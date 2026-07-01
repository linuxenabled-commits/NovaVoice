using Microsoft.Extensions.DependencyInjection;
using NovaVoice.Core.Services;
using NovaVoice.UI.Services;
using NovaVoice.UI.ViewModels;
using System.Windows;

namespace NovaVoice.UI;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App
{
    private ServiceProvider? _serviceProvider;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Set up dependency injection
        var services = new ServiceCollection();

        // Register services
        services.AddSingleton<IObsWebSocketService, ObsWebSocketService>();
        services.AddSingleton<IVoiceRecognitionService, VoiceRecognitionService>();
        services.AddSingleton<ISettingsService, SettingsService>();
        services.AddSingleton<INotificationService, NotificationService>();
        services.AddSingleton<IAudioDeviceService, AudioDeviceService>();
        services.AddSingleton<ICommandProcessor, CommandProcessor>();

        // Register ViewModels
        services.AddTransient<MainViewModel>();

        _serviceProvider = services.BuildServiceProvider();

        // Initialize services before showing window
        await InitializeServicesAsync();

        // Create the ViewModel from DI
        var viewModel = _serviceProvider.GetRequiredService<MainViewModel>();

        // Create the window manually
        var mainWindow = new MainWindow(viewModel);

        // Show the window
        mainWindow.Show();
    }

    private async Task InitializeServicesAsync()
    {
        try
        {
            // Load settings
            var settingsService = _serviceProvider?.GetRequiredService<ISettingsService>();
            var settings = await settingsService.LoadSettingsAsync();

            // Initialize Whisper model
            var voiceService = _serviceProvider?.GetRequiredService<IVoiceRecognitionService>();
            await voiceService.InitializeModelAsync();

            // Enumerate microphones
            var audioService = _serviceProvider?.GetRequiredService<IAudioDeviceService>();
            var microphones = await audioService.GetMicrophonesAsync();

            // Auto-select default microphone if none configured
            if (string.IsNullOrEmpty(settings.SelectedMicrophone) && microphones.Count > 0)
            {
                settings.SelectedMicrophone = microphones[0].Id;
                await settingsService.SaveSettingsAsync(settings);
            }

            // Auto-connect to OBS if enabled
            if (settings.AutoConnectObs && !string.IsNullOrEmpty(settings.ObsAddress))
            {
                var obsService = _serviceProvider?.GetRequiredService<IObsWebSocketService>();
                try
                {
                    await obsService.ConnectAsync(settings.ObsAddress, settings.ObsPassword);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Failed to auto-connect to OBS: {ex.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Service initialization failed: {ex.Message}");
        }
    }

    protected override void OnExit(ExitEventArgs e)
    {
        // Clean up services
        var obsService = _serviceProvider?.GetService<IObsWebSocketService>();
        if (obsService is IDisposable disposableObs)
        {
            disposableObs.Dispose();
        }

        var voiceService = _serviceProvider?.GetService<IVoiceRecognitionService>();
        if (voiceService is IDisposable disposableVoice)
        {
            disposableVoice.Dispose();
        }

        _serviceProvider?.Dispose();
        base.OnExit(e);
    }
}