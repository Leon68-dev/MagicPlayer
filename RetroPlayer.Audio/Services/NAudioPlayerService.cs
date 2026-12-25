using System.Runtime.InteropServices;
using RetroPlayer.Audio.Abstractions;
using RetroPlayer.Audio.Models;

namespace RetroPlayer.Audio.Services;

/// <summary>
/// Native C++ WASAPI and double-precision DSP implementation of IAudioPlayerService.
/// </summary>
public sealed class NAudioPlayerService : IAudioPlayerService, IGraphicEqualizerService
{
    private const int ParamVolumeMode = 1;
    private const int ParamMasterVolume = 2;
    private const int ParamVolumeLeft = 3;
    private const int ParamVolumeRight = 4;
    private const int ParamBalance = 5;
    private const int ParamBass = 6;
    private const int ParamTreble = 7;
    private const int ParamNoiseReductionEnabled = 8;
    private const int ParamNoiseReductionAmount = 9;
    private const int ParamMono = 10;
    private const int ParamMuted = 11;
    private const int ParamEq40Hz = 12;
    private const int ParamEq125Hz = 13;
    private const int ParamEq630Hz = 14;
    private const int ParamEq4kHz = 15;
    private const int ParamEq14kHz = 16;
    private const int ParamExclusiveMode = 17;

    private const int TelemetryVuLeft = 1;
    private const int TelemetryVuRight = 2;
    private const int TelemetryPeakLeft = 3;
    private const int TelemetryPeakRight = 4;

    private IntPtr _handle;
    private readonly EndedNativeCallback _endedCallback;
    private readonly StatusNativeCallback _statusCallback;
    private volatile bool _disposed;

    private AudioPlaybackStatus _status = AudioPlaybackStatus.Stopped;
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
    private bool _isExclusiveMode;
    private float _eq40Hz = 0.5f;
    private float _eq125Hz = 0.5f;
    private float _eq630Hz = 0.5f;
    private float _eq4kHz = 0.5f;
    private float _eq14kHz = 0.5f;

    public event EventHandler? PlaybackEnded;
    public event EventHandler<AudioPlaybackStatus>? StatusChanged;

    public AudioPlaybackStatus Status => _status;

    public TimeSpan CurrentPosition => _disposed || _handle == IntPtr.Zero ? TimeSpan.Zero : SafeSecondsToTimeSpan(NativeMethods.GetPosition(_handle));

    public TimeSpan TotalDuration => _disposed || _handle == IntPtr.Zero ? TimeSpan.Zero : SafeSecondsToTimeSpan(NativeMethods.GetDuration(_handle));

    public AudioVolumeMode VolumeMode
    {
        get => _volumeMode;
        set
        {
            _volumeMode = value;
            SetNativeParam(ParamVolumeMode, value == AudioVolumeMode.DualChannels ? 1.0f : 0.0f);
        }
    }

    public float MasterVolume
    {
        get => _masterVolume;
        set
        {
            _masterVolume = Math.Clamp(value, 0.0f, 1.0f);
            SetNativeParam(ParamMasterVolume, _masterVolume);
        }
    }

    public float VolumeLeft
    {
        get => _volumeLeft;
        set
        {
            _volumeLeft = Math.Clamp(value, 0.0f, 1.0f);
            SetNativeParam(ParamVolumeLeft, _volumeLeft);
        }
    }

    public float VolumeRight
    {
        get => _volumeRight;
        set
        {
            _volumeRight = Math.Clamp(value, 0.0f, 1.0f);
            SetNativeParam(ParamVolumeRight, _volumeRight);
        }
    }

    public float Balance
    {
        get => _balance;
        set
        {
            _balance = Math.Clamp(value, 0.0f, 1.0f);
            SetNativeParam(ParamBalance, _balance);
        }
    }

    public float Bass
    {
        get => _bass;
        set
        {
            _bass = Math.Clamp(value, 0.0f, 1.0f);
            SetNativeParam(ParamBass, _bass);
        }
    }

    public float Treble
    {
        get => _treble;
        set
        {
            _treble = Math.Clamp(value, 0.0f, 1.0f);
            SetNativeParam(ParamTreble, _treble);
        }
    }

    public bool IsNoiseReductionEnabled
    {
        get => _isNoiseReductionEnabled;
        set
        {
            _isNoiseReductionEnabled = value;
            SetNativeParam(ParamNoiseReductionEnabled, value ? 1.0f : 0.0f);
        }
    }

