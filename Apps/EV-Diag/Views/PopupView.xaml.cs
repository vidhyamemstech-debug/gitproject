namespace MAUI.Views;

public partial class PopupView : ContentView
{
    public PopupView()
    {
        InitializeComponent();
    }

    private void OnClose(object sender, EventArgs e)
    {
        this.IsVisible = false; // Hide popup when close button is clicked
    }

    public void Show()
    {
        this.IsVisible = true; // Show popup
    }

    public void Hide()
    {
        this.IsVisible = false; // Hide popup
    }
}