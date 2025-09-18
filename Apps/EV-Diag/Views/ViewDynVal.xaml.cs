using IvaDiag.UIFlow;
using Microsoft.Maui.Controls;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MAUI.Views;

public partial class ViewDynVal : ContentView
{
    SelectionHandler _callback;
    Thread bgw;
    AutoResetEvent dgvDVChanged = new AutoResetEvent(false);
    List<DyModelClass> dyModel;
    public ViewDynVal()
    {
        InitializeComponent();
    }
    List<DynModelClass> list;
    internal void SetDataFields(List<Tuple<string, string>> name_unit)
    {
        list = new List<DynModelClass>();
        for (int i = 0; i < name_unit.Count; i++)
        {

            var m = new DynModelClass
            {
                Name = name_unit[i].Item1,
                Value = "",
                Unit = name_unit[i].Item2
            };
            list.Add(m);
        }
        collectionViewDV.ItemsSource = null;
        collectionViewDV.ItemsSource = list;

        Device.BeginInvokeOnMainThread(() =>
        {
            if (list.Count > 0)
                collectionViewDV.ScrollTo(0, position: ScrollToPosition.Start, animate: false);
        });
    }

    internal void SetDataValue(int idx, string val)
    {
        list[idx].Value = val;
        dgvDVChanged.Set();
        Thread.Yield();
    }

    internal void SetL2Menu(string[] l2, SelectionHandler callback)
    {
        this._callback = callback;
        dyModel = new List<DyModelClass>();
        var firstVal = 0;
        foreach (var item in l2)
        {
            if (firstVal == 0)
            {
                dyModel.Add(new DyModelClass { Name = item, BackgroundColor = Color.FromArgb("#939598") });
                firstVal++;
            }
            else
            {
                dyModel.Add(new DyModelClass { Name = item, BackgroundColor = Color.FromArgb("#939598") });
                firstVal++;
            }
        }

        DynMenu.ItemsSource = dyModel;
        // DynMenu.SelectedItem = dyModel[0];
        ProcessSelection(l2[0]);
    }

    private void ProcessSelection(string v)
    {
        _callback(v);
        //if (_callback(v))
        //selected = mnu;
        //continue;
    }
    private DyModelClass previousSelectedItem;
    public class DyModelClass : INotifyPropertyChanged
    {
        private Color backgroundColor = Color.FromArgb("#999999");
        public string Name { get; set; }
        public Color BackgroundColor
        {
            get => backgroundColor;
            set
            {
                if (backgroundColor != value)
                {
                    backgroundColor = value;
                    OnPropertyChanged();
                }
            }
        }
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    private void MenuOnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        dyModel.ElementAt(0).BackgroundColor = Color.FromArgb("#939598");
        if (previousSelectedItem != null)
        {
            previousSelectedItem.BackgroundColor = Color.FromArgb("#939598");
        }
        var currentSelected = e.CurrentSelection.FirstOrDefault() as DyModelClass;
        if (currentSelected != null)
        {
            currentSelected.BackgroundColor = Color.FromArgb("#F47F21");
            previousSelectedItem = currentSelected;
            ProcessSelection(currentSelected.Name);
        }
    }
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
            tappedBorder.BackgroundColor = Color.FromArgb("#F47F21");
            _previousTappedBorder = tappedBorder;
        }
    }
}