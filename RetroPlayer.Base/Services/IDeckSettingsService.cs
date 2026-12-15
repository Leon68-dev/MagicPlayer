using RetroPlayer.Elements.Models;

namespace RetroPlayer.Base.Services;

/// <summary>
/// Base persisted audio, speed, switch, and orientation settings shared across tape decks.
/// </summary>
public class DeckSettingsBase
{
    public float MasterVolume { get; set; } = 0.70f;
    public float VolumeLeft { get; set; } = 0.75f;
    public float VolumeRight { get; set; } = 0.75f;
    public float Balance { get; set; } = 0.50f;
    public float Bass { get; set; } = 0.50f;
    public float Treble { get; set; } = 0.50f;
    public float NoiseReductionAmount { get; set; } = 0.60f;
    public int TapeSpeed { get; set; } = 9;
    public bool IsMono { get; set; }
    public bool IsNoiseReductionEnabled { get; set; }
    public bool IsMuted { get; set; }
    public bool IsPowered { get; set; } = true;
    public DeckRotation Rotation { get; set; } = DeckRotation.Deg0;
}

/// <summary>
/// Generic contract for loading and saving deck user settings.
/// </summary>
public interface IDeckSettingsService<TSettings> where TSettings : class, new()
{
    TSettings Load();
    void Save(TSettings settings);
}