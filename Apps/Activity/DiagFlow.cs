using hwl;
using Iva.Diagroot;
using IvaDiag.Activity;
using IvaDiag.DataModel;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;

namespace IvaDiag.UIFlow
{
    public interface IUIView
    {
        event UIEventHandler UIEvent;
        View Content { get; }
        View SubList { get; }
        View MainList { get; }
        void Init(Diagroot dr, object param);
        void Reload();
        void Stop();
        void HandleActivity(UIEvent ev, object data);
        bool IsLocked { get; }
    }

    public enum ViewType
    {
        Hide, Prev, Set,
        Default
    }
    public class View
    {
        public ViewType ViewType;
        public Object Widget;
    }

    public abstract class IViewVehSel : IUIView
    {
        public abstract View Content { get; }
        public View SubList { get { return new View { ViewType = ViewType.Hide }; } }
        public View MainList { get { return new View { ViewType = ViewType.Hide }; } }
        public bool IsLocked { get { return false; } }
        public abstract event UIEventHandler UIEvent;
        public abstract void Init(Diagroot dr, object param);
        public void Stop() { /* ignore */ }
        public void Reload() { /* ignore */}
        public void HandleActivity(UIEvent ev, object data) { /* ignore */ }

    }

    public abstract class IViewSplFn : IUIView
    {
        public abstract View Content { get; }
        public View SubList { get { return new View { ViewType = ViewType.Default }; } }
        public View MainList { get { return new View { ViewType = ViewType.Default }; } }

        public event UIEventHandler UIEvent = delegate { throw new NotImplementedException(); };
        public void HandleActivity(UIEvent ev, object data) { /* ignore */ }
        public abstract void UpdateSubList(string[] l, SelectedUIHandler callback);
        IUIView curFnView;
        string curFn;
        public bool IsLocked { get { return curFnView == null ? false : curFnView.IsLocked; } }
        ECUVariant ecu;
        public void Init(Diagroot dr, object param)
        {
            ecu = dr.ActiveECU.GetECU();
            curFn = "";
            string[] l = ecu.GetSplFuncList();
            var r = new List<string>();
            if (group == "Special Functions")
            {
                foreach (var ll in l)
                {
                    if (ll.Contains(";"))
                        continue;
                    r.Add(ll);
                }
            }
            else
            {
                foreach (var ll in l)
                {
                    var parts = ll.Split(';');
                    if (parts.Length == 1) continue;
                    var n = parts[0].Trim();
                    if (n == group)
                        r.Add(parts[1].Trim());
                }
            }
            UpdateSubList(r.ToArray(),
                (v, fn) =>
                {
                    if (v == null) return;
                    if (curFnView != null && curFnView.IsLocked) return;
                    if (curFnView == v && curFn == fn)
                    {
                        curFnView?.Reload();
                        return;
                    }
                    curFnView?.Stop();
                    curFnView = v;
                    curFnView.Init(dr, fn);
                    curFn = fn;
                });
        }
        public string GetSplFnView(string splFn)
        {
            var fn = ecu.GetSplFunc(splFn);
            return fn?.View;
        }
        public abstract void Reload();
        public abstract void Stop();
        string group;
        public void SetMainGroup(string grp)
        {
            group = grp;
        }
    }

    public abstract class IViewIdent : IUIView
    {
        public abstract View Content { get; }
        public View SubList { get { return new View { ViewType = ViewType.Hide }; } }
        public View MainList { get { return new View { ViewType = ViewType.Default }; } }
        public abstract event UIEventHandler UIEvent;
        public abstract void SetImage(string file);
        public abstract void SetDataFields(string[] fields);
        public abstract void SetDataValue(int idx, string val);
        public bool IsLocked { get; private set; }
        public virtual void Init(Diagroot dr, object param)
        {
            this.dr = dr;
            SetImage(dr.ActiveVeh.GetImageFile());
            var idents = dr.ActiveECU.GetECU().GetIdentCodes();
            //idents.Insert(0, "Mileage(User)");
            //idents.Insert(0, "Reg. No.");
            idents.Insert(0, dr.ActiveVeh.ModelName);
            SetDataFields(idents.ToArray());
            Reload();
        }
        protected Diagroot dr;
        public void Stop() { /* ignore */ }
        public void Reload()
        {
            IsLocked = true;
            //SetDataValue(0, dr.ActiveVeh.RegNo);
            //SetDataValue(1, dr.ActiveVeh.Mileage);
            var sess = ECUSession.GetSession(dr.ActiveECU);
            var rtn = new RtnIdent(dr);
            rtn.Valchanged += (i, v) =>
            {
                SetDataValue(i + 0, v);
            };
            rtn.ExecSync(sess);

            var rtnDTC = new RtnDTCRead(isHistory: false);
            rtnDTC.ExecSync(sess);
            SetDTCCode(rtnDTC.Result);
            IsLocked = false;
        }

