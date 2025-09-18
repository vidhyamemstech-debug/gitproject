using hwl;
using Iva.Diagroot;
using IvaDiag.Activity;
using IvaDiag.DataModel;
using System;
using System.Collections.Generic;
using System.Threading;

namespace IvaDiag.UIFlow
{
    public abstract class IViewEvacFill : IUIView
    {
        protected abstract void UpdateState(int st);
        public abstract void UpdatePreCond(string mne, float v, Edituple<float, float, bool> edituple);
        public abstract void UpdateIdent(string mne, string v);
        public abstract void UpdateDynVal(string mne, string v);
        public abstract void UpdateResVal(string mne, string v);
        public abstract void UpdateTime(List<Tuple<string, string, string>> p);
        public abstract void InitIdent(List<Tuple<string, string>> p);
        public abstract void InitPreCond(List<Tuple<string, string, string, string, string>> p);
        public abstract void InitDynList(List<Tuple<string, string, string>> p);
        public abstract void InitDynResult(List<Tuple<string, string, string>> p);  //newly added
        public abstract void InitParameter(List<Tuple<string, string, string, string>> p);
        public abstract void InitUI(int count, int codeLen, List<Tuple<string, string, string, string, string>> p, List<Tuple<string, string, string>> dynVals, List<Tuple<string, string, string>> resList);
        public abstract View Content { get; }
        public bool IsLocked { get; private set; }
        public View SubList { get { return new View { ViewType = ViewType.Default }; } }
        public View MainList { get { return new View { ViewType = ViewType.Default }; } }

        public event UIEventHandler UIEvent;
        bool Started = false;
        //public List<string> bytes = new List<string>();
        public void HandleActivity(UIEvent ev, object data)
        {
            switch (ev)
            {
                case UIFlow.UIEvent.Act1: Started = true; break;
                case UIFlow.UIEvent.Act2: Stop(); break;
                case UIFlow.UIEvent.Act3:
                    var list = (List<Tuple<string, string>>)data;


                    foreach (var d in list)
                    {
                        //act.time.Add(d.Item17;
                        act.time.Add(d.Item2);
                        //bytes.Add(byte.Parse(d.Item2));

                    }
                    // act.time.(bytes);
                    Started = true;
                    break;
            }
        }


        Actuator act;
        Actuator act2;
        string adj_eol;
        CommSession sess;
        protected List<Tuple<string, string, string>> B4List;
        protected List<Tuple<string, string, string>> AfterList;
        protected List<Tuple<string, string, string>> CurList;
        Diagroot dr;
        int delay;
        cCommParam skDllParam;
        ECUVariant ecu;
        SeedKeyLoader SKDll;
        int st = -1;
        string name;
        string diagSessParam;
        SplFnEvacFill_Param param;
        Adjustment adj;
        public void Init(Diagroot dr, object routine)
        {
            name = routine.ToString();
            this.dr = dr;
            ecu = dr.ActiveECU.GetECU();
            var fn = ecu.GetSplFunc(routine.ToString());
            param = new SplFnEvacFill_Param(fn.ViewParam);

            if (!int.TryParse(param.Delay, out delay))
                delay = 500;
            var aa = param.Actuator.Split(',');
            if (aa.Length != 2)
                throw new InvalidDataEntryException("Actuator '" + param.Actuator + "' should be in the form act1,act2");
            act = ecu.GetActuator(aa[0]); //initialize act2
            act2 = ecu.GetActuator(aa[1]);
            if (act == null)
                throw new InvalidDataEntryException("Actuator '" + param.Actuator + "' not found");

            Started = false;
            Stopped = false;
            st = 0;
            sess = ECUSession.GetSession(dr.ActiveECU);
            ParsePrecond(ecu, param.PreCond.Split(';'));
            ParseIdent(ecu, param.Ident, ref ident, ref IdentList, ref rtnIdent);
            ParseParameter(ecu, param.Parameter.Split(';'));
            ParseDynList(ecu, param.DynVals, ref dynVals, ref dynValsList, ref rtnDynVal);
            adj_eol = param.Adjustment;
            skDllParam = string.IsNullOrWhiteSpace(param.SKDll) ? null : ecu.GetCommParam(param.SKDll);
            if (skDllParam != null)
            {
                SKDll = new SeedKeyLoader();
                SKDll.LoadDll(skDllParam);
            }
            diagSessParam = param.DiagSession;
            //ParseDynResult()
            ParseDynList_Res(ecu, param.Result, ref results, ref resultsList, ref rtnDynRes);
            InitUI(5, 5, preCondList, dynValsList, resultsList);
            RunFunc();
        }
        void write_eol(byte val)
        {
            var srvcC3 = new RtnGenSendRecv
            {
                Param = new RoutineParam
                {
                    FF = sess.ECU.FF,
                }
            };
            #region Seed&Key
            if (skDllParam != null && !SKDll.Execute(dr, out string msg, out ECUResponse resp))
            {
                return;
            }
            #endregion
            if (adj_eol != null)
            {
                adj = ecu.GetAdjustment(adj_eol);
                var param = adj.GetRoutineParam();
                srvcC3.Param.Service = Service.Get(ecu, param.WriteSrvc, param.WriteParam + "," + val.ToString());
                if (!srvcC3.ExecSync(sess)) { throw new InvalidDataEntryException(" Test Completed, EOL_WRITE FAILED"); }
            }

        }
        void ParseDynList_Res(ECUVariant ecu,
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
            dynValsList = list;
            InitDynResult(list);
            rtn = new RtnDynVal(actList);
        }
        void ParseDynListresult(ECUVariant ecu,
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
            dynValsList = list;
            InitDynList(list);
            rtn = new RtnDynVal(actList);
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
            dynValsList = list;
            InitDynList(list);
            rtn = new RtnDynVal(actList);
        }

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

