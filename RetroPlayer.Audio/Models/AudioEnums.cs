namespace RetroPlayer.Audio.Models;

/// <summary>
/// Current playback state of the audio engine.
/// </summary>
public enum AudioPlaybackStatus
{
    Stopped,
    Playing,
    Paused
}

/// <summary>
/// Volume and channel balance topology used by the audio processor.
/// </summary>
public enum AudioVolumeMode
{
    MasterAndBalance,
    DualChannels
}