        public abstract void SetDTCCode(Tuple<string, string, string>[] result);

        public void HandleActivity(UIEvent ev, object data) { /* ignore */ }
    }

    public abstract class IViewReport : IUIView
    {
        public abstract View Content { get; }
        public View SubList { get { return new View { ViewType = ViewType.Hide }; } }
        public View MainList { get { return new View { ViewType = ViewType.Default }; } }
        public abstract event UIEventHandler UIEvent;
        public abstract void SetUserFields(Tuple<string, string>[] fields);
        public abstract void SetIdentFields(Tuple<string, string>[] fields);
        public bool IsLocked { get; private set; }
        public virtual void Init(Diagroot dr, object param)
        {
            this.dr = dr;
            Reload();
        }
        protected Diagroot dr;
        public void Stop() { /* ignore */ }
        public void Reload()
        {
            IsLocked = true;
            dynamic lic = DiagData.Lic;
            var sess = ECUSession.GetSession(dr.ActiveECU);
            var ecu = dr.ActiveECU.GetECU();
            var f = new List<Tuple<string, string>>
            {
                new Tuple<string, string>("Created by", lic.Name + ", " + lic.Company),
                new Tuple<string, string>("Created on", DateTime.Now.ToString("dd-MMM-yyyy hh:mm:ss tt")),
                new Tuple<string, string>("Vehicle", dr.ActiveVeh.ModelName + ", " + dr.ActiveVeh.RegNo),
                new Tuple<string, string>("Mileage(User)", dr.ActiveVeh.Mileage)
            };
            SetUserFields(f.ToArray());
            f.Clear();

            var rtn = new RtnIdent(dr);
            rtn.Valchanged += (i, v) =>
            {
                var ident = dr.ActiveECU.GetECU().Identification[i];
                f.Add(new Tuple<string, string>(ident.CodeName, v));
            };
            rtn.ExecSync(sess);
            SetIdentFields(f.ToArray());
            f.Clear();

            var rtnDTC = new RtnDTCRead(isHistory: false);
            rtnDTC.ExecSync(sess);
            SetDTCCode(rtnDTC.Result);

            var dyns = new List<Tuple<string, string, string>>();
            var repDynVals = ecu.GetRepDynVals();
            if (repDynVals != null)
            {
                var dynFun = new RtnDynVal(repDynVals.Values);
                dynFun.Init(sess);
                dynFun.Valchanged += (n, v) =>
                {
                    var dv = repDynVals[n];
                    dyns.Add(new Tuple<string, string, string>(dv.DispText, v, dv.Unit));
                };
                dynFun.ExecSync(sess);
            }
            SetDynFields(dyns.ToArray());
            IsLocked = false;
        }

        public abstract void SetDTCCode(Tuple<string, string, string>[] result);
        public abstract void SetDynFields(Tuple<string, string, string>[] fields);
        public void HandleActivity(UIEvent ev, object data) { /* ignore */ }
    }

    public abstract class IViewDTC : IUIView
    {
        public abstract View Content { get; }
        public View MainList { get { return new View { ViewType = ViewType.Default }; } }
        public View SubList { get { return new View { ViewType = ViewType.Hide }; } }
        public bool IsLocked { get; private set; }
        protected bool IsHistory;

        public abstract event UIEventHandler UIEvent;
        Diagroot dr;
        public void Init(Diagroot dr, object param)
        {
            this.dr = dr;
            Reload();
        }

        public void HandleActivity(UIEvent ev, object data)
        {
            var sess = ECUSession.GetSession(dr.ActiveECU);
            var ecu = dr.ActiveECU.GetECU();
            var srvc = Service.Get(ecu, ecu.DTCConfig.EraseServices, "");
            var r = new RtnGenSendRecv
            {
                Param = new RoutineParam { Service = srvc, FF = dr.ActiveECU.FF }
            };
            r.ExecSync(sess);
            Reload();
        }

