using RetroPlayer.Audio.Abstractions;
using RetroPlayer.Base.Services;
using RetroPlayer.Base.ViewModels;
using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using RetroPlayer.Devices.Devices.Cassette.Mayak232.Decks;
using RetroPlayer.Devices.Devices.Cassette.Mayak232.Services;
using RetroPlayer.Devices.Devices.Cassette.Mayak232.Widgets;

namespace RetroPlayer.Devices.Devices.Cassette.Mayak232;

/// <summary>
/// Mayak-232 Stereo ViewModel coordinating dual-channel playback, mains power sync, tape type/memory state, and immediate track switching.
/// </summary>
public sealed class Mayak232ViewModel : DeckMainViewModelBase<Mayak232Settings>
{
    public Mayak232ViewModel(IAudioPlayerService audioService, IFilePickerService filePickerService, IDeckSettingsService<Mayak232Settings> settingsService, SharedPlaybackContext sharedContext)
        : base(audioService, filePickerService, settingsService, sharedContext, ownsAudioService: false)
    {
    }

    /// <summary>
    /// Instantiates the Mayak-232 Stereo deck blueprint.
    /// </summary>
    protected override IDeckDefinition CreateDeck() => new Mayak232DeckDefinition();

    /// <summary>
    /// Restores tape formulation selection, counter memory flag, and VFD power state from settings.
    /// </summary>
    protected override void OnSettingsLoaded(Mayak232Settings settings)
    {
        if (ActiveDeck is Mayak232DeckDefinition mayakDeck)
        {
            mayakDeck.AuxState.SelectedTapeType = Enum.IsDefined(typeof(Mayak232TapeType), settings.TapeTypeIndex)
                ? (Mayak232TapeType)settings.TapeTypeIndex
                : Mayak232TapeType.Fe;
            mayakDeck.AuxState.IsMemoryEnabled = settings.IsMemoryEnabled;
            mayakDeck.AuxState.IsPowerOn = IsPowered;
        }
    }

    /// <summary>
    /// Saves the selected tape formulation and counter memory preference into persistent settings.
    /// </summary>
    protected override void OnSavingSettings(Mayak232Settings settings)
    {
        if (ActiveDeck is Mayak232DeckDefinition mayakDeck)
        {
            settings.TapeTypeIndex = (int)mayakDeck.AuxState.SelectedTapeType;
            settings.IsMemoryEnabled = mayakDeck.AuxState.IsMemoryEnabled;
        }
    }

    /// <summary>
    /// Returns the cassette spool rotation step per animation tick during playback.
    /// </summary>
    protected override float GetReelRotationStep() => 3.2f;

    /// <summary>
    /// Keeps AuxState.IsPowerOn synchronized with the base power flag after TogglePower actions.
    /// </summary>
    protected override void OnAfterDeckAction(DeckButtonAction action, bool isRightButton)
    {
        if (action == DeckButtonAction.TogglePower && ActiveDeck is Mayak232DeckDefinition mayakDeck)
        {
            mayakDeck.AuxState.IsPowerOn = IsPowered;
        }
    }

    /// <summary>
    /// Preserves immediate previous/next track switching on left-click for Rewind and FastForward keys.
    /// </summary>
    public override void HandleDeckAction(DeckButtonAction action, bool isRightButton)
    {
        if (!isRightButton && action == DeckButtonAction.Rewind)
        {
            PlayPreviousTrack();
            return;
        }

        if (!isRightButton && action == DeckButtonAction.FastForward)
        {
            PlayNextTrack();
            return;
        }

        base.HandleDeckAction(action, isRightButton);
    }
}
