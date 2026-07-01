using NovaVoice.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NovaVoice.Core.Services;

/// <summary>
/// Interface for audio device service
/// </summary>
public interface IAudioDeviceService
{
    /// <summary>
    /// Get available microphone devices
    /// </summary>
    Task<List<MicrophoneDevice>> GetMicrophonesAsync();
}
