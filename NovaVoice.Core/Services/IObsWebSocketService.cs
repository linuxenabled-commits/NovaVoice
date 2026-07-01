using NovaVoice.Models;
using System;
using System.Threading.Tasks;

namespace NovaVoice.Core.Services;

/// <summary>
/// Interface for OBS WebSocket v5 service
/// </summary>
public interface IObsWebSocketService
{
    /// <summary>
    /// Current connection status
    /// </summary>
    OBSConnectionStatus Status { get; }

    /// <summary>
    /// Event raised when connection status changes
    /// </summary>
    event EventHandler<OBSConnectionStatus>? StatusChanged;

    /// <summary>
    /// Connect to OBS WebSocket server
    /// </summary>
    Task ConnectAsync(string address, string password);

    /// <summary>
    /// Disconnect from OBS WebSocket server
    /// </summary>
    Task DisconnectAsync();

    /// <summary>
    /// Save the replay buffer
    /// </summary>
    Task SaveReplayBufferAsync();

    /// <summary>
    /// Toggle microphone mute state
    /// </summary>
    Task ToggleMicrophoneMuteAsync();

    /// <summary>
    /// Switch to a specific scene
    /// </summary>
    Task SwitchSceneAsync(string sceneName);

    /// <summary>
    /// Start streaming
    /// </summary>
    Task StartStreamingAsync();

    /// <summary>
    /// Stop streaming
    /// </summary>
    Task StopStreamingAsync();

    /// <summary>
    /// Start recording
    /// </summary>
    Task StartRecordingAsync();

    /// <summary>
    /// Stop recording
    /// </summary>
    Task StopRecordingAsync();
}
