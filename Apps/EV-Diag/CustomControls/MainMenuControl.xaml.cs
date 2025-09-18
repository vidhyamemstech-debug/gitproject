using IvaDiag.UIFlow;
using Microsoft.Maui.Controls;
using System.Collections.Generic;

namespace MAUI.CustomControls;

public partial class MainMenuControl : ContentView
{
    public MainMenuControl()
    {
        InitializeComponent();
    }

    List<Label> btns;
    SelectionHandler callback;

    void Select(Label b)
    {
        foreach (var bb in btns)
        {
            bb.Margin = 20;
            bb.BackgroundColor = Color.FromHex("#e5e5e5");
            bb.TextColor = Color.FromHex("#000000");
            bb.HeightRequest = 50;
            bb.FontSize = 24;
            bb.FontFamily = "ArialFont"; // Set Arial font
            bb.VerticalTextAlignment = TextAlignment.Center;
            bb.HorizontalTextAlignment = TextAlignment.Center;
        }

        b.BackgroundColor = Color.FromHex("#e5e5e5");
        b.Margin = 20;
        b.TextColor = Color.FromHex("#F47F21");
        b.FontSize = 24;
        b.HeightRequest = 50;
        b.FontFamily = "ArialFont"; // Set Arial font
        b.HorizontalOptions = LayoutOptions.Center;
        b.VerticalTextAlignment = TextAlignment.Center;
        b.HorizontalTextAlignment = TextAlignment.Center;
    }

    public void SetItems(string[] ll, SelectionHandler callback)
    {
        btns = new List<Label>();
        this.callback = callback;
        menustacklayout.Children.Clear();

        var Label_tap = new TapGestureRecognizer();
        Label_tap.Tapped += (s, e) =>
        {
            var b = s as Label;
            Select(b);
            callback(b.Text);
        };

        foreach (var l in ll)
        {
            var c = new Label()
            {
                Text = l,
                FontFamily = "ArialFont" // Set Arial font
            };
            c.GestureRecognizers.Add(Label_tap);
            menustacklayout.Children.Add(c);
            btns.Add(c);
        }

        if (btns.Count > 0)
        {
            Select(btns[0]);
            callback(btns[0].Text);
        }
    }
}
