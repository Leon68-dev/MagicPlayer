using RetroPlayer.Devices.Models;

namespace RetroPlayer.Devices.Services;

/// <summary>
/// Abstraction for displaying the modal device catalog dialog and returning the selected module.
/// </summary>
public interface IDeviceCatalogDialogService
{
    IDeviceModule? ShowCatalog(IDeviceCatalog catalog, string activeDeviceId);
}