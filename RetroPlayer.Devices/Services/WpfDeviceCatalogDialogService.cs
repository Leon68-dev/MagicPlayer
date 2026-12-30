using System.Windows;
using RetroPlayer.Devices.Models;
using RetroPlayer.Devices.ViewModels;
using RetroPlayer.Devices.Views;

namespace RetroPlayer.Devices.Services;

/// <summary>
/// WPF implementation presenting DeviceCatalogWindow modally over the active main window.
/// </summary>
public sealed class WpfDeviceCatalogDialogService : IDeviceCatalogDialogService
{
    /// <summary>
    /// Opens the device catalog dialog and returns the confirmed module or null when cancelled.
    /// </summary>
    public IDeviceModule? ShowCatalog(IDeviceCatalog catalog, string activeDeviceId)
    {
        ArgumentNullException.ThrowIfNull(catalog);

        DeviceCatalogViewModel catalogViewModel = new(catalog, activeDeviceId);
        DeviceCatalogWindow catalogWindow = new(catalogViewModel);

        Window? owner = Application.Current?.MainWindow;
        if (owner is not null && owner.IsLoaded)
        {
            catalogWindow.Owner = owner;
        }
        else
        {
            catalogWindow.WindowStartupLocation = WindowStartupLocation.CenterScreen;
        }

        return catalogWindow.ShowDialog() == true ? catalogViewModel.SelectedModule : null;
    }
}