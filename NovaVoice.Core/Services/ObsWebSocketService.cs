using NovaVoice.Models;
using ObsWebSocket.Net;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace NovaVoice.Core.Services;

/// <summary>
/// Implementation of OBS WebSocket v5 service using ObsWebSocket.Net
/// </summary>
public class ObsWebSocketService : IObsWebSocketService, IDisposable
{
    private ObsWebSocket? _obsWebSocket;
    private string _address = string.Empty;
    private string _password = string.Empty;
    private readonly object _lock = new();

    public OBSConnectionStatus Status { get; private set; } = new();
    public event EventHandler<OBSConnectionStatus>? StatusChanged;

    /// <inheritdoc/>
    public async Task ConnectAsync(string address, string password)
    {
        try
        {
            lock (_lock)
            {
                if (_obsWebSocket != null && _obsWebSocket.IsConnected)
                {
                    return;
                }

                _address = address;
                _password = password;
                _obsWebSocket = new ObsWebSocket();
            }

            // Parse address to get host and port
            var parts = address.Split(':');
            var host = parts[0];
            var port = parts.Length > 1 ? int.Parse(parts[1]) : 4455;

            // Connect to OBS
            await _obsWebSocket.ConnectAsync(host, port, password);

            UpdateStatus(true, "Connected");
        }
        catch (Exception ex)
        {
            UpdateStatus(false, $"Connection failed: {ex.Message}");
            throw;
        }
    }

    /// <inheritdoc/>
    public async Task DisconnectAsync()
    {
        try
        {
            lock (_lock)
            {
                if (_obsWebSocket != null && _obsWebSocket.IsConnected)
                {
                    _obsWebSocket.Disconnect();
                    _obsWebSocket.Dispose();
                    _obsWebSocket = null;
                }
            }

            UpdateStatus(false, "Disconnected");
        }
        catch (Exception ex)
        {
            UpdateStatus(false, $"Disconnect failed: {ex.Message}");
        }
    }

    /// <inheritdoc/>
    public async Task SaveReplayBufferAsync()
    {
        if (_obsWebSocket == null || !_obsWebSocket.IsConnected)
        {
            throw new InvalidOperationException("Not connected to OBS");
        }

        await _obsWebSocket.SaveReplayBufferAsync();
    }

    /// <inheritdoc/>
    public async Task ToggleMicrophoneMuteAsync()
    {
        if (_obsWebSocket == null || !_obsWebSocket.IsConnected)
        {
            throw new InvalidOperationException("Not connected to OBS");
        }

        // Get all inputs to find the microphone
        var inputs = await _obsWebSocket.GetInputListAsync();
        var micInput = inputs.FirstOrDefault(i => i.InputName.Contains("Mic") || i.InputName.Contains("Audio"));

        if (micInput != null)
        {
            await _obsWebSocket.SetInputMuteAsync(micInput.InputName, !micInput.InputMuted);
        }
    }

    /// <inheritdoc/>
    public async Task SwitchSceneAsync(string sceneName)
    {
        if (_obsWebSocket == null || !_obsWebSocket.IsConnected)
        {
            throw new InvalidOperationException("Not connected to OBS");
        }

        await _obsWebSocket.SetCurrentProgramSceneAsync(sceneName);
    }

    /// <inheritdoc/>
    public async Task StartStreamingAsync()
    {
        if (_obsWebSocket == null || !_obsWebSocket.IsConnected)
        {
            throw new InvalidOperationException("Not connected to OBS");
        }

        await _obsWebSocket.StartStreamAsync();
    }

    /// <inheritdoc/>
    public async Task StopStreamingAsync()
    {
        if (_obsWebSocket == null || !_obsWebSocket.IsConnected)
        {
            throw new InvalidOperationException("Not connected to OBS");
        }

        await _obsWebSocket.StopStreamAsync();
    }

    /// <inheritdoc/>
    public async Task StartRecordingAsync()
    {
        if (_obsWebSocket == null || !_obsWebSocket.IsConnected)
        {
            throw new InvalidOperationException("Not connected to OBS");
        }

        await _obsWebSocket.StartRecordAsync();
    }

    /// <inheritdoc/>
    public async Task StopRecordingAsync()
    {
        if (_obsWebSocket == null || !_obsWebSocket.IsConnected)
        {
            throw new InvalidOperationException("Not connected to OBS");
        }

        await _obsWebSocket.StopRecordAsync();
    }

    private void UpdateStatus(bool isConnected, string message)
    {
        Status = new OBSConnectionStatus
        {
            IsConnected = isConnected,
            StatusMessage = message,
            LastConnected = isConnected ? DateTime.UtcNow : Status.LastConnected
        };
        StatusChanged?.Invoke(this, Status);
    }

    public void Dispose()
    {
        DisconnectAsync().Wait();
        GC.SuppressFinalize(this);
    }
}
