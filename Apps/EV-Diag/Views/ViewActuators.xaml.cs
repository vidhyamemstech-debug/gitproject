using IvaDiag.UIFlow;
using System.Collections.ObjectModel;

namespace MAUI.Views;

public partial class ViewActuators : ContentView
{
    SelectionHandler _callback;
    Thread bgw;
    // List<ActuatorsModelClass> list;
    ObservableCollection<ActuatorsClass> list;
    Action<int> OnStart;
    Action<int> OnStop;
    public ViewActuators()
    {
        InitializeComponent();

        bgw = new Thread(/*handled*/() =>
        {
            try
            {
                while (true)
                {
                    dgvDVChanged.WaitOne();
                    Device.BeginInvokeOnMainThread(new Action(() =>
                    {
                        collectionViewAct.ItemsSource = null;
                        collectionViewAct.ItemsSource = list;

                    }));
                    Thread.Sleep(100);
                }
            }
            //catch (ThreadAbortException) { throw; }
            catch (Exception ex) { DBG.LogEx(this, ex); }
        })
        { Name = "MAUIActuators" };
        bgw.Start();
    }

    AutoResetEvent dgvDVChanged = new AutoResetEvent(false);
    internal void SetDataFields(List<Tuple<string, string, string, string>> name_stat_res, Action<int> OnStart, Action<int> OnStop, Action<string> OnValueChange)
    {
        APP.Log("App: ViewActuators: Count: " + name_stat_res.Count);

        list = new ObservableCollection<ActuatorsClass>();
        this.OnStart = OnStart;
        this.OnStop = OnStop;
        btnStart.IsEnabled = false;
        btnStop.IsEnabled = false;

        for (int i = 0; i < name_stat_res.Count; i++)
        {
            string st = "", r = "";
            if (name_stat_res[i].Item2 == "Completed")
            {
                st = "Success";
                r = "Completed";
            }
            else
            {
                st = name_stat_res[i].Item3;
                r = name_stat_res[i].Item2;
            }
            var m = new ActuatorsClass
            {
                Name = name_stat_res[i].Item1,
                Result = r,
                Status = st,
                UIParam = name_stat_res[i].Item4,
            };
            list.Add(m);
        }
        if (collectionViewAct.ItemsSource != null)
            ((ObservableCollection<ActuatorsClass>)collectionViewAct.ItemsSource).Clear();
        collectionViewAct.ItemsSource = list;
        ucActCtrl.ValueChanged = OnValueChange;
    }

    internal void SetDataValue(int idx, string stat, string res)
    {
        list[idx].Result = stat;
        list[idx].Status = res;
        if (stat == "Completed")
        {
            list[idx].Status = "Success";
            list[idx].Result = "Completed";
        }
        //dgvDVChanged.Set();
        //DoEvents();
    }
    public bool VerticalMode { get; set; }
    public static void DoEvents()
    {
        //Application.Current.Dispatcher.Invoke(DispatcherPriority.Background, new ThreadStart(delegate { }));
    }
    SelectionHandler callback;
    internal void SetL2Menu(string[] l2, SelectionHandler callback)
    {
        this.callback = callback;
        callback(l2[0]);

    }

    private void CollectionViewAct_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var p = e.CurrentSelection.FirstOrDefault() as ActuatorsClass;
        if (p == null)
        {
            btnStart.IsEnabled = false;
            btnStop.IsEnabled = false;
            return;
        }

        if (p != null)
        {
            foreach (var l in list)
            {
                if (l.Result == "Started" || l.Result.Contains("Remaining") || l.Result.Contains("Running"))
                {
                    btnStart.IsEnabled = false;
                    btnStop.IsEnabled = true;
                    return;
                }
                else
                {
                    btnStart.IsEnabled = true;
                    btnStop.IsEnabled = false;
                }
            }
            return;
        }
    }

    [Obsolete]
    private void BtnStart_Click(object sender, EventArgs e)
    {
        var p = collectionViewAct.SelectedItem as ActuatorsClass;
        //Get Index position
        var actuatorsList = collectionViewAct.ItemsSource as IList<ActuatorsClass>;
        int selectedIndex = -1;
        if (p != null && actuatorsList != null)
        {
            selectedIndex = actuatorsList.IndexOf(p);
        }
        p.Index = selectedIndex;
        if (p.Index < 0) return;
        btnStart.IsEnabled = false;
        btnStop.IsEnabled = true;
        ucActCtrl.SetEnable(true);
        // collectionViewAct.IsEnabled = false;
        new Thread(() =>
        {
            OnStart(p.Index);
            Device.BeginInvokeOnMainThread(new Action(() =>
            {
                btnStop.IsEnabled = false;
                btnStart.IsEnabled = true;
                // collectionViewAct.IsEnabled = true;
                ucActCtrl.SetEnable(false);
            }));
        })
        { Name = "MAUIActuators" }.Start();
    }

    private void BtnStop_Click(object sender, EventArgs e)
    {
        var p = collectionViewAct.SelectedItem as ActuatorsClass;
        OnStop?.Invoke(p.Index);
    }

    private void DgvDY_SelectedCellsChanged(object sender, SelectedItemChangedEventArgs e)
    {
        var p = collectionViewAct.SelectedItem as ActuatorsClass;
        if (p == null)
        {
            btnStart.IsEnabled = false;
            btnStop.IsEnabled = false;
            return;
        }
        btnStart.IsEnabled = true;
        btnStop.IsEnabled = false;
        ucActCtrl.SetUIParam(p.UIParam);
    }

    ViewCell lastCell;
    private void ViewCell_Tapped(object sender, System.EventArgs e)
    {
        if (lastCell != null)
            lastCell.View.BackgroundColor = Color.FromHex("#000000");
        var viewCell = (ViewCell)sender;
        if (viewCell.View != null)
        {
            viewCell.View.BackgroundColor = Color.FromHex("#87CEEB");
            lastCell = viewCell;

        }
    }


    private Border _previousTappedBorder = null; // Store the previously tapped border
    private void OnBorderTapped(object sender, EventArgs e)
    {
        var tappedBorder = sender as Border;
        if (tappedBorder != null)
        {
            // Reset the background color of the previously tapped border
            if (_previousTappedBorder != null)
            {
                _previousTappedBorder.BackgroundColor = Color.FromArgb("#FFFFFF"); // Original color (light gray)
            }
            // Change the background color of the tapped border
            tappedBorder.BackgroundColor = Color.FromArgb("#F47F21"); // Example color (Tomato)
                                                                      // Store the current tapped border as the previous tapped border
            _previousTappedBorder = tappedBorder;
        }
    }
}