        public void Reload()
        {
            var sess = ECUSession.GetSession(dr.ActiveECU);
            var r = new RtnDTCRead(isHistory: IsHistory);
            r.ExecSync(sess);
            var p = dr.ActiveECU.GetECU().DTCConfig.GetLinkPath();
            UpdateCode(p, r.Result, (c) =>
            {
                var env = new RtnDTCReadEnv(c, isHistory: IsHistory);
                env.ExecSync(sess);
                UpdateEnv(env.Result);
                return true;
            });
            UpdateEnv(null);
        }
        public abstract void UpdateEnv(Tuple<string, string, string>[] code);
        public abstract void UpdateCode(string basePath, Tuple<string, string, string>[] code, SelectionHandler callback);
        public void Stop()
        { }
    }

    public abstract class IViewAdjustments : IViewDynVal
    {
        private List<Tuple<Adjustment, DynVal, Adjustment_Type1>> adjList = new List<Tuple<Adjustment, DynVal, Adjustment_Type1>>();
        public abstract void SetDataFields(List<Tuple<string, string, string, string>> name_value_unit_uiparam,
             Action<int, string> OnValueSet);

        protected override bool ProcessItem(string l2)
        {
            if (IsLocked) return false;
            var ecu = dr.ActiveECU.GetECU();
            var ll = ecu.GetDataList(EGroupType.Adjustment, actL1, l2);
            var f = new List<Tuple<string, string, string, string>>();
            var dynList = new List<DynVal>();
            adjList.Clear();
            foreach (var l in ll)
            {
                var d = ecu.GetAdjustment(l);
                if (d == null) continue;
                var p = d.GetRoutineParam();
                var dy = ecu.GetDynValPar(p.DynVal);
                if (dy == null)
                    throw new InvalidDataEntryException("DynVal: " + p.DynVal + " in Adj " + d.Mnemonic + " not Available");
                dynList.Add(dy);
                adjList.Add(new Tuple<Adjustment, DynVal, Adjustment_Type1>(d, dy, p));
            }
            var sess = ECUSession.GetSession(dr.ActiveECU);
            IRoutine rtn = new RtnDynVal(dynList, true);
            rtn.Init(sess);
            rtn.ExecSync(sess);
            foreach (var a in adjList)
            {
                var d = a.Item1;
                var dy = a.Item2;
                var p = a.Item3;
                f.Add(new Tuple<string, string, string, string>(d.Text, dy.Value, dy.Unit, p.UIParam));
            }
            SetDataFields(f, (idx, v) =>
            {//Action<int, string> OnValueSet
                var a = adjList[idx];
                var p = a.Item3;
                var dyn = a.Item2;
                string sv;
                if (a.Item2.SplType != null)
                    sv = IRoutineParam.ApplySplConv(a.Item2.SplType, v);
                else if (a.Item2.IsEnum)
                    sv = IRoutineParam.ApplyEnum(a.Item2, v).ToString("0");
                else
                    sv = IRoutineParam.ApplyConv(p.Conv, v).ToString("0");
                var wp = p.WriteParam.Split(':');
                if (wp.Length > 1)
                {
                    var il = wp[1].Split(';');
                    int.TryParse(il[0], out var pos);
                    int.TryParse(il[1], out var len);
                    sv = wp[0] + "," + HexLib.GetHexString(dyn.Frame, len / 8, pos) + "," + sv;
                }
                else
                {
                    sv = p.WriteParam + "," + sv;
                }
                rtn = new RtnDiagSKGen(dr, p.WriteSrvc, sv);
                rtn.ExecSync(sess);
                if (!rtn.Resp.IsPositive)
                {
                    SetDataValue(idx, rtn.Resp.Result);
                    return;
                }
                rtn = new RtnDynVal(new[] { dyn });
                rtn.Init(sess);
                rtn.ExecSync(sess);
                SetDataValue(idx, dyn.Value);
            });
            return true;
        }

        public override void SetDataFields(List<Tuple<string, string>> name_unit)
        {
            throw new NotImplementedException();
        }
        public override void SetDataValue(int idx, string val)
        {
            throw new NotImplementedException();
        }
    }

