using RetroPlayer.Base.Services;

namespace RetroPlayer.Devices.Devices.Cassette.Vesna207.Services;

/// <summary>
/// Persisted audio, tone, switch, and dial backlight settings for the Vesna-207 Stereo tape deck.
/// </summary>
public sealed class Vesna207Settings : DeckSettingsBase
{
    public bool IsBacklightEnabled { get; set; }

    public Vesna207Settings()
    {
        MasterVolume = 0.65f;
        Bass = 0.50f;
        Treble = 0.65f;
    }
}
