using RetroPlayer.Base.Services;
using RetroPlayer.Elements.Models;

namespace RetroPlayer.Devices.Devices.ReelToReel.Jupiter106.Services;

/// <summary>
/// Persisted audio, speed, 5-band graphic equalizer, and orientation settings for the Jupiter MK-106S tape deck.
/// </summary>
public sealed class Jupiter106Settings : DeckSettingsBase
{
    public float Eq40Hz { get; set; } = 0.50f;
    public float Eq125Hz { get; set; } = 0.50f;
    public float Eq630Hz { get; set; } = 0.50f;
    public float Eq4kHz { get; set; } = 0.50f;
    public float Eq14kHz { get; set; } = 0.50f;
    public ReelStyle ReelStyle { get; set; } = ReelStyle.ThreeNarrowSpokes;

    public Jupiter106Settings()
    {
        TapeSpeed = 19;
    }
}