    public float NoiseReductionAmount
    {
        get => _noiseReductionAmount;
        set
        {
            _noiseReductionAmount = Math.Clamp(value, 0.0f, 1.0f);
            SetNativeParam(ParamNoiseReductionAmount, _noiseReductionAmount);
        }
    }

    public bool IsMono
    {
        get => _isMono;
        set
        {
            _isMono = value;
            SetNativeParam(ParamMono, value ? 1.0f : 0.0f);
        }
    }

    public bool IsMuted
    {
        get => _isMuted;
        set
        {
            _isMuted = value;
            SetNativeParam(ParamMuted, value ? 1.0f : 0.0f);
        }
    }

    public bool IsExclusiveMode
    {
        get => _isExclusiveMode;
        set
        {
            _isExclusiveMode = value;
            SetNativeParam(ParamExclusiveMode, value ? 1.0f : 0.0f);
        }
    }

    public float Eq40Hz
    {
        get => _eq40Hz;
        set
        {
            _eq40Hz = Math.Clamp(value, 0.0f, 1.0f);
            SetNativeParam(ParamEq40Hz, _eq40Hz);
        }
    }

    public float Eq125Hz
    {
        get => _eq125Hz;
        set
        {
            _eq125Hz = Math.Clamp(value, 0.0f, 1.0f);
            SetNativeParam(ParamEq125Hz, _eq125Hz);
        }
    }

    public float Eq630Hz
    {
        get => _eq630Hz;
        set
        {
            _eq630Hz = Math.Clamp(value, 0.0f, 1.0f);
            SetNativeParam(ParamEq630Hz, _eq630Hz);
        }
    }

    public float Eq4kHz
    {
        get => _eq4kHz;
        set
        {
            _eq4kHz = Math.Clamp(value, 0.0f, 1.0f);
            SetNativeParam(ParamEq4kHz, _eq4kHz);
        }
    }

    public float Eq14kHz
    {
        get => _eq14kHz;
        set
        {
            _eq14kHz = Math.Clamp(value, 0.0f, 1.0f);
            SetNativeParam(ParamEq14kHz, _eq14kHz);
        }
    }

    public float VuLeft => GetNativeTelemetry(TelemetryVuLeft);

    public float VuRight => GetNativeTelemetry(TelemetryVuRight);

    public bool PeakLeft => GetNativeTelemetry(TelemetryPeakLeft) > 0.5f;

    public bool PeakRight => GetNativeTelemetry(TelemetryPeakRight) > 0.5f;

    /// <summary>
    /// Initializes the native audio engine and registers lifecycle callbacks.
    /// </summary>
    public NAudioPlayerService()
    {
        _handle = NativeMethods.Create();
        if (_handle == IntPtr.Zero)
        {
            throw new InvalidOperationException("Failed to initialize native audio engine.");
        }

        _endedCallback = OnNativePlaybackEnded;
        _statusCallback = OnNativeStatusChanged;
        NativeMethods.SetCallbacks(_handle, _endedCallback, IntPtr.Zero, _statusCallback, IntPtr.Zero);
    }

    ~NAudioPlayerService()
    {
        Dispose(false);
    }

    /// <summary>
    /// Loads an audio file into the playback pipeline and prepares the DSP chain.
    /// </summary>
    public void Load(string filePath)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (string.IsNullOrWhiteSpace(filePath))
        {
            return;
        }

