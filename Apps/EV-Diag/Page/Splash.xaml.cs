using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using System.Management;
using Microsoft.Maui.ApplicationModel.Communication;


namespace MAUI.Page
{
    public partial class Splash : ContentPage, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private LanguageItem _selectedLanguage;
        private string _selectedUnits;

        public ObservableCollection<LanguageItem> Languages { get; set; }
        public ObservableCollection<string> Units { get; set; }

        public LanguageItem SelectedLanguage
        {
            get => _selectedLanguage;
            set
            {
                if (_selectedLanguage != value)
                {
                    _selectedLanguage = value;
                    OnPropertyChanged(nameof(SelectedLanguage));
                }
            }
        }

        public string SelectedUnits
        {
            get => _selectedUnits;
            set
            {
                if (_selectedUnits != value)
                {
                    _selectedUnits = value;
                    OnPropertyChanged(nameof(SelectedUnits));
                }
            }
        }

        //Define license file path here
        private readonly string LicenseFilePath = Path.Combine(
      Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
      "EV-Diag", "AppData", "ECUList", "AppExtension", "Demolog.json"
  );


        public Splash()
        {
            InitializeComponent();

            Languages = new ObservableCollection<LanguageItem>
            {
                new LanguageItem { Name = "English", Flag = "us_flag.png" },
                new LanguageItem { Name = "French", Flag = "france_flag.png" },
                new LanguageItem { Name = "Spanish", Flag = "spain_flag.png" }
            };

            SelectedLanguage = Languages[0];
            Units = new ObservableCollection<string> { "Imperial" };
            SelectedUnits = Units[0];

            LanguagePicker.SelectedIndexChanged += (s, e) =>
            {
                if (LanguagePicker.SelectedIndex >= 0)
                {
                    SelectedLanguage = Languages[LanguagePicker.SelectedIndex];
                }
            };

            BindingContext = this;
        }

        private void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        public class LanguageItem
        {
            public string Name { get; set; }
            public string Flag { get; set; }
        }


        private async void OnStartButtonClicked(object sender, EventArgs e)
        {
            string uuid = GetSystemUUID();
            string serverResponse = null;

            try
            {
                var client = new HttpClient();
                var url = "https://aibondscantool.com/license/license.php";

                var payload = new { deviceId = uuid };
                var json = JsonSerializer.Serialize(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(url, content);
                if (response.IsSuccessStatusCode)
                {
                    serverResponse = await response.Content.ReadAsStringAsync();

                    Directory.CreateDirectory(Path.GetDirectoryName(LicenseFilePath));
                    string encryptedData = EncryptionHelper.EncryptString(serverResponse);
                    File.WriteAllText(LicenseFilePath, encryptedData);
                }
            }
            catch
            {
                // Fallback to local license file
            }

            try
            {
                if (string.IsNullOrEmpty(serverResponse))
                {
                    if (File.Exists(LicenseFilePath))
                    {
                        string encryptedData = File.ReadAllText(LicenseFilePath);
                        serverResponse = EncryptionHelper.DecryptString(encryptedData);
                    }
                }

                if (!string.IsNullOrEmpty(serverResponse))
                {
                    using (JsonDocument doc = JsonDocument.Parse(serverResponse))
                    {
                        JsonElement root = doc.RootElement;

                        if (root.TryGetProperty("expiryDate", out JsonElement expiryDateElement))
                        {
                            if (DateTime.TryParse(expiryDateElement.GetString(), out DateTime expiryDate))
                            {
                                if (DateTime.Now > expiryDate)
                                {
                                    await DisplayAlert("Software Updated Required",
                                        $"Please update the software and contact the support team for further assistance.\n\n" +
                                        $"Error Code: AIB#0001\nSystem Code: {uuid}",
                                        "OK");

                                    return;
                                }

                                else
                                {
                                    await Navigation.PushAsync(new Dashboard());
                                    return;
                                }
                            }
                        }
                    }
                }

                await DisplayAlert("Error", "Try again.", "OK");
            }
            catch
            {
                await DisplayAlert("Error", "An unexpected error occurred", "OK");
            }
        }

        // Gets the system UUID
        private string GetSystemUUID()
        {
            try
            {
                var query = new SelectQuery("SELECT UUID FROM Win32_ComputerSystemProduct");
                using var searcher = new ManagementObjectSearcher(query);
                foreach (ManagementObject obj in searcher.Get())
                {
                    return obj["UUID"]?.ToString() ?? "UUID not found";
                }
                return "UUID not found";
            }
            catch
            {
                return "UUID error";
            }
        }
    }
}
