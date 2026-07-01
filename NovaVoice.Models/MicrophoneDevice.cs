namespace NovaVoice.Models;

/// <summary>
/// Represents an audio input device (microphone)
/// </summary>
public class MicrophoneDevice
{
    /// <summary>
    /// Device ID
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Device friendly name
    /// </summary>
    public string Name { get; set; } = string.Empty;
}
