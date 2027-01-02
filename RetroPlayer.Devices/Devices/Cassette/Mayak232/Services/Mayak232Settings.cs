using RetroPlayer.Base.Services;

namespace RetroPlayer.Devices.Devices.Cassette.Mayak232.Services;

/// <summary>
/// Persisted audio, tone, tape selector, and operational settings for the Mayak-232 stereo cassette deck.
/// </summary>
public sealed class Mayak232Settings : DeckSettingsBase
{
    public int TapeTypeIndex { get; set; }
    public bool IsMemoryEnabled { get; set; }

    public Mayak232Settings()
    {
        VolumeLeft = 0.65f;
        VolumeRight = 0.65f;
        Bass = 0.50f;
        Treble = 0.50f;
    }
}
