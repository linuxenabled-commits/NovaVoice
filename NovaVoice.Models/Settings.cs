using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace NovaVoice.Models;

/// <summary>
/// Application settings model
/// </summary>
public class Settings
{
    /// <summary>
    /// OBS WebSocket server address
    /// </summary>
    public string ObsAddress { get; set; } = "localhost:4455";

    /// <summary>
    /// OBS WebSocket password
    /// </summary>
    public string ObsPassword { get; set; } = string.Empty;

    /// <summary>
    /// Selected microphone device ID
    /// </summary>
    public string SelectedMicrophone { get; set; } = string.Empty;

    /// <summary>
    /// Whether to enable Windows notifications
    /// </summary>
    public bool EnableNotifications { get; set; } = true;

    /// <summary>
    /// Whether to enable confirmation sounds
    /// </summary>
    public bool EnableSounds { get; set; } = true;

    /// <summary>
    /// Whether to start with Windows
    /// </summary>
    public bool StartWithWindows { get; set; } = false;

    /// <summary>
    /// Whether to auto-connect to OBS on startup
    /// </summary>
    public bool AutoConnectObs { get; set; } = true;

    /// <summary>
    /// Whether to auto-start listening on startup
    /// </summary>
    public bool AutoStartListening { get; set; } = true;

    /// <summary>
    /// Trigger phrases for replay buffer (fuzzy matching)
    /// </summary>
    public List<string> TriggerPhrases { get; set; } = new()
    {
        "clip that",
        "save replay",
        "clip it",
        "save that",
        "replay that"
    };

    /// <summary>
    /// Voice commands configuration
    /// </summary>
    public List<VoiceCommand> Commands { get; set; } = GetDefaultCommands();

    /// <summary>
    /// Gets the default voice commands
    /// </summary>
    private static List<VoiceCommand> GetDefaultCommands()
    {
        return new List<VoiceCommand>
        {
            new() { Phrase = "clip that", Action = CommandAction.SaveReplay },
            new() { Phrase = "save replay", Action = CommandAction.SaveReplay },
            new() { Phrase = "mute mic", Action = CommandAction.ToggleMute },
            new() { Phrase = "brb", Action = CommandAction.SwitchScene, Parameter = "BRB" },
            new() { Phrase = "gameplay", Action = CommandAction.SwitchScene, Parameter = "Gameplay" },
            new() { Phrase = "starting soon", Action = CommandAction.SwitchScene, Parameter = "Starting Soon" }
        };
    }
}
