using EV_Diag.CustomControls;
using IvaDiag.DataModel;
using IvaDiag.UIFlow;
using MAUI.CustomControls;
using MAUI.Page;
using MauiPopup;
using Microsoft.Maui.Controls;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics.Arm;


//namespace EV_Diag.Views;
namespace MAUI.Views;
public partial class ViewRepairBleed : ContentView
{

    //Action<int> OnStart;
    //Action<int> OnStop;

    Action<string> OnStart;
    Action<string> OnStop;

    //internal Action<UIEvent,object> UIEvent;
    public event WinUIDataEventHandler UIEvent;
    PreCondition preCond;
    //Measurement measureCond;
    UIResult resCond;
    // Parameter parameterView;
    RepairBleeding_Parameter parameterView;
    RepairBleedingResultPopup _repairBleedingResultPopup;
    PrePopup prePopup;
    MenuLoadingBar _menuloadingbar;
    public ObservableCollection<MethodDetail> Methods { get; set; }
    public ViewRepairBleed()
    {
        InitializeComponent();
        preCond = new PreCondition();
        //measureCond = new Measurement();
        resCond = new UIResult();
        prePopup = new PrePopup();
        _menuloadingbar = new MenuLoadingBar();
        PopupAction.ClosePopup(_menuloadingbar);

        parameterView = new RepairBleeding_Parameter();



        Methods = new ObservableCollection<MethodDetail>
            {
                new MethodDetail { Name = "Pre-Conditions"},
                new MethodDetail { Name = "Tests"},
                //new MethodDetail { Name = "Measurement"},
                //new MethodDetail { Name = "Result"},
            };
        DynMenu.ItemsSource = Methods;

    }
    private void MenuOnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {

        var currentSelected = e.CurrentSelection.FirstOrDefault() as MethodDetail;
        if (currentSelected != null)
        {
            if (currentSelected.Name == "Pre-Conditions")
            {
                ContentSPnl.Children.Clear();
                var v = preCond;
                if (v == null) return;
                ContentSPnl.Children.Add(v);
            }
            else if (currentSelected.Name == "Tests")
            {
                ContentSPnl.Children.Clear();
                var v = parameterView;
                if (v == null) return;
                ContentSPnl.Children.Add(v);
            }
            UpdateMenuBackground(currentSelected.Name);
        }
    }
    internal void UpdatePreCond(string mne, float v, Edituple<float, float, bool> e)
    {
        preCond.Update(mne, v, e);

    }
    internal void InitPreCond(List<Tuple<string, string, string, string, string>> p)
    {
        try
        {
            preCond.Init(p);
            // PopupAction.ClosePopup(_menuloadingbar);
        }
        catch (Exception e)
        { Debug.Print(e.Message); }
    }
    internal void InitIdent(List<Tuple<string, string>> p)
    {
        try
        {
            preCond.InitIdent(p);
            var screens = new Screen[]
                   {
                        new Screen { Name = "screen1", Points = new List<string> { "Check and verify ECU identifications and Press Next." } },
                        new Screen { Name = "screen1", Points = new List<string> { "Turn Ignition ON.", "Press Next When Ready." } },
                        new Screen { Name = "screen1", Points = new List<string> { "Attach power bleeder and set to 29 PSI/2 Bar.", "Press Next When Ready.", } },
                   };
            var pop = new PrePopup();
            pop.show(screens);  // Pass the screens array to the PrePopup instance
            if (pop != null)
            {
                Device.BeginInvokeOnMainThread(async () =>
                {
                    PopupAction.DisplayPopup(pop);
                });
            }
            else
            {
                Debug.Print("Popup instance is null.");
            }
        }
        catch (Exception e)
        { Debug.Print(e.Message); }
    }

    internal void UpdateIdent(string mne, string v)
    {
        preCond.Update(mne, v);
    }
    internal void SetDataValues(int idx, string status, string result)
    {

        //while(status == "Completed")
        //{
        //    btnStart.IsEnabled = true;
        //}

        //if (status == "Completed")
        //{
        //    btnStart.IsEnabled = true;
        //    btnStart.IsVisible = true;
        //}


        //while (status == "Completed")
        //{
        //    if (status == "Completed")
        //    {
        //        btnStart.IsEnabled = true;
        //        btnStart.IsVisible = true;
        //    }
        //    else if (status == "failed")
        //    {
        //        btnStart.IsEnabled = true;
        //        btnStart.IsVisible = true;
        //    }
        //}

        parameterView.SetDataValues(idx, status, result);

    }

    internal void InitParameter(List<Tuple<string, string, string, string>> p)
    {
        try
        {
            parameterView.Init(p);

            //btnStart.IsVisible = false;
            //btnStop.IsVisible = false;
            //btnNext.IsVisible = true;
        }
        catch (Exception e)
        { Debug.Print(e.Message); }
    }

    //internal void InitDynList(List<Tuple<string, string, string>> p)
    //{
    //    try
    //    {
    //        measureCond.Init(p);
    //    }
    //    catch (Exception e)
    //    { Debug.Print(e.Message); }
    //}

