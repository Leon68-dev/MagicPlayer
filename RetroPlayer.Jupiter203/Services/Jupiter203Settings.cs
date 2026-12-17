using RetroPlayer.Base.Services;

namespace RetroPlayer.Jupiter203.Services;

/// <summary>
/// Persisted audio, speed, track switch, and orientation settings for the Jupiter-203 Stereo tape deck.
/// </summary>
public sealed class Jupiter203Settings : DeckSettingsBase
{
    public Jupiter203Settings()
    {
        TapeSpeed = 19;
    }
}