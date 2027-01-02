using RetroPlayer.Audio.Abstractions;
using RetroPlayer.Base.Services;
using RetroPlayer.Base.ViewModels;
using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using RetroPlayer.Devices.Devices.ReelToReel.Nota203.Decks;
using RetroPlayer.Devices.Devices.ReelToReel.Nota203.Services;


namespace RetroPlayer.Devices.Devices.ReelToReel.Nota203;

/// <summary>
/// Nota-203-1 Stereo ViewModel coordinating dual-channel playback, power state, tape speed (9/19), track latches, and seek sync.
/// </summary>
public sealed class Nota203ViewModel : DeckMainViewModelBase<Nota203Settings>
{
    public Nota203ViewModel(IAudioPlayerService audioService, IFilePickerService filePickerService, IDeckSettingsService<Nota203Settings> settingsService, SharedPlaybackContext sharedContext) : base(audioService, filePickerService, settingsService, sharedContext, ownsAudioService: false)
    {
    }

    /// <summary>
    /// Instantiates the Nota-203-1 Stereo deck blueprint.
    /// </summary>
    protected override IDeckDefinition CreateDeck() => new Nota203DeckDefinition();

    /// <summary>
    /// Restores tape speed (9 or 19 cm/s), reel style, and track switch latches from persisted settings.
    /// </summary>
    protected override void OnSettingsLoaded(Nota203Settings settings)
    {
        if (ActiveDeck is Nota203DeckDefinition notaDeck)
        {
            notaDeck.SpeedState.TapeSpeed = settings.TapeSpeed == 19 ? 19 : 9;
            notaDeck.TrackState.ApplyMonoState(settings.IsMono);
            notaDeck.ReelState.CurrentStyle = settings.ReelStyle;
        }
    }

    /// <summary>
    /// Saves the selected tape speed and reel style into persistent settings.
    /// </summary>
    protected override void OnSavingSettings(Nota203Settings settings)
    {
        if (ActiveDeck is Nota203DeckDefinition notaDeck)
        {
            settings.TapeSpeed = notaDeck.SpeedState.TapeSpeed;
            settings.ReelStyle = notaDeck.ReelState.CurrentStyle;
        }
    }

    /// <summary>
    /// Mirrors active rewind/fast-forward simulation onto the Nota-203 transport keys.
    /// </summary>
    protected override void OnSeekModeChanged(DeckSeekMode seekMode)
    {
        if (ActiveDeck is Nota203DeckDefinition notaDeck)
        {
            notaDeck.TransportState.SeekMode = seekMode;
        }
    }

    /// <summary>
    /// Returns the reel rotation step matching the active tape speed (9 or 19 cm/s).
    /// </summary>
    protected override float GetReelRotationStep()
    {
        int speed = (ActiveDeck as Nota203DeckDefinition)?.SpeedState.TapeSpeed ?? 9;
        return speed == 19 ? 5.4f : 2.8f;
    }
}
