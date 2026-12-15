namespace RetroPlayer.Nota203.Widgets;

/// <summary>
/// Shared tape speed state (9 or 19 cm/s) controlled by the Nota-203 right mechanical keys.
/// </summary>
public sealed class NotaSpeedState
{
    public int TapeSpeed { get; set; } = 9;
}

/// <summary>
/// Active simulated tape transport seek direction for the Nota-203 transport keys.
/// </summary>
public enum NotaSeekMode
{
    None,
    Rewind,
    FastForward
}

/// <summary>
/// Shared transport seek state allowing Nota-203 to display 3-second rewind/fast-forward before switching tracks.
/// </summary>
public sealed class NotaTransportState
{
    public NotaSeekMode SeekMode { get; set; } = NotaSeekMode.None;
}

/// <summary>
/// Selected channel mode for the mutually exclusive left radio-button group (1-4, 3-2, or Stereo).
/// </summary>
public enum NotaTrackButtonMode
{
    Track14,
    Track32,
    Stereo
}

/// <summary>
/// Shared mutually exclusive state for the left 1-4 / 3-2 / Stereo push buttons (only one pressed at a time).
/// </summary>
public sealed class NotaTrackSwitchState
{
    public NotaTrackButtonMode SelectedMode { get; set; } = NotaTrackButtonMode.Stereo;

    public bool IsMono => SelectedMode != NotaTrackButtonMode.Stereo;

    /// <summary>
    /// Initializes button selection to match the persisted Mono/Stereo setting on startup.
    /// </summary>
    public void ApplyMonoState(bool isMono) => SelectedMode = isMono ? NotaTrackButtonMode.Track14 : NotaTrackButtonMode.Stereo;
}

/// <summary>
/// Visual-only latching state for the four decorative input selector buttons under the VU meters.
/// </summary>
public sealed class NotaAuxButtonsState
{
    public int ActiveIndex { get; set; } = 2;
}