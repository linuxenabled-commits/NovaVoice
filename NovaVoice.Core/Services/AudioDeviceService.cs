using NovaVoice.Models;
using NAudio.CoreAudioApi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace NovaVoice.Core.Services;

/// <summary>
/// Implementation of audio device service using NAudio
/// </summary>
public class AudioDeviceService : IAudioDeviceService
{
    /// <inheritdoc/>
    public async Task<List<MicrophoneDevice>> GetMicrophonesAsync()
    {
        return await Task.Run(() =>
        {
            var microphones = new List<MicrophoneDevice>();

            try
            {
                // Use NAudio to enumerate all recording devices
                var enumerator = new MMDeviceEnumerator();
                var captureDevices = enumerator.EnumerateAudioEndPoints(DataFlow.Capture, DeviceState.Active);

                foreach (var device in captureDevices)
                {
                    microphones.Add(new MicrophoneDevice
                    {
                        Id = device.ID,
                        Name = device.FriendlyName
                    });
                }

                // If no devices found, add default option
                if (microphones.Count == 0)
                {
                    microphones.Add(new MicrophoneDevice
                    {
                        Id = "default",
                        Name = "Default Recording Device"
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to enumerate microphones: {ex.Message}");
                
                // Fallback to default device
                microphones.Add(new MicrophoneDevice
                {
                    Id = "default",
                    Name = "Default Recording Device"
                });
            }

            return microphones;
        });
    }

    /// <summary>
    /// Gets the default recording device
    /// </summary>
    public async Task<MicrophoneDevice?> GetDefaultMicrophoneAsync()
    {
        var microphones = await GetMicrophonesAsync();
        return microphones.FirstOrDefault();
    }
}
