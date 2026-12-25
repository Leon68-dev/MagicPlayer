using RetroPlayer.Base.Services;
using RetroPlayer.Elements.Models;

namespace RetroPlayer.Astra11013D.Services;

/// <summary>
/// Persisted audio, tape speed, reel flange style, and orientation settings for the Astra-110-1 stereo tape deck.
/// </summary>
public sealed class Astra110Settings : DeckSettingsBase
{
    public ReelStyle ReelStyle { get; set; } = ReelStyle.FourRectangularSlots;
    public double YawAngleDegrees { get; set; }


    public Astra110Settings()
    {
        TapeSpeed = 19;
    }

}