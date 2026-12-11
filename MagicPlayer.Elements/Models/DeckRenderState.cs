namespace MagicPlayer.Elements.Models;

/// <summary>
/// Immutable state snapshot passed to all deck widgets during rendering.
/// </summary>
public sealed record DeckRenderState
{
    public PlaybackStatus Status { get; init; } = PlaybackStatus.Stopped;
    public bool IsPowered { get; init; } = true;
    public bool HasTrack { get; init; }
    public bool IsPlaylistOpen { get; init; }
    public string CurrentTrackTitle { get; init; } = string.Empty;
    public string DeckDisplayName { get; init; } = string.Empty;
    public DeckRotation Rotation { get; init; } = DeckRotation.Deg180;

    public TimeSpan Position { get; init; } = TimeSpan.Zero;
    public TimeSpan Duration { get; init; } = TimeSpan.Zero;
    public float ReelAngle { get; init; }
    public float TapeProgress { get; init; }
    public int CounterValue { get; init; }

    public float VuLeft { get; init; }
    public float VuRight { get; init; }
    public bool PeakLeft { get; init; }
    public bool PeakRight { get; init; }

    public float MasterVolume { get; init; } = 0.75f;
    public float VolumeLeft { get; init; } = 0.75f;
    public float VolumeRight { get; init; } = 0.75f;
    public float Balance { get; init; } = 0.5f;
    public float Bass { get; init; } = 0.5f;
    public float Treble { get; init; } = 0.5f;
    public float NoiseReduction { get; init; }
    public bool IsNoiseReductionEnabled { get; init; }
    public bool IsMono { get; init; }
    public bool IsMuted { get; init; }

    /// <summary>
    /// Resolves a normalized control value (0..1) for the specified target.
    /// </summary>
    public float GetControlValue(DeckControlTarget target) => target switch
    {
        DeckControlTarget.MasterVolume => MasterVolume,
        DeckControlTarget.VolumeLeft => VolumeLeft,
        DeckControlTarget.VolumeRight => VolumeRight,
        DeckControlTarget.Balance => Balance,
        DeckControlTarget.Bass => Bass,
        DeckControlTarget.Treble => Treble,
        DeckControlTarget.NoiseReduction => NoiseReduction,
        _ => 0.0f
    };

    /// <summary>
    /// Resolves a continuous signal level (0..1) for the specified indicator source.
    /// </summary>
    public float GetIndicatorLevel(DeckIndicatorSource source) => source switch
    {
        DeckIndicatorSource.LeftChannel => VuLeft,
        DeckIndicatorSource.RightChannel => VuRight,
        DeckIndicatorSource.MonoMix => (VuLeft + VuRight) * 0.5f,
        DeckIndicatorSource.PeakLeft => PeakLeft ? 1.0f : 0.0f,
        DeckIndicatorSource.PeakRight => PeakRight ? 1.0f : 0.0f,
        DeckIndicatorSource.Power => IsPowered ? 1.0f : 0.0f,
        DeckIndicatorSource.PlayStatus => Status == PlaybackStatus.Playing ? 1.0f : 0.0f,
        DeckIndicatorSource.PauseStatus => Status == PlaybackStatus.Paused ? 1.0f : 0.0f,
        DeckIndicatorSource.NoiseReductionStatus => IsNoiseReductionEnabled ? 1.0f : 0.0f,
        _ => 0.0f
    };

    /// <summary>
    /// Resolves whether a binary indicator LED is currently lit.
    /// </summary>
    public bool IsIndicatorActive(DeckIndicatorSource source) => source switch
    {
        DeckIndicatorSource.PeakLeft => PeakLeft,
        DeckIndicatorSource.PeakRight => PeakRight,
        DeckIndicatorSource.Power => IsPowered,
        DeckIndicatorSource.PlayStatus => Status == PlaybackStatus.Playing,
        DeckIndicatorSource.PauseStatus => Status == PlaybackStatus.Paused,
        DeckIndicatorSource.NoiseReductionStatus => IsNoiseReductionEnabled,
        DeckIndicatorSource.LeftChannel => VuLeft > 0.85f,
        DeckIndicatorSource.RightChannel => VuRight > 0.85f,
        DeckIndicatorSource.MonoMix => (VuLeft + VuRight) * 0.5f > 0.85f,
        _ => false
    };

    /// <summary>
    /// Resolves whether a button bound to the given action should appear latched or active.
    /// </summary>
    public bool IsActionActive(DeckButtonAction action) => action switch
    {
        DeckButtonAction.Play => Status == PlaybackStatus.Playing,
        DeckButtonAction.Pause => Status == PlaybackStatus.Paused,
        DeckButtonAction.PlayPause => Status == PlaybackStatus.Playing,
        DeckButtonAction.Stop => Status == PlaybackStatus.Stopped,
        DeckButtonAction.ToggleNoiseReduction => IsNoiseReductionEnabled,
        DeckButtonAction.SetStereo => !IsMono,
        DeckButtonAction.SetMono => IsMono,
        DeckButtonAction.ToggleMute => IsMuted,
        DeckButtonAction.TogglePower => IsPowered,
        DeckButtonAction.OpenPlaylist => IsPlaylistOpen,
        _ => false
    };

}