using MAUI;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;

namespace MAUI.CustomControls;

public partial class EolParameter : ContentView
{
	public EolParameter()
	{
		InitializeComponent();
        Resources.Add("BoolToColorConverter", new BoolToColorConverter());
    }

    Dictionary<string, EolParameterModelClass> map = new Dictionary<string, EolParameterModelClass>();
    public static ObservableCollection<EolParameterModelClass> list;
    public static EolParameterModelClass SelectedItem;
    public void OnSelectionChanged(EolParameterModelClass selectedItem)
    {
        SelectedItem = selectedItem;
    }

    internal void Init(List<Tuple<string, string, string>> p)
    {
        try
        {
            //map.Clear();
            list?.Clear();
            list = new ObservableCollection<EolParameterModelClass>();
            if (p != null)
                foreach (var i in p)
                {
                    var pcm = new EolParameterModelClass
                    {
                        Name = i.Item1.Replace('_', ' '),    //modified by Ezhil 
                        ActuationTime = i.Item2,
                        DelayTime = i.Item3,
                        Result = " "
                        //Min = i.Item3,
                        //Max = i.Item4
                    };
                    // map.Add(i.Item1, pcm);
                    list.Add(pcm);
                }
            collectionViewSplParam.ItemsSource = list;
        }
        catch (Exception ex)
        { Debug.Print(ex.Message); }
    }
    private void OnIncrementTimeClicked(object sender, EventArgs e)
    {
        // Get the Button and its BindingContext
        Button button = (Button)sender;
        var item = (EolParameterModelClass)button.BindingContext;
        var name = item.Name;
        int currentTime = Convert.ToInt32(item.ActuationTime.ToString());
        var getSelectItems = list.Where(w => w.Name == name).FirstOrDefault();
        int minTime = 10;
        int maxTime = 327000;
        if (currentTime >= minTime && currentTime <= maxTime)
        {
            if (int.TryParse(item.ActuationTime, out int timeValue))
            {
                timeValue++; // Increment the value
                item.ActuationTime = timeValue.ToString(); // Update the Time property
            }
            else
            {
                item.ActuationTime = "1"; // Default to 1 if parsing fails
            }
        }
        // Increment the Time value (assuming Time is a string or integer property in the ViewModel)
    }

    internal void SetDataValues(int idx, string status, string result)
    {
        int index = idx;
        //collectionViewSplParam.SelectedItem = 3;
        //collectionViewSplParam.SelectedItem        //int index = list.IndexOf(list.FirstOrDefault(r => r.Name == name));
        if (index != -1)
        {
            // list[index].Status = status;
            list[index].Result = status;
        }
        else
        {
            throw new InvalidOperationException($"No item found with the name: {idx}");
        }

    }

    private void OnDecrementTimeClicked(object sender, EventArgs e)
    {
        // Get the Button and its BindingContext
        Button button = (Button)sender;
        var item = (EolParameterModelClass)button.BindingContext;
        var name = item.Name;
        int currentTime = Convert.ToInt32(item.ActuationTime);
        var getSelectItems = list.Where(w => w.Name == name).FirstOrDefault();
        int minTime = 10;
        int maxTime = 327000;
        if (currentTime > minTime && currentTime <= maxTime)
        {
            if (int.TryParse(item.ActuationTime, out int timeValue))
            {
                timeValue--; // Increment the value
                item.ActuationTime = timeValue.ToString(); // Update the Time property
            }
            else
            {
                item.ActuationTime = "1"; // Default to 1 if parsing fails
            }
        }
    }
    private void OnDelayIncrementTimeClicked(object sender, EventArgs e)
    {
        // Get the Button and its BindingContext
        Button button = (Button)sender;
        var item = (EolParameterModelClass)button.BindingContext;
        var name = item.Name;
        int currentTime = Convert.ToInt32(item.DelayTime.ToString());
        var getSelectItems = list.Where(w => w.Name == name).FirstOrDefault();
        int minTime = 10;
        int maxTime = 327000;
        if (currentTime >= minTime && currentTime <= maxTime)
        {
            if (int.TryParse(item.DelayTime, out int timeValue))
            {
                timeValue++; // Increment the value
                item.DelayTime = timeValue.ToString(); // Update the Time property
            }
            else
            {
                item.DelayTime = "1"; // Default to 1 if parsing fails
            }
        }
        // Increment the Time value (assuming Time is a string or integer property in the ViewModel)
    }
    private void OnDelayDecrementTimeClicked(object sender, EventArgs e)
    {
        // Get the Button and its BindingContext
        Button button = (Button)sender;
        var item = (EolParameterModelClass)button.BindingContext;
        var name = item.Name;
        int currentTime = Convert.ToInt32(item.DelayTime);
        var getSelectItems = list.Where(w => w.Name == name).FirstOrDefault();
        int minTime = 10;
        int maxTime = 327000;
        if (currentTime >= minTime && currentTime <= maxTime)
        {
            if (int.TryParse(item.DelayTime, out int timeValue))
            {
                timeValue--; // Increment the value
                item.DelayTime = timeValue.ToString(); // Update the Time property
            }
            else
            {
                item.DelayTime = "1"; // Default to 1 if parsing fails
            }
        }
    }
    //private Border _previousTappedBorder = null; // Store the previously tapped border
    //private void OnBorderTapped(object sender, EventArgs e)
    //{
    //    var tappedBorder = sender as Border;
    //    if (tappedBorder != null)
    //    {
    //        // Reset the background color of the previously tapped border
    //        if (_previousTappedBorder != null)
    //        {
    //            _previousTappedBorder.BackgroundColor = Color.FromArgb("#FFFFFF"); // Original color (light gray)
    //        }
    //        // Change the background color of the tapped border
    //        tappedBorder.BackgroundColor = Color.FromArgb("#999999"); // Example color (Tomato)
    //                                                                  // Store the current tapped border as the previous tapped border
    //        _previousTappedBorder = tappedBorder;
    //    }
    //}
    public class BoolToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isSelected && isSelected)
            {
                return Color.FromArgb("#FF999999");
            }
            return Color.FromHex("#FFFFFF");
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    public void recievedIndex(int index)
    {
        if (index >= 0 && index < list.Count)
        {
            var selectedItem = list[index];
            collectionViewSplParam.SelectedItem = selectedItem;
            // OnSelectionChanged(selectedItem);
        }
        else
        {
            Console.WriteLine("Invalid index.");
        }
    }
    private void collectionViewSplParam_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        foreach (var item in list)
        {
            item.IsSelected = false;
        }
        if (e.CurrentSelection.FirstOrDefault() is EolParameterModelClass selectedItem)
        {
            selectedItem.IsSelected = true;
            Console.WriteLine($"Selected Item: {selectedItem.Name}");
        }
        if (e.CurrentSelection.Count > 0)
        {
            // Get the selected item
            SelectedItem = e.CurrentSelection.FirstOrDefault() as EolParameterModelClass;
            // Call the method to handle the selected item
            OnSelectionChanged(SelectedItem);
        }
    }
}