using hwl;
using Iva.Diagroot;
using IvaDiag.Activity;
using IvaDiag.DataModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
namespace IvaDiag.UIFlow
{
    public abstract class IViewEOL : IUIView
    {
        protected abstract void UpdateState(int st);
        public abstract void UpdatePreCond(string mne, float v, Edituple<float, float, bool> edituple);
        public abstract void SetDataValue(int idx, string status, string result);
        public abstract void recievedIndex(int targetIndex);
        public abstract void UpdateIdent(string mne, string v);
        public abstract void UpdateDynVal(string mne, string v);

        public abstract void UpdateResVal(string mne, string v);
        public abstract void UpdateTime(List<Tuple<string, string, string>> p);
        public abstract void InitIdent(List<Tuple<string, string>> p);
        public abstract void InitPreCond(List<Tuple<string, string, string, string, string>> p);
        public abstract void InitDynList(List<Tuple<string, string, string>> p);
        public abstract void InitResList(List<Tuple<string, string, string>> p);
        public abstract void InitDynResult(List<Tuple<string, string, string>> p);  //newly added
        public abstract void InitParameter(List<Tuple<string, string, string>> p);
        public abstract void InitUI(int count, int codeLen, List<Tuple<string, string, string, string, string>> p, List<Tuple<string, string, string>> dynVals, List<Tuple<string, string, string>> resList);
        //public View Content => throw new NotImplementedException();
        public abstract View Content { get; }
        public View SubList { get { return new View { ViewType = ViewType.Default }; } }
        public View MainList { get { return new View { ViewType = ViewType.Default }; } }
        public bool IsLocked { get; private set; }
        /*  public event UIEventHandler UIEvent;*/
        public void Reload()
        {
            throw new NotImplementedException();
        }
        List<Tuple<string, string>> actlist = new List<Tuple<string, string>>();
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
        public event UIEventHandler UIEvent = delegate { throw new NotImplementedException(); };
        bool Started = false;
        bool Stopped = true;
        string[] timesplit;
        int idx = 0;
        public int flag = 0;
        public bool Act_OnOff(List<string> l, bool On)   //newly added to turn off/on Actuator
        {
            var srvcC3 = new RtnGenSendRecv
            {
                Param = new RoutineParam
                {
                    FF = sess.ECU.FF,
                }
            };
            foreach (var vs in l)
            {
                splact = ecu.GetActuator(vs);
                var param = splact.GetRoutineParam();
                if (On)
                {
                    //if (vs.Contains("speed")) continue;
                    srvcC3.Param.Service = Service.Get(ecu, param.Services[0], param.Start);
                }
                else
                {
                    srvcC3.Param.Service = Service.Get(ecu, param.Services[1], param.Start);
                }
                if (!srvcC3.ExecSync(sess))
                {
                    return false;
                }
            }
            flag++;
            return true;
        }
        public bool Act_OnOff(string l, bool On)   //newly added to turn off/on Actuator
        {
            var srvcC3 = new RtnGenSendRecv
            {
                Param = new RoutineParam
                {
                    FF = sess.ECU.FF,
                }
            };
            splact = ecu.GetActuator(l);
            var param = splact.GetRoutineParam();
            if (On)
            {
                srvcC3.Param.Service = Service.Get(ecu, param.Services[0], param.Start);
            }
            else
            {
                srvcC3.Param.Service = Service.Get(ecu, param.Services[1], param.Start);
            }
            if (!srvcC3.ExecSync(sess))
            {
                return false;
            }
            flag++;
            return true;
        }
        public bool Act_OnOff(ref Actuator splact, bool On)
        {
            var srvcC3 = new RtnGenSendRecv
            {
                Param = new RoutineParam
                {
                    FF = sess.ECU.FF,
                }
            };
            if (splact == null)
            {
                return false;
            }
            var param = splact.GetRoutineParam();
            if (On)
            {
                //srvcC3.Param.Service = Service.Get(ecu, param.Services[0], splact.time[0]);
                srvcC3.Param.Service = Service.Get(ecu, param.Services[0], param.Start);
            }
            else
            {
                srvcC3.Param.Service = Service.Get(ecu, param.Services[1], param.Start);
            }
            if (srvcC3.ExecSync(sess))
            {
                return true;
            }
            return false;
        }
        public void HandleActivity(UIEvent ev, object data)
        {
            act.time.Clear();
            switch (ev)
            {
                case UIFlow.UIEvent.Act1: Started = true; break;
                case UIFlow.UIEvent.Act2: Stop(); break;
                case UIFlow.UIEvent.Act4:
                    foreach (var T in (List<Tuple<string, string>>)data)
                    {
                        ActTime.Add(T.Item1); //TimerValue from Runtime
                        DelayTime.Add(T.Item2);
                    }
                    if (Act_OnOff(Actlist[0], false))    //To Turnoff/On Actuator
                        Started = true;
                    break;
            }
        }
        Dictionary<string, DynVal> ident = new Dictionary<string, DynVal>();
        Dictionary<string, DynVal> dynVals = new Dictionary<string, DynVal>();
        Dictionary<string, DynVal> results = new Dictionary<string, DynVal>();
        Dictionary<string, Edituple<float, float, bool>> preCondRes
            = new Dictionary<string, Edituple<float, float, bool>>();
        RtnDynVal rtnPreCondDynVal;
        RtnDynVal rtnIdent;
        RtnDynVal rtnDynVal;
        RtnDynVal rtnDynRes;
        List<Tuple<string, string, string, string, string>> preCondList;
        //List<Tuple<string, string>> InfoList = new List<Tuple<string, string>>();
        List<Tuple<string, string>> IdentList = new List<Tuple<string, string>>();
        List<Tuple<string, string, string>> dynValsList = new List<Tuple<string, string, string>>();
        List<Tuple<string, string, string>> resultsList = new List<Tuple<string, string, string>>();
        List<Tuple<string, string, string>> ParamList = new List<Tuple<string, string, string>>();
        List<string> ActTime = new List<string>();
        List<string> DelayTime = new List<string>();
        Actuator act;
        Actuator splact;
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
        int st = -1;
        AutoResetEvent stopTrigger = new AutoResetEvent(false);
        AutoResetEvent stopDone = new AutoResetEvent(false);
        RtnActuator rtnActuator;
        RtnActuator rtnActuator2;
        List<string> Actlist = new List<string>();
        protected string StatMsg;
        private void ParseAct_precond(ECUVariant ecu, string[] l)
        {
            Actlist.Clear();
            foreach (var d in l)
            {
                try
                {
                    if (d != "")
                    {
                        Actlist.Add(d);
                    }
                }
                catch (Exception ex)
                {
                    DBG.LogEx(this, ex);
                    throw new InvalidDataEntryException("E37: " + name + " Parameter List Failed");
                }
            }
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
                        ParamList.Add(new Tuple<string, string, string>(parts[0].ToString(), parts[1].ToString(), parts[2].ToString()));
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
        public void Init(Diagroot dr, object fnName)
        {
            name = fnName.ToString();
            this.dr = dr;
            ecu = dr.ActiveECU.GetECU();
            var fn = ecu.GetSplFunc(name);
            var param = new SplFnEOL_Param(fn.ViewParam);
            if (!int.TryParse(param.Delay, out delay))
                delay = 500;
            act = ecu.GetActuator(param.Actuator);
            if (act == null)
                throw new InvalidDataEntryException("Actuator '" + param.Actuator + "' not found");
            Started = false;
            Stopped = false;
            st = 0;
            sess = ECUSession.GetSession(dr.ActiveECU);
            //ParseReadInfo(ecu, param.PreCond);
            ParseIdent(ecu, param.Ident, ref ident, ref IdentList, ref rtnIdent);
            ParsePrecond(ecu, param.PreCond.Split(';'));
            ParseParameter(ecu, param.Parameter.Split(';'));
            ParseAct_precond(ecu, param.Act_precond.Split(','));
            ParseDynList(ecu, param.DynVals, ref dynVals, ref dynValsList, ref rtnDynVal);
            ParseDynList_Res(ecu, param.Result, ref results, ref resultsList, ref rtnDynRes);
           
            skDllParam = string.IsNullOrWhiteSpace(param.SKDll) ? null : ecu.GetCommParam(param.SKDll);
            //if (skDllParam != null)
            //{
            //    SKDll = new SeedKeyLoader();
            //    if (!SKDll.LoadDll(skDllParam))
            //        throw new InvalidDataEntryException("E161: " + "Seed Key dll load fault");
            //}
            if (skDllParam != null)
            {
                SKDll = new SeedKeyLoader();
                SKDll.LoadDll(skDllParam);
            }
            diagSessParam = param.DiagSession;
            InitUI(5, 5, preCondList, dynValsList, resultsList);
            RunFunc();
        }
        void ParseDynList(ECUVariant ecu,
            string dynList,
            ref Dictionary<string, DynVal> dic,
            ref List<Tuple<string, string, string>> list,
            ref RtnDynVal rtn)
        {
            list.Clear();
            dic.Clear();
            rtn?.Dispose();
            rtn = null;
            dic.Clear();
            var dyns = dynList.Split(',', ';');
            if (dyns.Length == 0) return;
            var actList = new List<DynVal>();
            //dic.Clear();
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
        void ParseDynList_Res(ECUVariant ecu,
   string dynList,
   ref Dictionary<string, DynVal> dic,
   ref List<Tuple<string, string, string>> list,
   ref RtnDynVal rtn)
        {
            list.Clear();
            dic.Clear();
            rtn?.Dispose();
            rtn = null;
            dic.Clear();
            var dyns = dynList.Split(',', ';');
            if (dyns.Length == 0) return;
            var actList = new List<DynVal>();
            //dic.Clear();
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
            InitResList(list);
            rtn = new RtnDynVal(actList);
        }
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
                    if (flag != 0) { Act_OnOff(Actlist, false); }
                    SetDataValue(idx, "failed", ex.Message);
                    DBG.LogEx(this, ex);
                    StatMsg = "Exception: " + ex.Message;
                    UpdateState(2);
                    stopDone.Set();
                    Stopped = true;
                    IsLocked = false;
                }
            })
            { Name = "Proc" + name }.Start();
        }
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
            //TestIdent();
        }
        int i = 0;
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
                        };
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
                        rtnIdent.ExecSync(sess);
                        foreach (var c in preCondRes)
                        {
                            if (!c.Value.Item3)
                            {
                                StatMsg = "Precondtion not passed";
                                UpdateState(st);
                                pass = false;//hardcoded one need to revert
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
                            // st = 3;
                            st = 99;
                            UpdateState(st);
                            rtnDynVal.Init(sess);
                            rtnDynVal.Valchanged += (mne, v) =>
                            {
                                UpdateDynVal(mne, v);
                            };
                            IsLocked = true;
                        }
                        if (Stopped) st = 5;
                        else
                        {
                            continue;
                        }
                        break;
                    case 99:
                        act.time.Clear();
                        if (i >= ParamList.Count)
                        {
                            st = 4;
                            i = 1;
                            break;
                        }
                        //  recievedIndex(2);
                        act = ecu.GetActuator(ParamList[i].Item1);
                        if (i == 0)
                        {
                            act.time.Add(ActTime[i]);
                        }
                        if (i == 1)
                        {
                            if (Act_OnOff(ref act, true))  //pumpMotor ON
                            {
                                SetDataValue(idx, "pump Turned ON", act.Result);
                                st = 99;
                                i++;
                                idx++;
                            }
                            break;
                        }
                        if (i == 2)
                        {
                            act.time.Add(ActTime[i]);
                            if (Act_OnOff(ref act, true))   //All inlet valves turned on
                                SetDataValue(idx, "Inlet Valves Turned ON", act.Result);
                            st = 99;
                            i++;
                            idx++;
                            break;
                        }
                        else if (i != 0 && i != 1)
                        {
                            act.time.Add(ActTime[i]);
                            act.time.Add(DelayTime[i]);
                        }
                        StatMsg = "Test Running...";
                        UpdateState(99);
                        st = 3;
                        break;
                    case 3:
                        rtnActuator = new RtnActuator(dr, act, () =>
                        {
                            Thread.Sleep(100);
                            SetDataValue(idx, act.Status, act.Result); //to update result and status as in Actuators
                                                                       // rtnDynVal.ExecSync(sess);
                        })
                        {
                            IgnoreCommonDiagSession = ignoreCommonDiagSession,
                            IgnoreCommonSKDLL = ignoreCommonSKDLL,
                            Retry = 3
                        };
                        if (!rtnActuator.ExecSyncEOL(sess))    //new fun for EOL
                        {
                            st = -1;
                            StatMsg = name + " Run failed: " + NegResp.Translate(rtnActuator.Resp);
                            UpdateState(st);
                            break;
                        }
                        else
                        if (Stopped)
                        {
                            st = rtnActuator.AllowStop ? 4 : 5;
                            //act.Result = "Stopped Successfully";
                        }//optional
                        else
                        {
                            st = 99;
                            i++;
                            idx++;
                        }
                        break;
                    case 4:
                        if (Act_OnOff(Actlist, false))
                        {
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
                        }
                        st = 5;
                        break;
                    case 5:
                        st = -1;
                        //if (Act_OnOff(Actlist, false))
                        //{
                        //    //SetDataValue(0,,,)
                        //  rtnDynVal.ExecSync(sess);
                        StatMsg = name + ": " + act.Status + ", " + act.Result;
                        //}
                        //else
                        //{
                        //    StatMsg = name + ": " + "failed" + ", ";
                        //    //StatMsg = name + ": " + act.Status + ", " + act.Result;
                        //}
                        UpdateState(st);
                        break;
                    case -1:
                    default:
                        stopTrigger.Set();
                        IsLocked = false;
                        Stopped = true;
                        stopDone.Set();
                        break;
                }
            }
        }  
    } 
}