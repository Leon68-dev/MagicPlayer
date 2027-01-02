using System.Windows;
using RetroPlayer.Devices.Devices.Cassette.Mayak232;
using RetroPlayer.Devices.Devices.Cassette.Vesna207;
using RetroPlayer.Devices.Devices.Cassette.Vesna211;
using RetroPlayer.Devices.Devices.ReelToReel.Jupiter106;
using RetroPlayer.Devices.Devices.ReelToReel.Mayak205;
using RetroPlayer.Devices.Devices.ReelToReel.Nota203;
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
        ShutdownMode = ShutdownMode.OnMainWindowClose;

        IDeviceModule[] modules =
        {
            new Vesna211DeviceModule(),
            new Vesna207DeviceModule(),
            new Mayak232DeviceModule(),
            new Jupiter106DeviceModule(),
            new Mayak205DeviceModule(),
            new Nota203DeviceModule()
        };

        DeviceCatalog catalog = new(modules);
        SharedPlaybackSession session = new();
        WpfDeviceCatalogDialogService catalogDialogService = new();
        WpfPlaylistWindowService playlistWindowService = new();
        MainShellViewModel shellViewModel = new(catalog, session, catalogDialogService, playlistWindowService);

        MainWindow window = new(shellViewModel, playlistWindowService);
        MainWindow = window;
        window.Show();
    }
}