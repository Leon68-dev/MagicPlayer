using RetroPlayer.Base.Services;
using RetroPlayer.Base.ViewModels;
using RetroPlayer.Devices.Devices.Cassette.Mayak232.Services;
using RetroPlayer.Devices.Models;
using RetroPlayer.Devices.Services;

namespace RetroPlayer.Devices.Devices.Cassette.Mayak232;

/// <summary>
/// Device module registering the Mayak-232 Stereo cassette deck with its own settings storage and dimensions.
/// </summary>
public sealed class Mayak232DeviceModule : IDeviceModule
{
    public DeviceDescriptor Descriptor { get; } = new(
        Id: "mayak-232",
        DisplayName: "Маяк-232 Стерео",
        Category: DeviceCategory.Cassette,
        RenderMode: DeviceRenderMode.Mode2D,
        WindowWidth: 1380.0,
        WindowHeight: 350.0,
        PlaylistTitle: "Playlist",
        PlaylistHeader: "TAPE PLAYLIST");

    /// <summary>
    /// Creates a Mayak232ViewModel connected to the shared playback session and isolated device settings.
    /// </summary>
    public IDeckHostViewModel CreateViewModel(SharedPlaybackSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        IDeckSettingsService<Mayak232Settings> settingsService = session.CreateDeviceSettingsService<Mayak232Settings>(Descriptor.Id);
        return new Mayak232ViewModel(session.AudioService, session.FilePickerService, settingsService, session.Context);
    }
}
