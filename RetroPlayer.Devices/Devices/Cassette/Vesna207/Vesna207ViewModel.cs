using RetroPlayer.Audio.Abstractions;
using RetroPlayer.Base.Services;
using RetroPlayer.Base.ViewModels;
using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using RetroPlayer.Devices.Devices.Cassette.Vesna207.Decks;
using RetroPlayer.Devices.Devices.Cassette.Vesna207.Services;


namespace RetroPlayer.Devices.Devices.Cassette.Vesna207;

/// <summary>
/// Vesna-207 Stereo ViewModel coordinating Master/Tone playback, dial backlight state, and immediate track switching.
/// </summary>
public sealed class Vesna207ViewModel : DeckMainViewModelBase<Vesna207Settings>
{
    protected override bool RequiresPowerForPlayback => false;

    public Vesna207ViewModel(IAudioPlayerService audioService, IFilePickerService filePickerService, IDeckSettingsService<Vesna207Settings> settingsService, SharedPlaybackContext sharedContext) 
        : base(audioService, filePickerService, settingsService, sharedContext, ownsAudioService: false)
    {
    }

    /// <summary>
    /// Instantiates the Vesna-207 Stereo deck blueprint.
    /// </summary>
    protected override IDeckDefinition CreateDeck() => new Vesna207DeckDefinition();

    /// <summary>
    /// Restores the dial backlight preference and keeps deck power active (red power LED lit).
    /// </summary>
    protected override void OnSettingsLoaded(Vesna207Settings settings)
    {
        IsPowered = true;

        if (ActiveDeck is Vesna207DeckDefinition vesnaDeck)
        {
            vesnaDeck.AuxState.IsBacklightEnabled = settings.IsBacklightEnabled;
        }
    }

    /// <summary>
    /// Saves the dial backlight preference into persistent settings.
    /// </summary>
    protected override void OnSavingSettings(Vesna207Settings settings)
    {
        if (ActiveDeck is Vesna207DeckDefinition vesnaDeck)
        {
            settings.IsBacklightEnabled = vesnaDeck.AuxState.IsBacklightEnabled;
        }
    }

    /// <summary>
    /// Returns the cassette spool rotation step per animation tick during playback.
    /// </summary>
    protected override float GetReelRotationStep() => 3.2f;

    /// <summary>
    /// Preserves immediate previous/next track switching on left-click for Rewind and FastForward keys.
    /// </summary>
    public override void HandleDeckAction(DeckButtonAction action, bool isRightButton)
    {
        if (!isRightButton && action == DeckButtonAction.Rewind)
        {
            PlayNextTrack();
            return;
        }

        if (!isRightButton && action == DeckButtonAction.FastForward)
        {
            PlayPreviousTrack();
            return;
        }

        base.HandleDeckAction(action, isRightButton);
    }
}
