using RetroPlayer.Base.Services;

namespace RetroPlayer.Mayak205.Services;

/// <summary>
/// Persisted audio, speed, track switch, and orientation settings for the Mayak-205 tape deck.
/// </summary>
public sealed class Mayak205Settings : DeckSettingsBase
{
    public Mayak205Settings()
    {
        TapeSpeed = 9;
    }
}