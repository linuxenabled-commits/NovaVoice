namespace NovaVoice.Models;

/// <summary>
/// Represents a voice command that can be executed
/// </summary>
public class VoiceCommand
{
    /// <summary>
    /// The phrase to detect
    /// </summary>
    public string Phrase { get; set; } = string.Empty;

    /// <summary>
    /// The action to perform when the phrase is detected
    /// </summary>
    public CommandAction Action { get; set; }

    /// <summary>
    /// Optional parameter for the action (e.g., scene name)
    /// </summary>
    public string? Parameter { get; set; }
}

/// <summary>
/// Enumeration of possible command actions
/// </summary>
public enum CommandAction
{
    /// <summary>
    /// Save the OBS replay buffer
    /// </summary>
    SaveReplay,

    /// <summary>
    /// Toggle the microphone mute state
    /// </summary>
    ToggleMute,

    /// <summary>
    /// Switch to a specific scene
    /// </summary>
    SwitchScene,

    /// <summary>
    /// Start streaming
    /// </summary>
    StartStreaming,

    /// <summary>
    /// Stop streaming
    /// </summary>
    StopStreaming,

    /// <summary>
    /// Start recording
    /// </summary>
    StartRecording,

    /// <summary>
    /// Stop recording
    /// </summary>
    StopRecording
}
