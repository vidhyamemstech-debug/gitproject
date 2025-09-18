using System;
using System.IO;
using System.Net.NetworkInformation;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

public class Demolog
{
    [JsonPropertyName("status")]
    public string Status { get; set; }

    [JsonPropertyName("message")]
    public string Message { get; set; }

    [JsonPropertyName("LastValidated")]
    public DateTime? LastValidated { get; set; }
}

public static class LicenseValidator
{
    private static string FilePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "EV-Diag", "AppData", "ECUList", "AppExtension", "Demolog.json");

    public static bool IsInternetAvailable()
    {
        try
        {
            return NetworkInterface.GetIsNetworkAvailable();
        }
        catch
        {
            return false;
        }
    }

    public static async Task<bool> IsLicenseExpiredAsync()
    {
        if (!IsInternetAvailable())
            return true;

        if (!File.Exists(FilePath))
            return true;

        try
        {
            string json = await File.ReadAllTextAsync(FilePath);
            var demolog = JsonSerializer.Deserialize<Demolog>(json);

            if (demolog == null)
                return true;

            if (demolog.Status?.Equals("expired", StringComparison.OrdinalIgnoreCase) == true)
                return true;

            if (demolog.Status?.Equals("success", StringComparison.OrdinalIgnoreCase) == true)
            {
                if (!demolog.LastValidated.HasValue)
                    return true;

                double days = (DateTime.Now - demolog.LastValidated.Value).TotalDays;
                if (days > 30)
                    return true;
            }

            return false;
        }
        catch
        {
            return true;
        }
    }
}