    public abstract class IViewActuators : IViewDynVal
    {
        private List<Actuator> actList = new List<Actuator>();
        public abstract void SetDataFields(List<Tuple<string, string, string, string>> name_stat_res,
             Action<int> OnStart, Action<int> OnStop, Action<string> OnValueSet);
        public virtual void SetDataValue(int idx, string stat, string res)
        {
            actList[idx].Status = stat;
            actList[idx].Result = res;
        }
        Actuator act;
        IRoutine rtn;
        protected override bool ProcessItem(string l2)
        {
            if (IsLocked) return false;
            var ecu = dr.ActiveECU.GetECU();
            var ll = ecu.GetDataList(EGroupType.Actuator, actL1, l2);
            var f = new List<Tuple<string, string, string, string>>();
            actList.Clear();
            foreach (var l in ll)
            {
                var d = ecu.GetActuator(l);
                if (d == null) continue;
                var p = d.GetRoutineParam();
                f.Add(new Tuple<string, string, string, string>(d.Text, d.Status, d.Result, p.UIParam));
                actList.Add(d);
            }
            SetDataFields(f, (idx) =>
            { //OnStart
                IsLocked = true;
                act = actList[idx];
                //act.Status = "Running";
                act.Status = "";
                act.Result = "";
                Thread.Yield();
                SetDataValue(idx, act.Status, act.Result);

                rtn = new RtnActuator(dr, act, () =>
                {
                    SetDataValue(idx, act.Status, act.Result);
                });
                var sess = ECUSession.GetSession(dr.ActiveECU);

                rtn.ExecSync(sess);
                IsLocked = false;
            }, (idx) =>
            {//OnStop
                if (!IsLocked) return;
                if (rtn.Stop())
                    IsLocked = false;
            }, (v) =>
            {//Action<double> OnValueSet
                rtn?.SetValue(v);
            });
            return true;
        }
        public override void SetDataFields(List<Tuple<string, string>> name_unit)
        {
            throw new NotImplementedException();
        }
        public override void SetDataValue(int idx, string val)
        {
            throw new NotImplementedException();
        }
    }

    public abstract class IViewDynVal : IUIView
    {
        public abstract View Content { get; }
        public View MainList { get { return new View { ViewType = ViewType.Default }; } }
        public View SubList { get { return new View { ViewType = ViewType.Default }; } }
        public event UIEventHandler UIEvent = delegate { throw new NotImplementedException(); };
        public abstract void SetDataFields(List<Tuple<string, string>> name_unit);
        public abstract void SetDataValue(int idx, string val);
        public bool IsLocked { get; protected set; }
        private List<DynVal> dynList = new List<DynVal>();
        readonly Dictionary<string, int> valList = new Dictionary<string, int>();
        public void HandleActivity(UIEvent ev, object data) { }
        protected string actL1;
        public virtual void Init(Diagroot dr, object param)
        {
            this.dr = dr;
            var gt = (EGroupType)param;
            var m = dr.ActiveECU.GetECU().GetL1Menu(gt);
            if (m != null)
                SetL1Menu(m, (l1) =>
                {
                    if (IsLocked) return false;
                    actL1 = l1;
                    SetL2Menu(dr.ActiveECU.GetECU().GetL2List(gt, l1), ProcessItem);
                    return true;
                });
        }
        protected virtual bool ProcessItem(string l2)
        {
            Stop();
            var ecu = dr.ActiveECU.GetECU();
            var ll = ecu.GetDataList(EGroupType.DynVal, actL1, l2);
            var f = new List<Tuple<string, string>>();
            dynList.Clear();
            foreach (var l in ll)
            {
                var d = ecu.GetDynValPar(l);
                if (d == null) continue;
                f.Add(new Tuple<string, string>(d.DispText, d.Unit));
                dynList.Add(d);
            }
            SetDataFields(f);
            Reload();
            return true;
        }
        public abstract void SetL2Menu(string[] v, SelectionHandler callback);
        public abstract void SetL1Menu(string[] l1, SelectionHandler callback);

        protected Diagroot dr;
        Thread thDynList = null;
        AutoResetEvent stopSignal = new AutoResetEvent(false);
        public void Stop()
        {
            if (thDynList != null)
            {
                stopSignal.Set();
                rtn.Stop();
                thDynList.Join();
                thDynList = null;
            }
        }
        RtnDynVal rtn;
        public void Reload()
        {
            Stop();
            thDynList =
            new Thread(/*handled*/() =>
            {
                try
                {
                    var sess = ECUSession.GetSession(dr.ActiveECU);
                    rtn = new RtnDynVal(dynList);
                    stopSignal.Reset();
                    rtn.Valchanged += (d, v) =>
                    {
                        for (int i = 0; i < dynList.Count; i++)
                        {
                            if (dynList[i].Mnemonic == d)
                                SetDataValue(i, v);
                        }
                    };
                    rtn.Init(sess);
                    while (!stopSignal.WaitOne(10))
                    {
                        try
                        {
                            rtn.ExecSync(sess);
                            //Debug.Print(DateTime.Now.ToString("ss:fff"));
                        }
                        catch (ThreadAbortException) { break; }
                        catch (Exception ex)
                        {
                            DBG.LogEx(this, ex);
                        }
                    }
                }
                catch (ThreadAbortException) { }
                catch (Exception ex)
                {
                    Debug.Print("DynValEx: " + ex.Message);
                }
                finally
                {
                    Debug.Print("DynValEx Exit");
                }
            })
            { Name = "ProcDynVal" };
            thDynList.Start();
        }
    }

