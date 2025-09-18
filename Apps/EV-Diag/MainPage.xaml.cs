using CommunityToolkit.Maui.Views;
using hwl;
using IvaDiag.Activity;
using IvaDiag.DataModel;
using IvaDiag.UIFlow;
using MAUI.CustomControls;
using MAUI.Page;
using MauiPopup;
using System.Diagnostics;

namespace MAUI
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            BindingContext = new Splash();
            if (File.Exists(@"c:\temp\iva_ev_diag.dbg"))
                Debugger.Launch();
        }
        protected override void OnHandlerChanged()
        {
            base.OnHandlerChanged();
#if WINDOWS
            Microsoft.UI.Xaml.Window window = (Microsoft.UI.Xaml.Window)App.Current.Windows.First<Window>().Handler.PlatformView;
            IntPtr windowHandle = WinRT.Interop.WindowNative.GetWindowHandle(window);
            Microsoft.UI.WindowId windowId = Microsoft.UI.Win32Interop.GetWindowIdFromWindow(windowHandle);
            Microsoft.UI.Windowing.AppWindow appWindow = Microsoft.UI.Windowing.AppWindow.GetFromWindowId(windowId);
            window.Closed += (o, e) =>
            {
                System.Diagnostics.Process.GetCurrentProcess().Kill();
            };
#endif
        }
        private async void ContentPage_Loaded(object sender, EventArgs e)
        {
            try
            {
                Title = AppData.AppName;
                var r = AppData.GetDiagRootFile();
            }
            catch (Exception ex)
            {
                await DisplayAlert(AppData.AppName, ex.InnerException.Message, "Close");
            }
            RunUI();
        }

        GridLength lastWidth = new GridLength(100);
        bool SetView(ViewType v, Grid p, Object c)
        {
            switch (v)
            {
                case ViewType.Hide:
                    return false;
                case ViewType.Prev:
                    return false;
                case ViewType.Set:
                case ViewType.Default:
                    p.Children.Clear();
                    if (c != null)
                        p.Children.Add(c as ContentView);
                    return true;
            }
            return false;
        }
        private void RunUI()
        {
            //mne.IsVisible = false;
            ui = new MAUIContainer(this, (p, v, c) =>
            {
                switch (p)
                {
                    case PanelType.Sub:
                        if (v == ViewType.Hide)
                        {
                            if (subMenuSize.Width.Value > 0)
                            {
                                lastWidth = subMenuSize.Width;
                            }
                            subMenuSize.Width = new GridLength(0);
                            break;
                        }
                        subMenuSize.Width = lastWidth;

                        if (v == ViewType.Default)
                        {
                            c = (ContentView)ui.DefaultSubList;
                        }
                        if (lastSub == c)
                            break;

                        lastSub = c;
                        SetView(v, pnlLeft, c);
                        break;

                    case PanelType.Main:
                        if (v == ViewType.Default || v == ViewType.Set)
                        {
                            if (!pnlMainList.IsVisible)
                            {
                                pnlMainList.IsVisible = true;// Visibility.Visible;
                                diagLogo.IsVisible = false;
                                menu.IsVisible = true;
                            }
                            if (v == ViewType.Default)
                            {
                                c = (ContentView)ui.DefaultMainList;// as ControlView;
                            }
                            if (lastMain == c) break;
                            lastMain = c;
                        }
                        else
                        {
                            pnlMainList.IsVisible = false;// Visibility.Collapsed;
                            diagLogo.IsVisible = true;
                            menu.IsVisible = false;
                            if (v == ViewType.Default)
                            {
                                c = (ContentView)ui.DefaultMainList;//as Control;
                            }
                            if (lastMain == c) break;
                            lastMain = c;
                        }
                        SetView(v, pnlMainList, c);
                        break;

                    case PanelType.Content:
                        if (v == ViewType.Set)
                        {
                            if (lastContent == c) break;
                            lastContent = c;
                        }
                        SetView(v, pnlContent, c);
                        break;
                }
            });
            hw = GetHW();
            if (hw == null)
            {
                DisplayAlert(AppData.AppName, "Hardware: '" + CurHW + "' not installed", "exit");
                return;
            }
            hw.ConnectionChanged += Hw_ConnectionChanged;

            hw.OnLog = (v) => { APP.Log("HWL: " + v); };

            DiagData.Init();
            //DiagData.Lic = Updater.LocalLic;
            diag = new DiagFlow(ui);
            diag.Run(DiagData.DR, hw);
        }
        DiagFlow diag;
        MAUIContainer ui;
        ContentView lastMain = null;
        ContentView lastSub = null;
        ContentView lastContent = null;
        IHwLayer hw;

        string CurHW = "";
        private IHwLayer GetHW()
        {
            try
            {
                CurHW = AppData.GetHWName();
                return HWSel.OpenHw(CurHW, AppData.GetDllRoot());
            }
            catch (Exception ex)
            {
                DisplayAlert(AppData.AppName, ex.Message, "close");
                return null;
            }
        }

        private void Hw_ConnectionChanged(IHwLayer src)
        {
            Dispatcher.Dispatch(() =>
            {
                var s = "PC ";
                s += hw.App2HW ? ("- " + CurHW + "[" + hw.Version + "]") : ("x " + CurHW);
                s += hw.HW2ECU ? " - ECU" : " x ECU";
              //  statusBar.Text = AppData.AppName;
                APP.Log("App: " + s);
            });
        }

        internal void ShowSpinner(Action<bool> cb)
        {
            var p = new LoadingPopup(DiagData.DR, (cancelled) => { cb(cancelled); });
            statusBar.Text = DiagData.DR.ActiveECU.ECUName;
            PopupAction.DisplayPopup(p);
        }

      

        internal void UpdateStatus()
        {
           
            statusBar.Text = "Menu > ECU Diagnostics > ";
            
        }
    }
}