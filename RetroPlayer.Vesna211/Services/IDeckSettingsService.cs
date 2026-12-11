using RetroPlayer.Elements.Models;

namespace RetroPlayer.Vesna211.Services;

/// <summary>
/// Persisted audio, switch, and orientation settings for a tape deck.
/// </summary>
public sealed class DeckSettings
{
    public float VolumeLeft { get; set; } = 0.5f;
    public float VolumeRight { get; set; } = 0.5f;
    public float Treble { get; set; } = 0.95f;
    public bool IsMono { get; set; }
    public bool IsNoiseReductionEnabled { get; set; }
    public bool IsMuted { get; set; }
    public DeckRotation Rotation { get; set; } = DeckRotation.Deg180;
}

/// <summary>
/// Contract for loading and saving deck user settings.
/// </summary>
public interface IDeckSettingsService
{
    DeckSettings Load();
    void Save(DeckSettings settings);
}