using NovaVoice.Core.Services;
using NovaVoice.Models;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using WpfApplication = System.Windows.Application;

namespace NovaVoice.UI.ViewModels;

/// <summary>
/// Main window ViewModel
/// </summary>
public class MainViewModel : ViewModelBase
{
    private readonly IObsWebSocketService _obsService;
    private readonly IVoiceRecognitionService _voiceService;
    private readonly ISettingsService _settingsService;
    private readonly ICommandProcessor _commandProcessor;
    private readonly IAudioDeviceService _audioDeviceService;
    private Settings _settings = new();

    private bool _isConnected;
    private string _connectionStatus = "Disconnected";
    private string _selectedMicrophone = string.Empty;
    private bool _isListening;
    private string _lastRecognizedText = string.Empty;

    public MainViewModel(
        IObsWebSocketService obsService,
        IVoiceRecognitionService voiceService,
        ISettingsService settingsService,
        ICommandProcessor commandProcessor,
        IAudioDeviceService audioDeviceService)
    {
        _obsService = obsService;
        _voiceService = voiceService;
        _settingsService = settingsService;
        _commandProcessor = commandProcessor;
        _audioDeviceService = audioDeviceService;

        _obsService.StatusChanged += OnObsStatusChanged;
        _voiceService.VoiceRecognized += OnVoiceRecognized;

        Microphones = new ObservableCollection<MicrophoneDevice>();
        LoadSettingsCommand = new RelayCommand(async () => await LoadSettingsAsync());
        SaveSettingsCommand = new RelayCommand(async () => await SaveSettingsAsync());
        ConnectToObsCommand = new RelayCommand(async () => await ConnectToObsAsync());
        DisconnectFromObsCommand = new RelayCommand(async () => await DisconnectFromObsAsync());
        StartListeningCommand = new RelayCommand(async () => await StartListeningAsync());
        StopListeningCommand = new RelayCommand(async () => await StopListeningAsync());
        OpenSettingsCommand = new RelayCommand(OpenSettings);
        MinimizeToTrayCommand = new RelayCommand(MinimizeToTray);
        ExitCommand = new RelayCommand(ExitApplication);
    }

    public ObservableCollection<MicrophoneDevice> Microphones { get; }

    public bool IsConnected
    {
        get => _isConnected;
        set => SetProperty(ref _isConnected, value);
    }

    public string ConnectionStatus
    {
        get => _connectionStatus;
        set => SetProperty(ref _connectionStatus, value);
    }

    public string SelectedMicrophone
    {
        get => _selectedMicrophone;
        set => SetProperty(ref _selectedMicrophone, value);
    }

    public bool IsListening
    {
        get => _isListening;
        set => SetProperty(ref _isListening, value);
    }

    public string LastRecognizedText
    {
        get => _lastRecognizedText;
        set => SetProperty(ref _lastRecognizedText, value);
    }

    public RelayCommand LoadSettingsCommand { get; }
    public RelayCommand SaveSettingsCommand { get; }
    public RelayCommand ConnectToObsCommand { get; }
    public RelayCommand DisconnectFromObsCommand { get; }
    public RelayCommand StartListeningCommand { get; }
    public RelayCommand StopListeningCommand { get; }
    public RelayCommand OpenSettingsCommand { get; }
    public RelayCommand MinimizeToTrayCommand { get; }
    public RelayCommand ExitCommand { get; }

    /// <summary>
    /// Initialize the ViewModel
    /// </summary>
    public async Task InitializeAsync()
    {
        await LoadSettingsAsync();
        await LoadMicrophonesAsync();

        // Auto-start listening if configured and microphone is selected
        if (_settings.AutoStartListening && !string.IsNullOrEmpty(_settings.SelectedMicrophone))
        {
            await StartListeningAsync();
        }
    }

    private async Task LoadSettingsAsync()
    {
        _settings = await _settingsService.LoadSettingsAsync();
        SelectedMicrophone = _settings.SelectedMicrophone;
    }

    private async Task SaveSettingsAsync()
    {
        _settings.SelectedMicrophone = SelectedMicrophone;
        await _settingsService.SaveSettingsAsync(_settings);
    }

    private async Task LoadMicrophonesAsync()
    {
        var microphones = await _audioDeviceService.GetMicrophonesAsync();
        Microphones.Clear();
        foreach (var mic in microphones)
        {
            Microphones.Add(mic);
        }
    }

    private async Task ConnectToObsAsync()
    {
        try
        {
            await _obsService.ConnectAsync(_settings.ObsAddress, _settings.ObsPassword);
        }
        catch (Exception ex)
        {
            ConnectionStatus = $"Connection failed: {ex.Message}";
        }
    }

    private async Task DisconnectFromObsAsync()
    {
        await _obsService.DisconnectAsync();
    }

    private async Task StartListeningAsync()
    {
        if (string.IsNullOrEmpty(SelectedMicrophone))
        {
            ConnectionStatus = "Please select a microphone first";
            return;
        }

        _voiceService.SetWakePhrases(_settings.TriggerPhrases.ToArray());
        _voiceService.SetCommands(_settings.Commands.ToArray());
        await _voiceService.StartListeningAsync(SelectedMicrophone);
        IsListening = true;
    }

    private async Task StopListeningAsync()
    {
        await _voiceService.StopListeningAsync();
        IsListening = false;
    }

    private void OpenSettings()
    {
        // Open settings window
        var settingsWindow = new Views.SettingsWindow(_settings, _settingsService, _audioDeviceService);
        settingsWindow.ShowDialog();

        // Reload settings after closing
        _ = LoadSettingsAsync();
    }

    private void MinimizeToTray()
    {
        // This will be handled by the view
        WpfApplication.Current.MainWindow?.Hide();
    }

    private void ExitApplication()
    {
        WpfApplication.Current.Shutdown();
    }

    private void OnObsStatusChanged(object? sender, OBSConnectionStatus status)
    {
        IsConnected = status.IsConnected;
        ConnectionStatus = status.StatusMessage;

        // Auto-reconnect if disconnected and enabled
        if (!status.IsConnected && _settings.AutoConnectObs && !string.IsNullOrEmpty(_settings.ObsAddress))
        {
            _ = Task.Delay(5000).ContinueWith(_ => ConnectToObsAsync());
        }
    }

    private async void OnVoiceRecognized(object? sender, VoiceRecognitionResult result)
    {
        LastRecognizedText = result.Text;

        if (result.IsCommand && result.MatchedCommand != null)
        {
            try
            {
                await _commandProcessor.ProcessCommandAsync(result.MatchedCommand);
            }
            catch (Exception ex)
            {
                ConnectionStatus = $"Command failed: {ex.Message}";
            }
        }
    }
}
