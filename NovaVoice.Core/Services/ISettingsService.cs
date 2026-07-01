using NovaVoice.Models;
using System.Threading.Tasks;

namespace NovaVoice.Core.Services;

/// <summary>
/// Interface for settings management service
/// </summary>
public interface ISettingsService
{
    /// <summary>
    /// Load settings from file
    /// </summary>
    Task<Settings> LoadSettingsAsync();

    /// <summary>
    /// Save settings to file
    /// </summary>
    Task SaveSettingsAsync(Settings settings);
}
