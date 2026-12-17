using RetroPlayer.Base.ViewModels;

namespace RetroPlayer.Jupiter203.Widgets;

/// <summary>
/// Visual positions of the decorative left rotary selector (ВЫКЛ / 19 / 9 / У).
/// </summary>
public enum JupiterModeDialPosition
{
    Off,
    Speed19,
    Speed9,
    Amplifier
}

/// <summary>
/// Shared state for the left rotary mode selector knob controlling mains power and tape speed (ВЫКЛ / 19 / 9 / У).
/// </summary>
public sealed class JupiterModeDialState
{
    public JupiterModeDialPosition Position { get; set; } = JupiterModeDialPosition.Speed19;
    public int TapeSpeed { get; set; } = 19;

    public event Action<JupiterModeDialPosition>? PositionChanged;

    /// <summary>
    /// Updates the dial position, applies the matching tape speed when 9 or 19 is selected, and notifies subscribers.
    /// </summary>
    public void SelectPosition(JupiterModeDialPosition position)
    {
        Position = position;
        if (position == JupiterModeDialPosition.Speed19)
        {
            TapeSpeed = 19;
        }
        else if (position == JupiterModeDialPosition.Speed9)
        {
            TapeSpeed = 9;
        }

        PositionChanged?.Invoke(position);
    }
}

/// <summary>
/// Shared transport seek state allowing the right transport lever to display 3-second rewind/fast-forward before switching tracks.
/// </summary>
public sealed class JupiterTransportState
{
    public DeckSeekMode SeekMode { get; set; } = DeckSeekMode.None;
}

/// <summary>
/// Selected track mode for the mutually exclusive vertical radio-button group (1-4, 3-2, or Stereo).
/// </summary>
public enum JupiterTrackButtonMode
{
    Track14,
    Track32,
    Stereo
}

/// <summary>
/// Shared mutually exclusive state for the 1-4 / 3-2 / Stereo push buttons (only one pressed at a time).
/// </summary>
public sealed class JupiterTrackSwitchState
{
    public JupiterTrackButtonMode SelectedMode { get; set; } = JupiterTrackButtonMode.Stereo;

    public bool IsMono => SelectedMode != JupiterTrackButtonMode.Stereo;

    /// <summary>
    /// Initializes button selection to match the persisted Mono/Stereo setting on startup.
    /// </summary>
    public void ApplyMonoState(bool isMono) => SelectedMode = isMono ? JupiterTrackButtonMode.Track14 : JupiterTrackButtonMode.Stereo;
}

/// <summary>
/// Visual-only latching state for decorative buttons (Autostop and Record).
/// </summary>
public sealed class JupiterDecorativeButtonsState
{
    public bool IsAutostopLatched { get; set; }
    public bool IsRecordLatched { get; set; }
}