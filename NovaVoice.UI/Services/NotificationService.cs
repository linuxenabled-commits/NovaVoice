using NovaVoice.Core.Services;
using System;
using System.Media;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NovaVoice.UI.Services;

/// <summary>
/// Implementation of notification service
/// </summary>
public class NotificationService : INotificationService
{
    /// <inheritdoc/>
    public async Task ShowNotificationAsync(string title, string message)
    {
        await Task.Run(() =>
        {
            // Use Windows Forms NotifyIcon for tray notifications
            try
            {
                var notifyIcon = new NotifyIcon
                {
                    Visible = true,
                    Icon = SystemIcons.Application,
                    BalloonTipTitle = title,
                    BalloonTipText = message
                };

                notifyIcon.ShowBalloonTip(3000);

                // Clean up after showing
                Task.Delay(4000).ContinueWith(_ =>
                {
                    notifyIcon.Dispose();
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to show notification: {ex.Message}");
            }
        });
    }

    /// <inheritdoc/>
    public async Task PlaySoundAsync()
    {
        await Task.Run(() =>
        {
            try
            {
                // Play a system sound
                SystemSounds.Exclamation.Play();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to play sound: {ex.Message}");
            }
        });
    }
}
