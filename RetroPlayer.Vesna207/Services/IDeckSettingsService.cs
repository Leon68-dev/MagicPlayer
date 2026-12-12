namespace RetroPlayer.Vesna207.Services;

/// <summary>
/// Persisted audio, tone, switch, and backlight settings for the Vesna-207 tape deck.
/// </summary>
public sealed class DeckSettings
{
    public float MasterVolume { get; set; } = 0.65f;
    public float Bass { get; set; } = 0.5f;
    public float Treble { get; set; } = 0.65f;
    public bool IsMono { get; set; }
    public bool IsNoiseReductionEnabled { get; set; }
    public bool IsBacklightEnabled { get; set; }
}

/// <summary>
/// Contract for loading and saving deck user settings.
/// </summary>
public interface IDeckSettingsService
{
    DeckSettings Load();
    void Save(DeckSettings settings);
}