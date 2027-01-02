using RetroPlayer.Base.Services;
using RetroPlayer.Base.ViewModels;
using RetroPlayer.Devices.Devices.ReelToReel.Mayak205.Services;
using RetroPlayer.Devices.Models;
using RetroPlayer.Devices.Services;
namespace RetroPlayer.Devices.Devices.ReelToReel.Mayak205;

/// <summary>
/// Device module registering the Mayak-205 Reel-to-Reel stereo deck with its own settings storage and dimensions.
/// </summary>
public sealed class Mayak205DeviceModule : IDeviceModule
{
    public DeviceDescriptor Descriptor { get; } = new(
        Id: "mayak-205",
        DisplayName: "Маяк-205",
        Category: DeviceCategory.ReelToReel,
        RenderMode: DeviceRenderMode.Mode2D,
        WindowWidth: 1200.0,
        WindowHeight: 974.0,
        PlaylistTitle: "Playlist",
        PlaylistHeader: "TAPE PLAYLIST");

    /// <summary>
    /// Creates a Mayak205ViewModel connected to the shared playback session and isolated device settings.
    /// </summary>
    public IDeckHostViewModel CreateViewModel(SharedPlaybackSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        IDeckSettingsService<Mayak205Settings> settingsService = session.CreateDeviceSettingsService<Mayak205Settings>(Descriptor.Id);
        return new Mayak205ViewModel(session.AudioService, session.FilePickerService, settingsService, session.Context);
    }
}
