using NovaVoice.Models;
using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Whisper.net;
using Whisper.net.Ggml;

namespace NovaVoice.Core.Services;

/// <summary>
/// Implementation of voice recognition service using Whisper.net with NAudio audio capture
/// </summary>
public class VoiceRecognitionService : IVoiceRecognitionService, IDisposable
{
    private CancellationTokenSource? _cancellationTokenSource;
    private string[] _triggerPhrases = Array.Empty<string>();
    private VoiceCommand[] _commands = Array.Empty<VoiceCommand>();
    private string _selectedMicrophone = string.Empty;
    private WhisperProcessor? _whisperProcessor;
    private WasapiCapture? _waveIn;
    private readonly object _lock = new();

    public bool IsListening { get; private set; }
    public event EventHandler<VoiceRecognitionResult>? VoiceRecognized;

    /// <inheritdoc/>
    public Task StartListeningAsync(string microphoneId)
    {
        if (IsListening)
        {
            return Task.CompletedTask;
        }

        _selectedMicrophone = microphoneId;
        _cancellationTokenSource = new CancellationTokenSource();
        IsListening = true;

        _ = ListenLoopAsync(_cancellationTokenSource.Token);

        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    public async Task StopListeningAsync()
    {
        if (!IsListening)
        {
            return;
        }

        _cancellationTokenSource?.Cancel();
        IsListening = false;

        // Stop audio capture
        lock (_lock)
        {
            _waveIn?.StopRecording();
            _waveIn?.Dispose();
            _waveIn = null;
        }

        // Give time for the loop to stop
        await Task.Delay(500);
    }

    /// <inheritdoc/>
    public void SetWakePhrases(string[] phrases)
    {
        _triggerPhrases = phrases ?? Array.Empty<string>();
    }

    /// <inheritdoc/>
    public void SetCommands(VoiceCommand[] commands)
    {
        _commands = commands ?? Array.Empty<VoiceCommand>();
    }

    /// <summary>
    /// Initialize the Whisper model
    /// </summary>
    public async Task InitializeModelAsync()
    {
        try
        {
            // Load the base.en model
            // In production, you would download this once and cache it
            var modelPath = "ggml-base.en.bin";
            
            // Check if model exists, if not, download it
            if (!System.IO.File.Exists(modelPath))
            {
                Console.WriteLine("Downloading Whisper model...");
                await using var modelStream = await WhisperGgmlDownloader.GetGgmlModelAsync(GgmlType.Base, QuantizationType.Q4_0);
                await using var fileWriter = System.IO.File.Create(modelPath);
                await modelStream.CopyToAsync(fileWriter);
                Console.WriteLine("Model downloaded successfully");
            }

            _whisperProcessor = WhisperProcessorBuilder.FromPath(modelPath)
                .WithLanguage("auto")
                .Build();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to initialize Whisper model: {ex.Message}");
            throw;
        }
    }

    private async Task ListenLoopAsync(CancellationToken cancellationToken)
    {
        try
        {
            // Initialize audio capture
            await InitializeAudioCaptureAsync();

            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    // Capture audio segment (3 seconds)
                    var audioData = await CaptureAudioSegmentAsync(cancellationToken);
                    
                    if (audioData == null || audioData.Length == 0)
                    {
                        continue;
                    }

                    // Process with Whisper
                    var text = await ProcessAudioWithWhisperAsync(audioData);
                    
                    if (!string.IsNullOrEmpty(text))
                    {
                        var result = ProcessRecognition(text);
                        VoiceRecognized?.Invoke(this, result);
                    }
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Voice recognition error: {ex.Message}");
                    // Continue listening despite errors
                    await Task.Delay(1000, cancellationToken);
                }
            }
        }
        finally
        {
            lock (_lock)
            {
                _waveIn?.StopRecording();
                _waveIn?.Dispose();
                _waveIn = null;
            }
        }

