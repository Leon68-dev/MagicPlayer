using RetroPlayer.Base.Services;
using RetroPlayer.Elements.Models;

namespace RetroPlayer.Vesna211.Services;

/// <summary>
/// Persisted audio, switch, and orientation settings for the Vesna-211 Stereo cassette deck.
/// </summary>
public sealed class Vesna211Settings : DeckSettingsBase
{
    public Vesna211Settings()
    {
        VolumeLeft = 0.5f;
        VolumeRight = 0.5f;
        Treble = 0.95f;
        Rotation = DeckRotation.Deg180;
    }
}