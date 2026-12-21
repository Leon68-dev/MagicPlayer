using RetroPlayer.Audio.Abstractions;
using RetroPlayer.Base.Services;
using RetroPlayer.Base.ViewModels;
using RetroPlayer.Elements.Rendering.Abstractions;
using RetroPlayer.Nota203.Decks;
using RetroPlayer.Nota203.Services;

namespace RetroPlayer.Nota203.ViewModels;

/// <summary>
/// Nota-203-1 Stereo ViewModel coordinating dual-channel playback, power state, tape speed (9/19), track latches, and seek sync.
/// </summary>
public sealed class MainViewModel : DeckMainViewModelBase<Nota203Settings>
{
    public MainViewModel(IAudioPlayerService audioService, IFilePickerService filePickerService, IDeckSettingsService<Nota203Settings> settingsService)
        : base(audioService, filePickerService, settingsService)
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