using RetroPlayer.Audio.Abstractions;
using RetroPlayer.Audio.Models;
using NAudio.Wave;

namespace RetroPlayer.Audio.Services;

/// <summary>
/// NAudio-based implementation of IAudioPlayerService with real-time DSP and VU metering.
/// </summary>
public sealed class NAudioPlayerService : IAudioPlayerService, IGraphicEqualizerService
{
    private WaveOut? _waveOut;
    private AudioFileReader? _audioReader;
    private TapeDspSampleProvider? _dsp;
    private GraphicEqualizerSampleProvider? _equalizer;

    private AudioPlaybackStatus _status = AudioPlaybackStatus.Stopped;
    private bool _suppressPlaybackEnded;
    private bool _disposed;

    private AudioVolumeMode _volumeMode = AudioVolumeMode.MasterAndBalance;
    private float _masterVolume = 0.75f;
    private float _volumeLeft = 0.75f;
    private float _volumeRight = 0.75f;
    private float _balance = 0.5f;
    private float _bass = 0.5f;
    private float _treble = 0.5f;
    private bool _isNoiseReductionEnabled;
    private float _noiseReductionAmount = 0.6f;
    private bool _isMono;
    private bool _isMuted;
    private float _eq40Hz = 0.5f;
    private float _eq125Hz = 0.5f;
    private float _eq630Hz = 0.5f;
    private float _eq4kHz = 0.5f;
    private float _eq14kHz = 0.5f;
    public event EventHandler? PlaybackEnded;
    public event EventHandler<AudioPlaybackStatus>? StatusChanged;

    public AudioPlaybackStatus Status => _status;
    public TimeSpan CurrentPosition => _audioReader?.CurrentTime ?? TimeSpan.Zero;
    public TimeSpan TotalDuration => _audioReader?.TotalTime ?? TimeSpan.Zero;

    public AudioVolumeMode VolumeMode
    {
        get => _volumeMode;
        set
        {
            _volumeMode = value;
            if (_dsp is not null)
                _dsp.VolumeMode = value;
        }
    }

    public float MasterVolume
    {
        get => _masterVolume;
        set
        {
            _masterVolume = Math.Clamp(value, 0.0f, 1.0f);
            if (_dsp is not null)
                _dsp.MasterVolume = _masterVolume;
        }
    }

    public float VolumeLeft
    {
        get => _volumeLeft;
        set
        {
            _volumeLeft = Math.Clamp(value, 0.0f, 1.0f);
            if (_dsp is not null)
                _dsp.VolumeLeft = _volumeLeft;
        }
    }

    public float VolumeRight
    {
        get => _volumeRight;
        set
        {
            _volumeRight = Math.Clamp(value, 0.0f, 1.0f);
            if (_dsp is not null)
                _dsp.VolumeRight = _volumeRight;
        }
    }

    public float Balance
    {
        get => _balance;
        set
        {
            _balance = Math.Clamp(value, 0.0f, 1.0f);
            if (_dsp is not null)
                _dsp.Balance = _balance;
        }
    }

    public float Bass
    {
        get => _bass;
        set
        {
            _bass = Math.Clamp(value, 0.0f, 1.0f);
            if (_dsp is not null)
                _dsp.Bass = _bass;
        }
    }

    public float Treble
    {
        get => _treble;
        set
        {
            _treble = Math.Clamp(value, 0.0f, 1.0f);
            if (_dsp is not null)
                _dsp.Treble = _treble;
        }
    }

    public bool IsNoiseReductionEnabled
    {
        get => _isNoiseReductionEnabled;
        set
        {
            _isNoiseReductionEnabled = value;
            if (_dsp is not null)
                _dsp.IsNoiseReductionEnabled = value;
        }
    }

    public float NoiseReductionAmount
    {
        get => _noiseReductionAmount;
        set
        {
            _noiseReductionAmount = Math.Clamp(value, 0.0f, 1.0f);
            if (_dsp is not null)
                _dsp.NoiseReductionAmount = _noiseReductionAmount;
        }
    }

    public bool IsMono
    {
        get => _isMono;
        set
        {
            _isMono = value;
            if (_dsp is not null)
                _dsp.IsMono = value;
        }
    }

    public bool IsMuted
    {
        get => _isMuted;
        set
        {
            _isMuted = value;
            if (_dsp is not null)
                _dsp.IsMuted = value;
        }
    }

    public float Eq40Hz
    {
        get => _eq40Hz;
        set
        {
            _eq40Hz = Math.Clamp(value, 0.0f, 1.0f);
            if (_equalizer is not null)
                _equalizer.Eq40Hz = _eq40Hz;
        }
    }

    public float Eq125Hz
    {
        get => _eq125Hz;
        set
        {
            _eq125Hz = Math.Clamp(value, 0.0f, 1.0f);
            if (_equalizer is not null)
                _equalizer.Eq125Hz = _eq125Hz;
        }
    }

    public float Eq630Hz
    {
        get => _eq630Hz;
        set
        {
            _eq630Hz = Math.Clamp(value, 0.0f, 1.0f);
            if (_equalizer is not null)
                _equalizer.Eq630Hz = _eq630Hz;
        }
    }

    public float Eq4kHz
    {
        get => _eq4kHz;
        set
        {
            _eq4kHz = Math.Clamp(value, 0.0f, 1.0f);
            if (_equalizer is not null)
                _equalizer.Eq4kHz = _eq4kHz;
        }
    }

