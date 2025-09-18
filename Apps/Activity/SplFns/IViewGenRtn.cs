using hwl;
using Iva.Diagroot;
using IvaDiag.Activity;
using IvaDiag.DataModel;
using System;
using System.Collections.Generic;
using System.Threading;

namespace IvaDiag.UIFlow
{
    public abstract class IViewGenRtn : IUIView
    {
        protected abstract void UpdateState(int st);

        public abstract void UpdatePreCond(string mne, float v, Edituple<float, float, bool> edituple);
        public abstract void UpdateDynVal(string mne, string v);
        public abstract void UpdateResVal(string mne, string v);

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

        Dictionary<string, DynVal> dynVals = new Dictionary<string, DynVal>();
        Dictionary<string, DynVal> results = new Dictionary<string, DynVal>();
        Dictionary<string, Edituple<float, float, bool>> preCondRes
            = new Dictionary<string, Edituple<float, float, bool>>();
        RtnDynVal rtnPreCondDynVal;
        RtnDynVal rtnDynVal;
        RtnDynVal rtnDynRes;
        List<Tuple<string, string, string, string, string>> preCondList;
        List<Tuple<string, string>> InfoList = new List<Tuple<string, string>>();
        List<Tuple<string, string, string>> dynValsList = new List<Tuple<string, string, string>>();
        List<Tuple<string, string, string>> resultsList = new List<Tuple<string, string, string>>();
        void ParsePrecond(ECUVariant ecu, string p)
        {
            if (string.IsNullOrEmpty(p))
            {
                preCondList = null;
                rtnPreCondDynVal = null;
                return;
            }
            var l = p.Split(';');
            var actList = new List<DynVal>();
            preCondRes.Clear();
            preCondList = new List<Tuple<string, string, string, string, string>>();
            foreach (var d in l)
            {
                try
                {
                    var parts = d.Split(',');
                    var dp = ecu.GetDynValPar(parts[0]);
                    if (dp != null)
                    {
                        actList.Add(dp);
                        preCondRes.Add(dp.Mnemonic, new Edituple<float, float, bool>(float.Parse(parts[1]), float.Parse(parts[2]), false));
                        preCondList.Add(new Tuple<string, string, string, string, string>(
                            dp.Mnemonic, dp.DispText, dp.Unit, parts[1], parts[2]
                            ));
                    }
                }
                catch (Exception ex)
                {
                    DBG.LogEx(this, ex);
                    throw new InvalidDataEntryException("E36: " + name + "Parse Precond Failed");
                }
            }
            if (rtnPreCondDynVal != null)
                rtnPreCondDynVal.Dispose();
            rtnPreCondDynVal = new RtnDynVal(actList);
        }

        void ParseDynList(ECUVariant ecu,
            string dynList,
            ref Dictionary<string, DynVal> dic,
            ref List<Tuple<string, string, string>> list,
            ref RtnDynVal rtn)
        {
            var dyns = dynList.Split(',', ';');
            list.Clear();
            dic.Clear();
            rtn?.Dispose();
            rtn = null;
            if (dyns.Length == 0) return;
            var actList = new List<DynVal>();
            dic.Clear();
            foreach (var dyn in dyns)
            {
                try
                {
                    var dp = ecu.GetDynValPar(dyn);
                    if (dp != null)
                    {
                        actList.Add(dp);
                        dic.Add(dp.Mnemonic, dp);
                        list.Add(new Tuple<string, string, string>(
                            dp.Mnemonic,
                            dp.DispText,
                            dp.Unit
                            ));
                    }
                }
                catch (Exception ex)
                {
                    DBG.LogEx(this, ex);
                    throw new InvalidDataEntryException("E37: " + name + " Dyn List Failed");
                }
            }
            rtn = new RtnDynVal(actList);
        }

        Actuator act;
        CommSession sess;
        Diagroot dr;
        string name;
        public abstract void InitUI(string content, string imagePath,
            List<Tuple<string, string, string, string, string>> preCond, //id, name, unit, min, max
            List<Tuple<string, string, string>> dynVals, //id, name, unit
            List<Tuple<string, string, string>> resList //id, name, unit
            );
        int delay;
        cCommParam skDllParam;
        string diagSessParam;
        ECUVariant ecu;
        SeedKeyLoader SKDll;
        public void Init(Diagroot dr, object fnName)
        {
            name = fnName.ToString();
            this.dr = dr;
            ecu = dr.ActiveECU.GetECU();
            var fn = ecu.GetSplFunc(name);
            var param = new SplFnGenRtn_Param(fn.ViewParam);

            if (!int.TryParse(param.Delay, out delay))
                delay = 100;

            act = ecu.GetActuator(param.Actuator);
            if (act == null)
                throw new InvalidDataEntryException("Actuator '" + param.Actuator + "' not found");

            Started = false;
            Stopped = false;
            st = 0;
            sess = ECUSession.GetSession(dr.ActiveECU);
            ParseReadInfo(ecu, param.PreCond);
            ParsePrecond(ecu, param.PreCond);
            ParseDynList(ecu, param.DynVals, ref dynVals, ref dynValsList, ref rtnDynVal);
            ParseDynList(ecu, param.Result, ref results, ref resultsList, ref rtnDynRes);
            diagSessParam = param.DiagSession;
            skDllParam = string.IsNullOrWhiteSpace(param.SKDll) ? null : ecu.GetCommParam(param.SKDll);
            if (skDllParam != null)
            {
                SKDll = new SeedKeyLoader();
                if (!SKDll.LoadDll(skDllParam))
                    throw new InvalidDataEntryException("E161: " + "Seed Key dll load fault");
            }

            InitUI(param.Text, dr.GetImagePath(param.Image),
                preCondList,
                dynValsList.Count > 0 ? dynValsList : null,
                resultsList.Count > 0 ? resultsList : null
                );
            RunFunc();
        }

