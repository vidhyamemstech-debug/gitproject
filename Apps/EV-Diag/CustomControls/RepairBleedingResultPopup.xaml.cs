using MAUI;
using MauiPopup;
using MauiPopup.Views;

namespace EV_Diag.CustomControls;

public partial class RepairBleedingResultPopup : BasePopupPage
{
    public RepairBleedingResultPopup()
    {
        InitializeComponent();
    }


    private void OnClose(object sender, EventArgs e)
    {
        this.IsVisible = false; // Hide popup when close button is clicked
        PopupAction.ClosePopup(this);
    }

    public void Show(string message)
    {

        RepairBleedingResultMessage.Text = message;
        this.IsVisible = true; // Show popup

    }


    public void Hide()
    {
        this.IsVisible = false; // Hide popup
        PopupAction.ClosePopup(this);
    }
}