    public float Eq14kHz
    {
        get => _eq14kHz;
        set
        {
            _eq14kHz = Math.Clamp(value, 0.0f, 1.0f);
            if (_equalizer is not null)
                _equalizer.Eq14kHz = _eq14kHz;
        }
    }

    public float VuLeft => _status == AudioPlaybackStatus.Playing ? (_dsp?.VuLeft ?? 0.0f) : 0.0f;
    public float VuRight => _status == AudioPlaybackStatus.Playing ? (_dsp?.VuRight ?? 0.0f) : 0.0f;
    public bool PeakLeft => _status == AudioPlaybackStatus.Playing && (_dsp?.PeakLeft ?? false);
    public bool PeakRight => _status == AudioPlaybackStatus.Playing && (_dsp?.PeakRight ?? false);

    /// <summary>
    /// Loads an audio file into the playback pipeline and prepares the DSP chain.
    /// </summary>
    public void Load(string filePath)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        UnloadCurrent();

        _audioReader = new AudioFileReader(filePath);
        _equalizer = new GraphicEqualizerSampleProvider(_audioReader)
        {
            Eq40Hz = _eq40Hz,
            Eq125Hz = _eq125Hz,
            Eq630Hz = _eq630Hz,
            Eq4kHz = _eq4kHz,
            Eq14kHz = _eq14kHz
        };

        _dsp = new TapeDspSampleProvider(_equalizer)
        {
            VolumeMode = _volumeMode,
            MasterVolume = _masterVolume,
            VolumeLeft = _volumeLeft,
            VolumeRight = _volumeRight,
            Balance = _balance,
            Bass = _bass,
            Treble = _treble,
            IsNoiseReductionEnabled = _isNoiseReductionEnabled,
            NoiseReductionAmount = _noiseReductionAmount,
            IsMono = _isMono,
            IsMuted = _isMuted
        };

        _waveOut = new WaveOut { BufferMilliseconds = 40 };
        _waveOut.PlaybackStopped += OnWaveOutPlaybackStopped;
        _waveOut.Init(_dsp);

        SetStatus(AudioPlaybackStatus.Stopped);
    }

    /// <summary>
    /// Starts or resumes audio playback.
    /// </summary>
    public void Play()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (_waveOut is null || _audioReader is null)
        {
            return;
        }

        _suppressPlaybackEnded = false;
        _waveOut.Play();
        SetStatus(AudioPlaybackStatus.Playing);
    }

    /// <summary>
    /// Pauses active playback while keeping the current tape position.
    /// </summary>
    public void Pause()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (_waveOut is null || _status != AudioPlaybackStatus.Playing)
        {
            return;
        }

        _waveOut.Pause();
        _dsp?.ResetMeters();
        SetStatus(AudioPlaybackStatus.Paused);
    }

    /// <summary>
    /// Stops playback and rewinds the current track to the beginning.
    /// </summary>
    public void Stop()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (_waveOut is null || _audioReader is null)
        {
            SetStatus(AudioPlaybackStatus.Stopped);
            return;
        }

        _suppressPlaybackEnded = true;
        SetStatus(AudioPlaybackStatus.Stopped);
        _waveOut.Stop();

        _audioReader.Position = 0;
        _dsp?.ResetMeters();
    }

    /// <summary>
    /// Seeks to the specified playback position within the loaded track.
    /// </summary>
    public void Seek(TimeSpan position)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (_audioReader is null)
        {
            return;
        }

        TimeSpan clamped = position < TimeSpan.Zero ? TimeSpan.Zero : (position > _audioReader.TotalTime ? _audioReader.TotalTime : position);
        _audioReader.CurrentTime = clamped;
    }

    /// <summary>
    /// Probes the total duration of an audio file without disturbing active playback.
    /// </summary>
    public TimeSpan ReadDuration(string filePath)
    {
        try
        {
            using AudioFileReader probe = new(filePath);
            return probe.TotalTime;
        }
        catch
        {
            return TimeSpan.Zero;
        }
    }

    /// <summary>
    /// Disposes audio resources and playback output device.
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        UnloadCurrent();
    }

    private void UnloadCurrent()
    {
        if (_waveOut is not null)
        {
            _suppressPlaybackEnded = true;
            _waveOut.PlaybackStopped -= OnWaveOutPlaybackStopped;
            _waveOut.Stop();
            _waveOut.Dispose();
            _waveOut = null;
            _suppressPlaybackEnded = false;
        }

        _dsp = null;
        _equalizer = null;

        if (_audioReader is not null)
        {
            _audioReader.Dispose();
            _audioReader = null;
        }
    }

    private void OnWaveOutPlaybackStopped(object? sender, StoppedEventArgs e)
    {
        if (_suppressPlaybackEnded || _disposed || _status != AudioPlaybackStatus.Playing || _waveOut?.PlaybackState != PlaybackState.Stopped)
        {
            return;
        }

        _dsp?.ResetMeters();
        SetStatus(AudioPlaybackStatus.Stopped);
        PlaybackEnded?.Invoke(this, EventArgs.Empty);
    }

    private void SetStatus(AudioPlaybackStatus status)
    {
        if (_status == status)
        {
            return;
        }

        _status = status;
        StatusChanged?.Invoke(this, status);
    }
}