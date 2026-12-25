using RetroPlayer.Astra11013D.Decks;
using RetroPlayer.Astra11013D.Services;
using RetroPlayer.Audio.Abstractions;
using RetroPlayer.Base.Services;
using RetroPlayer.Base.ViewModels;
using RetroPlayer.Elements.Rendering.Abstractions;

namespace RetroPlayer.Astra11013D.ViewModels;

/// <summary>
/// Astra-110-1 ViewModel coordinating deck blueprint creation, tape speed (9/19), stereo/mono track latches, and seek sync.
/// </summary>
public sealed class MainViewModel : DeckMainViewModelBase<Astra110Settings>
{
    public double YawAngleDegrees { get; set; }

    public MainViewModel(IAudioPlayerService audioService, IFilePickerService filePickerService, IDeckSettingsService<Astra110Settings> settingsService) : base(audioService, filePickerService, settingsService)
    {
    }

    /// <summary>
    /// Instantiates the Astra-110-1 deck blueprint.
    /// </summary>
    protected override IDeckDefinition CreateDeck() => new Astra110DeckDefinition();

    /// <summary>
    /// Restores track stereo/mono latches, tape speed, and reel flange style from persisted settings.
    /// </summary>
    protected override void OnSettingsLoaded(Astra110Settings settings)
    {
        if (ActiveDeck is not Astra110DeckDefinition deck)
        {
            return;
        }

        YawAngleDegrees = settings.YawAngleDegrees;
        deck.TrackState.ApplyMonoState(settings.IsMono);
        deck.SpeedState.TapeSpeed = settings.TapeSpeed == 9 ? 9 : 19;
        deck.ReelState.CurrentStyle = settings.ReelStyle;
        
    }

    /// <summary>
    /// Saves the active tape speed and selected reel flange style into persistent settings.
    /// </summary>
    protected override void OnSavingSettings(Astra110Settings settings)
    {
        if (ActiveDeck is not Astra110DeckDefinition deck)
        {
            return;
        }

        settings.YawAngleDegrees = YawAngleDegrees;
        settings.TapeSpeed = deck.SpeedState.TapeSpeed;
        settings.ReelStyle = deck.ReelState.CurrentStyle;
    }

    /// <summary>
    /// Mirrors active rewind/fast-forward simulation onto the 5-position rotary transport dial.
    /// </summary>
    protected override void OnSeekModeChanged(DeckSeekMode seekMode)
    {
        if (ActiveDeck is Astra110DeckDefinition deck)
        {
            deck.TransportState.SeekMode = seekMode;
        }
    }

    /// <summary>
    /// Returns the reel rotation step matching the active tape speed (9 or 19 cm/s).
    /// </summary>
    protected override float GetReelRotationStep()
    {
        int speed = (ActiveDeck as Astra110DeckDefinition)?.SpeedState.TapeSpeed ?? 19;
        return speed == 9 ? 2.8f : 5.4f;
    }
}