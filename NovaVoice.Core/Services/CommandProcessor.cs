using NovaVoice.Models;
using System;
using System.Threading.Tasks;

namespace NovaVoice.Core.Services;

/// <summary>
/// Implementation of command processor
/// </summary>
public class CommandProcessor : ICommandProcessor
{
    private readonly IObsWebSocketService _obsService;
    private readonly INotificationService _notificationService;
    private readonly Settings _settings;

    public CommandProcessor(
        IObsWebSocketService obsService,
        INotificationService notificationService,
        Settings settings)
    {
        _obsService = obsService;
        _notificationService = notificationService;
        _settings = settings;
    }

    /// <inheritdoc/>
    public async Task ProcessCommandAsync(VoiceCommand command)
    {
        try
        {
            switch (command.Action)
            {
                case CommandAction.SaveReplay:
                    await _obsService.SaveReplayBufferAsync();
                    if (_settings.EnableNotifications)
                    {
                        await _notificationService.ShowNotificationAsync("Replay Saved", "Your replay buffer has been saved.");
                    }
                    if (_settings.EnableSounds)
                    {
                        await _notificationService.PlaySoundAsync();
                    }
                    break;

                case CommandAction.ToggleMute:
                    await _obsService.ToggleMicrophoneMuteAsync();
                    break;

                case CommandAction.SwitchScene:
                    if (!string.IsNullOrEmpty(command.Parameter))
                    {
                        await _obsService.SwitchSceneAsync(command.Parameter);
                    }
                    break;

                case CommandAction.StartStreaming:
                    await _obsService.StartStreamingAsync();
                    break;

                case CommandAction.StopStreaming:
                    await _obsService.StopStreamingAsync();
                    break;

                case CommandAction.StartRecording:
                    await _obsService.StartRecordingAsync();
                    break;

                case CommandAction.StopRecording:
                    await _obsService.StopRecordingAsync();
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to process command '{command.Phrase}': {ex.Message}");
            throw;
        }
    }
}
