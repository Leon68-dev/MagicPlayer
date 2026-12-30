using RetroPlayer.Base.Services;

namespace RetroPlayer.Devices.Models;

/// <summary>
/// Persisted application-level settings storing the last active device and shared playlist state.
/// </summary>
public sealed class DevicesAppSettings
{
    public string LastDeviceId { get; set; } = string.Empty;
    public string CurrentPlaylistPath { get; set; } = string.Empty;
    public int CurrentTrackIndex { get; set; } = -1;
    public bool IsShuffleEnabled { get; set; }
    public PlaylistRepeatMode RepeatMode { get; set; } = PlaylistRepeatMode.All;
    public List<SavedPlaylistTrack> SavedPlaylistTracks { get; set; } = new();
}