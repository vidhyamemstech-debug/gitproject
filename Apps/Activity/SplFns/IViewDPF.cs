using hwl;
using Iva.Diagroot;
using IvaDiag.Activity;
using IvaDiag.DataModel;
using System;
using System.Collections.Generic;

namespace IvaDiag.UIFlow
{
    public abstract class IViewDPF : IUIView
    {
        public abstract View Content { get; }
        public bool IsLocked { get; private set; }
        public View SubList { get { return new View { ViewType = ViewType.Default }; } }
        public View MainList { get { return new View { ViewType = ViewType.Default }; } }

        public event UIEventHandler UIEvent = delegate { throw new NotImplementedException(); };
        public abstract void InitUI(Tuple<int, string>[] cases, string ecuName);
        public abstract void UpdateFields(Tuple<string, string, string, string, bool>[] dyns);
        public abstract void UpdateStatus(bool success, string text);
        int curCase;
        public void HandleActivity(UIEvent ev, object data)
        {
            switch (ev)
            {
                case UIFlow.UIEvent.Act1: //Read
                    curCase = (int)data;
                    Reload();
                    break;
                case UIFlow.UIEvent.Act2: //write
                    var t = (Tuple<int, Tuple<string, string>[]>)data;
                    Write(t.Item1, t.Item2);
                    break;
            }
        }
        Diagroot dr;
        SplFnDPF_Param param;
        cCommParam skDllParam;
        string RtnType;

        public void Init(Diagroot dr, object view)
        {
            this.dr = dr;
            var ecu = dr.ActiveECU.GetECU();
            var fn = ecu.GetSplFunc(view.ToString());
            RtnType = fn.RoutineParam;
            param = new SplFnDPF_Param(fn.ViewParam);
            if (!string.IsNullOrWhiteSpace(param.SKDll))
            {
                SKDll = new SeedKeyLoader();
                skDllParam = ecu.GetCommParam(param.SKDll);
                SKDll.LoadDll(skDllParam);
            }
            InitUI(GetCaseNames(param.Cases), dr.ActiveECU.ECUName);
            allDyns = GetDynVals(ecu, param.Dyns);
            curCase = 0;
            Reload();
        }
        Dictionary<string, DynVal> allDyns;
        private Dictionary<string, DynVal> GetDynVals(ECUVariant ecu, string[] items)
        {
            var ret = new Dictionary<string, DynVal>();
            if (items != null) foreach (var v in items)
                {
                    var d = ecu.GetDynValPar(v);
                    if (d == null) continue;
                    ret.Add(d.Mnemonic, d);
                }
            return ret;
        }
        Dictionary<int, SplFnDPF_Case> cases;
        private Tuple<int, string>[] GetCaseNames(SplFnDPF_Case[] cases)
        {
            this.cases = new Dictionary<int, SplFnDPF_Case>();
            var ret = new List<Tuple<int, string>>();
            if (cases != null)
            {
                foreach (var c in cases)
                {
                    ret.Add(new Tuple<int, string>(c.CaseNo, c.CaseName));
                    this.cases.Add(c.CaseNo, c);
                }
            }
            return ret.ToArray();
        }

        SeedKeyLoader SKDll;
        public void Reload()
        {
            IsLocked = true;
            var sess = ECUSession.GetSession(dr.ActiveECU);
            var ecu = dr.ActiveECU.GetECU();

            #region StartDiag
            var parts = param.DiagSession.Split(':');
            if (parts.Length == 2)
            {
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
                    UpdateStatus(false, "StartDiag Err: " + srvcDiag.Resp.Result);
                    IsLocked = false;
                    return;
                }
            }
            #endregion

            #region Seed&Key
            if (!SKDll.Execute(dr, out string msg, out ECUResponse resp))
            {
                UpdateStatus(false, "Seed Key Err: " + resp.Result);
                IsLocked = false;
                return;
            }
            #endregion
            var rtn = new RtnDynVal(allDyns.Values);
            rtn.Init(sess);
            if (!rtn.ExecSync(sess))
            {
                UpdateStatus(false, "Read Err: " + rtn.Resp.Result);
                IsLocked = false;
                return;
            }

            var r = new List<Tuple<string, string, string, string, bool>>();
            if (curCase == 0)
            {
                foreach (var d in allDyns.Values)
                    r.Add(new Tuple<string, string, string, string, bool>(d.Mnemonic, d.DispText, d.Value, d.Unit, true));
            }
            else
            {
                bool @readonly = false;
                //if (curCase == 6)
                //@readonly = false;
                foreach (var k in cases[curCase].Dyns)
                {
                    if (string.IsNullOrEmpty(k)) continue;
                    var d = allDyns[k];
                    r.Add(new Tuple<string, string, string, string, bool>
                        (d.Mnemonic, d.DispText, d.Value, d.Unit, @readonly));
                }

            }
            UpdateStatus(true, "Read Success");
            UpdateFields(r.ToArray());
            IsLocked = false;
        }

        public void Write(int caseNo, Tuple<string, string>[] data)
        {
            IsLocked = true;
            var sess = ECUSession.GetSession(dr.ActiveECU);
            var ecu = dr.ActiveECU.GetECU();

            #region StartDiag
            var parts = param.DiagSession.Split(':');
            if (parts.Length != 2)
                throw new InvalidDataEntryException("E32: " + "C3i-Diag Service");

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
                UpdateStatus(false, "StartDiag Err: " + srvcDiag.Resp.Result);
                IsLocked = false;
                return;
            }

            #endregion

            #region Seed&Key
            if (!SKDll.Execute(dr, out string msg, out ECUResponse resp))
            {
                UpdateStatus(false, "Seed Key Err: " + resp.Result);
                IsLocked = false;
                return;
            }
            #endregion
            var srvcC3 = new RtnGenSendRecv
            {
                Param = new RoutineParam
                {
                    FF = sess.ECU.FF,
                }
            };
            srvcC3.Param.Service = Service.Get(ecu, param.WriteSrvc, "");
            srvcC3.Param.Service.Req[3] = (byte)caseNo;
            for (var i = 0; i < data.Length; i++)
            {
                var d = allDyns[data[i].Item1];
                d.Reverse(srvcC3.Param.Service.Req, data[i].Item2);
            }
            if (!srvcC3.ExecSync(sess))
            {
                UpdateStatus(false, "Write Err: " + srvcC3.Resp.Result);
                IsLocked = false;
                return;
            }
            //FillInjBytes(data[i], srvcC3.Param.Service.Req, 3);
            UpdateStatus(true, "Write Success");
            IsLocked = false;
        }
        public void Stop()
        {
        }
    }
}