    public class MethodDetail : INotifyPropertyChanged
    {
        private string _name;
        private Color _backgroundColor = Colors.Transparent; // Default color
        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged();
                }
            }
        }
        public Color BackgroundColor
        {
            get => _backgroundColor;
            set
            {
                if (_backgroundColor != value)
                {
                    _backgroundColor = value;
                    OnPropertyChanged();
                }
            }
        }
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
    internal void InitUI(int count, int codeLen, List<Tuple<string, string, string, string, string>> p, List<Tuple<string, string, string>> dynVals, List<Tuple<string, string, string>> resList)
    {

        if (p.Count != 0)
        {
            preCond.Init(p);
            ContentSPnl.Children.Clear();
            var v = preCond;
            if (v == null) return;
            ContentSPnl.Children.Add(v);

            btnStart.IsVisible = false;
            btnStop.IsVisible = false;
            btnNext.IsVisible = true;
        }
        UpdateMenuBackground("Pre-Conditions");
    }

    internal void InitUI(int count, int codeLen, List<Tuple<string, string, string, string, string>> p)
    {
        preCond.Init(p);
        if (p != null)
        {
            ContentSPnl.Children.Clear();
            var v = preCond;
            if (v == null) return;
            ContentSPnl.Children.Add(v);
        }
    }



    private async void btnStart_Clicked(object sender, EventArgs e)
    {
        var selectedParameter = RepairBleeding_Parameter.SelectedItem;
        var list = RepairBleeding_Parameter.list;
        var idx = (list.IndexOf(selectedParameter)).ToString();
        if (selectedParameter == null)
        {
            // Disable the start button and enable the stop button
            btnStart.IsEnabled = true;
            btnStop.IsEnabled = false;
            EnableState(btnStart.IsEnabled, btnStop.IsEnabled);
            // MyFrame.IsVisible = true;
            // ShowAlert("Alert", "You can first select any one collection item after clicking the start button.");
            //await Application.Current.MainPage.Navigation.PushAsync(new NewPopup());
            popupView.Show();
        }
        else
        {
            UIEvent?.Invoke(IvaDiag.UIFlow.UIEvent.Act3, selectedParameter.Name.ToUpper().Replace(' ', '_') + "," + idx);
        }
    }


    private void ShowAlert(string title, string message)
    {
        Device.BeginInvokeOnMainThread(() =>
        {
            // Assuming you are in a ContentPage or have access to the current Page
            Application.Current.MainPage.DisplayAlert(title, message, "OK");


        });
    }







    //btnStart.IsEnabled = false;
    //btnStop.IsEnabled = true;
    //ucActCtrl.SetEnable(true);




    //public  void SetDataValue(int idx, string stat, string res)
    //{


    //}


    private void btnNext_Clicked(object sender, EventArgs e)
    {
        ContentSPnl.Children.Clear();
        var v = parameterView;
        if (v == null) return;
        ContentSPnl.Children.Add(v);
        var RepairBleedingParameter = new Screen[]
       {
            new Screen { Name = "screen1", Points = new List<string> { "The brake pedal must be pumped continuously once the bleeder is opened", "Follow the test sequence as", "Rear Left(RL)", "Front Left(FL)", "Front Rear(FR)", "Rear Right(RR)" } },
            new Screen { Name = "screen1", Points = new List<string> { "Select start and then open the first bleeder in the sequence.", "Once the bleeder is open start pumping the brake pedal." } },
       };
        var pop = new PrePopup();
        pop.show(RepairBleedingParameter);
        PopupAction.DisplayPopup(pop);

        btnStart.IsVisible = true;
        btnStop.IsVisible = true;
        //btnStart.IsEnabled = false;
        //btnStop.IsEnabled  = false;

        btnNext.IsVisible = false;
        UpdateMenuBackground("Tests");
    }
    internal void EnableState(bool v1, bool v2)
    {
        Dispatcher.Dispatch(new Action(() =>
        {
            btnStart.IsEnabled = v1;
            btnStop.IsEnabled = v2;
        }));
    }


    internal void SetStatusMsg(string statMsg)
    {
        Dispatcher.Dispatch(new Action(() =>
        {
            lblStatus.Text = statMsg;
            if (statMsg.Contains("Completed, 1"))
            {
                //ContentSPnl.Children.Clear();
                //var v = resCond;
                //if (v == null) return;
                //ContentSPnl.Children.Add(v);
                //UpdateMenuBackground("Result");
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    _repairBleedingResultPopup = new RepairBleedingResultPopup();
                    _repairBleedingResultPopup.Show(statMsg.Split(',')[0]);
                    PopupAction.DisplayPopup(_repairBleedingResultPopup);
                });
            }
        }));
    }

    private void BtnStop_Click(object sender, EventArgs e)
    {
        //var p = collectionViewAct.SelectedItem as ActuatorsClass;
        //OnStop?.Invoke(p.Index);


        var selectedParameter = RepairBleeding_Parameter.SelectedItem;
        UIEvent?.Invoke(IvaDiag.UIFlow.UIEvent.Act2, null);

        //OnStop?.Invoke(selectedParameter.Name);

    }



    internal void UpdateResVal(string mne, string v)
    {
        /*dynRes.Update(mne, v);
        if (initFlag2 == false)
        {
            initFlag2 = true;
            if (tpgRes.IsVisible)
                Dispatcher.BeginInvoke(new Action(() =>
                {
                    tpgRes.Focus();
                }));
        }*/
        resCond.Update(mne, v);
    }

    //Update background color changes process
    private void UpdateMenuBackground(string selectedMethodName)
    {
        foreach (var method in Methods)
        {
            if (method.Name == selectedMethodName)
            {
                method.BackgroundColor = Color.FromArgb("#F47F21"); // Highlight color
            }
            else
            {
                method.BackgroundColor = Color.FromArgb("#939598");  // Default color
            }
        }
    }

    internal void InitResList(List<Tuple<string, string, string>> p)
    {
        resCond.Init(p);
    }
}