    public abstract class IViewRecord : IUIView
    {
        public abstract View Content { get; }
        public View MainList { get { return new View { ViewType = ViewType.Default }; } }
        public View SubList { get { return new View { ViewType = ViewType.Hide }; } }
        public bool IsLocked { get; private set; }

        public abstract void SetDataFields(string file, List<string> name);
        public abstract void SetLog(bool running, double ms, List<string> data);
        public event UIEventHandler UIEvent = delegate { throw new NotImplementedException(); };

        AutoResetEvent stopSignal = new AutoResetEvent(false);
        Diagroot dr;
        CommSession sess;
        public void Init(Diagroot dr, object param)
        {
            this.dr = dr;
            sess = ECUSession.GetSession(dr.ActiveECU);
            var ecu = dr.ActiveECU.GetECU();
            actList = ecu.GetRecDynVals();
            if (actList == null)
                return;
            var l = new List<string>();
            foreach (var dd in actList.Values)
            {
                l.Add(dd.Mnemonic);
                dd.New = 0;
            }
            dynamic lic = DiagData.Lic;
            SetDataFields(lic.Name + "_" + dr.ActiveOEM + "_" + dr.ActiveVeh.ModelName + "_" + dr.ActiveVeh.RegNo, l);
        }
        Dictionary<string, DynVal> actList;
        public int Period = 1000;
        public void HandleActivity(UIEvent ev, object data)
        {
            switch (ev)
            {
                case UIFlow.UIEvent.Act1:
                    Period = (int)data;
                    Start();
                    break;

                case UIFlow.UIEvent.Act2:
                    Stop();
                    break;
            }
        }

        RtnDynVal rtn;
        Thread thDynList;
        public void Reload()
        {
        }

        public void Start()
        {
            if (actList == null)
            {
                SetLog(false, 0, null);
                return;
            }
            if (IsLocked) return;
            IsLocked = true;
            thDynList =
            new Thread(/*handled*/() =>
            {
                try
                {
                    rtn = new RtnDynVal(actList.Values);
                    stopSignal.Reset();
                    rtn.Valchanged += (d, v) =>
                    {
                        actList[d].New++;
                    };
                    rtn.Init(sess);


                    var st = DateTime.Now.AddMilliseconds(Period);
                    var ts = st;
                    while (!stopSignal.WaitOne(10))
                    {
                        try
                        {
                            rtn.ExecSync(sess);
                        }
                        catch (ThreadAbortException) { break; }
                        catch (Exception ex)
                        {
                            DBG.LogEx(this, ex);
                        }
                        if (ts <= DateTime.Now)
                        {
                            var l = new List<string>();
                            foreach (var dd in actList.Values)
                            {
                                l.Add(dd.New > 0 ? dd.Value : "");
                                dd.New = 0;
                            }
                            SetLog(true, (ts - st).TotalMilliseconds, l);
                            ts = DateTime.Now.AddMilliseconds(Period);
                        }
                    }
                }
                catch (ThreadAbortException) { }
                SetLog(false, 0, null);
                IsLocked = false;
            })
            { Name = "ProcRecord" };
            thDynList.Start();
        }

        public void Stop()
        {
            stopSignal.Set();
        }
    }

    public delegate void UIEventHandler(IUIView src, UIEvent ev, IUIView next);
    public delegate void UIDataEventHandler(UIEvent ev, object data);
    //newly added
    public enum UIEvent
    {
        MainSelection,
        SubSelection,
        Home,
        Next,
        Back,
        Cancel,
        Reload,
        Act1,
        Act2,
        Act3,
        Act4,
        Act5,
        Act6,
        Act7,
        Act8,
        ShowErr,
    }

