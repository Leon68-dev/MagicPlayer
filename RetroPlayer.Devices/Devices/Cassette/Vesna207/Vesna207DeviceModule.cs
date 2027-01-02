using RetroPlayer.Base.Services;
using RetroPlayer.Base.ViewModels;
using RetroPlayer.Devices.Devices.Cassette.Vesna207.Services;
using RetroPlayer.Devices.Models;
using RetroPlayer.Devices.Services;

namespace RetroPlayer.Devices.Devices.Cassette.Vesna207;

/// <summary>
/// Device module registering the Vesna-207 Stereo cassette deck with its own settings storage and dimensions.
/// </summary>
public sealed class Vesna207DeviceModule : IDeviceModule
{
    public DeviceDescriptor Descriptor { get; } = new(
        Id: "vesna-207",
        DisplayName: "Весна-207 Стерео",
        Category: DeviceCategory.Cassette,
        RenderMode: DeviceRenderMode.Mode2D,
        WindowWidth: 820.0,
        WindowHeight: 585.0,
        PlaylistTitle: "Playlist",
        PlaylistHeader: "TAPE PLAYLIST");

    /// <summary>
    /// Creates a Vesna207ViewModel connected to the shared playback session and isolated device settings.
    /// </summary>
    public IDeckHostViewModel CreateViewModel(SharedPlaybackSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        IDeckSettingsService<Vesna207Settings> settingsService = session.CreateDeviceSettingsService<Vesna207Settings>(Descriptor.Id);
        return new Vesna207ViewModel(session.AudioService, session.FilePickerService, settingsService, session.Context);
    }
}
