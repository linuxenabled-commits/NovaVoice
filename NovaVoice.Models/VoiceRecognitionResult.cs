namespace NovaVoice.Models;

/// <summary>
/// Result from voice recognition
/// </summary>
public class VoiceRecognitionResult
{
    /// <summary>
    /// The recognized text
    /// </summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>
    /// Confidence score (0-1)
    /// </summary>
    public float Confidence { get; set; }

    /// <summary>
    /// Whether the result is considered a match for a command
    /// </summary>
    public bool IsCommand { get; set; }

    /// <summary>
    /// The matched command, if any
    /// </summary>
    public VoiceCommand? MatchedCommand { get; set; }

    /// <summary>
    /// Timestamp of the recognition
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
