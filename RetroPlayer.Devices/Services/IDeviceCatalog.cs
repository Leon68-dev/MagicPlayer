using RetroPlayer.Devices.Models;

namespace RetroPlayer.Devices.Services;

/// <summary>
/// Contract for querying and filtering registered tape deck modules without hardcoded switch statements.
/// </summary>
public interface IDeviceCatalog
{
    IReadOnlyList<IDeviceModule> GetAll();
    IReadOnlyList<IDeviceModule> Filter(DeviceCategory? category = null, DeviceRenderMode? renderMode = null);
    IDeviceModule? FindById(string? deviceId);
    IDeviceModule ResolveOrDefault(string? deviceId);
}