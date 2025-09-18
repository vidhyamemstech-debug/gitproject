namespace MAUI.Views;

using EV_Diag.CustomControls;
using Iva.AutoUpdate;
using IvaDiag.DataModel;
using IvaDiag.UIFlow;
using MAUI;
using MAUI.CustomControls;
using MauiPopup;
using Microsoft.Maui.Controls;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics.Arm;


public partial class ViewEOL : ContentView
{
    public event WinUIDataEventHandler UIEvent;
    PreCondition preCond;
    Measurement measureCond;
    UIResult resCond;
    EolParameter parameterView;
    public static EolParameterModelClass SelectedItem;
    public ObservableCollection<MethodDetail> Methods { get; set; }


    PrePopup prePopup;
    public ViewEOL()
    {
        InitializeComponent();
        preCond = new PreCondition();
        measureCond = new Measurement();
        resCond = new UIResult();
        parameterView = new EolParameter();
        prePopup = new PrePopup();

        Methods = new ObservableCollection<MethodDetail>
            {
                new MethodDetail { Name = "Pre Conditions"},
                new MethodDetail { Name = "Parameters"},
                //new MethodDetail { Name = "Measurement"},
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
                   new Screen { Name = "screen1", Points = new List<string> { "Should match pre condition", "Choose the test method either manual or automatic" , "Click Next" } },

                 };
            var pop = new PrePopup();
            pop.show(screens);  // Pass the screens array to the PrePopup instance
            PopupAction.DisplayPopup(pop);


            
               
           
            //PopupAction.DisplayPopup(pop);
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
    internal void InitParameter(List<Tuple<string, string, string>> p)
    {
        try
        {
            parameterView.Init(p);
        }
        catch (Exception e)
        { Debug.Print(e.Message); }
    }
    internal void recievedIndex(int targetIndex)
    {
        parameterView.recievedIndex(targetIndex);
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
        // .Update(mne, v);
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
    internal void SetStatusMsg(string statMsg)
    {
        Dispatcher.Dispatch(new Action(() =>
        {
            lblStatus.Text = statMsg;  //Completed, 1
            if (statMsg.Contains("Completed, 1"))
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
        var selectedParameter = EolParameter.SelectedItem;
        //var x = EolParameter.list[0];
        //var pList = new List<Tuple<string, string>>();*/
        var list = EolParameter.list;
        List<Tuple<string, string>> actTime = new List<Tuple<string, string>>();
        foreach (var item in list)
        {
            actTime.Add((new Tuple<string, string>(item.ActuationTime, item.DelayTime)));
        }
        if (selectedParameter == null)
        {
            // Disable the start button and enable the stop button
            btnStart.IsEnabled = true;
            btnStop.IsEnabled = false;
            EnableState(btnStart.IsEnabled, btnStop.IsEnabled);
            // MyFrame.IsVisible = true;
            // ShowAlert("Alert", "You can first select any one collection item after clicking the start button.");
            //await Application.Current.MainPage.Navigation.PushAsync(new NewPopup());
            //popupView.Show();
        }
        else
        {
            //selectedParameter.Name = selectedParameter.Name.Replace(' ', '_');  //(to convert into mnemonic)
            UIEvent?.Invoke(IvaDiag.UIFlow.UIEvent.Act4, actTime);
        }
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

        var screens = new Screen[]
        {
  new Screen { Name = "screen1", Points = new List<string> { " The timings must be individually suited per the" +
  " dynamic behavior of the vehicle on the test rig! All proposed times are recommended " +
  "values by our and must be confirmed by trials.", "Dynamic Test " , "Test Sequence: FL FR→RL→RR" } },
         };
        var pop = new PrePopup();
        pop.show(screens);
        PopupAction.DisplayPopup(pop);



        btnStart.IsVisible = true;
        btnStop.IsVisible = true;
        btnNext.IsVisible = false;
        //Update background color changes process
        UpdateMenuBackground("Parameters");
    }
    private void btnStop_Clicked(object sender, EventArgs e)
    {
        //var p = collectionViewAct.SelectedItem as ActuatorsClass;
        //OnStop?.Invoke(p.Index);
        var selectedParameter = RepairBleeding_Parameter.SelectedItem;
        UIEvent?.Invoke(IvaDiag.UIFlow.UIEvent.Act2, null);
        //OnStop?.Invoke(selectedParameter.Name);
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
}










