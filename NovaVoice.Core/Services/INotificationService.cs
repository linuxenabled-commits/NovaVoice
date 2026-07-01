using System.Threading.Tasks;

namespace NovaVoice.Core.Services;

/// <summary>
/// Interface for notification service
/// </summary>
public interface INotificationService
{
    /// <summary>
    /// Show a Windows notification
    /// </summary>
    Task ShowNotificationAsync(string title, string message);

    /// <summary>
    /// Play a notification sound
    /// </summary>
    Task PlaySoundAsync();
}
