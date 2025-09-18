using System.Collections.ObjectModel;

namespace MAUI.Page;

public partial class Dashboard : ContentPage
{
    public ObservableCollection<Tuple<string, string>> MenuItems { get; set; }
    public Command<Tuple<string, string>> ItemTappedCommand { get; }
    public Dashboard()
    {
        InitializeComponent();
       
        //TruckImage.Source = "https://cdn-kkkhn.nitrocdn.com/WjPkRRkBjTnphmWSczDUEWcJpiDhXKEc/assets/images/optimized/rev-ce78d12/theevreport.com/wp-content/uploads/2023/07/B4-1024x683.jpg";
        // Initialize the ObservableCollection with data
        MenuItems = new ObservableCollection<Tuple<string, string>>
        {
            new Tuple<string, string>("squares.png", "Dashboard"),
            new Tuple<string, string>("chipp.png", "ECU Diagnostics"),
            new Tuple<string, string>("deliverytruck.png", "ECU Flash"),
            new Tuple<string, string>("compliance.png", "Settings"),
            new Tuple<string, string>("clipboard.png", "Reports"),
            new Tuple<string, string>("question.png", "Help")
        };
        // Set the BindingContext to the current instance
        BindingContext = this;
    }
    
    private void Border_PointerEntered(object sender, PointerEventArgs e)
    {
        if (sender is Border border)
        {
            border.BackgroundColor = Color.FromArgb("#F47F21"); // Orange on hover
        }
    }

    private Border _previouslySelectedBorder;
    private async void OnItemTapped(object sender, TappedEventArgs e)
    {
        if (sender is Border tappedBorder)
        {
            // Reset the previously selected border, if any
            if (_previouslySelectedBorder != null && _previouslySelectedBorder != tappedBorder)
            {
                _previouslySelectedBorder.BackgroundColor = Colors.White;
            }

            // Set current tapped border to orange
            tappedBorder.BackgroundColor = Color.FromArgb("#F47F21");

            // Store the newly tapped border
            _previouslySelectedBorder = tappedBorder;

            // Extract the bound menu item
            if (tappedBorder.BindingContext is Tuple<string, string> selectedItem)
            {
                await Task.Delay(180);

                // Navigate based on the label
                if (selectedItem.Item2 == "ECU Diagnostics")
                {
                    await Navigation.PushAsync(new MainPage());
                }
                // You can add more conditions here for other buttons like "Settings", etc.
            }
        }
    }


    private void Border_PointerExited(object sender, PointerEventArgs e)
    {
        if (sender is Border border)
        {
            border.BackgroundColor = Colors.White; // Revert to white when hover ends
        }
    }


    private async void OnBackButtonClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Splash());
    }
    private void ImageButton_Pressed(object sender, EventArgs e)
    {
        PressedBackground.IsVisible = true;
    }

    private void ImageButton_Released(object sender, EventArgs e)
    {
        PressedBackground.IsVisible = false;
    }
}