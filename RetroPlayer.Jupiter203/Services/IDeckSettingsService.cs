using RetroPlayer.Elements.Models;

namespace RetroPlayer.Jupiter203.Services;

/// <summary>
/// Persisted audio, speed, switch, and orientation settings for the Nota-203-1 Stereo tape deck.
/// </summary>
public sealed class DeckSettings
{
    public float VolumeLeft { get; set; } = 0.75f;
    public float VolumeRight { get; set; } = 0.75f;
    public float Bass { get; set; } = 0.65f;
    public float Treble { get; set; } = 0.95f;
    public float NoiseReductionAmount { get; set; } = 0.60f;
    public int TapeSpeed { get; set; } = 9;
    public bool IsMono { get; set; }
    public bool IsNoiseReductionEnabled { get; set; }
    public bool IsPowered { get; set; } = true;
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