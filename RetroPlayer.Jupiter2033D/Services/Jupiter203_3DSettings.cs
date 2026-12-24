using RetroPlayer.Base.Services;
using RetroPlayer.Elements.Models;

namespace RetroPlayer.Jupiter2033D.Services;

/// <summary>
/// Persisted audio, tape speed, track latch, and reel style settings for the 3D Jupiter-203 Stereo deck.
/// </summary>
public sealed class Jupiter2033DSettings : DeckSettingsBase
{
    public ReelStyle ReelStyle { get; set; } = ReelStyle.ThreeRectangularSlots;
    public double YawAngleDegrees { get; set; } = 0.0;

    public Jupiter2033DSettings()
    {
        TapeSpeed = 19;
    }
}