    public abstract class UIContainer
    {
        public abstract IUIView VehSelection { get; }
        public abstract IUIView Ident { get; }
        public abstract IUIView Report { get; }
        public abstract IUIView Record { get; }
        public abstract IUIView DTC { get; }
        public abstract IUIView DTCHist { get; }
        public abstract IUIView DynVal { get; }
        public abstract IUIView Actuator { get; }
        public abstract IUIView Adjustment { get; }
        public abstract IUIView SplFn { get; }
        public abstract IUIView SplFnC3i { get; }
        public abstract IUIView SplFnDPF { get; }
        public abstract IUIView SplFnSPCS { get; }
        public abstract IUIView SplFnGenRtn { get; }
        public abstract IUIView SplFnEvacRoutine { get; }
        public abstract IUIView SplFnEOL { get; }
        public virtual void ShowView(IUIView view) { ActView = view; }
        public IUIView ActView { get; private set; }
        public object DefaultContent { get; protected set; }
        public object DefaultSubList { get; protected set; }
        public object DefaultMainList { get; protected set; }

        //newly adding 
        public abstract IUIView SplFnRepairBleed { get; }
        public abstract void InitMainList(string[] l, SelectionHandler calback);
        public abstract void InitSubList(string[] l, SelectionHandler calback);
        public abstract IUIView GetView(string f);
        protected Diagroot dr;
        public virtual void Init(Diagroot dr) { this.dr = dr; }
        public abstract void WaitForECUConnection(Action<bool> cb);
        public abstract void ShowEx(Exception ex);
    }

    public delegate void ShowPanel(object v);
    public class DiagFlow
    {
        UIContainer _ui;
        IUIView _next;
        IHwLayer _hw;
        CommSession _comm;
        public DiagFlow(UIContainer ui) { _ui = ui; }
        public void Run(Diagroot dr, IHwLayer hw)
        {
            _hw = hw;
            dr.ActHw = hw;
            ECUSession.Init(hw);
            _ui.Init(dr);
            _ui.VehSelection.UIEvent += (s, e, n) =>
            {
                if (e == UIEvent.Next)
                {
                    var ecu = dr.ActiveECU.GetECU();
                    _comm = ECUSession.GetSession(dr.ActiveECU);
                    if (dr.WkUpECU != null)
                    {
                        var rtn = new RtnIdent(dr);
                        rtn.ExecSync_WkUp(_comm);
                        dr.SelectECU(dr.WkUpECU.Split('/')[0]);
                        ecu = dr.ActiveECU.GetECU();
                        ECUSession.Close(_comm.ECU);
                        _comm = ECUSession.GetSession(dr.ActiveECU);
                    }
                    _ui.WaitForECUConnection((cancelled) =>
                    {
                        if (cancelled)
                        {
                            ECUSession.Close(_comm.ECU);
                            return;
                        }

                        var fn = Translator.GetFunctionArray(dr.ActiveECU.VisibleFunctions);
                        var splfnGrp = ecu.GetSplFuncGroup();
                        if (splfnGrp.Count > 0)
                        {
                            var r = new List<string>();
                            r.AddRange(fn);
                            r.InsertRange(r.IndexOf("Special Functions") + 1, splfnGrp);
                            fn = r.ToArray();
                        }
                        _ui.InitMainList(fn, (f) =>
                        {
                            if (_ui.ActView.IsLocked) return false;
                            OnUIEvent(_ui.ActView, UIEvent.Next, _ui.GetView(f));
                            return true;
                        });
                        //_next = _ui.Ident;
                        //_ui.Ident.UIEvent += OnUIEvent;
                        //_ui.ShowView(_ui.Ident);
                    });
                }
            };
            _ui.ShowView(_ui.VehSelection);
        }

        private void OnUIEvent(IUIView src, UIEvent ev, IUIView next)
        {
            if (next == null) next = _next;
            switch (ev)
            {
                case UIEvent.Next:
                case UIEvent.Back:
                    if (src.IsLocked) return;
                    src.Stop();
                    src.UIEvent -= OnUIEvent;
                    next.UIEvent += OnUIEvent;
                    _ui.ShowView(next);
                    break;
                case UIEvent.Home:
                    if (src.IsLocked) return;
                    ECUSession.Close(_comm.ECU);
                    src.UIEvent -= OnUIEvent;
                    _ui.ShowView(_ui.VehSelection);
                    break;
                case UIEvent.Reload:
                    src.Reload();
                    break;
                case UIEvent.Act1:
                    src.HandleActivity(ev, null);
                    break;
            }
        }
    }
    public delegate bool SelectionHandler(string s);
    public delegate void SelectedUIHandler(IUIView v, string fn);
}
