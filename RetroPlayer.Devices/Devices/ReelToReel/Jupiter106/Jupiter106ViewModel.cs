using RetroPlayer.Audio.Abstractions;
using RetroPlayer.Base.Services;
using RetroPlayer.Base.ViewModels;
using RetroPlayer.Elements.Rendering.Abstractions;
using RetroPlayer.Devices.Devices.ReelToReel.Jupiter106.Decks;
using RetroPlayer.Devices.Devices.ReelToReel.Jupiter106.Services;
using RetroPlayer.Devices.Devices.ReelToReel.Jupiter106.Widgets;

namespace RetroPlayer.Devices.Devices.ReelToReel.Jupiter106;

/// <summary>
/// Jupiter MK-106S ViewModel coordinating deck creation, tape speed (9.5/19), 5-band graphic EQ, mono latches, and seek sync.
/// </summary>
public sealed class Jupiter106ViewModel : DeckMainViewModelBase<Jupiter106Settings>
{
    public Jupiter106ViewModel(IAudioPlayerService audioService, IFilePickerService filePickerService, IDeckSettingsService<Jupiter106Settings> settingsService, SharedPlaybackContext sharedContext) : base(audioService, filePickerService, settingsService, sharedContext, ownsAudioService: false)
    {
    }

    /// <summary>
    /// Instantiates the Jupiter MK-106S deck blueprint.
    /// </summary>
    protected override IDeckDefinition CreateDeck() => new Jupiter106DeckDefinition();

    /// <summary>
    /// Restores mono latches, tape speed, reel style, and 5-band equalizer levels from persisted settings.
    /// </summary>
    protected override void OnSettingsLoaded(Jupiter106Settings settings)
    {
        if (ActiveDeck is not Jupiter106DeckDefinition deck)
        {
            return;
        }

        deck.MonoState.ApplyMonoState(settings.IsMono);
        deck.ModeDialState.TapeSpeed = settings.TapeSpeed == 9 ? 9 : 19;
        deck.ModeDialState.Position = deck.ModeDialState.TapeSpeed == 9 ? Jupiter106ModeDialPosition.Speed95 : Jupiter106ModeDialPosition.Speed19;
        deck.ReelState.CurrentStyle = settings.ReelStyle;

        deck.EqualizerState.Band40Hz = Math.Clamp(settings.Eq40Hz, 0.0f, 1.0f);
        deck.EqualizerState.Band125Hz = Math.Clamp(settings.Eq125Hz, 0.0f, 1.0f);
        deck.EqualizerState.Band630Hz = Math.Clamp(settings.Eq630Hz, 0.0f, 1.0f);
        deck.EqualizerState.Band4kHz = Math.Clamp(settings.Eq4kHz, 0.0f, 1.0f);
        deck.EqualizerState.Band14kHz = Math.Clamp(settings.Eq14kHz, 0.0f, 1.0f);

        if (AudioService is IGraphicEqualizerService eq)
        {
            eq.Eq40Hz = deck.EqualizerState.Band40Hz;
            eq.Eq125Hz = deck.EqualizerState.Band125Hz;
            eq.Eq630Hz = deck.EqualizerState.Band630Hz;
            eq.Eq4kHz = deck.EqualizerState.Band4kHz;
            eq.Eq14kHz = deck.EqualizerState.Band14kHz;
        }

        deck.EqualizerState.BandChanged += OnEqualizerBandChanged;
    }

    /// <summary>
    /// Saves the active tape speed, selected reel style, and 5-band graphic equalizer positions into persistent settings.
    /// </summary>
    protected override void OnSavingSettings(Jupiter106Settings settings)
    {
        if (ActiveDeck is not Jupiter106DeckDefinition deck)
        {
            return;
        }

        settings.TapeSpeed = deck.ModeDialState.TapeSpeed;
        settings.ReelStyle = deck.ReelState.CurrentStyle;
        settings.Eq40Hz = deck.EqualizerState.Band40Hz;
        settings.Eq125Hz = deck.EqualizerState.Band125Hz;
        settings.Eq630Hz = deck.EqualizerState.Band630Hz;
        settings.Eq4kHz = deck.EqualizerState.Band4kHz;
        settings.Eq14kHz = deck.EqualizerState.Band14kHz;
    }

    /// <summary>
    /// Mirrors active rewind/fast-forward simulation onto the right transport lever switch.
    /// </summary>
    protected override void OnSeekModeChanged(DeckSeekMode seekMode)
    {
        if (ActiveDeck is Jupiter106DeckDefinition deck)
        {
            deck.TransportState.SeekMode = seekMode;
        }
    }

    /// <summary>
    /// Returns the reel rotation step matching the active tape speed (9.5 or 19 cm/s).
    /// </summary>
    protected override float GetReelRotationStep()
    {
        int speed = (ActiveDeck as Jupiter106DeckDefinition)?.ModeDialState.TapeSpeed ?? 19;
        return speed == 9 ? 2.8f : 5.4f;
    }

    private void OnEqualizerBandChanged(Jupiter106EqBand band, float value)
    {
        if (AudioService is not IGraphicEqualizerService eq)
        {
            return;
        }

        switch (band)
        {
            case Jupiter106EqBand.Hz40:
                eq.Eq40Hz = value;
                break;
            case Jupiter106EqBand.Hz125:
                eq.Eq125Hz = value;
                break;
            case Jupiter106EqBand.Hz630:
                eq.Eq630Hz = value;
                break;
            case Jupiter106EqBand.Khz4:
                eq.Eq4kHz = value;
                break;
            case Jupiter106EqBand.Khz14:
                eq.Eq14kHz = value;
                break;
        }
    }
}
