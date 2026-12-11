using MagicPlayer.Audio.Models;

namespace MagicPlayer.Audio.Abstractions;

/// <summary>
/// Contract for audio playback, seeking, DSP tone control, and real-time VU metering.
/// </summary>
public interface IAudioPlayerService : IDisposable
{
    event EventHandler? PlaybackEnded;
    event EventHandler<AudioPlaybackStatus>? StatusChanged;

    AudioPlaybackStatus Status { get; }
    TimeSpan CurrentPosition { get; }
    TimeSpan TotalDuration { get; }

    AudioVolumeMode VolumeMode { get; set; }
    float MasterVolume { get; set; }
    float VolumeLeft { get; set; }
    float VolumeRight { get; set; }
    float Balance { get; set; }
    float Bass { get; set; }
    float Treble { get; set; }
    bool IsNoiseReductionEnabled { get; set; }
    float NoiseReductionAmount { get; set; }
    bool IsMono { get; set; }
    bool IsMuted { get; set; }
    float VuLeft { get; }
    float VuRight { get; }
    bool PeakLeft { get; }
    bool PeakRight { get; }

    void Load(string filePath);
    void Play();
    void Pause();
    void Stop();
    void Seek(TimeSpan position);
    TimeSpan ReadDuration(string filePath);
}