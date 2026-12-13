namespace RetroPlayer.Mayak232.Services;

/// <summary>
/// Persisted audio, tone, tape selector, and operational settings for the Mayak-232 stereo cassette deck.
/// </summary>
public sealed class DeckSettings
{
    public float VolumeLeft { get; set; } = 0.65f;
    public float VolumeRight { get; set; } = 0.65f;
    public float Bass { get; set; } = 0.5f;
    public float Treble { get; set; } = 0.5f;
    public bool IsMono { get; set; }
    public bool IsNoiseReductionEnabled { get; set; }
    public int TapeTypeIndex { get; set; }
    public bool IsMemoryEnabled { get; set; }
}

/// <summary>
/// Contract for loading and saving Mayak-232 deck user settings.
/// </summary>
public interface IDeckSettingsService
{
    DeckSettings Load();

    void Save(DeckSettings settings);
}