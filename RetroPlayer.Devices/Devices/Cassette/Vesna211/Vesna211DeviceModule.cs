using RetroPlayer.Base.Services;
using RetroPlayer.Base.ViewModels;
using RetroPlayer.Devices.Models;
using RetroPlayer.Devices.Services;
using RetroPlayer.Vesna211.Services;

namespace RetroPlayer.Devices.Devices.Cassette.Vesna211;

/// <summary>
/// Device module registering the Vesna-211 Stereo 2D cassette deck with its own settings storage and dimensions.
/// </summary>
public sealed class Vesna211DeviceModule : IDeviceModule
{
    public DeviceDescriptor Descriptor { get; } = new(
        Id: "vesna-211",
        DisplayName: "Весна-211 Стерео",
        Category: DeviceCategory.Cassette,
        RenderMode: DeviceRenderMode.Mode2D,
        WindowWidth: 820.0,
        WindowHeight: 580.0,
        PlaylistTitle: "Playlist",
        PlaylistHeader: "TAPE PLAYLIST");

    /// <summary>
    /// Creates a Vesna-211 ViewModel connected to the shared playback session and isolated device settings.
    /// </summary>
    public IDeckHostViewModel CreateViewModel(SharedPlaybackSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        IDeckSettingsService<Vesna211Settings> settingsService = session.CreateDeviceSettingsService<Vesna211Settings>(Descriptor.Id);
        return new Vesna211ViewModel(session.AudioService, session.FilePickerService, settingsService, session.Context);
    }
}