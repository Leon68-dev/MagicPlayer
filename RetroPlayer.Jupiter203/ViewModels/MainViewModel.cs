using RetroPlayer.Audio.Abstractions;
using RetroPlayer.Base.Services;
using RetroPlayer.Base.ViewModels;
using RetroPlayer.Elements.Rendering.Abstractions;
using RetroPlayer.Jupiter203.Decks;
using RetroPlayer.Jupiter203.Services;
using RetroPlayer.Jupiter203.Widgets;

namespace RetroPlayer.Jupiter203.ViewModels;

/// <summary>
/// Jupiter-203 Stereo ViewModel coordinating deck creation, mains power switch, tape speed (9/19), track latches, and seek sync.
/// </summary>
public sealed class MainViewModel : DeckMainViewModelBase<Jupiter203Settings>
{
    public MainViewModel(IAudioPlayerService audioService, IFilePickerService filePickerService, IDeckSettingsService<Jupiter203Settings> settingsService) : base(audioService, filePickerService, settingsService)
    {
    }

    /// <summary>
    /// Instantiates the Jupiter-203 Stereo deck blueprint.
    /// </summary>
    protected override IDeckDefinition CreateDeck() => new Jupiter203DeckDefinition();

    /// <summary>
    /// Restores track latches, tape speed, reel style, and power dial position from persisted settings.
    /// </summary>
    protected override void OnSettingsLoaded(Jupiter203Settings settings)
    {
        if (ActiveDeck is Jupiter203DeckDefinition jupiterDeck)
        {
            jupiterDeck.TrackState.ApplyMonoState(settings.IsMono);
            jupiterDeck.ModeDialState.TapeSpeed = settings.TapeSpeed == 9 ? 9 : 19;
            jupiterDeck.ModeDialState.Position = !settings.IsPowered
                ? JupiterModeDialPosition.Off
                : (jupiterDeck.ModeDialState.TapeSpeed == 9 ? JupiterModeDialPosition.Speed9 : JupiterModeDialPosition.Speed19);
            jupiterDeck.ReelState.CurrentStyle = settings.ReelStyle;
            jupiterDeck.ModeDialState.PositionChanged += OnModeDialPositionChanged;
        }
    }

    /// <summary>
    /// Saves the selected tape speed and reel style into persistent settings.
    /// </summary>
    protected override void OnSavingSettings(Jupiter203Settings settings)
    {
        if (ActiveDeck is Jupiter203DeckDefinition jupiterDeck)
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
        if (ActiveDeck is Jupiter203DeckDefinition jupiterDeck)
        {
            jupiterDeck.TransportState.SeekMode = seekMode;
        }
    }

    /// <summary>
    /// Returns the reel rotation step matching the active tape speed (9 or 19 cm/s).
    /// </summary>
    protected override float GetReelRotationStep()
    {
        int speed = (ActiveDeck as Jupiter203DeckDefinition)?.ModeDialState.TapeSpeed ?? 19;
        return speed == 9 ? 2.8f : 5.4f;
    }

    private void OnModeDialPositionChanged(JupiterModeDialPosition position)
    {
        bool shouldBePowered = position != JupiterModeDialPosition.Off;
        if (IsPowered != shouldBePowered)
        {
            TogglePower();
        }
    }
}