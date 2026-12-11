namespace MagicPlayer.Elements.Models;

/// <summary>
/// Volume and channel balance topology used by a tape deck.
/// </summary>
public enum DeckVolumeMode
{
    MasterAndBalance,
    DualChannels
}
/// <summary>
/// Physical rotation angle of the tape deck canvas.
/// </summary>
public enum DeckRotation
{
    Deg0,
    Deg90,
    Deg180,
    Deg270
}

/// <summary>
/// Current audio playback state.
/// </summary>
public enum PlaybackStatus
{
    Stopped,
    Playing,
    Paused
}

/// <summary>
/// Standard actions that any button or mechanical key in JSON can bind to.
/// </summary>
public enum DeckButtonAction
{
    None,
    Play,
    Pause,
    PlayPause,
    Stop,
    Previous,
    Next,
    Rewind,
    FastForward,
    Eject,
    OpenPlaylist,
    ResetCounter,
    TogglePower,
    ToggleNoiseReduction,
    SetStereo,
    SetMono,
    ToggleMute,
    RotateDeck,
    SwitchDeck,
    MinimizeWindow,
    CloseWindow
}

/// <summary>
/// Audio and DSP parameters that any slider or rotary knob in JSON can control.
/// </summary>
public enum DeckControlTarget
{
    None,
    MasterVolume,
    VolumeLeft,
    VolumeRight,
    Balance,
    Bass,
    Treble,
    NoiseReduction
}

/// <summary>
/// Signal or status sources for VU meters and indicator LEDs.
/// </summary>
public enum DeckIndicatorSource
{
    None,
    LeftChannel,
    RightChannel,
    MonoMix,
    PeakLeft,
    PeakRight,
    Power,
    PlayStatus,
    PauseStatus,
    NoiseReductionStatus
}

/// <summary>
/// Visual pattern for speaker grilles.
/// </summary>
public enum SpeakerGrilleStyle
{
    RoundedSlots,
    HorizontalRibs,
    DotMatrix
}

/// <summary>
/// Visual form factor for VU meters.
/// </summary>
public enum VuMeterStyle
{
    EdgewiseSlot,
    WideDial,
    LedBar
}

/// <summary>
/// Visual style for tape transport mechanical keys.
/// </summary>
public enum MechanicalKeyStyle
{
    PianoRect,
    PillRibbed
}

/// <summary>
/// Shape variants for push buttons.
/// </summary>
public enum ButtonShape
{
    Rectangle,
    Circle,
    Pill
}

/// <summary>
/// Placement of a text label relative to its control.
/// </summary>
public enum LabelPlacement
{
    None,
    Top,
    Bottom,
    Left,
    Right
}