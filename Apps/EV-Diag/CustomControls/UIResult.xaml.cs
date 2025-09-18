using System.Collections.ObjectModel;
using System.Diagnostics;

namespace MAUI.CustomControls;

public partial class UIResult : ContentView
{
    ObservableCollection<MesurementModelClass> list;
    Dictionary<string, MesurementModelClass> mapDyn = new Dictionary<string, MesurementModelClass>();
    AutoResetEvent dgvDVChanged = new AutoResetEvent(false);
    public UIResult()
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
                        Value = "",
                        Unit = i.Item3,
                        MNE = i.Item1
                    };
                    list.Add(pcm);
                    mapDyn.Add(i.Item1, pcm);
                }
            collectionViewEvacFillResult.ItemsSource = list;
        }
        catch (Exception ex)
        //{ Debug.Print(ex.Message);
        //
        {
            Console.WriteLine(ex.Message);
        }
    }
    internal void Update(string mne, string v)
    {
        try
        {
            //var r = mapDyn[mne];
            //r.Value = v.ToString();
            //dgvDVChanged.Set();

            var r = mapDyn[mne];
            r.Value = v.ToString();
            dgvDVChanged.Set();
            Thread.Yield();

           
        }
        catch (Exception ex)
        { Debug.Print(ex.Message); }
        //{ Debug.Print(ex.Message); }
    }
    //Update the Background color in collection view items
    private Border _previousTappedBorder = null;
    private void OnBorderTapped(object sender, EventArgs e)
    {
        var tappedBorder = sender as Border;
        if (tappedBorder != null)
        {
            if (_previousTappedBorder != null)
            {
                _previousTappedBorder.BackgroundColor = Color.FromArgb("#FFFFFF");
            }
            tappedBorder.BackgroundColor = Color.FromArgb("#999999");
            _previousTappedBorder = tappedBorder;
        }
    }
}