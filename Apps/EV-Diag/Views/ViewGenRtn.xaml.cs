using IvaDiag.DataModel;
using IvaDiag.UIFlow;
using MAUI.CustomControls;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace MAUI.Views;

public partial class ViewGenRtn : ContentView
{
    internal Action<UIEvent> UIEvent;
    PreCondition preCond;
    Measurement measureCond;
    UIResult resCond;
    Parameter perCond;
    public ObservableCollection<MethodDetail> Methods { get; set; }
    public ViewGenRtn()
    {
        InitializeComponent();
        preCond = new PreCondition();
        measureCond = new Measurement();
        resCond = new UIResult();
        perCond = new Parameter();
        Methods = new ObservableCollection<MethodDetail>
            {
                new MethodDetail { Name = "Pre Conditions"},
                new MethodDetail { Name = "Parameters"},
                new MethodDetail { Name = "Measurement"},
                new MethodDetail { Name = "Result"},

            };
        DynMenu.ItemsSource = Methods;
    }


    internal void EnableState(bool v1, bool v2)
    {
        //Dispatcher.BeginInvoke(new Action(() =>
        //{
        //    btnStart.IsEnabled = v1;
        //    btnStop.IsEnabled = v2;
        //}));
    }
    bool initFlag1;
    bool initFlag2;
    internal void InitUI(string content, string imagePath, List<Tuple<string, string, string, string, string>> preCondList, List<Tuple<string, string, string>> dynVals, List<Tuple<string, string, string>> resList)
    {
        initFlag1 = false;
        initFlag2 = false;
        preCond.Init(preCondList);
        if (preCondList != null)
        {
            ContentSPnl.Children.Clear();
            var v = preCond;
            if (v == null) return;
            ContentSPnl.Children.Add(v);
        }


    }

    internal void SetStatusMsg(string statMsg)
    {
        //throw new NotImplementedException();
    }

    internal void UpdateDynVal(string mne, string v)
    {
        //throw new NotImplementedException();
    }



    internal void UpdateResVal(string mne, string v)
    {
        throw new NotImplementedException();
    }

    public class MethodDetail
    {
        public string Name { get; set; }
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
                var v = perCond;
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
        }
    }


    internal void InitPreCond(List<Tuple<string, string, string, string, string>> p)
    {
        try
        {
            preCond.Init(p);
        }
        catch (Exception e)
        { Debug.Print(e.Message); }
    }

    internal void UpdatePreCond(string mne, float v, Edituple<float, float, bool> e)
    {
        preCond.Update(mne, v, e);

    }






}