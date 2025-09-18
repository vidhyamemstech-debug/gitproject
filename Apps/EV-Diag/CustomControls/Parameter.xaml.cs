using System.Collections.ObjectModel;
using System.Diagnostics;

namespace MAUI.CustomControls;

public partial class Parameter : ContentView
{
    public Parameter()
    {
        InitializeComponent();
    }

    Dictionary<string, ParameterModelClass> map = new Dictionary<string, ParameterModelClass>();
    //List<PreConditionModelClass> list;
    public static ObservableCollection<ParameterModelClass> list;

    internal void Init(List<Tuple<string, string, string, string>> p)
    {

        try
        {
            //map.Clear();
            list?.Clear();
            list = new ObservableCollection<ParameterModelClass>();
            if (p != null)
                foreach (var i in p)
                {
                    var pcm = new ParameterModelClass
                    {
                        Name = i.Item2,
                        Test = i.Item1,
                        Time = i.Item3,
                        Min = i.Item3,
                        Max = i.Item4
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
        var item = (ParameterModelClass)button.BindingContext;
        var name = item.Name;
        int currentTime = Convert.ToInt32(item.Time.ToString());
        var getSelectItems = list.Where(w => w.Name == name).FirstOrDefault();
        int minTime = Convert.ToInt32(item.Min);
        int maxTime = Convert.ToInt32(item.Max);
        if (currentTime >= minTime && currentTime <= maxTime)
        {
            if (int.TryParse(item.Time, out int timeValue))
            {
                timeValue++; // Increment the value
                item.Time = timeValue.ToString(); // Update the Time property
            }
            else
            {
                item.Time = "1"; // Default to 1 if parsing fails
            }
        }
        // Increment the Time value (assuming Time is a string or integer property in the ViewModel)

    }

    private void OnDecrementTimeClicked(object sender, EventArgs e)
    {
        // Get the Button and its BindingContext
        Button button = (Button)sender;
        var item = (ParameterModelClass)button.BindingContext;
        var name = item.Name;
        int currentTime = Convert.ToInt32(item.Time);
        var getSelectItems = list.Where(w => w.Name == name).FirstOrDefault();
        int minTime = Convert.ToInt32(item.Min);
        int maxTime = Convert.ToInt32(item.Max);
        if (minTime < currentTime)
        {
            var cTime = currentTime;
            cTime--;// Increment the value
            item.Time = cTime.ToString(); // Update the Time property
        }
        else
        {
            item.Time = minTime.ToString(); 
        }
        //if (currentTime >= minTime && currentTime <= maxTime)
        //{
        //    if (int.TryParse(item.Time, out int timeValue))
        //    {
        //        timeValue--; // Increment the value
        //        item.Time = timeValue.ToString(); // Update the Time property
        //    }
        //    else
        //    {
        //        item.Time = "1"; // Default to 1 if parsing fails
        //    }
        //}
    }

    //private void btnStart_Clicked(object sender, EventArgs e)
    //{

    //    var lst = new List<Tuple<string, string, string>>();
    //    foreach (var d in list)
    //    {
    //        lst.Add(new Tuple<string, string, string>(d.Test, d.Name, d.Time));
    //    }
       
    //    var v = measureCond;
    //    if (v == null) return;
    //    ContentSPnl.Children.Add(v);
    //    //ViewEvacFillUpdateTime(lst);
    //}
}