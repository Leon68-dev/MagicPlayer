using RetroPlayer.Base.ViewModels;
using RetroPlayer.Devices.Services;

namespace RetroPlayer.Devices.Models;

/// <summary>
/// Polymorphic device module contract supplying model metadata and creating its ViewModel without switch statements.
/// </summary>
public interface IDeviceModule
{
    DeviceDescriptor Descriptor { get; }
    IDeckHostViewModel CreateViewModel(SharedPlaybackSession session);
}