using MauiPopup;
using EV_Diag.CustomControls;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using Microsoft.Maui.Controls;
using MAUI.CustomControls;

namespace MAUI.CustomControls;
public partial class RepairBleeding_Parameter : ContentView
{
    public RepairBleeding_Parameter()
    {
        InitializeComponent();

    }

    public static ObservableCollection<RepairBleedingParameterModelClass> list;
    public static RepairBleedingParameterModelClass SelectedItem;



    internal void Init(List<Tuple<string, string, string, string>> p)

    {
        List<string> str = new List<string>();
        list = new ObservableCollection<RepairBleedingParameterModelClass>();

        foreach (var i in p)
        {
            str.Add(i.Item1);
            str.Add(i.Item2);
            str.Add(i.Item3);
            str.Add(i.Item4);

        }


        foreach (var s in str)
        {
            var rpm = new RepairBleedingParameterModelClass
            {
                Name = s,
                Status = "",
                Result = ""
            };

            list.Add(rpm);

        }

        collectionViewRepairBleedingSplParam.ItemsSource = list;

    }






    internal void SetDataValues(int idx, string status, string result)
    {
        int index = idx;
        //int index = list.IndexOf(list.FirstOrDefault(r => r.Name == name));
        if (index == 0 && status == "Completed")
        {
            var RepairBleedingParameter = new Screen[]
                  {
            new Screen { Name = "screen1", Points = new List<string> { "Close the bleeder.", "Stop pumping the brake pedal.", "Continue on to the next wheel in the sequence.", "Repeat the same steps for the remaining wheels." } },
                  };

            MainThread.BeginInvokeOnMainThread(() =>
            {
                var pop = new PrePopup();
                pop.show(RepairBleedingParameter);
                PopupAction.DisplayPopup(pop);
            });
        }
        if (index != -1)
        {
            list[index].Status = status;
            list[index].Result = result;
        }
        else
        {
            throw new InvalidOperationException($"No item found with the name: {idx}");
        }

    }


    public void OnSelectionChanged(RepairBleedingParameterModelClass selectedItem)
    {
        SelectedItem = selectedItem;
    }


    private void CollectionViewRepairBleedingSplParam_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        //var p = e.CurrentSelection.FirstOrDefault() as ActuatorsClass;
        if (e.CurrentSelection.Count > 0)
        {
            // Get the selected item
            SelectedItem = e.CurrentSelection.FirstOrDefault() as RepairBleedingParameterModelClass;

            // Call the method to handle the selected item
            OnSelectionChanged(SelectedItem);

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






