using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using NovaVoice.Models;
using WpfApplication = System.Windows.Application;
using MediaBrush = System.Windows.Media.Brush;

namespace NovaVoice.UI.Converters;

/// <summary>
/// Converts boolean to color brush (green for true, red for false)
/// </summary>
public class BoolToColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool boolValue)
        {
            return boolValue ? new SolidColorBrush(Colors.LimeGreen) : new SolidColorBrush(Colors.Red);
        }
        return new SolidColorBrush(Colors.Gray);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// Converts boolean to status color brush
/// </summary>
public class BoolToStatusColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool boolValue)
        {
            return boolValue ? WpfApplication.Current.FindResource("SuccessColor") as MediaBrush 
                            : WpfApplication.Current.FindResource("ErrorColor") as MediaBrush;
        }
        return WpfApplication.Current.FindResource("WarningColor") as MediaBrush;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// Converts listening state to text
/// </summary>
public class ListeningToTextConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool isListening)
        {
            return isListening ? "Listening..." : "Not Listening";
        }
        return "Unknown";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// Converts listening state to button text
/// </summary>
public class ListeningToButtonTextConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool isListening)
        {
            return isListening ? "Stop Listening" : "Start Listening";
        }
        return "Start Listening";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// Converts CommandAction to string
/// </summary>
public class CommandActionToStringConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is CommandAction action)
        {
            return action.ToString();
        }
        return string.Empty;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is string str && Enum.TryParse<CommandAction>(str, out var action))
        {
            return action;
        }
        return CommandAction.SaveReplay;
    }
}

/// <summary>
/// Provides static values for CommandAction enum
/// </summary>
public static class CommandActionValues
{
    public static CommandAction[] AllActions => (CommandAction[])Enum.GetValues(typeof(CommandAction));
}
