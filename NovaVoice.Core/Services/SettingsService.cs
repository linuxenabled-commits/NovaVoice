using NovaVoice.Models;
using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;

namespace NovaVoice.Core.Services;

/// <summary>
/// Implementation of settings management service
/// </summary>
public class SettingsService : ISettingsService
{
    private readonly string _settingsFilePath;

    public SettingsService()
    {
        var appDataPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "NovaVoice");
        
        if (!Directory.Exists(appDataPath))
        {
            Directory.CreateDirectory(appDataPath);
        }

        _settingsFilePath = Path.Combine(appDataPath, "settings.json");
    }

    /// <inheritdoc/>
    public async Task<Settings> LoadSettingsAsync()
    {
        try
        {
            if (File.Exists(_settingsFilePath))
            {
                var json = await File.ReadAllTextAsync(_settingsFilePath);
                var settings = JsonSerializer.Deserialize<Settings>(json);
                return settings ?? new Settings();
            }

            return new Settings();
        }
        catch (Exception ex)
        {
            // If loading fails, return default settings
            Console.WriteLine($"Failed to load settings: {ex.Message}");
            return new Settings();
        }
    }

    /// <inheritdoc/>
    public async Task SaveSettingsAsync(Settings settings)
    {
        try
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            var json = JsonSerializer.Serialize(settings, options);
            await File.WriteAllTextAsync(_settingsFilePath, json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to save settings: {ex.Message}");
            throw;
        }
    }
}
