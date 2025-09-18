using hwl;
using Iva.Diagroot;
using IvaDiag.Activity;
using IvaDiag.DataModel;
using System;
using System.Collections.Generic;
using System.Threading;

namespace IvaDiag.UIFlow
{
    public abstract class IViewSPCS : IUIView
    {
        public abstract void UpdatePreCond(string mne, float v, Edituple<float, float, bool> edituple);
        protected abstract void UpdateState(int st);
        public abstract void UpdateMDPList(int v, List<Tuple<string, string, string>> b4List);
        protected abstract void InitMDPList(int injCount, int arrCount);
        public abstract void InitPreCond(List<Tuple<string, string, string, string, string>> p);

        public abstract View Content { get; }

        public View SubList { get { return new View { ViewType = ViewType.Default }; } }
        public View MainList { get { return new View { ViewType = ViewType.Default }; } }
        public bool IsLocked { get; set; }

        public event UIEventHandler UIEvent = delegate { throw new NotImplementedException(); };
        bool Started = false;
        public void HandleActivity(UIEvent ev, object data)
        {
            switch (ev)
            {
                case UIFlow.UIEvent.Act1: Started = true; break;
                case UIFlow.UIEvent.Act2: Stop(); break;
            }
        }

        Dictionary<string, DynVal> mdpList = new Dictionary<string, DynVal>();
        Dictionary<string, Edituple<float, float, bool>> precond = new Dictionary<string, Edituple<float, float, bool>>();
        RtnDynVal rtnPreCondDynVal;
        RtnDynVal rtnMDP;
        void ParsePrecond(ECUVariant ecu, string[] l)
        {
            var actList = new List<DynVal>();
            var pList = new List<Tuple<string, string, string, string, string>>();
            precond.Clear();
            foreach (var d in l)
            {
                try
                {
                    var parts = d.Split(',');
                    var dp = ecu.GetDynValPar(parts[0]);
                    if (dp != null)
                    {
                        actList.Add(dp);
                        precond.Add(dp.Mnemonic, new Edituple<float, float, bool>(float.Parse(parts[1]), float.Parse(parts[2]), false));
                        pList.Add(new Tuple<string, string, string, string, string>(
                            dp.Mnemonic, dp.DispText, dp.Unit, parts[1], parts[2]
                            ));
                    }
                }
                catch (Exception ex)
                {
                    DBG.LogEx(this, ex);
                    throw new InvalidDataEntryException("E38: " + "SPCS Precond Failed");
                }
            }
            InitPreCond(pList);
            if (rtnPreCondDynVal != null) rtnPreCondDynVal.Dispose();
            rtnPreCondDynVal = new RtnDynVal(actList);
        }

        void ParseMDP(ECUVariant ecu, string mdp, int injCount, int arrCount)
        {
            var actList = new List<DynVal>();
            mdpList.Clear();
            for (int inj = 0; inj < injCount; inj++)
                for (int arr = 0; arr < arrCount; arr++)
                {
                    try
                    {
                        var dp = ecu.GetDynValPar(mdp + "_" + inj + "_" + arr);
                        if (dp != null)
                        {
                            actList.Add(dp);
                            mdpList.Add(dp.Mnemonic, dp);
                        }
                    }
                    catch (Exception ex)
                    {
                        DBG.LogEx(this, ex);
                        throw new InvalidDataEntryException("E39: " + "SPCS MDP List Failed");
                    }
                }
            rtnMDP?.Dispose();
            rtnMDP = new RtnDynVal(actList);
        }

        Actuator act;
        CommSession sess;
        protected List<Tuple<string, string, string>> B4List;
        protected List<Tuple<string, string, string>> AfterList;
        protected List<Tuple<string, string, string>> CurList;
        Diagroot dr;
        int delay;
        cCommParam skDllParam;
        ECUVariant ecu;
        SeedKeyLoader SKDll;
        public void Init(Diagroot dr, object routine)
        {
            this.dr = dr;
            ecu = dr.ActiveECU.GetECU();
            var fn = ecu.GetSplFunc(routine.ToString());
            var param = new SplFnSPCS_Param(fn.ViewParam);

            if (!int.TryParse(param.Delay, out delay))
                delay = 100;

            act = ecu.GetActuator(param.Actuator);
            if (act == null)
                throw new InvalidDataEntryException("Actuator '" + param.Actuator + "' not found");

            Started = false;
            Stopped = false;
            st = 0;
            sess = ECUSession.GetSession(dr.ActiveECU);
            InitMDPList(param.InjCount, param.ArrCount);
            ParseMDP(ecu, param.MDP, param.InjCount, param.ArrCount);
            ParsePrecond(ecu, param.PreCond.Split(';'));
            rtnMDP.Init(sess);

            rtnPreCondDynVal.Init(sess);
            rtnPreCondDynVal.Valchanged += (mne, v) =>
            {
                var min = precond[mne].Item1;
                var max = precond[mne].Item2;
                precond[mne].Item3 = float.TryParse(v, out float f)
                 ? (f > max ? false : f < min ? false : true)
                 : false;
                UpdatePreCond(mne, f, precond[mne]);
            };
            skDllParam = string.IsNullOrWhiteSpace(param.SKDll) ? null : ecu.GetCommParam(param.SKDll);
            if (skDllParam != null)
            {
                SKDll = new SeedKeyLoader();
                if (!SKDll.LoadDll(skDllParam))
                    throw new InvalidDataEntryException("E144: " + "Seed Key dll load fault");
            }
            RunFunc();
        }

