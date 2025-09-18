using CommunityToolkit.Maui.Views;
using IvaDiag.DataModel;

namespace MAUI.CustomControls;

public partial class LoadingBar : Popup
{
    public LoadingBar()
    {
        InitializeComponent();
    }
    Diagroot dr;
    public LoadingBar(Diagroot dr)
    {
        this.dr = dr;
        InitializeComponent();
        IDispatcherTimer timer = Dispatcher.CreateTimer();
        timer.Interval = TimeSpan.FromMilliseconds(100);
        timer.Tick += timer1_Tick;
        timer.Start();
    }

    private void ImageButton_Clicked(object sender, EventArgs e)
    {
        Close();
    }
    private void timer1_Tick(object sender, EventArgs e)
    {
        if (dr.ActHw.HW2ECU)
            Close();
    }
}