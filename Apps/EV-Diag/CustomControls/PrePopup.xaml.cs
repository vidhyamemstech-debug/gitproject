using MAUI;
using MauiPopup;
using MauiPopup.Views;

namespace EV_Diag.CustomControls;

public partial class PrePopup : BasePopupPage
{
    private Screen[] screens;
    private int currentScreenIndex = 0;
    public PrePopup()
	{
		InitializeComponent();
	}
	public void show(string content,string btn) 
	{
	    contentLabel.Text = content;
        btnPre.Text = btn;
    }
    public void show(Screen[] screens)
    {
        this.screens = screens;
        currentScreenIndex = 0;
        DisplayCurrentScreen();
        UpdateButtonText();
    }
    private void DisplayCurrentScreen()
    {
        var currentScreen = screens[currentScreenIndex];
        var formattedList = currentScreen.Points
            .Select((item, index) => $"{index + 1}. {item}")
            .ToList();
        contentLabel.Text = string.Join("\n", formattedList);
    }
    private void UpdateButtonText()
    {
        if (currentScreenIndex == screens.Length - 1)
        {
            btnPre.Text = "OK";
        }
        else
        {
            btnPre.Text = "Next";
        }
    }
    private void btnPre_Clicked(object sender, EventArgs e)
    {
        if (currentScreenIndex == screens.Length - 1 && btnPre.Text == "OK")
        {
            // Close the popup when OK is clicked
            PopupAction.ClosePopup(this);
        }
        else
        {
            currentScreenIndex++;
            DisplayCurrentScreen();
            UpdateButtonText();
        }
    }
}