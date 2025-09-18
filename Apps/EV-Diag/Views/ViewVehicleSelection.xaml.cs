using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;

namespace MAUI.Views;

public partial class ViewVehicleSelection : ContentView
{
    public ObservableCollection<Item> Items { get; set; }
    GetListEventHandler _callback;
    bool doEvents = false;
    public string Img { get; set; } = "";
    public string oemName { get; set; } = "";
    public string sVehicle { get; set; } = "";
    public ImageViewModel imageModel;
    private List<string> WkUpList = new List<string>();

    public ViewVehicleSelection()
    {
        InitializeComponent();
    }

    internal void Init(string[] oem, GetListEventHandler callback)
    {
        _callback = callback;
        oemName = oem[0];
        var vModels = callback(ListType.OEM, oem[0]);
        var img = callback(ListType.Image, vModels[0]);

        myPicker.ItemsSource = vModels;
        myPicker.SelectedIndex = 0;
        APP.Log("App: ViewVehicleSelection screen");
    }

    internal void SetImage(string file)
    {
        // Not used for now
    }

    private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var collectionView = sender as CollectionView;
        var selectedItem = e.CurrentSelection.FirstOrDefault() as Item;

        // Deselect all items
        if (Items != null)
        {
            foreach (var item in Items)
                item.IsSelected = false;
        }

        if (selectedItem != null)
        {
            selectedItem.IsSelected = true;

            string s;
            if (WkUpList.Any(x => x.StartsWith(selectedItem.Name)))
            {
                selectedItem.Name = WkUpList.FirstOrDefault(x => x.StartsWith(selectedItem.Name));
                s = oemName + "," + sVehicle + "," + selectedItem.Name + ",,";
            }
            else
            {
                s = oemName + "," + sVehicle + "," + selectedItem.Name + ",,";
            }

            _callback(ListType.Done, s);
            APP.Log("App: ECU Start: " + s);

            // Delay navigation so the color stays
            Dispatcher.Dispatch(async () =>
            {
                await Task.Delay(5000); // Optional short delay to show orange

                // Go to the next page
               

                // Clear selection AFTER navigating
                selectedItem.IsSelected = false;
            });
        }
    }



    private void OnPickerSelectedIndexChanged(object sender, EventArgs e)
    {
        if (myPicker.SelectedIndex != -1)
        {
            string selectedItem = myPicker.Items[myPicker.SelectedIndex];
            sVehicle = selectedItem;
            var img = _callback(ListType.Image, selectedItem);
            imageModel = new ImageViewModel();
            BindingContext = imageModel;
            imageModel.ImageUrl = img[0].ToString();

            var ecu = _callback(ListType.Ecu, selectedItem);
            Items = new ObservableCollection<Item>();
            WkUpList.Clear();

            string[] ecuList = ecu[0].Split(", ");
            foreach (var dt in ecuList)
            {
                if (!dt.Contains("/"))
                {
                    var src = _callback(ListType.EcuImage, dt);
                    Items.Add(new Item { Name = dt, Img = src[0].ToString() });
                }
                else
                {
                    var _src = _callback(ListType.EcuImage, dt.Split("/")[0]);
                    Items.Add(new Item { Name = dt.Split("/")[0], Img = _src[0].ToString() });
                    WkUpList.Add(dt);
                }
            }

            collectionECUs.ItemsSource = Items;
        }
    }

    public class Item : INotifyPropertyChanged
    {
        public string Name { get; set; } = "";
        public string Img { get; set; } = "";

        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected != value)
                {
                    _isSelected = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsSelected)));
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }

    private async void OnBackButtonClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new MAUI.Page.Dashboard());
    }

    private void ImageButton_Pressed(object sender, EventArgs e)
    {
        PressedBackground.IsVisible = true;
    }

    private void ImageButton_Released(object sender, EventArgs e)
    {
        PressedBackground.IsVisible = false;
    }
    public void ResetECUSelection()
    {
        if (Items != null)
        {
            foreach (var item in Items)
                item.IsSelected = false;
        }
    }


}
