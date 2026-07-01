using NovaVoice.Models;
using System;
using System.Threading.Tasks;

namespace NovaVoice.Core.Services;

/// <summary>
/// Interface for command processor
/// </summary>
public interface ICommandProcessor
{
    /// <summary>
    /// Process a recognized voice command
    /// </summary>
    Task ProcessCommandAsync(VoiceCommand command);
}
