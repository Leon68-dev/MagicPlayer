namespace RetroPlayer.Base.Services;

/// <summary>
/// Contract for preventing and restoring OS screensaver, display off, and system sleep during active playback.
/// </summary>
public interface IScreenSaverInhibitor : IDisposable
{
    void SetPreventScreenSaver(bool prevent);
}