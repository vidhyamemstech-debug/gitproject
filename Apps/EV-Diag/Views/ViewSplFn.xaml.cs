namespace MAUI.Views;

public partial class ViewSplFn : ContentView
{
    public ViewSplFn()
    {
        InitializeComponent();
    }

    public object ContentPanel
    {
        get
        {
            return this;
        }
        set
        {
            ContentPnl.Children.Clear();
            var v = value as ContentView;
            if (v == null) return;
            ContentPnl.Children.Add(v);
        }
    }
}