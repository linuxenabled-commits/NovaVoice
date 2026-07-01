# Nova Voice

A professional Windows desktop application for voice-controlled OBS Studio automation, built with C# .NET 8 and WPF.

## Features

- **Modern Dark UI**: Beautiful purple galaxy theme with a professional look
- **System Tray Support**: Runs in background with minimize-to-tray functionality
- **OBS WebSocket v5 Integration**: Connect to OBS Studio for remote control
- **Auto-Reconnect**: Automatically reconnects to OBS if connection is lost
- **Voice Recognition**: Offline voice recognition using Whisper.cpp (simulated in current implementation)
- **Customizable Commands**: Configure voice commands for various OBS actions
- **Replay Buffer**: Save OBS replay buffer with Windows notifications
- **Settings Management**: JSON-based settings with automatic loading on startup
- **MVVM Architecture**: Clean separation of concerns with dependency injection

## Default Voice Commands

- "Clip that" → Save Replay Buffer
- "Save replay" → Save Replay Buffer
- "Mute mic" → Toggle OBS microphone mute
- "BRB" → Switch to BRB scene
- "Gameplay" → Switch to Gameplay scene
- "Starting soon" → Switch to Starting Soon scene

## Project Structure

```
NovaVoice/
├── NovaVoice.sln
├── NovaVoice.Models/          # Data models and enums
│   ├── Settings.cs
│   ├── VoiceCommand.cs
│   ├── OBSConnectionStatus.cs
│   ├── MicrophoneDevice.cs
│   └── VoiceRecognitionResult.cs
├── NovaVoice.Core/            # Business logic and services
│   ├── Services/
│   │   ├── IObsWebSocketService.cs
│   │   ├── ObsWebSocketService.cs
│   │   ├── IVoiceRecognitionService.cs
│   │   ├── VoiceRecognitionService.cs
│   │   ├── ISettingsService.cs
│   │   ├── SettingsService.cs
│   │   ├── INotificationService.cs
│   │   ├── IAudioDeviceService.cs
│   │   ├── AudioDeviceService.cs
│   │   ├── ICommandProcessor.cs
│   │   └── CommandProcessor.cs
└── NovaVoice.UI/              # WPF user interface
    ├── ViewModels/
    │   ├── ViewModelBase.cs
    │   ├── MainViewModel.cs
    │   ├── SettingsViewModel.cs
    │   └── RelayCommands.cs
    ├── Views/
    │   ├── MainWindow.xaml
    │   ├── MainWindow.xaml.cs
    │   ├── SettingsWindow.xaml
    │   └── SettingsWindow.xaml.cs
    ├── Converters/
    │   └── BoolToColorConverter.cs
    ├── Services/
    │   └── NotificationService.cs
    ├── App.xaml
    └── App.xaml.cs
```

## Architecture

### MVVM Pattern
- **Models**: Data structures in NovaVoice.Models project
- **ViewModels**: Presentation logic in NovaVoice.UI/ViewModels
- **Views**: XAML UI in NovaVoice.UI/Views

### Dependency Injection
Uses Microsoft.Extensions.DependencyInjection for:
- Service registration and lifetime management
- Loose coupling between components
- Testable architecture

### Async/Await
All I/O operations use async/await for:
- Non-blocking UI
- Better performance
- Proper resource management

## Requirements

- .NET 8.0 SDK
- Windows 10 or later
- OBS Studio with OBS WebSocket v5 plugin
- Visual Studio 2022 (recommended)

## Building the Solution

```bash
# Navigate to the solution directory
cd C:\Users\rescue\CascadeProjects\NovaVoice

# Restore NuGet packages
dotnet restore

# Build the solution
dotnet build

# Run the application
dotnet run --project NovaVoice.UI
```

## Configuration

### OBS WebSocket Setup

1. Install OBS WebSocket v5 plugin in OBS Studio
2. Configure the plugin in OBS → Tools → WebSocket Server Settings
3. Note the server address (default: localhost:4455)
4. Set a password for authentication (recommended)

### Application Settings

Settings are stored in:
```
%AppData%\NovaVoice\settings.json
```

Configure the following in the Settings window:
- **OBS Address**: WebSocket server address (e.g., localhost:4455)
- **OBS Password**: Authentication password
- **Microphone**: Select your input device
- **Wake Phrases**: Comma-separated phrases to trigger command recognition
- **Voice Commands**: Add/remove custom commands
- **Notifications**: Enable/disable Windows notifications
- **Sounds**: Enable/disable confirmation sounds
- **Start with Windows**: Auto-start on system boot

## Voice Recognition

The current implementation uses a simulated voice recognition service for demonstration. To integrate actual Whisper.cpp:

1. Download whisper.cpp binaries
2. Place in the application directory
3. Update `VoiceRecognitionService.cs` to use P/Invoke or a .NET wrapper
4. Configure audio capture from selected microphone
5. Process audio through whisper.cpp for transcription

## OBS WebSocket API

The application supports the following OBS actions:

- **SaveReplayBuffer**: Save the current replay buffer
- **ToggleInputMute**: Toggle microphone mute state
- **SetCurrentProgramScene**: Switch to a specific scene
- **StartStream**: Start streaming
- **StopStream**: Stop streaming
- **StartRecord**: Start recording
- **StopRecord**: Stop recording

## Troubleshooting

### Connection Issues
- Verify OBS WebSocket plugin is installed and enabled
- Check OBS WebSocket server is running
- Confirm address and password are correct
- Check firewall settings

### Microphone Issues
- Ensure microphone is properly connected
- Check Windows privacy settings for microphone access
- Verify microphone is not muted in Windows settings

### Voice Recognition Issues
- Ensure wake phrases are configured
- Check microphone selection in settings
- Verify audio levels are sufficient
- For production, integrate actual Whisper.cpp

## Development

### Adding New Commands

1. Add command to `Settings.cs` default commands
2. Implement action in `CommandProcessor.cs`
3. Add corresponding OBS WebSocket request in `ObsWebSocketService.cs`

### Extending the UI

The application uses a dark purple galaxy theme defined in `App.xaml`. To customize:
- Modify color resources in `App.xaml`
- Update control styles as needed
- Add new converters for data binding

## License

This project is provided as-is for educational and personal use.

## Contributing

Contributions are welcome! Please ensure:
- Code follows existing patterns
- XML documentation is included
- Changes are tested
- Commit messages are descriptive
