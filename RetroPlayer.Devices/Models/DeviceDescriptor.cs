namespace RetroPlayer.Devices.Models;

/// <summary>
/// Immutable metadata describing a registered tape deck model and its window dimensions.
/// </summary>
public sealed record DeviceDescriptor(string Id, string DisplayName, DeviceCategory Category, DeviceRenderMode RenderMode, double WindowWidth, double WindowHeight, string PlaylistTitle = "Playlist", string PlaylistHeader = "PLAYLIST");