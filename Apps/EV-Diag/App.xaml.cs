#if WINDOWS
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Windows.Graphics;
using Microsoft.Win32;
using System.Management;
#endif

using Microsoft.Maui.Devices;
using System.Timers;
using System.Runtime.InteropServices;
using Application = Microsoft.Maui.Controls.Application;
using System.Diagnostics;
using System.Text.Json;
using System.IO;

namespace MAUI
{
    public partial class App : Application
    {
        public static string LicenseFilePath = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
    "EV-Diag", "AppData", "ECUList", "AppExtension", "Demolog.json"
);


        public App()
        {
            InitializeComponent();
            MainPage = new NavigationPage(new Page.Splash());

            // Run license check from JSON immediately
            _ = CheckLicenseStatusFromFile();
        }

        private async Task CheckLicenseStatusFromFile()
        {
            try
            {
                if (!File.Exists(LicenseFilePath))
                {
                    return; // No file to check
                }

                string jsonContent = File.ReadAllText(LicenseFilePath);

                using JsonDocument doc = JsonDocument.Parse(jsonContent);
                JsonElement root = doc.RootElement;

                if (root.TryGetProperty("licenses", out JsonElement licensesElement))
                {
                    foreach (JsonProperty license in licensesElement.EnumerateObject())
                    {
                        JsonElement licenseInfo = license.Value;

                        if (licenseInfo.TryGetProperty("status", out JsonElement statusElement))
                        {
                            string status = statusElement.GetString();
                            if (status?.ToLower() == "expired")
                            {
                                await MainThread.InvokeOnMainThreadAsync(async () =>
                                {
                                    await MainPage.DisplayAlert(
                                        "Updated Required",
                                        "\nPlease contact support.",
                                        "OK");
                                    await NavigateToSplashPage();
                                });

                                return; // Exit after first expired status
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error checking license: {ex.Message}");
            }
        }

        private async Task<string> GetDeviceIdAsync()
        {
#if WINDOWS
            try
            {
                ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT * FROM Win32_ComputerSystemProduct");
                foreach (ManagementObject queryObj in searcher.Get())
                {
                    return queryObj["UUID"]?.ToString() ?? "Unknown-Windows-Device";
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"UUID error: {ex.Message}");
                return "Error-Windows-UUID";
            }
#endif
            return $"{DeviceInfo.Manufacturer}-{DeviceInfo.Model}-{DeviceInfo.Platform}";
        }

        private async Task NavigateToSplashPage()
        {
            await Task.Delay(2000); // Optional delay for user to read popup
            if (MainPage is NavigationPage navigationPage)
            {
                await navigationPage.PopToRootAsync();
            }
            else
            {
                MainPage = new NavigationPage(new Page.Splash());
            }
        }
    }

    public class LicenseInfo
    {
        public string CreatedDate { get; set; }
        public string ExpiryDate { get; set; }
        public int ValidityDays { get; set; }
        public string Status { get; set; }
        public List<string> LoginHistory { get; set; } = new List<string>();
    }

    public class Licenses
    {
        public Dictionary<string, LicenseInfo> licenses { get; set; } = new Dictionary<string, LicenseInfo>();
    }
}
