using NovaVoice.Core.Services;
using NovaVoice.Models;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace NovaVoice.UI.ViewModels;

/// <summary>
/// Settings window ViewModel
/// </summary>
public class SettingsViewModel : ViewModelBase
{
    private readonly ISettingsService _settingsService;
    private readonly IAudioDeviceService _audioDeviceService;
    private Settings _settings;

    private string _obsAddress = string.Empty;
    private string _obsPassword = string.Empty;
    private string _selectedMicrophone = string.Empty;
    private bool _enableNotifications;
    private bool _enableSounds;
    private bool _startWithWindows;
    private string _wakePhrasesText = string.Empty;
    private bool _autoConnectObs;
    private bool _autoStartListening;

    public ObservableCollection<MicrophoneDevice> Microphones { get; }
    public ObservableCollection<VoiceCommand> Commands { get; }

    public string ObsAddress
    {
        get => _obsAddress;
        set => SetProperty(ref _obsAddress, value);
    }

    public string ObsPassword
    {
        get => _obsPassword;
        set => SetProperty(ref _obsPassword, value);
    }

    public string SelectedMicrophone
    {
        get => _selectedMicrophone;
        set => SetProperty(ref _selectedMicrophone, value);
    }

    public bool EnableNotifications
    {
        get => _enableNotifications;
        set => SetProperty(ref _enableNotifications, value);
    }

    public bool EnableSounds
    {
        get => _enableSounds;
        set => SetProperty(ref _enableSounds, value);
    }

    public bool StartWithWindows
    {
        get => _startWithWindows;
        set => SetProperty(ref _startWithWindows, value);
    }

    public string WakePhrasesText
    {
        get => _wakePhrasesText;
        set => SetProperty(ref _wakePhrasesText, value);
    }

    public bool AutoConnectObs
    {
        get => _autoConnectObs;
        set => SetProperty(ref _autoConnectObs, value);
    }

    public bool AutoStartListening
    {
        get => _autoStartListening;
        set => SetProperty(ref _autoStartListening, value);
    }

    public SettingsViewModel(
        Settings settings,
        ISettingsService settingsService,
        IAudioDeviceService audioDeviceService)
    {
        _settings = settings;
        _settingsService = settingsService;
        _audioDeviceService = audioDeviceService;

        Microphones = new ObservableCollection<MicrophoneDevice>();
        Commands = new ObservableCollection<VoiceCommand>();

        LoadFromSettings();
    }

    /// <summary>
    /// Load settings into the ViewModel
    /// </summary>
    public void LoadFromSettings()
    {
        ObsAddress = _settings.ObsAddress;
        ObsPassword = _settings.ObsPassword;
        SelectedMicrophone = _settings.SelectedMicrophone;
        EnableNotifications = _settings.EnableNotifications;
        EnableSounds = _settings.EnableSounds;
        StartWithWindows = _settings.StartWithWindows;
        WakePhrasesText = string.Join(", ", _settings.TriggerPhrases);
        AutoConnectObs = _settings.AutoConnectObs;
        AutoStartListening = _settings.AutoStartListening;

        Commands.Clear();
        foreach (var cmd in _settings.Commands)
        {
            Commands.Add(cmd);
        }
    }

    /// <summary>
    /// Save settings from the ViewModel
    /// </summary>
    public async Task SaveSettingsAsync()
    {
        _settings.ObsAddress = ObsAddress;
        _settings.ObsPassword = ObsPassword;
        _settings.SelectedMicrophone = SelectedMicrophone;
        _settings.EnableNotifications = EnableNotifications;
        _settings.EnableSounds = EnableSounds;
        _settings.StartWithWindows = StartWithWindows;
        _settings.TriggerPhrases = WakePhrasesText.Split(',')
            .Select(p => p.Trim())
            .Where(p => !string.IsNullOrEmpty(p))
            .ToList();
        _settings.AutoConnectObs = AutoConnectObs;
        _settings.AutoStartListening = AutoStartListening;

        _settings.Commands = Commands.ToList();

        await _settingsService.SaveSettingsAsync(_settings);
    }

    /// <summary>
    /// Load available microphones
    /// </summary>
    public async Task LoadMicrophonesAsync()
    {
        var microphones = await _audioDeviceService.GetMicrophonesAsync();
        Microphones.Clear();
        foreach (var mic in microphones)
        {
            Microphones.Add(mic);
        }
    }

    /// <summary>
    /// Add a new command
    /// </summary>
    public void AddCommand()
    {
        Commands.Add(new VoiceCommand { Phrase = "New command", Action = CommandAction.SaveReplay });
    }

    /// <summary>
    /// Remove a command
    /// </summary>
    public void RemoveCommand(VoiceCommand command)
    {
        Commands.Remove(command);
    }
}
