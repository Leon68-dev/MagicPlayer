using RetroPlayer.Base.Services;
using RetroPlayer.Base.ViewModels;
using RetroPlayer.Devices.Devices.ReelToReel.Nota203.Services;
using RetroPlayer.Devices.Models;
using RetroPlayer.Devices.Services;

namespace RetroPlayer.Devices.Devices.ReelToReel.Nota203;

/// <summary>
/// Device module registering the Nota-203-1 Stereo reel-to-reel tape deck with its own settings storage and dimensions.
/// </summary>
public sealed class Nota203DeviceModule : IDeviceModule
{
    public DeviceDescriptor Descriptor { get; } = new(
        Id: "nota-203",
        DisplayName: "Нота-203-1 Стерео",
        Category: DeviceCategory.ReelToReel,
        RenderMode: DeviceRenderMode.Mode2D,
        WindowWidth: 1200.0,
        WindowHeight: 974.0,
        PlaylistTitle: "Playlist",
        PlaylistHeader: "TAPE PLAYLIST");

    /// <summary>
    /// Creates a Nota203ViewModel connected to the shared playback session and isolated device settings.
    /// </summary>
    public IDeckHostViewModel CreateViewModel(SharedPlaybackSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        IDeckSettingsService<Nota203Settings> settingsService = session.CreateDeviceSettingsService<Nota203Settings>(Descriptor.Id);
        return new Nota203ViewModel(session.AudioService, session.FilePickerService, settingsService, session.Context);
    }
}
