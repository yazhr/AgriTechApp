using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace AgriTechApp.Util;

public static class DatabaseConnection
{
    public static SqlConnection CreateConnection()
    {
        var configuredConnectionString = Environment.GetEnvironmentVariable("AGRITECH_CONNECTION_STRING");
        if (string.IsNullOrWhiteSpace(configuredConnectionString))
        {
            var settingsPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            if (!File.Exists(settingsPath))
            {
                throw new InvalidOperationException($"Database settings file was not found: {settingsPath}");
            }

            using var document = JsonDocument.Parse(File.ReadAllText(settingsPath));
            configuredConnectionString = document.RootElement
                .GetProperty("ConnectionStrings")
                .GetProperty("AgriTech")
                .GetString();
        }

        if (string.IsNullOrWhiteSpace(configuredConnectionString))
        {
            throw new InvalidOperationException("The AgriTech database connection string is empty.");
        }

        return new SqlConnection(configuredConnectionString);
    }
}
