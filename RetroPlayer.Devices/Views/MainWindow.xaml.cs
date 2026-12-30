using System.Windows;
using RetroPlayer.Base.ViewModels;
using RetroPlayer.Base.Views;
using RetroPlayer.Devices.Models;
using RetroPlayer.Devices.ViewModels;

namespace RetroPlayer.Devices.Views;

/// <summary>
/// Minimal host window wiring MainShellViewModel to the shared rendering surface, playlist window, and device catalog dialog.
/// </summary>
public partial class MainWindow : Window
{
    private readonly MainShellViewModel _shellViewModel;
    private readonly PlaylistWindow _sharedPlaylistWindow;

    public MainWindow(MainShellViewModel shellViewModel)
    {
        _shellViewModel = shellViewModel ?? throw new ArgumentNullException(nameof(shellViewModel));
        DataContext = _shellViewModel;

        InitializeComponent();

        _sharedPlaylistWindow = new PlaylistWindow("Playlist", "PLAYLIST");

        Loaded += OnLoaded;
        DeckCanvas.RequestSwitchDeck += OnRequestSwitchDeck;
        _shellViewModel.ActiveDeviceChanging += OnActiveDeviceChanging;
        _shellViewModel.ActiveDeviceChanged += OnActiveDeviceChanged;
        _shellViewModel.RequestOpenCatalog += OnRequestOpenCatalog;

        _shellViewModel.Initialize();
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        Loaded -= OnLoaded;
        _sharedPlaylistWindow.Owner = this;
    }

    protected override void OnClosed(EventArgs e)
    {
        Loaded -= OnLoaded;
        DeckCanvas.RequestSwitchDeck -= OnRequestSwitchDeck;
        _shellViewModel.ActiveDeviceChanging -= OnActiveDeviceChanging;
        _shellViewModel.ActiveDeviceChanged -= OnActiveDeviceChanged;
        _shellViewModel.RequestOpenCatalog -= OnRequestOpenCatalog;

        _shellViewModel.Dispose();
        base.OnClosed(e);
    }

    private void OnActiveDeviceChanging() => DeckCanvas.Detach(disposeViewModel: false);

    private void OnActiveDeviceChanged(IDeviceModule module, IDeckHostViewModel viewModel)
    {
        DeviceDescriptor descriptor = module.Descriptor;
        _sharedPlaylistWindow.Title = descriptor.PlaylistTitle;
        DeckCanvas.Attach(this, viewModel, descriptor.PlaylistTitle, descriptor.PlaylistHeader, _sharedPlaylistWindow);
    }

    private void OnRequestSwitchDeck() => _shellViewModel.OpenCatalogCommand.Execute(null);

    private void OnRequestOpenCatalog(DeviceCatalogViewModel catalogViewModel)
    {
        DeviceCatalogWindow catalogWindow = new(catalogViewModel)
        {
            Owner = this
        };

        if (catalogWindow.ShowDialog() == true)
        {
            _shellViewModel.SwitchToDevice(catalogViewModel.SelectedModule);
        }
    }
}