using RetroPlayer.Base.Services;
using RetroPlayer.Elements.Models;

namespace RetroPlayer.Devices.Devices.ReelToReel.Nota203.Services;

/// <summary>
/// Persisted audio, fixed tone profile, speed, switch, and orientation settings for the Nota-203-1 Stereo tape deck.
/// </summary>
public sealed class Nota203Settings : DeckSettingsBase
{
    public ReelStyle ReelStyle { get; set; } = ReelStyle.TwoRectangularSlots;

    public Nota203Settings()
    {
        Bass = 0.65f;
        Treble = 0.95f;
        NoiseReductionAmount = 0.60f;
        TapeSpeed = 19;
    }
}
