using RetroPlayer.Base.Views;

namespace RetroPlayer.Devices.Services;

/// <summary>
/// Manages the single shared PlaylistWindow instance across device switches.
/// </summary>
public interface IPlaylistWindowService
{
    PlaylistWindow SharedWindow { get; }
    void UpdateTitle(string title);
}