using NAudio.Dsp;
using NAudio.Wave;
using RetroPlayer.Audio.Abstractions;

namespace RetroPlayer.Audio.Services;

/// <summary>
/// Real-time 5-band graphic equalizer ISampleProvider decorator (40 Hz, 125 Hz, 630 Hz, 4 kHz, 14 kHz, +/-12 dB).
/// </summary>
public sealed class GraphicEqualizerSampleProvider : ISampleProvider, IGraphicEqualizerService
{
    private readonly ISampleProvider _source;
    private readonly object _filterLock = new();

    private BiQuadFilter _f40Left = null!;
    private BiQuadFilter _f40Right = null!;
    private BiQuadFilter _f125Left = null!;
    private BiQuadFilter _f125Right = null!;
    private BiQuadFilter _f630Left = null!;
    private BiQuadFilter _f630Right = null!;
    private BiQuadFilter _f4kLeft = null!;
    private BiQuadFilter _f4kRight = null!;
    private BiQuadFilter _f14kLeft = null!;
    private BiQuadFilter _f14kRight = null!;

    private bool _filtersDirty = true;

    private volatile float _eq40Hz = 0.5f;
    private volatile float _eq125Hz = 0.5f;
    private volatile float _eq630Hz = 0.5f;
    private volatile float _eq4kHz = 0.5f;
    private volatile float _eq14kHz = 0.5f;

    public WaveFormat WaveFormat => _source.WaveFormat;

    public float Eq40Hz { get => _eq40Hz; set { _eq40Hz = Math.Clamp(value, 0.0f, 1.0f); _filtersDirty = true; } }
    public float Eq125Hz { get => _eq125Hz; set { _eq125Hz = Math.Clamp(value, 0.0f, 1.0f); _filtersDirty = true; } }
    public float Eq630Hz { get => _eq630Hz; set { _eq630Hz = Math.Clamp(value, 0.0f, 1.0f); _filtersDirty = true; } }
    public float Eq4kHz { get => _eq4kHz; set { _eq4kHz = Math.Clamp(value, 0.0f, 1.0f); _filtersDirty = true; } }
    public float Eq14kHz { get => _eq14kHz; set { _eq14kHz = Math.Clamp(value, 0.0f, 1.0f); _filtersDirty = true; } }

    /// <summary>
    /// Initializes the 5-band graphic equalizer wrapping the upstream sample provider.
    /// </summary>
    public GraphicEqualizerSampleProvider(ISampleProvider source)
    {
        _source = source ?? throw new ArgumentNullException(nameof(source));
        RebuildFilters();
    }

    /// <summary>
    /// Reads audio samples from the source and applies active peaking EQ bands.
    /// </summary>
    public int Read(Span<float> buffer)
    {
        int samplesRead = _source.Read(buffer);
        if (samplesRead <= 0)
        {
            return samplesRead;
        }

        if (_filtersDirty)
        {
            RebuildFilters();
        }

        bool apply40 = MathF.Abs(_eq40Hz - 0.5f) > 0.01f;
        bool apply125 = MathF.Abs(_eq125Hz - 0.5f) > 0.01f;
        bool apply630 = MathF.Abs(_eq630Hz - 0.5f) > 0.01f;
        bool apply4k = MathF.Abs(_eq4kHz - 0.5f) > 0.01f;
        bool apply14k = MathF.Abs(_eq14kHz - 0.5f) > 0.01f;

        if (!apply40 && !apply125 && !apply630 && !apply4k && !apply14k)
        {
            return samplesRead;
        }

        Span<float> span = buffer[..samplesRead];
        int channels = Math.Max(1, WaveFormat.Channels);

        lock (_filterLock)
        {
            if (channels == 1)
            {
                for (int i = 0; i < span.Length; i++)
                {
                    float s = span[i];
                    if (apply40)
                        s = _f40Left.Transform(s);
                    if (apply125)
                        s = _f125Left.Transform(s);
                    if (apply630)
                        s = _f630Left.Transform(s);
                    if (apply4k)
                        s = _f4kLeft.Transform(s);
                    if (apply14k)
                        s = _f14kLeft.Transform(s);
                    span[i] = s;
                }
            }
            else
            {
                for (int i = 0; i + 1 < span.Length; i += channels)
                {
                    float l = span[i];
                    float r = span[i + 1];

                    if (apply40)
                    { l = _f40Left.Transform(l); r = _f40Right.Transform(r); }
                    if (apply125)
                    { l = _f125Left.Transform(l); r = _f125Right.Transform(r); }
                    if (apply630)
                    { l = _f630Left.Transform(l); r = _f630Right.Transform(r); }
                    if (apply4k)
                    { l = _f4kLeft.Transform(l); r = _f4kRight.Transform(r); }
                    if (apply14k)
                    { l = _f14kLeft.Transform(l); r = _f14kRight.Transform(r); }

                    span[i] = l;
                    span[i + 1] = r;
                }
            }
        }

        return samplesRead;
    }

    private void RebuildFilters()
    {
        float sr = Math.Max(8000, WaveFormat.SampleRate);
        float maxFreq = sr * 0.45f;
        const float q = 0.9f;

        float db40 = (_eq40Hz - 0.5f) * 24.0f;
        float db125 = (_eq125Hz - 0.5f) * 24.0f;
        float db630 = (_eq630Hz - 0.5f) * 24.0f;
        float db4k = (_eq4kHz - 0.5f) * 24.0f;
        float db14k = (_eq14kHz - 0.5f) * 24.0f;

        lock (_filterLock)
        {
            _f40Left = BiQuadFilter.PeakingEQ(sr, MathF.Min(40.0f, maxFreq), q, db40);
            _f40Right = BiQuadFilter.PeakingEQ(sr, MathF.Min(40.0f, maxFreq), q, db40);
            _f125Left = BiQuadFilter.PeakingEQ(sr, MathF.Min(125.0f, maxFreq), q, db125);
            _f125Right = BiQuadFilter.PeakingEQ(sr, MathF.Min(125.0f, maxFreq), q, db125);
            _f630Left = BiQuadFilter.PeakingEQ(sr, MathF.Min(630.0f, maxFreq), q, db630);
            _f630Right = BiQuadFilter.PeakingEQ(sr, MathF.Min(630.0f, maxFreq), q, db630);
            _f4kLeft = BiQuadFilter.PeakingEQ(sr, MathF.Min(4000.0f, maxFreq), q, db4k);
            _f4kRight = BiQuadFilter.PeakingEQ(sr, MathF.Min(4000.0f, maxFreq), q, db4k);
            _f14kLeft = BiQuadFilter.PeakingEQ(sr, MathF.Min(14000.0f, maxFreq), q, db14k);
            _f14kRight = BiQuadFilter.PeakingEQ(sr, MathF.Min(14000.0f, maxFreq), q, db14k);
            _filtersDirty = false;
        }
    }
}