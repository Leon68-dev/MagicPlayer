using RetroPlayer.Audio.Abstractions;
using RetroPlayer.Base.Services;
using RetroPlayer.Base.ViewModels;
using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using RetroPlayer.Vesna211.Decks;
using RetroPlayer.Vesna211.Services;

namespace RetroPlayer.Devices.Devices.Cassette.Vesna211;

/// <summary>
/// Vesna-211 Stereo ViewModel coordinating dual-channel cassette playback, rotation, and immediate track switching.
/// </summary>
public sealed class Vesna211ViewModel : DeckMainViewModelBase<Vesna211Settings>
{
    protected override bool RequiresPowerForPlayback => false;

    public Vesna211ViewModel(IAudioPlayerService audioService, IFilePickerService filePickerService, IDeckSettingsService<Vesna211Settings> settingsService, SharedPlaybackContext sharedContext) : base(audioService, filePickerService, settingsService, sharedContext, ownsAudioService: false)
    {
    }

    /// <summary>
    /// Instantiates the Vesna-211 Stereo deck blueprint.
    /// </summary>
    protected override IDeckDefinition CreateDeck() => new Vesna211DeckDefinition();

    /// <summary>
    /// Keeps deck power active because Vesna-211 has no separate mains toggle switch.
    /// </summary>
    protected override void OnSettingsLoaded(Vesna211Settings settings) => IsPowered = true;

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