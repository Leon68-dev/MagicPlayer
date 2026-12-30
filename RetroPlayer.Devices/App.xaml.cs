using System.Windows;
using RetroPlayer.Devices.Devices.Cassette.Vesna211;
using RetroPlayer.Devices.Models;
using RetroPlayer.Devices.Services;
using RetroPlayer.Devices.ViewModels;
using RetroPlayer.Devices.Views;

namespace RetroPlayer.Devices;

/// <summary>
/// Application composition root registering device modules and launching the shared host window.
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        IDeviceModule[] modules =
        {
            new Vesna211DeviceModule()
        };

        DeviceCatalog catalog = new(modules);
        SharedPlaybackSession session = new();
        MainShellViewModel shellViewModel = new(catalog, session);

        MainWindow window = new(shellViewModel);
        MainWindow = window;
        window.Show();
    }
}