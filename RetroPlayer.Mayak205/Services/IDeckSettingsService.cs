using RetroPlayer.Elements.Models;

namespace RetroPlayer.Mayak205.Services;

/// <summary>
/// Persisted audio, speed, switch, and orientation settings for the Mayak-205 tape deck.
/// </summary>
public sealed class DeckSettings
{
    public float MasterVolume { get; set; } = 0.70f;
    public float VolumeLeft { get; set; } = 0.75f;
    public float VolumeRight { get; set; } = 0.75f;
    public float Balance { get; set; } = 0.50f;
    public float Bass { get; set; } = 0.50f;
    public float Treble { get; set; } = 0.50f;
    public int TapeSpeed { get; set; } = 9;
    public bool IsMono { get; set; }
    public bool IsNoiseReductionEnabled { get; set; }
    public bool IsMuted { get; set; }
    public DeckRotation Rotation { get; set; } = DeckRotation.Deg0;
}

/// <summary>
/// Contract for loading and saving deck user settings.
/// </summary>
public interface IDeckSettingsService
{
    DeckSettings Load();
    void Save(DeckSettings settings);
}