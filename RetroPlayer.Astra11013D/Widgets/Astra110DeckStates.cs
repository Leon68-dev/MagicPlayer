using RetroPlayer.Base.ViewModels;

namespace RetroPlayer.Astra11013D.Widgets;

/// <summary>
/// Shared tape speed state (9 or 19 cm/s) for the Astra-110-1 speed lever switch.
/// </summary>
public sealed class Astra110SpeedState
{
    public int TapeSpeed { get; set; } = 19;

    public event Action<int>? SpeedChanged;

    /// <summary>
    /// Selects a valid tape speed (9 or 19 cm/s) and notifies listeners.
    /// </summary>
    public void SelectSpeed(int speed)
    {
        int normalized = speed == 9 ? 9 : 19;
        if (TapeSpeed == normalized)
        {
            return;
        }

        TapeSpeed = normalized;
        SpeedChanged?.Invoke(normalized);
    }

    /// <summary>
    /// Toggles between 9 cm/s and 19 cm/s tape speeds.
    /// </summary>
    public void ToggleSpeed() => SelectSpeed(TapeSpeed == 9 ? 19 : 9);
}

/// <summary>
/// Shared transport seek and stop-detent state for the large 5-position rotary transport selector.
/// </summary>
public sealed class Astra110TransportState
{
    public DeckSeekMode SeekMode { get; set; } = DeckSeekMode.None;
    public int LastStopSide { get; set; } = -1;
}

/// <summary>
/// Shared track switch state for 1-4 and 3-2 buttons (both pressed = Stereo, one unlatched = Mono).
/// </summary>
public sealed class Astra110TrackSwitchState
{
    public bool IsTrack14Pressed { get; private set; } = true;
    public bool IsTrack32Pressed { get; private set; } = true;

    public bool IsMono => !(IsTrack14Pressed && IsTrack32Pressed);

    /// <summary>
    /// Restores the button latches from a persisted Mono/Stereo flag.
    /// </summary>
    public void ApplyMonoState(bool isMono)
    {
        if (isMono)
        {
            IsTrack14Pressed = false;
            IsTrack32Pressed = true;
            return;
        }

        IsTrack14Pressed = true;
        IsTrack32Pressed = true;
    }

    /// <summary>
    /// Toggles the 1-4 track latch while ensuring at least one track button remains engaged.
    /// </summary>
    public bool ToggleTrack14()
    {
        if (!IsMono)
        {
            IsTrack14Pressed = false;
            IsTrack32Pressed = true;
        }
        else if (!IsTrack14Pressed)
        {
            IsTrack14Pressed = true;
            IsTrack32Pressed = true;
        }
        else
        {
            IsTrack14Pressed = false;
            IsTrack32Pressed = true;
        }

        return IsMono;
    }

    /// <summary>
    /// Toggles the 3-2 track latch while ensuring at least one track button remains engaged.
    /// </summary>
    public bool ToggleTrack32()
    {
        if (!IsMono)
        {
            IsTrack32Pressed = false;
            IsTrack14Pressed = true;
        }
        else if (!IsTrack32Pressed)
        {
            IsTrack32Pressed = true;
            IsTrack14Pressed = true;
        }
        else
        {
            IsTrack32Pressed = false;
            IsTrack14Pressed = true;
        }

        return IsMono;
    }
}

/// <summary>
/// Visual-only latching and fader state for decorative Astra-110-1 controls that do not alter playback audio.
/// </summary>
public sealed class Astra110DecorativeButtonsState
{
    public bool IsInputButtonLatched { get; set; }
    public bool IsSwitchButtonLatched { get; set; }
    public bool IsMonitorButtonLatched { get; set; }
    public bool IsRecordButtonLatched { get; set; }
    public float RecordLevelLeft { get; set; } = 0.50f;
    public float RecordLevelRight { get; set; } = 0.50f;
}