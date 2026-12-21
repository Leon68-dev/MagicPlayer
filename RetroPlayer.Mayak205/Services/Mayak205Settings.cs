using RetroPlayer.Base.Services;
using RetroPlayer.Elements.Models;

namespace RetroPlayer.Mayak205.Services;

/// <summary>
/// Persisted audio, speed, track switch, and orientation settings for the Mayak-205 tape deck.
/// </summary>
public sealed class Mayak205Settings : DeckSettingsBase
{
    public ReelStyle ReelStyle { get; set; } = ReelStyle.SixAlternatingCircles;

    public Mayak205Settings()
    {
        TapeSpeed = 9;
    }
}