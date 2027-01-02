using RetroPlayer.Base.ViewModels;

namespace RetroPlayer.Devices.Devices.ReelToReel.Jupiter106.Widgets;

/// <summary>
/// Positions of the left rotary selector on the Jupiter MK-106S (9.5 / 19 / УСИЛИТЕЛЬ).
/// </summary>
public enum Jupiter106ModeDialPosition
{
    Speed95,
    Speed19,
    Amplifier
}

/// <summary>
/// Shared state for the left rotary speed and amplifier mode selector.
/// </summary>
public sealed class Jupiter106ModeDialState
{
    public Jupiter106ModeDialPosition Position { get; set; } = Jupiter106ModeDialPosition.Speed19;
    public int TapeSpeed { get; set; } = 19;

    public event Action<Jupiter106ModeDialPosition>? PositionChanged;

    /// <summary>
    /// Selects a dial position, updates the tape speed when 9.5 or 19 is chosen, and notifies listeners.
    /// </summary>
    public void SelectPosition(Jupiter106ModeDialPosition position)
    {
        Position = position;
        if (position == Jupiter106ModeDialPosition.Speed19)
        {
            TapeSpeed = 19;
        }
        else if (position == Jupiter106ModeDialPosition.Speed95)
        {
            TapeSpeed = 9;
        }

        PositionChanged?.Invoke(position);
    }
}

/// <summary>
/// Shared transport seek state allowing the right transport lever to animate rewind and fast-forward.
/// </summary>
public sealed class Jupiter106TransportState
{
    public DeckSeekMode SeekMode { get; set; } = DeckSeekMode.None;
}

/// <summary>
/// Active latch state for the MONO I, MONO II, and STEREO radio-group buttons.
/// </summary>
public enum Jupiter106MonoSelection
{
    Stereo,
    Mono1,
    Mono2
}


//// <summary>
/// Shared mutually exclusive state for the MONO I, MONO II, and STEREO push buttons.
/// </summary>
public sealed class Jupiter106MonoSwitchState
{
    public Jupiter106MonoSelection Selection { get; set; } = Jupiter106MonoSelection.Stereo;

    public bool IsMono => Selection != Jupiter106MonoSelection.Stereo;

    /// <summary>
    /// Synchronizes the visual latch state from a persisted Mono/Stereo boolean.
    /// </summary>
    public void ApplyMonoState(bool isMono) => Selection = isMono ? Jupiter106MonoSelection.Mono1 : Jupiter106MonoSelection.Stereo;
}

/// <summary>
/// Visual-only latching state for decorative MK-106S buttons that do not alter playback audio.
/// </summary>
public sealed class Jupiter106DecorativeButtonsState
{
    public bool IsRecordLatched { get; set; }
    public bool IsControlLatched { get; set; }
    public bool IsAuxButtonLatched { get; set; }
}

/// <summary>
/// Center frequencies of the Jupiter MK-106S 5-band graphic equalizer.
/// </summary>
public enum Jupiter106EqBand
{
    Hz40,
    Hz125,
    Hz630,
    Khz4,
    Khz14
}

/// <summary>
/// Shared state for the 5-band graphic equalizer sliders (40 Hz, 125 Hz, 630 Hz, 4 kHz, 14 kHz).
/// </summary>
public sealed class Jupiter106EqualizerState
{
    public float Band40Hz { get; set; } = 0.50f;
    public float Band125Hz { get; set; } = 0.50f;
    public float Band630Hz { get; set; } = 0.50f;
    public float Band4kHz { get; set; } = 0.50f;
    public float Band14kHz { get; set; } = 0.50f;

    public event Action<Jupiter106EqBand, float>? BandChanged;

    /// <summary>
    /// Gets the normalized slider position (0..1) for the specified frequency band.
    /// </summary>
    public float GetBandValue(Jupiter106EqBand band) => band switch
    {
        Jupiter106EqBand.Hz40 => Band40Hz,
        Jupiter106EqBand.Hz125 => Band125Hz,
        Jupiter106EqBand.Hz630 => Band630Hz,
        Jupiter106EqBand.Khz4 => Band4kHz,
        Jupiter106EqBand.Khz14 => Band14kHz,
        _ => 0.50f
    };

    /// <summary>
    /// Clamps and updates the normalized value for the specified frequency band and raises BandChanged.
    /// </summary>
    public void SetBandValue(Jupiter106EqBand band, float value)
    {
        float clamped = Math.Clamp(value, 0.0f, 1.0f);
        switch (band)
        {
            case Jupiter106EqBand.Hz40:
                Band40Hz = clamped;
                break;
            case Jupiter106EqBand.Hz125:
                Band125Hz = clamped;
                break;
            case Jupiter106EqBand.Hz630:
                Band630Hz = clamped;
                break;
            case Jupiter106EqBand.Khz4:
                Band4kHz = clamped;
                break;
            case Jupiter106EqBand.Khz14:
                Band14kHz = clamped;
                break;
        }

        BandChanged?.Invoke(band, clamped);
    }
}