        NativeMethods.Open(_handle, filePath);
    }

    /// <summary>
    /// Starts or resumes audio playback.
    /// </summary>
    public void Play()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        NativeMethods.Play(_handle);
    }

    /// <summary>
    /// Pauses active playback while keeping the current tape position.
    /// </summary>
    public void Pause()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        NativeMethods.Pause(_handle);
    }

    /// <summary>
    /// Stops playback and rewinds the current track to the beginning.
    /// </summary>
    public void Stop()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        NativeMethods.Stop(_handle);
    }

    /// <summary>
    /// Seeks to the specified playback position within the loaded track.
    /// </summary>
    public void Seek(TimeSpan position)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        double seconds = Math.Max(0.0, position.TotalSeconds);
        NativeMethods.Seek(_handle, seconds);
    }

    /// <summary>
    /// Probes the total duration of an audio file without disturbing active playback.
    /// </summary>
    public TimeSpan ReadDuration(string filePath)
    {
        if (_disposed || _handle == IntPtr.Zero || string.IsNullOrWhiteSpace(filePath))
        {
            return TimeSpan.Zero;
        }

        try
        {
            return SafeSecondsToTimeSpan(NativeMethods.ProbeDuration(_handle, filePath));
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
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    private void Dispose(bool disposing)
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        IntPtr handle = Interlocked.Exchange(ref _handle, IntPtr.Zero);
        if (handle != IntPtr.Zero)
        {
            NativeMethods.SetCallbacks(handle, null, IntPtr.Zero, null, IntPtr.Zero);
            NativeMethods.Destroy(handle);
        }

        if (disposing)
        {
            _status = AudioPlaybackStatus.Stopped;
        }
    }

    private void SetNativeParam(int paramId, float value)
    {
        if (!_disposed && _handle != IntPtr.Zero)
        {
            NativeMethods.SetParam(_handle, paramId, value);
        }
    }

    private float GetNativeTelemetry(int telemetryId)
    {
        if (_disposed || _handle == IntPtr.Zero || _status != AudioPlaybackStatus.Playing)
        {
            return 0.0f;
        }

        return NativeMethods.GetTelemetry(_handle, telemetryId);
    }

    private void OnNativePlaybackEnded(IntPtr userData)
    {
        if (_disposed)
        {
            return;
        }

        // Dispatch asynchronously so subscribers can safely call Load/Play/Stop without joining the renderer thread.
        ThreadPool.QueueUserWorkItem(_ =>
        {
            if (!_disposed)
            {
                PlaybackEnded?.Invoke(this, EventArgs.Empty);
            }
        });
    }

    private void OnNativeStatusChanged(IntPtr userData, int status)
    {
        if (_disposed)
        {
            return;
        }

        AudioPlaybackStatus nextStatus = status switch
        {
            1 => AudioPlaybackStatus.Playing,
            2 => AudioPlaybackStatus.Paused,
            _ => AudioPlaybackStatus.Stopped
        };

        if (_status == nextStatus)
        {
            return;
        }

        _status = nextStatus;
        StatusChanged?.Invoke(this, nextStatus);
    }

    private static TimeSpan SafeSecondsToTimeSpan(double seconds)
    {
        if (double.IsNaN(seconds) || double.IsInfinity(seconds) || seconds <= 0.0)
        {
            return TimeSpan.Zero;
        }

        return TimeSpan.FromSeconds(seconds);
    }

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void EndedNativeCallback(IntPtr userData);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void StatusNativeCallback(IntPtr userData, int status);

    private static class NativeMethods
    {
        private const string DllName = "RetroPlayer.Audio.Native.dll";

        [DllImport(DllName, EntryPoint = "rp_a_new", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern IntPtr Create();

        [DllImport(DllName, EntryPoint = "rp_a_del", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void Destroy(IntPtr handle);

        [DllImport(DllName, EntryPoint = "rp_a_cb", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SetCallbacks(IntPtr handle, EndedNativeCallback? endedCb, IntPtr endedUser, StatusNativeCallback? statusCb, IntPtr statusUser);

        [DllImport(DllName, EntryPoint = "rp_a_open", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, ExactSpelling = true)]
        public static extern int Open(IntPtr handle, string path);

        [DllImport(DllName, EntryPoint = "rp_a_play", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Play(IntPtr handle);

        [DllImport(DllName, EntryPoint = "rp_a_pause", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void Pause(IntPtr handle);

        [DllImport(DllName, EntryPoint = "rp_a_stop", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void Stop(IntPtr handle);

        [DllImport(DllName, EntryPoint = "rp_a_seek", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void Seek(IntPtr handle, double seconds);

        [DllImport(DllName, EntryPoint = "rp_a_pos", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern double GetPosition(IntPtr handle);

        [DllImport(DllName, EntryPoint = "rp_a_dur", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern double GetDuration(IntPtr handle);

        [DllImport(DllName, EntryPoint = "rp_a_stat", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int GetStatus(IntPtr handle);

        [DllImport(DllName, EntryPoint = "rp_a_set", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SetParam(IntPtr handle, int paramId, float value);

        [DllImport(DllName, EntryPoint = "rp_a_get", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern float GetTelemetry(IntPtr handle, int telemetryId);

        [DllImport(DllName, EntryPoint = "rp_a_probe", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, ExactSpelling = true)]
        public static extern double ProbeDuration(IntPtr handle, string path);
    }
}