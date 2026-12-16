using RetroPlayer.Audio.Abstractions;
using RetroPlayer.Base.Services;
using RetroPlayer.Base.ViewModels;
using RetroPlayer.Elements.Rendering.Abstractions;
using RetroPlayer.Jupiter203.Decks;
using RetroPlayer.Jupiter203.Services;

namespace RetroPlayer.Jupiter203.ViewModels;

/// <summary>
/// Jupiter-203 Stereo ViewModel providing model-specific deck creation, track latch restoration, and transport seek sync.
/// </summary>
public sealed class MainViewModel : DeckMainViewModelBase<Jupiter203Settings>
{
    protected override bool RequiresPowerForPlayback => false;

    public MainViewModel(IAudioPlayerService audioService, Base.Services.IFilePickerService filePickerService, IDeckSettingsService<Jupiter203Settings> settingsService) : base(audioService, filePickerService, settingsService)
    {
    }

    /// <summary>
    /// Instantiates the Jupiter-203 Stereo deck blueprint.
    /// </summary>
    protected override IDeckDefinition CreateDeck() => new Jupiter203DeckDefinition();

    /// <summary>
    /// Restores the mutually exclusive 1-4 / 3-2 / Stereo track button state from persisted settings.
    /// </summary>
    protected override void OnSettingsLoaded(Jupiter203Settings settings)
    {
        if (ActiveDeck is Jupiter203DeckDefinition jupiterDeck)
        {
            jupiterDeck.TrackState.ApplyMonoState(settings.IsMono);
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
    /// Uses 19 cm/s reel rotation speed by default for Jupiter-203 Stereo.
    /// </summary>
    protected override float GetReelRotationStep() => 5.4f;

}