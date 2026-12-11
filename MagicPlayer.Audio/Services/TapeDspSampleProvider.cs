using MagicPlayer.Audio.Models;
using NAudio.Dsp;
using NAudio.Wave;

namespace MagicPlayer.Audio.Services;

/// <summary>
/// Real-time ISampleProvider applying volume topology, BiQuad tone filters, noise reduction, and VU metering.
/// </summary>
public sealed class TapeDspSampleProvider : ISampleProvider
{
    private readonly ISampleProvider _source;
    private readonly object _filterLock = new();

    private BiQuadFilter _bassLeft = null!;
    private BiQuadFilter _bassRight = null!;
    private BiQuadFilter _trebleLeft = null!;
    private BiQuadFilter _trebleRight = null!;
    private BiQuadFilter _noiseLeft = null!;
    private BiQuadFilter _noiseRight = null!;

    private bool _filtersDirty = true;

    private volatile AudioVolumeMode _volumeMode = AudioVolumeMode.MasterAndBalance;
    private volatile float _masterVolume = 0.75f;
    private volatile float _volumeLeft = 0.75f;
    private volatile float _volumeRight = 0.75f;
    private volatile float _balance = 0.5f;
    private volatile float _bass = 0.5f;
    private volatile float _treble = 0.5f;
    private volatile bool _noiseReductionEnabled;
    private volatile float _noiseReductionAmount = 0.6f;
    private volatile bool _isMono;
    private volatile bool _isMuted;
    private volatile float _vuLeft;
    private volatile float _vuRight;
    private volatile float _peakHoldLeft;
    private volatile float _peakHoldRight;

    public WaveFormat WaveFormat => _source.WaveFormat;

    public AudioVolumeMode VolumeMode { get => _volumeMode; set => _volumeMode = value; }
    public float MasterVolume { get => _masterVolume; set => _masterVolume = Math.Clamp(value, 0.0f, 1.0f); }
    public float VolumeLeft { get => _volumeLeft; set => _volumeLeft = Math.Clamp(value, 0.0f, 1.0f); }
    public float VolumeRight { get => _volumeRight; set => _volumeRight = Math.Clamp(value, 0.0f, 1.0f); }
    public float Balance { get => _balance; set => _balance = Math.Clamp(value, 0.0f, 1.0f); }

    public float Bass
    {
        get => _bass;
        set
        {
            _bass = Math.Clamp(value, 0.0f, 1.0f);
            _filtersDirty = true;
        }
    }

    public float Treble
    {
        get => _treble;
        set
        {
            _treble = Math.Clamp(value, 0.0f, 1.0f);
            _filtersDirty = true;
        }
    }

    public bool IsNoiseReductionEnabled
    {
        get => _noiseReductionEnabled;
        set
        {
            _noiseReductionEnabled = value;
            _filtersDirty = true;
        }
    }

    public float NoiseReductionAmount
    {
        get => _noiseReductionAmount;
        set
        {
            _noiseReductionAmount = Math.Clamp(value, 0.0f, 1.0f);
            _filtersDirty = true;
        }
    }

    public bool IsMono { get => _isMono; set => _isMono = value; }
    public bool IsMuted { get => _isMuted; set => _isMuted = value; }

    public float VuLeft => _vuLeft;
    public float VuRight => _vuRight;
    public bool PeakLeft => _peakHoldLeft > 0.0f;
    public bool PeakRight => _peakHoldRight > 0.0f;

    /// <summary>
    /// Initializes a new DSP processor wrapping the given sample provider.
    /// </summary>
    public TapeDspSampleProvider(ISampleProvider source)
    {
        _source = source ?? throw new ArgumentNullException(nameof(source));
        RebuildFilters();
    }

    /// <summary>
    /// Resets VU meters and peak hold indicators to zero.
    /// </summary>
    public void ResetMeters()
    {
        _vuLeft = 0.0f;
        _vuRight = 0.0f;
        _peakHoldLeft = 0.0f;
        _peakHoldRight = 0.0f;
    }