        Dictionary<string, DynVal> ident = new Dictionary<string, DynVal>();
        Dictionary<string, DynVal> dynVals = new Dictionary<string, DynVal>();
        Dictionary<string, DynVal> results = new Dictionary<string, DynVal>();
        Dictionary<string, Edituple<float, float, bool>> preCondRes = new Dictionary<string, Edituple<float, float, bool>>();
        RtnDynVal rtnPreCondDynVal;
        RtnDynVal rtnIdent;
        RtnDynVal rtnDynVal;
        RtnDynVal rtnDynRes;
        List<Tuple<string, string, string, string, string>> preCondList;
        List<Tuple<string, string, string>> dynValsList = new List<Tuple<string, string, string>>();
        List<Tuple<string, string>> IdentList = new List<Tuple<string, string>>();
        List<Tuple<string, string, string, string>> ParamList = new List<Tuple<string, string, string, string>>();
        List<Tuple<string, string, string>> resultsList = new List<Tuple<string, string, string>>();
        RtnDynVal rtnMDP;
        private void ParsePrecond(ECUVariant ecu, string[] l)
        {
            var actList = new List<DynVal>();
            var pList = new List<Tuple<string, string, string, string, string>>();
            preCondRes.Clear();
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
            preCondList = pList;
            InitPreCond(pList);
            if (rtnPreCondDynVal != null) rtnPreCondDynVal.Dispose();
            rtnPreCondDynVal = new RtnDynVal(actList);
        }

        private void ParseIdent(ECUVariant ecu, string identList, ref Dictionary<string, DynVal> dic, ref List<Tuple<string, string>> list, ref RtnDynVal rtn)
        {
            IdentList.Clear();
            dic.Clear();
            list.Clear();
            var splDyn = identList.Split(',');
            var actList = new List<DynVal>();
            foreach (var dyn in splDyn)
            {
                try
                {
                    var dp = ecu.GetDynValPar(dyn);
                    if (dp != null)
                    {
                        actList.Add(dp);
                        dic.Add(dp.Mnemonic, dp);
                        list.Add(new Tuple<string, string>(
                           dp.Mnemonic,
                           dp.DispText
                            ));
                    }
                }
                catch (Exception ex)
                {
                    DBG.LogEx(this, ex);
                    throw new InvalidDataEntryException("E37: " + name + " Dyn List Failed");
                }
            }
            InitIdent(list);
            rtn = new RtnDynVal(actList);
            TestIdent();
        }

        private void ParseParameter(ECUVariant ecu, string[] l)
        {
            ParamList.Clear();
            foreach (var d in l)
            {
                try
                {
                    if (d != "")
                    {
                        var parts = d.Split(',');
                        ParamList.Add(new Tuple<string, string, string, string>("Evac & Fill Test", parts[0].ToString(), parts[1].ToString(), parts[2].ToString()));
                    }

                }
                catch (Exception ex)
                {
                    DBG.LogEx(this, ex);
                    throw new InvalidDataEntryException("E37: " + name + " Parameter List Failed");
                }

            }
            InitParameter(ParamList);
        }
        public void Reload()
        {
            throw new NotImplementedException();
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
        private void TestIdent()
        {
            rtnIdent.Init(sess);
            rtnIdent.Valchanged += (mne, v) =>
            {
                UpdateIdent(mne, v);
            };
            rtnIdent.ExecSync(sess);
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
                        rtnIdent.Init(sess);
                        rtnIdent.Valchanged += (mne, v) =>
                        {
                            UpdateIdent(mne, v);
                        };       //uncommented one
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
                        //rtnIdent.ExecSync(sess);
                        bool pass = true;
                        rtnPreCondDynVal.ExecSync(sess);
                        foreach (var c in preCondRes)
                        {
                            if (!c.Value.Item3)
                            {
                                StatMsg = "Precondtion not passed";
                                UpdateState(st);
                                pass = false;//hardcode by satheesh
                                st = 2;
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
                        skDllParam = string.IsNullOrWhiteSpace(param.SKDll) ? null : ecu.GetCommParam(param.SKDll);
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
                        rtnActuator = new RtnActuator(dr, act, act2, () =>
                        {
                            Thread.Sleep(100);
                            rtnDynVal.ExecSync(sess);
                        })   //we have to do function overload
                        {
                            IgnoreCommonDiagSession = ignoreCommonDiagSession,
                            IgnoreCommonSKDLL = ignoreCommonSKDLL,
                            Retry = 3
                        };
                        if (!rtnActuator.ExecSync2(sess))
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
                        if (act.Status == "Completed")
                        {
                            write_eol(170);
                        }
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
    }//CLASSS
}//nameSpaCE
