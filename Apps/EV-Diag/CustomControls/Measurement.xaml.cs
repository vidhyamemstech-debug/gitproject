using EV_Diag.CustomControls;
using MauiPopup;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace MAUI.CustomControls;

public partial class Measurement : ContentView
{
    ObservableCollection<MesurementModelClass> list;
    Dictionary<string, MesurementModelClass> mapDyn = new Dictionary<string, MesurementModelClass>();
    AutoResetEvent dgvDVChanged = new AutoResetEvent(false);
    public Measurement()
    {
        InitializeComponent();
        list = new ObservableCollection<MesurementModelClass>();
    }

    internal void Init(List<Tuple<string, string, string>> p)
    {

        try
        {
          list.Clear();
            mapDyn.Clear();
            if (p != null)
                foreach (var i in p)
                {
                    var pcm = new MesurementModelClass
                    {
                        Name = i.Item1,
                        Value= "",
                        Unit = i.Item3,
                        MNE = i.Item1
                    };
                    list.Add(pcm);
                    mapDyn.Add(i.Item1, pcm);
                }
            collectionViewDyn.ItemsSource = list;



        }
        catch (Exception ex)
        { Debug.Print(ex.Message); }
    }

    internal void Update(string mne, string v)
    {
        try
        {
            var r = mapDyn[mne];
            r.Value = v.ToString();
            dgvDVChanged.Set();
            Thread.Yield();

            //foreach (var item in list)
            //{
            //    item.Value = v.ToString();

            //    if (item.Name == r.Name)
            //    {
            //        item.Value = v.ToString();
            //    }

            //}
        }
        catch (Exception ex)
        { Debug.Print(ex.Message); }
    }


}