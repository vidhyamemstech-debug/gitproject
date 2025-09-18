using CommunityToolkit.Maui.Views;
using MAUI.CustomControls;

using IvaDiag.DataModel;
using MauiPopup;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace MAUI.CustomControls;

public partial class PreCondition : ContentView
{
    AutoResetEvent dgvDVChanged = new AutoResetEvent(false);
    Thread bgw;
    public PreCondition()
    {
        InitializeComponent();


        bgw = new Thread(/*handled*/() =>
        {
            try
            {
                while (true)
                {
                    dgvDVChanged.WaitOne();
                    MainThread.BeginInvokeOnMainThread(new Action(() =>
                    {
                        collectionViewSplDyn.ItemsSource = null;
                        collectionViewSplDyn.ItemsSource = list;

                    }));
                    Thread.Sleep(100);
                }
            }
            //catch (ThreadAbortException) { throw; }
            catch (Exception ex) { DBG.LogEx(this, ex); }
        })
        { Name = "PreCondDynVal" };
        bgw.Start();

        //preList.IsVisible = false;
        //oemList.IsVisible = true;

        // var myPopup = new SplPopup();

    }
    Dictionary<string, PreConditionModelClass> map = new Dictionary<string, PreConditionModelClass>();
    Dictionary<string, PreConditionModelClass> mapIdent = new Dictionary<string, PreConditionModelClass>();
    //List<PreConditionModelClass> list;
    ObservableCollection<PreConditionModelClass> list;
    ObservableCollection<PreConditionModelClass> listIdent;
    internal void Init(List<Tuple<string, string, string, string, string>> p)
    {

        try
        {
            map.Clear();
            list?.Clear();
            list = new ObservableCollection<PreConditionModelClass>();
            if (p != null)
                foreach (var i in p)
                {
                    var pcm = new PreConditionModelClass
                    {
                        Name = i.Item2,
                        Value = "",
                        Unit = i.Item3,
                        Min = i.Item4,
                        Max = i.Item5,
                        Result = ""
                    };
                    map.Add(i.Item1, pcm);
                    list.Add(pcm);
                }
            collectionViewSplDyn.ItemsSource = list;
        }
        catch (Exception ex)
        { Debug.Print(ex.Message); }
    }

    internal void InitIdent(List<Tuple<string, string>> p)
    {

        try
        {
            mapIdent.Clear();
            listIdent?.Clear();
            listIdent = new ObservableCollection<PreConditionModelClass>();
            if (p != null)
                foreach (var i in p)
                {
                    var pcm = new PreConditionModelClass
                    {
                        Name = i.Item2,
                        Value = ""
                    };
                    mapIdent.Add(i.Item1, pcm);
                    listIdent.Add(pcm);
                }
            collectionViewIdent.ItemsSource = listIdent;
        }
        catch (Exception ex)
        { Debug.Print(ex.Message); }
    }

    internal void Update(string mne, float v, Edituple<float, float, bool> e)
    {
        try
        {
            var r = map[mne];
            r.Value = v.ToString();
            r.Result = e.Item3.ToString();
            dgvDVChanged.Set();
            Thread.Yield();

            foreach (var item in list)
            {
                if (item.Name == r.Name)
                {
                    item.Value = v.ToString();
                    item.Result = e.Item3.ToString();
                }
                
            }
        }
        catch (Exception ex)
        { Debug.Print(ex.Message); }
    }
    internal void Update(string mne, string v)
    {
        try
        {

            var r = mapIdent[mne];
            r.Value = v.ToString();
            dgvDVChanged.Set();
            Thread.Yield();

            foreach (var item in listIdent)
            {
                if (item.Name == r.Name)
                { item.Value = v.ToString(); }
            }

        }
        catch (Exception ex)
        { Debug.Print(ex.Message); }
    }
}