        IsListening = false;
    }

    private async Task InitializeAudioCaptureAsync()
    {
        lock (_lock)
        {
            // Dispose existing capture if any
            _waveIn?.Dispose();
            _waveIn = null;

            // Create new audio capture
            if (_selectedMicrophone == "default" || string.IsNullOrEmpty(_selectedMicrophone))
            {
                _waveIn = new WasapiCapture();
            }
            else
            {
                // Try to use specific device by ID
                try
                {
                    var enumerator = new NAudio.CoreAudioApi.MMDeviceEnumerator();
                    var device = enumerator.GetDevice(_selectedMicrophone);
                    _waveIn = new WasapiCapture(device);
                }
                catch
                {
                    // Fallback to default
                    _waveIn = new WasapiCapture();
                }
            }

            _waveIn.WaveFormat = new WaveFormat(16000, 16, 1); // 16kHz, 16-bit, mono for Whisper
            _waveIn.RecordingStopped += (s, e) => { };
        }

        _waveIn.StartRecording();
    }

    private async Task<float[]?> CaptureAudioSegmentAsync(CancellationToken cancellationToken)
    {
        try
        {
            // Capture 3 seconds of audio
            var duration = TimeSpan.FromSeconds(3);
            var sampleRate = 16000;
            var samplesToCapture = (int)(sampleRate * duration.TotalSeconds);
            var buffer = new float[samplesToCapture];
            var samplesCaptured = 0;

            using var bufferedWaveProvider = new BufferedWaveProvider(_waveIn.WaveFormat)
            {
                BufferDuration = TimeSpan.FromSeconds(5),
                DiscardOnBufferOverflow = true
            };

            _waveIn.DataAvailable += (s, e) =>
            {
                bufferedWaveProvider.AddSamples(e.Buffer, 0, e.BytesRecorded);
            };

            // Wait for enough samples
            var startTime = DateTime.UtcNow;
            while (samplesCaptured < samplesToCapture && 
                   (DateTime.UtcNow - startTime) < duration &&
                   !cancellationToken.IsCancellationRequested)
            {
                await Task.Delay(100, cancellationToken);

                var availableSamples = bufferedWaveProvider.BufferedBytes / 4; // 4 bytes per float
                if (availableSamples > 0)
                {
                    var readBuffer = new byte[availableSamples * 4];
                    var read = bufferedWaveProvider.Read(readBuffer, 0, readBuffer.Length);
                    
                    for (int i = 0; i < read / 4 && samplesCaptured < samplesToCapture; i++)
                    {
                        buffer[samplesCaptured++] = BitConverter.ToSingle(readBuffer, i * 4);
                    }
                }
            }

            return samplesCaptured > 0 ? buffer.Take(samplesCaptured).ToArray() : null;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Audio capture error: {ex.Message}");
            return null;
        }
    }

    private async Task<string> ProcessAudioWithWhisperAsync(float[] audioData)
    {
        if (_whisperProcessor == null)
        {
            return string.Empty;
        }

        try
        {
            return await Task.Run(() =>
            {
                using var memoryStream = new System.IO.MemoryStream();
                
                // Convert float samples to 16-bit PCM
                var pcmData = new short[audioData.Length];
                for (int i = 0; i < audioData.Length; i++)
                {
                    pcmData[i] = (short)(audioData[i] * short.MaxValue);
                }

                // Write to memory stream
                var bytes = new byte[pcmData.Length * 2];
                Buffer.BlockCopy(pcmData, 0, bytes, 0, bytes.Length);
                memoryStream.Write(bytes, 0, bytes.Length);
                memoryStream.Seek(0, System.IO.SeekOrigin.Begin);

                // Process with Whisper
                var results = _whisperProcessor.Process(memoryStream);
                return string.Join(" ", results.Select(r => r.Text)).Trim();
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Whisper processing error: {ex.Message}");
            return string.Empty;
        }
    }

    private VoiceRecognitionResult ProcessRecognition(string text)
    {
        var result = new VoiceRecognitionResult
        {
            Text = text,
            Confidence = 0.85f, // Whisper doesn't provide confidence in this version
            Timestamp = DateTime.UtcNow
        };

        // Convert to lowercase for fuzzy matching
        var lowerText = text.ToLowerInvariant();

        // Check for trigger phrases using fuzzy matching
        foreach (var phrase in _triggerPhrases)
        {
            if (FuzzyMatch(lowerText, phrase.ToLowerInvariant()))
            {
                result.IsCommand = true;
                result.MatchedCommand = new VoiceCommand
                {
                    Phrase = phrase,
                    Action = CommandAction.SaveReplay
                };
                break;
            }
        }

        // Also check against configured commands
        if (!result.IsCommand)
        {
            foreach (var cmd in _commands)
            {
                if (FuzzyMatch(lowerText, cmd.Phrase.ToLowerInvariant()))
                {
                    result.IsCommand = true;
                    result.MatchedCommand = cmd;
                    break;
                }
            }
        }

        return result;
    }

    /// <summary>
    /// Fuzzy string matching using Levenshtein distance
    /// </summary>
    private bool FuzzyMatch(string text, string phrase, int maxDistance = 2)
    {
        if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(phrase))
        {
            return false;
        }

        // Check if phrase is contained in text
        if (text.Contains(phrase))
        {
            return true;
        }

        // Check if text is contained in phrase
        if (phrase.Contains(text))
        {
            return true;
        }

        // Use Levenshtein distance for fuzzy matching
        var distance = LevenshteinDistance(text, phrase);
        var threshold = Math.Max(phrase.Length / 3, maxDistance);
        
        return distance <= threshold;
    }

    /// <summary>
    /// Calculate Levenshtein distance between two strings
    /// </summary>
    private int LevenshteinDistance(string s, string t)
    {
        var n = s.Length;
        var m = t.Length;
        var d = new int[n + 1, m + 1];

        if (n == 0) return m;
        if (m == 0) return n;

        for (var i = 0; i <= n; d[i, 0] = i++) { }
        for (var j = 0; j <= m; d[0, j] = j++) { }

        for (var i = 1; i <= n; i++)
        {
            for (var j = 1; j <= m; j++)
            {
                var cost = (t[j - 1] == s[i - 1]) ? 0 : 1;
                d[i, j] = Math.Min(
                    Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1),
                    d[i - 1, j - 1] + cost);
            }
        }

        return d[n, m];
    }

    public void Dispose()
    {
        StopListeningAsync().Wait();
        _whisperProcessor?.Dispose();
        GC.SuppressFinalize(this);
    }
}