        int st = -1;
        AutoResetEvent stopTrigger = new AutoResetEvent(false);
        AutoResetEvent stopDone = new AutoResetEvent(false);
        RtnActuator rtnActuator;
        protected string StatMsg;
        void RunFunc()
        {
            new Thread(/*handled*/() =>
            {
                stopTrigger.Reset();
                stopDone.Reset();
                Stopped = false;
                try { RunFuncProc(); }
                catch (Exception ex)
                {
                    DBG.LogEx(this, ex);
                    StatMsg = "Ëxception: " + ex.Message;
                    UpdateState(-1);
                    stopDone.Set();
                    Stopped = true;
                    IsLocked = false;
                }
            })
            { Name = "ProcSPCS" }.Start();
        }
        void RunFuncProc()
        {
            while (true)
            {
                stopTrigger.WaitOne(delay);

                switch (st)
                {
                    case 0:// Record before values
                        if (!rtnMDP.ExecSync(sess))
                        {
                            StatMsg = "MDP Read failed: " + NegResp.Translate(rtnMDP.Resp);
                            st = -1;
                            UpdateState(st);
                            break;
                        }
                        B4List = new List<Tuple<string, string, string>>();
                        CurList = new List<Tuple<string, string, string>>();
                        AfterList = new List<Tuple<string, string, string>>();
                        foreach (var d in mdpList.Values)
                            B4List.Add(new Tuple<string, string, string>(d.DispText, d.Value, d.Unit));
                        UpdateMDPList(0, B4List);
                        st = 1;
                        if (Stopped) st = 5;
                        break;

                    case 1:// start precond check
                        if (Stopped)
                        {
                            st = 5;
                            break;
                        }
                        if (rtnPreCondDynVal == null)
                        {
                            st = 2;
                            UpdateState(st);
                            break;
                        }
                        bool pass = true;
                        rtnPreCondDynVal.ExecSync(sess);
                        foreach (var c in precond)
                        {
                            if (!c.Value.Item3)
                            {
                                StatMsg = "Precondtion not passed";
                                UpdateState(st);
                                pass = false;
                                break;
                            }
                        }
                        if (pass)
                        {
                            StatMsg = "Precondtion OK, waiting for Start";
                            UpdateState(2);
                            if (Started)
                                st = 2;
                        }
                        break;
                    case 2:
                        if (skDllParam != null)
                        {
                            #region Seed&Key
                            SKDll.LoadDll(skDllParam);
                            if (!SKDll.Execute(dr, out string msg, out ECUResponse resp))
                            {
                                StatMsg = msg;
                                st = -1;
                                UpdateState(st);
                                break;
                            }
                            #endregion
                        }
                        st = 21;
                        break;
                    case 21:
                        if (Started)
                        {
                            st = 3;
                            StatMsg = "Test Running...";
                            UpdateState(st);
                            IsLocked = true;
                        }
                        if (Stopped) st = 5;
                        break;
                    case 3:
                        rtnActuator = new RtnActuator(dr, act, () =>
                        {
                            Thread.Sleep(100);
                            if (rtnMDP.ExecSync(sess))
                            {
                                CurList.Clear();
                                foreach (var d in mdpList.Values)
                                    CurList.Add(new Tuple<string, string, string>(d.DispText, d.Value, d.Unit));
                                UpdateMDPList(1, CurList);
                            }
                        })
                        { Retry = 3 };
                        if (!rtnActuator.ExecSync(sess))
                        {
                            st = -1;
                            StatMsg = "SPCS Run failed: " + NegResp.Translate(rtnActuator.Resp);
                            UpdateState(st);
                            break;
                        }
                        st = 4;
                        if (Stopped) st = 5;
                        break;

                    case 4:
                        if (!rtnMDP.ExecSync(sess))
                        {
                            st = -1;
                            StatMsg = "MDP Read failed: " + NegResp.Translate(rtnMDP.Resp);
                            UpdateState(st);
                            break;
                        }
                        foreach (var d in mdpList.Values)
                            AfterList.Add(new Tuple<string, string, string>(d.DispText, d.Value, d.Unit));
                        UpdateMDPList(2, AfterList);
                        st = 5;
                        break;

                    case 5:
                        st = -1;
                        StatMsg = Stopped ? "SPCS Aborted" : "SPCS Completed Successfully...";
                        UpdateState(st);
                        break;

                    case -1:
                    default:
                        stopTrigger.Set();
                        IsLocked = false;
                        Stopped = true;
                        stopDone.Set();
                        return;
                }
            }
        }


        public void Reload()
        {
        }
        bool Stopped = true;
        public void Stop()
        {
            if (Stopped) return;
            Stopped = true;
            stopTrigger.Set();
            rtnActuator?.Stop();
            StatMsg = "User Aborted";
            stopDone.WaitOne();
            rtnActuator?.Dispose();
            rtnMDP?.Dispose();
            rtnPreCondDynVal?.Dispose();
        }
    }
}