        private void ParseReadInfo(ECUVariant ecu, string preCond)
        {
            var e = ecu.Identification;
            List<Tuple<string, string>> r = new List<Tuple<string, string>>();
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
                    StatMsg = "Exception: " + ex.Message;
                    UpdateState(-1);
                    stopDone.Set();
                    Stopped = true;
                    IsLocked = false;
                }
            })
            { Name = "Proc" + name }.Start();
        }
        void RunFuncProc()
        {
            bool ignoreCommonDiagSession = false;
            bool ignoreCommonSKDLL = false;
            while (true)
            {
                stopTrigger.WaitOne(delay);

                switch (st)
                {
                    case 0:
                        if (rtnPreCondDynVal != null)
                        {
                            rtnPreCondDynVal.Init(sess);
                            rtnPreCondDynVal.Valchanged += (mne, v) =>
                            {
                                var min = preCondRes[mne].Item1;
                                var max = preCondRes[mne].Item2;
                                preCondRes[mne].Item3 = float.TryParse(v, out float f)
                                 ? (f > max ? false : f < min ? false : true)
                                 : false;
                                UpdatePreCond(mne, f, preCondRes[mne]);
                            };
                        }
                        st = 1;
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
                        foreach (var c in preCondRes)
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
                        if (string.IsNullOrWhiteSpace(diagSessParam) != true)
                        {
                            ignoreCommonDiagSession = true;
                            #region StartDiag
                            var parts = diagSessParam.Split(':');
                            if (parts.Length != 2)
                                throw new InvalidDataEntryException("E265: " + "DiagSession Service");

                            var srvcDiag = new RtnGenSendRecv
                            {
                                Param = new RoutineParam
                                {
                                    FF = sess.ECU.FF,
                                    Service = Service.Get(ecu, parts[0], parts[1]),
                                }
                            };

                            if (!srvcDiag.ExecSync(sess))
                            {
                                StatMsg = "DiagSession Err: " + srvcDiag.Resp.Result;
                                st = -1;
                                UpdateState(st);
                                IsLocked = false;
                                break;
                            }

                            #endregion
                        }

                        if (skDllParam != null)
                        {
                            #region Seed&Key
                            ignoreCommonSKDLL = true;
                            if (!SKDll.Execute(dr, out string msg, out ECUResponse resp))
                            {
                                StatMsg = msg;
                                st = -1;
                                UpdateState(st);
                                return;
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
                            rtnDynVal.Init(sess);
                            rtnDynVal.Valchanged += (mne, v) =>
                            {
                                UpdateDynVal(mne, v);
                            };
                            IsLocked = true;
                        }
                        if (Stopped) st = 5;
                        break;
                    case 3:
                        rtnActuator = new RtnActuator(dr, act, () =>
                        {
                            Thread.Sleep(100);
                            rtnDynVal.ExecSync(sess);
                        })
                        {
                            IgnoreCommonDiagSession = ignoreCommonDiagSession,
                            IgnoreCommonSKDLL = ignoreCommonSKDLL,
                            Retry = 3
                        };
                        if (!rtnActuator.ExecSync(sess))
                        {
                            st = -1;
                            StatMsg = name + " Run failed: " + NegResp.Translate(rtnActuator.Resp);
                            UpdateState(st);
                            break;
                        }
                        else

                        if (Stopped)
                            st = rtnActuator.AllowStop ? 4 : 5;
                        else
                            st = 4;
                        break;

                    case 4:
                        if (rtnDynRes != null)
                        {
                            rtnDynRes.Init(sess);
                            rtnDynRes.Valchanged += (mne, v) =>
                            {
                                UpdateResVal(mne, v);
                            };
                            if (!rtnDynRes.ExecSync(sess))
                            {
                                st = -1;
                                StatMsg = name + " Results Read failed: " + NegResp.Translate(rtnDynRes.Resp);
                                UpdateState(st);
                                break;
                            }
                        }
                        st = 5;
                        break;

                    case 5:
                        st = -1;
                        StatMsg = name + ": " + act.Status + ", " + act.Result;// (Stopped ? " Aborted" : " Completed Successfully...");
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
            rtnDynVal?.Dispose();
            rtnPreCondDynVal?.Dispose();
        }
    }
}
