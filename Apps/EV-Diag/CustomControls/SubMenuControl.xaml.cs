using IvaDiag.DataModel;
using IvaDiag.UIFlow;
using MauiPopup;
using Microsoft.Maui.Controls;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Maui.Dispatching;

namespace MAUI.CustomControls;

public partial class SubMenuControl : ContentView
{
    private List<Button> btns;
    private SelectionHandler callback;

    public SubMenuControl()
    {
        InitializeComponent();

    }

    private void Select(Button b)
    {
        // Reset all buttons to default
        foreach (var bb in btns)
        {
            bb.BackgroundColor = Color.FromHex("#939598");
            bb.TextColor = Color.FromHex("#000000");
            bb.HeightRequest = 40;
            bb.Padding = new Thickness(5);
            bb.Margin = new Thickness(5);
            bb.FontSize = 16;
            bb.FontAttributes = FontAttributes.Bold;
            bb.CornerRadius = 0;
        }

        // Highlight selected button
        b.BackgroundColor = Color.FromHex("#F47F21");
        b.TextColor = Color.FromHex("#000000");
        b.HeightRequest = 40;
        b.Padding = new Thickness(5);
        b.Margin = new Thickness(5);
        b.FontSize = 16;
        b.FontAttributes = FontAttributes.Bold;
        b.CornerRadius = 0;

        // Update status bar with only ECU name
        UpdateStatus();

        callback?.Invoke(b.Text);
    }

    public void SetItems(string[] items, SelectionHandler callback)
    {
        btns = new List<Button>();
        this.callback = callback;
        menustacklayout.Children.Clear();

        foreach (var item in items)
        {
            var button = new Button { Text = item };
            button.Clicked += (s, e) => Select(button);
            menustacklayout.Children.Add(button);
            btns.Add(button);
        }

        // Select first button by default
        if (btns.Count > 0)
        {
            Select(btns[0]);
        }
    }

    internal void ShowSpinner(Action<bool> cb)
    {
        var popup = new LoadingPopup(DiagData.DR, (cancelled) => cb(cancelled));

        UpdateStatus();

        PopupAction.DisplayPopup(popup);
    }

    internal void UpdateStatus()
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            if (DiagData.DR?.ActiveECU != null)
            {
                Console.WriteLine($"ECU Name Updated: {DiagData.DR.ActiveECU.ECUName}");
                statusBar.Text = DiagData.DR.ActiveECU.ECUName;
            }
            else
            {
                Console.WriteLine("No Active ECU detected!");
                statusBar.Text = "No ECU Connected";
            }

            // Ensure UI updates correctly
            statusBar.Dispatcher.Dispatch(() =>
            {
                statusBar.IsVisible = false;
                statusBar.IsVisible = true;
            });
        });
    }
}
