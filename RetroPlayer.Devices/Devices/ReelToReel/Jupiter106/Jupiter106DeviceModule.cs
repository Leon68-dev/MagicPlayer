using RetroPlayer.Audio.Abstractions;
using RetroPlayer.Base.Services;
using RetroPlayer.Base.ViewModels;
using RetroPlayer.Devices.Devices.ReelToReel.Jupiter106.Services;
using RetroPlayer.Devices.Models;
using RetroPlayer.Devices.Services;


namespace RetroPlayer.Devices.Devices.ReelToReel.Jupiter106;

/// <summary>
/// Device module registering the Jupiter MK-106S Reel-to-Reel stereo deck with its own settings storage and dimensions.
/// </summary>
public sealed class Jupiter106DeviceModule : IDeviceModule
{
    public DeviceDescriptor Descriptor { get; } = new(
        Id: "jupiter-mk106s",
        DisplayName: "Юпитер МК-106С",
        Category: DeviceCategory.ReelToReel,
        RenderMode: DeviceRenderMode.Mode2D,
        WindowWidth: 940.0,
        WindowHeight: 965.0,
        PlaylistTitle: "Playlist",
        PlaylistHeader: "TAPE PLAYLIST");

    /// <summary>
    /// Creates a Jupiter MK-106S ViewModel connected to the shared playback session and isolated device settings.
    /// </summary>
    public IDeckHostViewModel CreateViewModel(SharedPlaybackSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        IDeckSettingsService<Jupiter106Settings> settingsService = session.CreateDeviceSettingsService<Jupiter106Settings>(Descriptor.Id);
        return new Jupiter106ViewModel(session.AudioService, session.FilePickerService, settingsService, session.Context);
    }
}
