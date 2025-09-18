using IvaDiag.DataModel;
using IvaDiag.UIFlow;
using View = IvaDiag.UIFlow.View;
using System.Diagnostics;
using Iva.AutoUpdate;
using System.Reflection;

#if WPF
using System.Windows;
using System.Windows.Controls;
using WpfApp.CustomControls;
using WpfApp.Views;
using ParentView = WpfApp.WpfUIContainer;
using System.Windows.Forms;
#endif

#if WINFRMS
using IvaDiag.WinFrms.Views;
using System.Windows.Forms;
using ParentView = winFrms.FrmUIContainer;
using System.Windows.Forms;
#endif

#if MAUI
using StubToCleanUP;
using ParentView = MAUI.MAUIContainer;
using MAUI.Views;
using MAUI.CustomControls;
using System.Threading;
using System.Timers;
using Microsoft.Maui.Controls;
using MAUI.Page;
using MauiPopup;
#endif


#if WPF
namespace WpfApp
#endif

#if WINFRMS
namespace winFrms
#endif

#if MAUI
namespace MAUI
#endif
{
    class UIVehSel : IViewVehSel
    {
        ViewVehicleSelection view;
        UIContainer parent;
        public UIVehSel(UIContainer parent, ViewVehicleSelection view)
        {
            this.parent = parent;
            this.view = view;
        }

        public override View Content { get { return new View() { ViewType = ViewType.Set, Widget = view }; } }

        public override event UIEventHandler UIEvent;

        public override void Init(Diagroot dr, object param)
        {
            view.Init(dr.GetOEMList(), (t, v) =>
            {
                try
                {
                    switch (t)
                    {
                        case ListType.OEM:
                            dr.ActiveOEM = v;
                            return dr.GetVehList();
                        case ListType.Model:
                            return dr.GetModel(v);
                        case ListType.Image:
                            return dr.GetImage(v);
                        case ListType.Ecu:
                            return dr.GetEcuList(v);
                        case ListType.EcuImage:
                            return dr.GetEcuImage(v);
                        case ListType.Done:
                            var parts = v.Split(',');
                            dr.SelectVehicle(parts[1], parts[2]);
                            dr.SelectECU(parts[2]);
                            dr.ActiveVeh.Mileage = parts[3];
                            dr.ActiveVeh.RegNo = parts[4];
                            UIEvent(this, IvaDiag.UIFlow.UIEvent.Next, null);
                            return null;
                    }
                }
                catch (Exception ex)
                {
                    DBG.LogEx(this, ex);
                    parent.ShowEx(ex);
                }
                return null;
            });
        }
    }

    class UIDTC : IViewDTC
    {
        public UIDTC(ViewDtcs viewDTC, bool isHistory)
        {
            this.viewDTC = viewDTC;
            viewDTC.UIEvent += ViewDTC_UIEvent;
            base.IsHistory = isHistory;
        }

        private void ViewDTC_UIEvent(UIEvent e)
        {
            UIEvent(this, e, null);
        }

        ViewDtcs viewDTC;
        public override View Content
        {
            get
            {
                return new View { ViewType = ViewType.Set, Widget = viewDTC };
            }
        }

        public override event UIEventHandler UIEvent;

        public override void UpdateEnv(Tuple<string, string, string>[] code)
        {
            viewDTC.UpdateEnv(code);
        }

        public override void UpdateCode(string basePath, Tuple<string, string, string>[] code, SelectionHandler callback)
        {
            viewDTC.UpdateCode(basePath, code, callback);
        }
    }

    class UIActuators : IViewActuators
    {
        private ViewActuators viewActuators;
        ParentView parent;
        public UIActuators(ViewActuators viewActuators, ParentView parent)
        {
            this.viewActuators = viewActuators;
            this.parent = parent;
        }

        public override View Content
        {
            get
            {
                return new View { ViewType = ViewType.Set, Widget = viewActuators };
            }
        }
        public override void Init(Diagroot dr, object param)
        {
            base.Init(dr, EGroupType.Actuator);
        }
        public override void SetDataFields(List<Tuple<string, string, string, string>> name_stat_res,
            Action<int> OnStart, Action<int> OnStop, Action<string> OnValueChange)
        {
            viewActuators.SetDataFields(name_stat_res, (idx) =>
            {
                try
                {
                    OnStart(idx);
                }
                catch (ThreadAbortException) { throw; }
                catch (Exception ex)
                {
                    DBG.LogEx(this, ex);
                    SetDataValue(idx, "Failed", "Exception");
                    parent.ShowEx(ex);
                    IsLocked = false;
                }
            }, OnStop, OnValueChange);
        }

        public override void SetDataValue(int idx, string stat, string res)
        {
            base.SetDataValue(idx, stat, res);
            viewActuators.SetDataValue(idx, stat, res);
        }

        public override void SetL1Menu(string[] l1, SelectionHandler callback)
        {
            parent.InitSubList(l1, callback);
        }

        public override void SetL2Menu(string[] l2, SelectionHandler callback)
        {
            viewActuators.SetL2Menu(l2, callback);
        }
    }

    class UIAdjustments : IViewAdjustments
    {
        private ViewAdjustments viewAdjustments;
        ParentView parent;
        public UIAdjustments(ViewAdjustments viewAdjustments, ParentView parent)
        {
            this.viewAdjustments = viewAdjustments;
            this.parent = parent;
        }

        public override View Content
        {
            get
            {
                return new View { ViewType = ViewType.Set, Widget = viewAdjustments };
            }
        }
        public override void Init(Diagroot dr, object param)
        {
            base.Init(dr, EGroupType.Adjustment);
        }
        public override void SetDataFields(List<Tuple<string, string, string, string>> name_val_unit_uiparam,
            Action<int, string> OnValueChange)
        {
            viewAdjustments.SetDataFields(name_val_unit_uiparam, OnValueChange);
        }

        public override void SetDataValue(int idx, string val)
        {
            viewAdjustments.SetDataValue(idx, val);
        }

        public override void SetL1Menu(string[] l1, SelectionHandler callback)
        {
            parent.InitSubList(l1, callback);
        }

        public override void SetL2Menu(string[] l2, SelectionHandler callback)
        {
            viewAdjustments.SetL2Menu(l2, callback);
        }
    }

    class UIDynVal : IViewDynVal
    {
        private ViewDynVal viewDynParam;
        ParentView parent;
        public UIDynVal(ViewDynVal viewDynParam, ParentView parent)
        {
            this.viewDynParam = viewDynParam;
            this.parent = parent;
        }

        public override View Content
        {
            get
            {
                return new View { ViewType = ViewType.Set, Widget = viewDynParam };
            }
        }
        public override void Init(Diagroot dr, object param)
        {
            base.Init(dr, EGroupType.DynVal);
        }
        public override void SetDataFields(List<Tuple<string, string>> name_unit)
        {
            viewDynParam.SetDataFields(name_unit);
        }

        public override void SetDataValue(int idx, string val)
        {
            viewDynParam.SetDataValue(idx, val);
        }

        public override void SetL1Menu(string[] l1, SelectionHandler callback)
        {
            parent.InitSubList(l1, callback);
        }

        public override void SetL2Menu(string[] l2, SelectionHandler callback)
        {
            viewDynParam.SetL2Menu(l2, callback);
        }
    }

    class UIIdent : IViewIdent
    {
        private ViewIdent view;

        public UIIdent(ViewIdent view)
        {
            this.view = view;
        }

        public override View Content { get { return new View() { ViewType = ViewType.Set, Widget = view }; } }


        public override event UIEventHandler UIEvent;

        public override void SetDataFields(string[] fields)
        {
            view.SetDataFields(fields, (e) =>
            {
                UIEvent(this, e, null);
            });
        }

        public override void SetDataValue(int idx, string val)
        {
            view.SetDataValue(idx, val);
        }

        public override void SetImage(string file)
        {
            view.SetImage(file);
        }

        public override void SetDTCCode(Tuple<string, string, string>[] result)
        {
            view.SetDTCCode(result);
        }
    }

    class UIRecord : IViewRecord
    {
        private ViewRecord view;

        public UIRecord(ViewRecord view)
        {
            this.view = view;
            view.UIEvent += (e, d) => { HandleActivity(e, d); };
        }


        public override View Content { get { return new View() { ViewType = ViewType.Set, Widget = view }; } }

        public override void SetDataFields(string file, List<string> name)
        {
            view.SetDataFields(file, name);
        }

        public override void SetLog(bool running, double ms, List<string> data)
        {
            view.SetDataValue(running, ms, data);
        }
    }

    class UIReport : IViewReport
    {
        private ViewReport view;

        public UIReport(ViewReport view)
        {
            this.view = view;
        }

        public override View Content { get { return new View() { ViewType = ViewType.Set, Widget = view }; } }


        public override event UIEventHandler UIEvent;
        public override void SetIdentFields(Tuple<string, string>[] fields)
        {
            view.SetIdentFields(fields, (e) =>
            {
                UIEvent(this, e, null);
            });
        }
        public override void SetUserFields(Tuple<string, string>[] fields)
        {
            view.SetUserFields(fields);
        }

        public override void SetDynFields(Tuple<string, string, string>[] fields)
        {
            view.SetDynFields(fields);
        }

        public override void SetDTCCode(Tuple<string, string, string>[] result)
        {
            view.SetDTCCode(result);
        }
    }

    class UIC3i : IViewC3i
    {
        private ViewC3i viewC3i;

        public UIC3i(ViewC3i viewC3i)
        {
            this.viewC3i = viewC3i;
            viewC3i.UIEvent += HandleActivity;
        }
        public override void UpdateFields(string[] data, string err)
        {
            viewC3i.UpdateFields(data, err);
        }
        public override void InitUI(int count, int codeLen, string imagePath)
        {
            viewC3i.InitUI(count, codeLen, imagePath);
        }
        public override View Content { get { return new View() { ViewType = ViewType.Set, Widget = viewC3i }; } }
    }

    class EvacFill : IViewEvacFill
    {
        private ViewEvacFill viewEvacFill;
        public EvacFill(ViewEvacFill viewEvacFill)
        {
            this.viewEvacFill = viewEvacFill;
            this.viewEvacFill.UIEvent += HandleActivity;

        }

        protected override void UpdateState(int st)
        {
            viewEvacFill.SetStatusMsg(StatMsg);
            switch (st)
            {
                case 2:
                    viewEvacFill.EnableState(true, false);
                    break;
                case 3:
                    viewEvacFill.EnableState(false, true);
                    break;
                default:
                    viewEvacFill.EnableState(false, false);
                    break;
            }
        }
        public override void UpdatePreCond(string mne, float v, Edituple<float, float, bool> edituple)
        {
            viewEvacFill.UpdatePreCond(mne, v, edituple);
        }
        public override void UpdateDynVal(string mne, string v)
        {
            viewEvacFill.UpdateDynVal(mne, v);
        }
        public override void UpdateResVal(string mne, string v)
        {
            viewEvacFill.UpdateResVal(mne, v);
        }

        public override void InitPreCond(List<Tuple<string, string, string, string, string>> p)
        {
            viewEvacFill.InitPreCond(p);
        }

        public override void InitParameter(List<Tuple<string, string, string, string>> p)
        {
            viewEvacFill.InitParameter(p);
        }

        public override void UpdateTime(List<Tuple<string, string, string>> p)
        {
            throw new NotImplementedException();
        }

        public override void UpdateIdent(string mne, string v)
        {
            viewEvacFill.UpdateIdent(mne, v);
        }

        public override void InitIdent(List<Tuple<string, string>> p)
        {
            viewEvacFill.InitIdent(p);
        }

        public override void InitDynList(List<Tuple<string, string, string>> p)
        {
            viewEvacFill.InitDynList(p);
            // throw new NotImplementedException();
        }
        public override void InitDynResult(List<Tuple<string, string, string>> p)
        {
            viewEvacFill.InitResList(p);
            //throw new NotImplementedException();    
        }

        public override void InitUI(int count, int codeLen, List<Tuple<string, string, string, string, string>> preCond, List<Tuple<string, string, string>> dynVals, List<Tuple<string, string, string>> resList)
        {

            viewEvacFill.InitUI(count, codeLen, preCond, dynVals, resList);
        }



        public override View Content { get { return new View() { ViewType = ViewType.Set, Widget = viewEvacFill }; } }
    } //Evac & Fill

    class RepairBleeding : IViewRepairBleeding
    {
        private ViewRepairBleed viewRepairBleed;
        public RepairBleeding(ViewRepairBleed viewRepairBleed)
        {
            this.viewRepairBleed = viewRepairBleed;
            this.viewRepairBleed.UIEvent += HandleActivity;

        }

        public override event UIEventHandler UIEvent;

        public override bool Equals(object? obj)
        {
            return base.Equals(obj);
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }



        public override void SetDataValue(int idx, string status, string result)
        {

            viewRepairBleed.SetDataValues(idx, status, result);
        }



        public override void InitDynList(List<Tuple<string, string, string>> p)
        {

        }





        //public override void SetDataValue(int idx, string stat, string res)
        //{
        //    base.SetDataValue(idx, stat, res);
        //    viewActuators.SetDataValue(idx, stat, res);
        //}








        public override void InitIdent(List<Tuple<string, string>> p)
        {
            //throw new NotImplementedException();
            viewRepairBleed.InitIdent(p);
        }

        public override void InitParameter(List<Tuple<string, string, string, string>> p)
        {
            //throw new NotImplementedException();
            viewRepairBleed.InitParameter(p);
        }
        //public override void UpdateStatus(string name,string status, string result)
        //{
        //    viewRepairBleed.UpdateStatus(name,status, result);

        //}

        public override void InitPreCond(List<Tuple<string, string, string, string, string>> p)
        {
            viewRepairBleed.InitPreCond(p);
        }

        public override void InitUI(int count, int codeLen, List<Tuple<string, string, string, string, string>> preCond, List<Tuple<string, string, string>> dynVals, List<Tuple<string, string, string>> resList)
        {
            viewRepairBleed.InitUI(count, codeLen, preCond, dynVals, resList);
        }
        /*public override void InitUI(int count, int codeLen, List<Tuple<string, string, string, string, string>> preCond,List<Tuple<string, string, string>> resList)
        {
            viewRepairBleed.InitUI(count, codeLen, preCond,resList);
        }*/

        /*public override void Reload()
        {
            throw new NotImplementedException();
        }*/

        public override string? ToString()
        {
            return base.ToString();
        }

        public override void UpdateDynVal(string mne, string v)
        {
            throw new NotImplementedException();
        }

        public override void UpdateIdent(string mne, string v)
        {
            //throw new NotImplementedException();
            viewRepairBleed.UpdateIdent(mne, v);
        }

        public override void UpdatePreCond(string mne, float v, Edituple<float, float, bool> edituple)
        {
            viewRepairBleed.UpdatePreCond(mne, v, edituple);
            //throw new NotImplementedException();
        }

        public override void UpdateResVal(string mne, string v)
        {
            viewRepairBleed.UpdateResVal(mne, v);
        }

        public override void UpdateTime(List<Tuple<string, string, string>> p)
        {
            throw new NotImplementedException();
        }


        protected override void UpdateState(int st)
        {
            viewRepairBleed.SetStatusMsg(StatMsg);
            switch (st)
            {    //need to work on this
                case 2:
                    viewRepairBleed.EnableState(true, false);
                    break;
                case 3:
                    viewRepairBleed.EnableState(false, true);
                    break;
                default:
                    viewRepairBleed.EnableState(false, false);
                    break;
            }
        }

        public override void InitDynResult(List<Tuple<string, string, string>> p)
        {
            viewRepairBleed.InitResList(p);
        }

        public override View Content { get { return new View() { ViewType = ViewType.Set, Widget = viewRepairBleed }; } }
    }
    class EOL : IViewEOL
    {
        private ViewEOL viewEol;   //need to create viewEOl eol
        public EOL(ViewEOL viewEol)
        {
            this.viewEol = viewEol;
            this.viewEol.UIEvent += HandleActivity;
        }
        public override View Content { get { return new View() { ViewType = ViewType.Set, Widget = viewEol }; } }
        //public override View Content => throw new NotImplementedException();
        public override void InitDynList(List<Tuple<string, string, string>> p)
        {
            viewEol.InitDynList(p);
        }
        public override void SetDataValue(int idx, string status, string result)
        {
            viewEol.SetDataValues(idx, status, result);
        }
        public override void InitDynResult(List<Tuple<string, string, string>> p)
        {
            throw new NotImplementedException();
        }
        public override void InitIdent(List<Tuple<string, string>> p)
        {
            viewEol.InitIdent(p);
        }
        public override void InitParameter(List<Tuple<string, string, string>> p)
        {
            viewEol.InitParameter(p);
            //throw new NotImplementedException();
        }
        public override void InitPreCond(List<Tuple<string, string, string, string, string>> p)
        {
            viewEol.InitPreCond(p);
        }
        public override void InitUI(int count, int codeLen, List<Tuple<string, string, string, string, string>> p, List<Tuple<string, string, string>> dynVals, List<Tuple<string, string, string>> resList)
        {
            viewEol.InitUI(count, codeLen, p, dynVals, resList);
            //throw new NotImplementedException();
        }
        public override void InitUI(string content, string imagePath, List<Tuple<string, string, string, string, string>> preCond, List<Tuple<string, string, string>> dynVals, List<Tuple<string, string, string>> resList)
        {
            throw new NotImplementedException();
        }
        public override string? ToString()
        {
            return base.ToString();
        }
        public override void UpdateDynVal(string mne, string v)
        {
            throw new NotImplementedException();
        }
        public override void UpdateIdent(string mne, string v)
        {
            viewEol.UpdateIdent(mne, v);
        }
        public override void UpdatePreCond(string mne, float v, Edituple<float, float, bool> edituple)
        {
            viewEol.UpdatePreCond(mne, v, edituple);
            //throw new NotImplementedException();
        }
        public override void UpdateResVal(string mne, string v)
        {
            viewEol.UpdateResVal(mne, v);
        }
        public override void UpdateTime(List<Tuple<string, string, string>> p)
        {
            throw new NotImplementedException();
        }
        protected override void UpdateState(int st)
        {
            viewEol.SetStatusMsg(StatMsg);
            switch (st)
            {
                case 2:
                    viewEol.EnableState(true, false);
                    break;
                case 3:
                    viewEol.EnableState(false, true);
                    break;
                default:
                    viewEol.EnableState(false, false);
                    break;
            }
        }
        public override void recievedIndex(int targetIndex)
        {
            viewEol.recievedIndex(targetIndex);
        }
        public override void InitResList(List<Tuple<string, string, string>> p)
        {
            viewEol.InitResList(p);
        }


    }









    class UIDPF : IViewDPF
    {
        private ViewDPF viewDPF;

        public UIDPF(ViewDPF viewDPF)
        {
            this.viewDPF = viewDPF;
            this.viewDPF.UIEvent += HandleActivity;
        }
        public override void UpdateStatus(bool success, string text)
        {
            viewDPF.UpdateStatus(success, text);
        }
        public override void UpdateFields(Tuple<string, string, string, string, bool>[] dyns)
        {
            viewDPF.UpdateFields(dyns);
        }
        public override void InitUI(Tuple<int, string>[] cases, string ecuName)
        {
            viewDPF.InitUI(cases, ecuName);
        }
        public override View Content { get { return new View() { ViewType = ViewType.Set, Widget = viewDPF }; } }
    }

    class UISPCS : IViewSPCS
    {
        public ViewSPCS viewSPCS;
        public UISPCS(ViewSPCS viewSPCS)
        {
            this.viewSPCS = viewSPCS;
            this.viewSPCS.UIEvent += (e) => { HandleActivity(e, null); };
        }

        public override View Content { get { return new View() { ViewType = ViewType.Set, Widget = viewSPCS }; } }

        protected override void InitMDPList(int injCount, int arrCount)
        {
            viewSPCS.InitMDPList(injCount, arrCount);
        }
        public override void UpdateMDPList(int v, List<Tuple<string, string, string>> list)
        {
            viewSPCS.UpdateMDPList(v, list);
        }

        protected override void UpdateState(int st)
        {
            viewSPCS.SetStatusMsg(StatMsg);
            switch (st)
            {
                case 2:
                    viewSPCS.EnableState(true, false);
                    break;
                case 3:
                    viewSPCS.EnableState(false, true);
                    break;
                default:
                    viewSPCS.EnableState(false, false);
                    break;
            }
        }

        public override void InitPreCond(List<Tuple<string, string, string, string, string>> p)
        {
            viewSPCS.InitPreCond(p);
        }
        public override void UpdatePreCond(string mne, float v, Edituple<float, float, bool> e)
        {
            viewSPCS.UpdatePreCond(mne, v, e);
        }
    }

    class UIGenRtn : IViewGenRtn
    {
        public ViewGenRtn view;

        public UIGenRtn(ViewGenRtn view)
        {
            this.view = view;
            this.view.UIEvent += (e) => { HandleActivity(e, null); };
        }

        public override View Content { get { return new View() { ViewType = ViewType.Set, Widget = view }; } }



        protected override void UpdateState(int st)
        {
            view.SetStatusMsg(StatMsg);
            switch (st)
            {
                case 2:
                    view.EnableState(true, false);
                    break;
                case 3:
                    view.EnableState(false, true);
                    break;
                default:
                    view.EnableState(false, false);
                    break;
            }
        }


        public override void UpdatePreCond(string mne, float v, Edituple<float, float, bool> e)
        {
            view.UpdatePreCond(mne, v, e);
        }

        public override void UpdateDynVal(string mne, string v)
        {
            view.UpdateDynVal(mne, v);
        }

        public override void UpdateResVal(string mne, string v)
        {
            view.UpdateResVal(mne, v);
        }

        public override void InitUI(string content, string imagePath, List<Tuple<string, string, string, string, string>> preCond, List<Tuple<string, string, string>> dynVals, List<Tuple<string, string, string>> resList)
        {
            view.InitUI(content, imagePath, preCond, dynVals, resList);
        }
    }

    class UISplFn : IViewSplFn
    {
        private ParentView parent;
        ViewSplFn viewSplFn;
        public UISplFn(ParentView frmUIContainer, ViewSplFn viewSplFn)
        {
            this.parent = frmUIContainer;
            this.viewSplFn = viewSplFn;
        }
        public override View Content
        {
            get
            {
                return new View() { ViewType = ViewType.Set, Widget = viewSplFn };
            }
        }

        public override void Reload()
        {
            curView.Reload();
        }

        public override void Stop()
        {
            curView?.Stop();
        }
        IUIView curView;
        public override void UpdateSubList(string[] l, SelectedUIHandler callback)
        {
            parent.InitSubList(l, (fn) =>
            {
                if (curView != null && curView.IsLocked) return false;
                curView = parent.GetView(GetSplFnView(fn));
                if (curView == null) return false;
                viewSplFn.ContentPanel = curView.Content.Widget;
                callback(curView, fn);
                return true;
            });
        }
    }
#if WPF
	public class WpfUIContainer : UIContainer
	{
		readonly Window frm;
		readonly SetViewContentHandler callback;
		public WpfUIContainer(Window frm, SetViewContentHandler callback)
		{
			this.frm = frm;
			this.callback = callback;
			this.DefaultMainList = new MainMenuControl();
			this.DefaultSubList = new SubMenuControl();
		}

		public override void ShowEx(Exception ex)
		{
			MessageBox.Show(ex.GetType().Name + ": " + ex.Message,
				APP.Title, MessageBoxButton.OK, MessageBoxImage.Error);
		}

		public override void InitMainList(string[] l, SelectionHandler calback)
		{
			var c = DefaultMainList as MainMenuControl;
			c.SetItems(l, calback);
		}

		public override void InitSubList(string[] l, SelectionHandler calback)
		{
			var c = DefaultSubList as SubMenuControl;
			c.SetItems(l, calback);
		}
		public override bool WaitForECUConnection()
		{
			var f = new LoadingBar(dr);
			((WpfMain)frm).ShowSpinner(f);
			return dr.ActHw.HW2ECU;

		}


#endif
#if MAUI
    public class MAUIContainer : UIContainer
    {
        readonly ContentPage frm;
        readonly SetViewContentHandler callback;
        public static MenuLoadingBar menuLoadingBar;

        public MAUIContainer(ContentPage frm, SetViewContentHandler callback)
        {
            this.frm = frm;
            this.callback = callback;
            this.DefaultMainList = new MainMenuControl();
            this.DefaultSubList = new SubMenuControl();
            menuLoadingBar = new MenuLoadingBar();

        }

        public override void ShowEx(Exception ex)
        {
            //MessageBox.Show(ex.GetType().Name + ": " + ex.Message);
            //APP.Title, MessageBoxButton.OK, MessageBoxImage.Error);
        }

        public override void InitMainList(string[] l, SelectionHandler calback)
        {
            var c = DefaultMainList as MainMenuControl;
            c.SetItems(l, calback);
        }

        public override void InitSubList(string[] l, SelectionHandler calback)
        {
            var c = DefaultSubList as SubMenuControl;
            c?.SetItems(l, calback);
        }

        public override void WaitForECUConnection(Action<bool> cb)
        {
            ((MainPage)frm).ShowSpinner(cb);
        }
#endif


#if WINFRMS
	public class FrmUIContainer : UIContainer
    {
        readonly FrmMain frm;
        readonly SetViewContentHandler callback;
        public FrmUIContainer(FrmMain frm, SetViewContentHandler callback)
        {
            this.frm = frm;
            this.callback = callback;
            this.DefaultMainList = new ListButtons(false);
            this.DefaultSubList = new ListButtons(true);
        }

        public override void ShowEx(Exception ex)
        {
            MessageBox.Show(ex.GetType().Name + ": " + ex.Message,
                APP.Title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public override void InitMainList(string[] l, SelectionHandler calback)
        {
            var c = DefaultMainList as ListButtons;
            c.SetItems(l, calback);
        }

        public override void InitSubList(string[] l, SelectionHandler calback)
        {
            var c = DefaultSubList as ListButtons;
            c.SetItems(l, calback);
        }


        public override bool WaitForECUConnection()
        {
            var f = new Spinner(dr);
            f.ShowDialog(frm);
            return dr.ActHw.HW2ECU;
        }
#endif

        UIVehSel _uiVehSel;
        public override IUIView VehSelection
        {
            get
            {
                if (_uiVehSel == null)
                    _uiVehSel = new UIVehSel(this, new ViewVehicleSelection());
                return _uiVehSel;
            }
        }

        UIIdent _uiIdent;
        public override IUIView Ident
        {
            get
            {
                if (_uiIdent == null)
                    _uiIdent = new UIIdent(new ViewIdent());
                return _uiIdent;
            }
        }

        UIReport _uiReport;
        public override IUIView Report
        {
            get
            {
                if (_uiReport == null)
                    _uiReport = new UIReport(new ViewReport());
                return _uiReport;
            }
        }

        UIRecord _uiRecord;
        public override IUIView Record
        {
            get
            {
                if (_uiRecord == null)
                    _uiRecord = new UIRecord(new ViewRecord());
                return _uiRecord;
            }
        }
        UIDTC _uiDTC;
        public override IUIView DTC
        {
            get
            {
                if (_uiDTC == null)
                    _uiDTC = new UIDTC(new ViewDtcs() { ShowErase = true },
                        isHistory: false);
                return _uiDTC;
            }
        }
        UIDTC _uiDTCHist;
        public override IUIView DTCHist
        {
            get
            {
                if (_uiDTCHist == null)
                    _uiDTCHist = new UIDTC(new ViewDtcs() { ShowErase = true },
                        isHistory: true);
                return _uiDTCHist;
            }
        }

        IViewDynVal _uiDynVal;
        public override IUIView DynVal
        {
            get
            {
                if (_uiDynVal == null)
                    _uiDynVal = new UIDynVal(new ViewDynVal(), this);
                return _uiDynVal;
            }
        }
        IViewActuators _uiActuator;
        public override IUIView Actuator
        {
            get
            {
                if (_uiActuator == null)
                    _uiActuator = new UIActuators(new ViewActuators(), this);
                return _uiActuator;
            }
        }
        IViewAdjustments _uiAdjustment;
        public override IUIView Adjustment
        {
            get
            {
                if (_uiAdjustment == null)
                    _uiAdjustment = new UIAdjustments(new ViewAdjustments(), this);
                return _uiAdjustment;
            }
        }
        IViewSplFn _uiSplFn;
        public override IUIView SplFn
        {
            get
            {
                if (_uiSplFn == null)
                    _uiSplFn = new UISplFn(this, new ViewSplFn());
                return _uiSplFn;
            }
        }
        IViewC3i _uiC3i;
        public override IUIView SplFnC3i
        {
            get
            {
                if (_uiC3i == null)
                    _uiC3i = new UIC3i(new ViewC3i());
                return _uiC3i;
            }
        }

        IViewEvacFill _uiEvac;
        public override IUIView SplFnEvacRoutine
        {
            get
            {
                if (_uiEvac == null)
                    _uiEvac = new EvacFill(new ViewEvacFill());
                return _uiEvac;
            }
        }
        IViewRepairBleeding _uiRepairBleed;
        public override IUIView SplFnRepairBleed
        {
            get
            {
                if (_uiRepairBleed == null)
                    _uiRepairBleed = new RepairBleeding(new ViewRepairBleed());
                return _uiRepairBleed;
            }
        }
        IViewEOL _uiEol;
        public override IUIView SplFnEOL
        {
            get
            {
                if (_uiEol == null)
                    _uiEol = new EOL(new ViewEOL());
                return _uiEol;
            }
        }
        //public abstract IUIView SplFnEOL


        IViewDPF _uiDPF;
        public override IUIView SplFnDPF
        {
            get
            {
                if (_uiDPF == null)
                    _uiDPF = new UIDPF(new ViewDPF());
                return _uiDPF;
            }
        }

        IViewGenRtn _uiGenRtn;
        public override IUIView SplFnGenRtn
        {
            get
            {
                if (_uiGenRtn == null)
                    _uiGenRtn = new UIGenRtn(new ViewGenRtn());
                return _uiGenRtn;
            }
        }

        IViewSPCS _uiSPCS;
        public override IUIView SplFnSPCS
        {
            get
            {
                if (_uiSPCS == null)
                    _uiSPCS = new UISPCS(new ViewSPCS());
                return _uiSPCS;
            }
        }

        //public override void ShowView(IUIView view)
        //{
        //    view.Init(dr, null);
        //    base.ShowView(view);
        //    callback(PanelType.Main, view.MainList.ViewType, (ContentView)view.MainList.Widget);
        //    callback(PanelType.Sub, view.SubList.ViewType, (ContentView)view.SubList.Widget);
        //    callback(PanelType.Content, view.Content.ViewType, (ContentView)view.Content.Widget);
        //}



        private SemaphoreSlim _loadingSemaphore = new SemaphoreSlim(1, 1);
        private bool _isLoading = false;

        public override async void ShowView(IUIView view)
        {
            await ShowViewAsync(view);
        }

        private async Task ShowViewAsync(IUIView view)
        {
            try
            {
                var widgetName = view.Content.Widget.ToString();

                //Check for specific view and show loading if necessary
                if (widgetName != "MAUI.Views.ViewVehicleSelection")
                {
                    if (!_isLoading)
                    {
                        await showLoading(); // Show loading popup

                    }

                    await Task.Delay(3000); // Simulated delay sometimes "delay time + synchronous operation" calculated automatically
                }

                // Initialize the view
                view.Init(dr, null);

                // Close loading if it was open
                if (_isLoading)
                {
                    await closeLoading();
                }

                // Perform synchronous operations
                base.ShowView(view);
                callback(PanelType.Main, view.MainList.ViewType, (ContentView)view.MainList.Widget);
                callback(PanelType.Sub, view.SubList.ViewType, (ContentView)view.SubList.Widget);
                callback(PanelType.Content, view.Content.ViewType, (ContentView)view.Content.Widget);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in ShowViewAsync: {ex.Message}");
            }
            finally
            {
                // Ensure loading popup is sometime does not closed in case of an exception using this scenerio 
                if (_isLoading)
                {
                    await closeLoading();
                }
            }
        }

        public async Task showLoading()
        {
            await _loadingSemaphore.WaitAsync();
            try
            {
                if (_isLoading) return;
                _isLoading = true;

                Device.BeginInvokeOnMainThread(async () =>
                {
                    await PopupAction.DisplayPopup(menuLoadingBar);
                });
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error displaying popup: {ex.Message}");
            }
            finally
            {
                _loadingSemaphore.Release();
            }
        }

        public async Task closeLoading()
        {
            await _loadingSemaphore.WaitAsync(); // Ensure single access
            try
            {
                if (_isLoading)
                {
                    await PopupAction.ClosePopup(menuLoadingBar);
                    _isLoading = false; // Mark as not loading
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error closing popup: {ex.Message}");
            }
            finally
            {
                _loadingSemaphore.Release();
            }
        }



























        public override IUIView GetView(string f)
        {
            switch (f)
            {
                case "Read Info": return Ident;
                case "Generate Report": return Report;
                case "Record": return Record;
                case "Dynamic Values": return DynVal;
                case "VehSel": return VehSelection;
                case "DTC": return DTC;
                case "DTC History": return DTCHist;
                case "Actuators": return Actuator;
                case "Adjustments": return Adjustment;
                case "C3i": return SplFnC3i;
                case "DPF": return SplFnDPF;
                case "SPCS": return SplFnSPCS;
                case "GenericRoutine": return SplFnGenRtn;
                case "Evac": return SplFnEvacRoutine;
                case "RepairBleed": return SplFnRepairBleed;
                case "EOL": return SplFnEOL;


                case "Special Functions":
                default:
                    var s = (IViewSplFn)SplFn;
                    s.SetMainGroup(f);
                    return s;
            }
            //return null;
        }
    }
    public enum ListType { OEM, Model, Image, Ecu, EcuImage, Done }
    public delegate string[] GetListEventHandler(ListType t, string v);
    public delegate void WinUIEventHandler(UIEvent e);
    public delegate void WinUIDataEventHandler(UIEvent e, object data);
    public delegate void WinUIDataEventHandler_new(UIEvent e, string val, object data);
    public enum PanelType { Main, Sub, Content }
    public delegate void SetViewContentHandler(PanelType p, ViewType v, ContentView c);
}

public static class APP
{
    public static string Title = "AIBOND Diag v1.0.1";

    static int logState = 0;
    static string logFile = "";
    public static void Log(string s)
    {
        if (logState == 1) return;
        if (logState == 2)
        {
            if (s.StartsWith("Tx"))
                Debug.Print("");
            lock (logFile)
                File.AppendAllText(logFile, DateTime.Now.ToString("O") + ": " + s + Environment.NewLine);
            return;
        }
        logFile = @"c:\
\evdiag-hw-dbg.txt";
        logState = File.Exists(logFile) ? 2 : 1;
        logFile = @"c:\temp\evdiag-hw-dbg-" + DateTime.Now.ToString("yyyyMMddhhmmss") + ".log";
    }

    public static void CheckUpdates(dynamic w)
    {
        SIMutex.CreateNewMutex("IvaECUDiagApp");
        if (SIMutex.IsOtherInstanceRunning)
        {
            SettingsManager.Default.SaveSetting("BringToFront", 1);
            Process.GetCurrentProcess().Kill();
            return;
        }
        var upd = new AndrUpdater(new BlCfg());
        var parts = upd.LocalVersion?.Split('.');
        if (parts?.Length == 4)
            Title += "." + parts[3];
        new Thread(() =>
        {
            if (upd.CheckUpdate((e) => { }) == Result.NewVersion)
            {
                if (w.GetUpdateConfirmation())
                {
                    SIMutex.Release();
                    var p = Path.GetFullPath(Assembly.GetExecutingAssembly().Location + "/../ECUDiagAutoUpdate.exe");
                    if (File.Exists(p))
                        Process.Start(p);
                    Process.GetCurrentProcess().Kill();
                    return;
                }
            }
            while (true)
            {
                Thread.Sleep(1000);
                var v = SettingsManager.Default.GetSetting("BringToFront", 0);
                if (v == 1)
                {
                    SettingsManager.Default.SaveSetting("BringToFront", 0);
                    w.BTF();
                }
            }
        })
        { Name = "BTFMonitor" }.Start();
    }

    internal static void ShowErr(string v)
    {
        //MessageBox.Show(v, "ECUDiag");//,MessageBoxButton.OK, MessageBoxImage.Error,
        //MessageBoxResult.OK, MessageBoxOptions.ServiceNotification);
    }
}
public class AppExitException : Exception
{
    public AppExitException(string message) : base(message)
    {
    }
}




