using RetroPlayer.Base.Services;
using RetroPlayer.Elements.Models;

namespace RetroPlayer.Jupiter203_3D.Services;

/// <summary>
/// Persisted audio, tape speed, track latch, and reel style settings for the 3D Jupiter-203 Stereo deck.
/// </summary>
public sealed class Jupiter203_3DSettings : DeckSettingsBase
{
    public ReelStyle ReelStyle { get; set; } = ReelStyle.ThreeRectangularSlots;
    public double YawAngleDegrees { get; set; } = 0.0;

    public Jupiter203_3DSettings()
    {
        TapeSpeed = 19;
    }
}