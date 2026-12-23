using RetroPlayer.Audio.Abstractions;
using RetroPlayer.Base.Services;
using RetroPlayer.Base.ViewModels;
using RetroPlayer.Elements.Rendering.Abstractions;
using RetroPlayer.Jupiter203_3D.Decks;
using RetroPlayer.Jupiter203_3D.Services;

namespace RetroPlayer.Jupiter203_3D.ViewModels;

/// <summary>
/// 3D Jupiter-203 Stereo ViewModel coordinating deck creation, mains power dial, tape speed (9/19), track latches, and seek sync.
/// </summary>
public sealed class MainViewModel : DeckMainViewModelBase<Jupiter203_3DSettings>
{
    public double YawAngleDegrees { get; set; }

    public MainViewModel(IAudioPlayerService audioService, IFilePickerService filePickerService, IDeckSettingsService<Jupiter203_3DSettings> settingsService) : base(audioService, filePickerService, settingsService)
    {
    }

    /// <summary>
    /// Instantiates the 3D Jupiter-203 Stereo deck blueprint.
    /// </summary>
    protected override IDeckDefinition CreateDeck() => new Jupiter3DFrontDeckDefinition();

    /// <summary>
    /// Restores track latches, tape speed, reel style, power dial position, and 3D yaw angle from persisted settings.
    /// </summary>
    protected override void OnSettingsLoaded(Jupiter203_3DSettings settings)
    {
        YawAngleDegrees = settings.YawAngleDegrees;

        if (ActiveDeck is Jupiter3DFrontDeckDefinition jupiterDeck)
        {
            jupiterDeck.TrackState.ApplyMonoState(settings.IsMono);
            jupiterDeck.ModeDialState.TapeSpeed = settings.TapeSpeed == 9 ? 9 : 19;
            jupiterDeck.ModeDialState.Position = !settings.IsPowered
                ? Jupiter3DModeDialPosition.Off
                : (jupiterDeck.ModeDialState.TapeSpeed == 9 ? Jupiter3DModeDialPosition.Speed9 : Jupiter3DModeDialPosition.Speed19);
            jupiterDeck.ReelState.CurrentStyle = settings.ReelStyle;
            jupiterDeck.ModeDialState.PositionChanged += OnModeDialPositionChanged;
        }
    }

    /// <summary>
    /// Saves the selected tape speed, reel style, and 3D yaw angle into persistent settings.
    /// </summary>
    protected override void OnSavingSettings(Jupiter203_3DSettings settings)
    {
        settings.YawAngleDegrees = YawAngleDegrees;

        if (ActiveDeck is Jupiter3DFrontDeckDefinition jupiterDeck)
        {
            settings.TapeSpeed = jupiterDeck.ModeDialState.TapeSpeed;
            settings.ReelStyle = jupiterDeck.ReelState.CurrentStyle;
        }
    }

    /// <summary>
    /// Mirrors active rewind/fast-forward simulation onto the right transport lever switch.
    /// </summary>
    protected override void OnSeekModeChanged(DeckSeekMode seekMode)
    {
        if (ActiveDeck is Jupiter3DFrontDeckDefinition jupiterDeck)
        {
            jupiterDeck.TransportState.SeekMode = seekMode;
        }
    }

    /// <summary>
    /// Returns the reel rotation step matching the active tape speed (9 or 19 cm/s).
    /// </summary>
    protected override float GetReelRotationStep()
    {
        int speed = (ActiveDeck as Jupiter3DFrontDeckDefinition)?.ModeDialState.TapeSpeed ?? 19;
        return speed == 9 ? 2.8f : 5.4f;
    }

    private void OnModeDialPositionChanged(Jupiter3DModeDialPosition position)
    {
        bool shouldBePowered = position != Jupiter3DModeDialPosition.Off;
        if (IsPowered != shouldBePowered)
        {
            TogglePower();
        }
    }
}