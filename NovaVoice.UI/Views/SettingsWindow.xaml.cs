using System.Windows;
using NovaVoice.Core.Services;
using NovaVoice.Models;
using NovaVoice.UI.ViewModels;

namespace NovaVoice.UI.Views;

/// <summary>
/// Interaction logic for SettingsWindow.xaml
/// </summary>
public partial class SettingsWindow : Window
{
    private readonly SettingsViewModel _viewModel;

    public SettingsWindow(Settings settings, ISettingsService settingsService, IAudioDeviceService audioDeviceService)
    {
        InitializeComponent();
        _viewModel = new SettingsViewModel(settings, settingsService, audioDeviceService);
        DataContext = _viewModel;

        _ = _viewModel.LoadMicrophonesAsync();
    }

    private void AddCommand_Click(object sender, RoutedEventArgs e)
    {
        _viewModel.AddCommand();
    }

    private void RemoveCommand_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.DataContext is VoiceCommand command)
        {
            _viewModel.RemoveCommand(command);
        }
    }

    private async void Save_Click(object sender, RoutedEventArgs e)
    {
        await _viewModel.SaveSettingsAsync();
        DialogResult = true;
        Close();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
