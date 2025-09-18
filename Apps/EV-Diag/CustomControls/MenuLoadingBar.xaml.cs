using MauiPopup;
using MauiPopup.Views;

namespace MAUI.CustomControls;

public partial class MenuLoadingBar : BasePopupPage
{
    CancellationTokenSource cts = new CancellationTokenSource();
    public MenuLoadingBar()
    {
        InitializeComponent();
    }
    private void ImageButton_Clicked(object sender, EventArgs e)
    {
      
        PopupAction.ClosePopup();
    }
}