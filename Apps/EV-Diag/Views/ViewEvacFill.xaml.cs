using MAUI.CustomControls;
using IvaDiag.DataModel;
using IvaDiag.UIFlow;
using MAUI.CustomControls;
using MauiPopup;
using Microsoft.Maui.Controls;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics.Arm;
using EV_Diag.CustomControls;

namespace MAUI.Views;

public partial class ViewEvacFill : ContentView
{
    //internal Action<UIEvent,object> UIEvent;
    public event WinUIDataEventHandler UIEvent;
    PreCondition preCond;
    Measurement measureCond;
    UIResult resCond;
    Parameter parameterView;
    PrePopup prePopup;
    MenuLoadingBar _menuloadingbar;

    public static int click = 0;
    public ObservableCollection<MethodDetail> Methods { get; set; }
    public ViewEvacFill()
    {

        InitializeComponent();
        preCond = new PreCondition();
        measureCond = new Measurement();
        resCond = new UIResult();
        parameterView = new Parameter();
        prePopup = new PrePopup();
        _menuloadingbar = new MenuLoadingBar();
        PopupAction.ClosePopup(_menuloadingbar);


        Methods = new ObservableCollection<MethodDetail>
            {
                new MethodDetail { Name = "Pre Conditions"},
                new MethodDetail { Name = "Parameters"},
                new MethodDetail { Name = "Measurement"},
                new MethodDetail { Name = "Result"},

            };
        DynMenu.ItemsSource = Methods;



    }

    private void MenuOnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {

        var currentSelected = e.CurrentSelection.FirstOrDefault() as MethodDetail;
        if (currentSelected != null)
        {
            if (currentSelected.Name == "Pre Conditions")
            {
                ContentSPnl.Children.Clear();
                var v = preCond;
                if (v == null) return;
                ContentSPnl.Children.Add(v);
            }
            else if (currentSelected.Name == "Parameters")
            {
                ContentSPnl.Children.Clear();
                var v = parameterView;
                if (v == null) return;
                ContentSPnl.Children.Add(v);
            }
            else if (currentSelected.Name == "Measurement")
            {
                ContentSPnl.Children.Clear();
                var v = measureCond;
                if (v == null) return;
                ContentSPnl.Children.Add(v);
            }
            else if (currentSelected.Name == "Result")
            {
                ContentSPnl.Children.Clear();
                var v = resCond;
                if (v == null) return;
                ContentSPnl.Children.Add(v);
            }

            //Update background color changes process
            UpdateMenuBackground(currentSelected.Name);
        }
    }


    internal void InitPreCond(List<Tuple<string, string, string, string, string>> p)
    {
        try
        {
            preCond.Init(p);
           
            var screens = new Screen[]
                  {
                 new Screen { Name = "screen1", Points = new List<string> { "Check and verify ECU identifications and press next" } },
                 new Screen { Name = "screen1", Points = new List<string> { " Should match pre condition and then click next" } },
              };
            var pop = new PrePopup();
            pop.show(screens);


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

    internal void InitIdent(List<Tuple<string, string>> p)
    {
        try
        {
            preCond.InitIdent(p);
        }
        catch (Exception e)
        { Debug.Print(e.Message); }
    }

    internal void InitParameter(List<Tuple<string, string, string, string>> p)
    {
        try
        {
            parameterView.Init(p);
          
        }
        catch (Exception e)
        { Debug.Print(e.Message); }
    }


    internal void InitDynList(List<Tuple<string, string, string>> p)
    {
        try
        {
             measureCond.Init(p);
         
        }
        catch (Exception e)
        { Debug.Print(e.Message); }
    }
    internal void InitResList(List<Tuple<string, string, string>> p)
    {
        try
        {
            resCond.Init(p);

        }
        catch (Exception e)
        { Debug.Print(e.Message); }
    }

    internal void UpdatePreCond(string mne, float v, Edituple<float, float, bool> e)
    {
        preCond.Update(mne, v, e);

    }

    internal void UpdateIdent(string mne, string v)
    {
        preCond.Update(mne, v);

    }
    internal void UpdateDynVal(string mne, string v)
    {
        //if (initFlag1 == false)
        //{
        //    initFlag1 = true;
        //    if (tpgMes.IsVisible)
        //        Dispatcher.BeginInvoke(new Action(() =>
        //        {
        //            tpgMes.Focus();
        //        }));
        //}

        measureCond.Update(mne, v);
    }
    internal void UpdateTime(List<Tuple<string, string, string>> p)
    {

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
            if (statMsg.Contains("Completed, 0")|| statMsg.Contains("Completed, 1"))
            {
                ContentSPnl.Children.Clear();
                var v = resCond;
                if (v == null) return;
                ContentSPnl.Children.Add(v);

                //Update background color changes process
                UpdateMenuBackground("Result");
            }
        }));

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

            //Update background color changes process
            UpdateMenuBackground("Pre Conditions");
        }

        //if (dynVals.Count != 0)
        //{
        //    ContentSPnl.Children.Clear();
        //    var v = measureCond;
        //    if (v == null) return;
        //    ContentSPnl.Children.Add(v);
        //}

        //if (resList.Count != 0)
        //{
        //    ContentSPnl.Children.Clear();
        //    var v = resCond;
        //    if (v == null) return;
        //    ContentSPnl.Children.Add(v);
        //}
    }

    //Update background color changes process (hide this method)

    //public class MethodDetail
    //{
    //    public string Name { get; set; }
    //}



    //Update background color changes process (using this method )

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








    private void btnStart_Clicked(object sender, EventArgs e)
    {
        var x = Parameter.list;
        var pList = new List<Tuple<string, string>>();
        foreach (var item in x)
        {
            pList.Add(new Tuple<string, string>(item.Name, item.Time));
        }
        UIEvent?.Invoke(IvaDiag.UIFlow.UIEvent.Act3, pList);
        ContentSPnl.Children.Clear();
        var v = measureCond;
        if (v == null) return;
        ContentSPnl.Children.Add(v);


        //Update background color changes process
        UpdateMenuBackground("Measurement");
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

            //Update background color changes process
            UpdateMenuBackground("Pre Conditions");
        }
    }


    private void btnNext_Clicked(object sender, EventArgs e)
    {
        ContentSPnl.Children.Clear();
        var v = parameterView;
        if (v == null) return;
        ContentSPnl.Children.Add(v);
        var screenNotes = new Screen[]
      {
         new Screen { Name = "screen1", Points = new List<string> { "Set the timer before start the test.", " Evac & Fill time' has to be between 2 s and 150 s. If Time exceeds this limit, the ECU the maximum allowed value", " Evac & Fill time' should not be smaller than time until start of pump motor, otherwise, NRC 13h will be reported." } }
      };
        var pop = new PrePopup();
        pop.show(screenNotes);
        PopupAction.DisplayPopup(pop);
        btnStart.IsVisible = true;
        btnStop.IsVisible = true;
        btnNext.IsVisible = false;

        //Update background color changes process
        UpdateMenuBackground("Parameters");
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

    private void btnStop_Clicked(object sender, EventArgs e)
    {
           UIEvent?.Invoke(IvaDiag.UIFlow.UIEvent.Act2, null);
    }
}