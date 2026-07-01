namespace NovaVoice.Models;

/// <summary>
/// Represents the current OBS connection status
/// </summary>
public class OBSConnectionStatus
{
    /// <summary>
    /// Whether connected to OBS
    /// </summary>
    public bool IsConnected { get; set; }

    /// <summary>
    /// Connection status message
    /// </summary>
    public string StatusMessage { get; set; } = "Disconnected";

    /// <summary>
    /// Last connection attempt timestamp
    /// </summary>
    public DateTime? LastConnected { get; set; }
}
