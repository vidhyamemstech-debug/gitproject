using System.Collections.ObjectModel;
using Microsoft.Maui.Controls;

namespace MAUI.Controls
{
    public partial class CustomDropdown : ContentView
    {
        public static readonly BindableProperty ItemsProperty =
            BindableProperty.Create(nameof(Items), typeof(ObservableCollection<DropdownItem>), typeof(CustomDropdown), new ObservableCollection<DropdownItem>());

        public static readonly BindableProperty SelectedItemProperty =
            BindableProperty.Create(nameof(SelectedItem), typeof(DropdownItem), typeof(CustomDropdown), default(DropdownItem), BindingMode.TwoWay);

        public static readonly BindableProperty IsDropdownOpenProperty =
            BindableProperty.Create(nameof(IsDropdownOpen), typeof(bool), typeof(CustomDropdown), false);

        public ObservableCollection<DropdownItem> Items
        {
            get => (ObservableCollection<DropdownItem>)GetValue(ItemsProperty);
            set => SetValue(ItemsProperty, value);
        }

        public DropdownItem SelectedItem
        {
            get => (DropdownItem)GetValue(SelectedItemProperty);
            set => SetValue(SelectedItemProperty, value);
        }

        public bool IsDropdownOpen
        {
            get => (bool)GetValue(IsDropdownOpenProperty);
            set => SetValue(IsDropdownOpenProperty, value);
        }

        public CustomDropdown()
        {
            InitializeComponent();
        }

        private void OnDropdownButtonClicked(object sender, EventArgs e)
        {
            IsDropdownOpen = !IsDropdownOpen;
            Console.WriteLine($"Dropdown is {(IsDropdownOpen ? "open" : "closed")}");
        }
       
    }
   


    public class DropdownItem
    {
        public string Name { get; set; }
        public string Flag { get; set; } // Path to flag image
    }
}
