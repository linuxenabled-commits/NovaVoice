using NovaVoice.Models;
using System;
using System.Threading.Tasks;

namespace NovaVoice.Core.Services;

/// <summary>
/// Interface for voice recognition service
/// </summary>
public interface IVoiceRecognitionService
{
    /// <summary>
    /// Whether the service is currently listening
    /// </summary>
    bool IsListening { get; }

    /// <summary>
    /// Event raised when voice is recognized
    /// </summary>
    event EventHandler<VoiceRecognitionResult>? VoiceRecognized;

    /// <summary>
    /// Initialize the Whisper model
    /// </summary>
    Task InitializeModelAsync();

    /// <summary>
    /// Start listening for voice input
    /// </summary>
    Task StartListeningAsync(string microphoneId);

    /// <summary>
    /// Stop listening for voice input
    /// </summary>
    Task StopListeningAsync();

    /// <summary>
    /// Set the trigger phrases to listen for
    /// </summary>
    void SetWakePhrases(string[] phrases);

    /// <summary>
    /// Set the voice commands to match against
    /// </summary>
    void SetCommands(VoiceCommand[] commands);
}
