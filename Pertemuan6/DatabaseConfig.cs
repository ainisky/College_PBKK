using System.IO;
using System.Text.Json;

namespace StudentRegistrationApp.Repositories;

/// <summary>
/// Membaca connection string SQL Server dari berkas appsettings.json.
/// </summary>
public static class DatabaseConfig
{
    private const string FallbackConnectionString =
        @"Server=.\SQLEXPRESS;Database=StudentRegistrationDB;Trusted_Connection=True;TrustServerCertificate=True;";

    public static string GetConnectionString()
    {
        string configPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (!File.Exists(configPath))
        {
            return FallbackConnectionString;
        }

        using FileStream stream = File.OpenRead(configPath);
        using JsonDocument doc = JsonDocument.Parse(stream);

        if (doc.RootElement.TryGetProperty("ConnectionStrings", out JsonElement connSection) &&
            connSection.TryGetProperty("DefaultConnection", out JsonElement defaultConn))
        {
            string? value = defaultConn.GetString();
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }
        }

        return FallbackConnectionString;
    }
}