    /// <summary>
    /// Reads audio samples, applies tone/noise filters and channel gain, and updates VU/peak telemetry.
    /// </summary>
    public int Read(Span<float> buffer)
    {
        int samplesRead = _source.Read(buffer);
        if (samplesRead <= 0)
        {
            ResetMeters();
            return samplesRead;
        }

        if (_filtersDirty)
        {
            RebuildFilters();
        }

        Span<float> span = buffer[..samplesRead];
        int channels = Math.Max(1, WaveFormat.Channels);
        ComputeChannelGains(out float gainL, out float gainR);

        bool applyBass = MathF.Abs(_bass - 0.5f) > 0.01f;
        bool applyTreble = MathF.Abs(_treble - 0.5f) > 0.01f;
        bool applyNoise = _noiseReductionEnabled;
        bool isMono = _isMono;

        float peakL = 0.0f;
        float peakR = 0.0f;

        lock (_filterLock)
        {
            if (channels == 1)
            {
                float monoGain = isMono ? gainL : (gainL + gainR) * 0.5f;
                for (int i = 0; i < span.Length; i++)
                {
                    float s = span[i];
                    if (applyBass)
                        s = _bassLeft.Transform(s);
                    if (applyTreble)
                        s = _trebleLeft.Transform(s);
                    if (applyNoise)
                        s = _noiseLeft.Transform(s);

                    s = Math.Clamp(s * monoGain, -1.0f, 1.0f);
                    span[i] = s;
                    float abs = MathF.Abs(s);
                    if (abs > peakL)
                        peakL = abs;
                }

                peakR = peakL;
            }
            else
            {
                for (int i = 0; i + 1 < span.Length; i += channels)
                {
                    float l = span[i];
                    float r = span[i + 1];

                    if (applyBass)
                    {
                        l = _bassLeft.Transform(l);
                        r = _bassRight.Transform(r);
                    }

                    if (applyTreble)
                    {
                        l = _trebleLeft.Transform(l);
                        r = _trebleRight.Transform(r);
                    }

                    if (applyNoise)
                    {
                        l = _noiseLeft.Transform(l);
                        r = _noiseRight.Transform(r);
                    }

                    if (isMono)
                    {
                        float mono = (l + r) * 0.5f;
                        l = mono;
                        r = mono;
                    }

                    l = Math.Clamp(l * gainL, -1.0f, 1.0f);
                    r = Math.Clamp(r * gainR, -1.0f, 1.0f);
                    span[i] = l;
                    span[i + 1] = r;

                    float absL = MathF.Abs(l);
                    float absR = MathF.Abs(r);
                    if (absL > peakL)
                        peakL = absL;
                    if (absR > peakR)
                        peakR = absR;
                }
            }
        }

        UpdateMeters(peakL, peakR, samplesRead, channels);
        return samplesRead;
    }

    private void ComputeChannelGains(out float gainL, out float gainR)
    {
        if (_isMuted)
        {
            gainL = 0.0f;
            gainR = 0.0f;
            return;
        }

        if (_volumeMode == AudioVolumeMode.DualChannels)
        {
            if (_isMono)
            {
                float monoGain = MathF.Pow(_volumeLeft, 1.5f);
                gainL = monoGain;
                gainR = monoGain;
                return;
            }

            gainL = MathF.Pow(_volumeLeft, 1.5f);
            gainR = MathF.Pow(_volumeRight, 1.5f);
            return;
        }

        float panL = _balance <= 0.5f ? 1.0f : (1.0f - _balance) * 2.0f;
        float panR = _balance >= 0.5f ? 1.0f : _balance * 2.0f;
        float master = MathF.Pow(_masterVolume, 1.5f);
        gainL = master * panL;
        gainR = master * panR;
    }

    private void UpdateMeters(float peakL, float peakR, int samplesRead, int channels)
    {
        float dt = (float)samplesRead / (Math.Max(8000, WaveFormat.SampleRate) * channels);
        float targetL = Math.Clamp(MathF.Sqrt(peakL) * 1.05f, 0.0f, 1.0f);
        float targetR = Math.Clamp(MathF.Sqrt(peakR) * 1.05f, 0.0f, 1.0f);

        float attack = 1.0f - MathF.Exp(-dt / 0.032f);
        float release = 1.0f - MathF.Exp(-dt / 0.16f);

        _vuLeft = targetL > _vuLeft ? _vuLeft + (targetL - _vuLeft) * attack : _vuLeft + (targetL - _vuLeft) * release;
        _vuRight = targetR > _vuRight ? _vuRight + (targetR - _vuRight) * attack : _vuRight + (targetR - _vuRight) * release;

        _peakHoldLeft = peakL >= 0.86f ? 0.24f : MathF.Max(0.0f, _peakHoldLeft - dt);
        _peakHoldRight = peakR >= 0.86f ? 0.24f : MathF.Max(0.0f, _peakHoldRight - dt);
    }

    private void RebuildFilters()
    {
        float sr = Math.Max(8000, WaveFormat.SampleRate);
        float bassDb = (_bass - 0.5f) * 22.0f;
        float trebleDb = (_treble - 0.5f) * 22.0f;
        float nrCutoff = 14500.0f - _noiseReductionAmount * 9500.0f;

        lock (_filterLock)
        {
            _bassLeft = BiQuadFilter.LowShelf(sr, 140.0f, 0.8f, bassDb);
            _bassRight = BiQuadFilter.LowShelf(sr, 140.0f, 0.8f, bassDb);
            _trebleLeft = BiQuadFilter.HighShelf(sr, 4500.0f, 0.8f, trebleDb);
            _trebleRight = BiQuadFilter.HighShelf(sr, 4500.0f, 0.8f, trebleDb);
            _noiseLeft = BiQuadFilter.LowPassFilter(sr, nrCutoff, 0.707f);
            _noiseRight = BiQuadFilter.LowPassFilter(sr, nrCutoff, 0.707f);
            _filtersDirty = false;
        }
    }
}