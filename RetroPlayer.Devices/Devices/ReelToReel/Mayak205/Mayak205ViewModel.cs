using RetroPlayer.Audio.Abstractions;
using RetroPlayer.Base.Services;
using RetroPlayer.Base.ViewModels;
using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using RetroPlayer.Devices.Devices.ReelToReel.Mayak205.Decks;
using RetroPlayer.Devices.Devices.ReelToReel.Mayak205.Services;
using RetroPlayer.Devices.Devices.ReelToReel.Mayak205.Widgets;

namespace RetroPlayer.Devices.Devices.ReelToReel.Mayak205;

/// <summary>
/// Mayak-205 ViewModel coordinating deck creation, tape speed (4/9/19), track latches, and seek sync.
/// </summary>
public sealed class Mayak205ViewModel : DeckMainViewModelBase<Mayak205Settings>
{
    public Mayak205ViewModel(IAudioPlayerService audioService, IFilePickerService filePickerService, IDeckSettingsService<Mayak205Settings> settingsService, SharedPlaybackContext sharedContext) : base(audioService, filePickerService, settingsService, sharedContext, ownsAudioService: false)
    {
    }

    /// <summary>
    /// Instantiates the Mayak-205 deck blueprint.
    /// </summary>
    protected override IDeckDefinition CreateDeck() => new Mayak205DeckDefinition();

    /// <summary>
    /// Restores tape speed, reel style, and stereo/mono track latches from persisted settings.
    /// </summary>
    protected override void OnSettingsLoaded(Mayak205Settings settings)
    {
        IsPowered = true;

        if (ActiveDeck is Mayak205DeckDefinition mayakDeck)
        {
            mayakDeck.SpeedState.TapeSpeed = settings.TapeSpeed;
            mayakDeck.TrackState.ApplyMonoState(settings.IsMono);
            mayakDeck.ReelState.CurrentStyle = settings.ReelStyle;
        }
    }

    /// <summary>
    /// Saves the selected tape speed and reel style into persistent settings.
    /// </summary>
    protected override void OnSavingSettings(Mayak205Settings settings)
    {
        if (ActiveDeck is Mayak205DeckDefinition mayakDeck)
        {
            settings.TapeSpeed = mayakDeck.SpeedState.TapeSpeed;
            settings.ReelStyle = mayakDeck.ReelState.CurrentStyle;
        }
    }

    /// <summary>
    /// Mirrors active rewind/fast-forward simulation onto the right transport lever switch.
    /// </summary>
    protected override void OnSeekModeChanged(DeckSeekMode seekMode)
    {
        if (ActiveDeck is Mayak205DeckDefinition mayakDeck)
        {
            mayakDeck.TransportState.SeekMode = seekMode;
        }
    }

    /// <summary>
    /// Returns the reel rotation step matching the active tape speed (4, 9, or 19 cm/s).
    /// </summary>
    protected override float GetReelRotationStep()
    {
        int speed = (ActiveDeck as Mayak205DeckDefinition)?.SpeedState.TapeSpeed ?? 9;
        return speed switch
        {
            4 => 1.4f,
            19 => 5.4f,
            _ => 2.8f
        };
    }

    /// <summary>
    /// Synchronizes the 1-4 / 3-2 track latches when Stereo mode is engaged via the left headphone button.
    /// </summary>
    protected override void OnAfterDeckAction(DeckButtonAction action, bool isRightButton)
    {
        if (action == DeckButtonAction.SetStereo && ActiveDeck is Mayak205DeckDefinition mayakDeck)
        {
            mayakDeck.TrackState.EngageStereo();
        }
    }
}
