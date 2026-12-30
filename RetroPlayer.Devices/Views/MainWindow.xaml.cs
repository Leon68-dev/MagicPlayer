using System.Windows;
using RetroPlayer.Base.ViewModels;
using RetroPlayer.Devices.Models;
using RetroPlayer.Devices.Services;
using RetroPlayer.Devices.ViewModels;

namespace RetroPlayer.Devices.Views;

/// <summary>
/// Minimal host window binding MainShellViewModel to the active rendering surface.
/// </summary>
public partial class MainWindow : Window
{
    private readonly MainShellViewModel _shellViewModel;
    private readonly IPlaylistWindowService _playlistWindowService;

    public MainWindow(MainShellViewModel shellViewModel, IPlaylistWindowService playlistWindowService)
    {
        _shellViewModel = shellViewModel ?? throw new ArgumentNullException(nameof(shellViewModel));
        _playlistWindowService = playlistWindowService ?? throw new ArgumentNullException(nameof(playlistWindowService));
        DataContext = _shellViewModel;

        InitializeComponent();

        DeckCanvas.RequestSwitchDeck += OnRequestSwitchDeck;
        _shellViewModel.ActiveDeviceChanging += OnActiveDeviceChanging;
        _shellViewModel.ActiveDeviceChanged += OnActiveDeviceChanged;

        _shellViewModel.Initialize();
    }

    protected override void OnClosed(EventArgs e)
    {
        DeckCanvas.RequestSwitchDeck -= OnRequestSwitchDeck;
        _shellViewModel.ActiveDeviceChanging -= OnActiveDeviceChanging;
        _shellViewModel.ActiveDeviceChanged -= OnActiveDeviceChanged;

        _shellViewModel.Dispose();
        base.OnClosed(e);
    }

    private void OnActiveDeviceChanging() => DeckCanvas.Detach(disposeViewModel: false);

    private void OnActiveDeviceChanged(IDeviceModule module, IDeckHostViewModel viewModel)
    {
        DeviceDescriptor descriptor = module.Descriptor;
        DeckCanvas.Attach(this, viewModel, descriptor.PlaylistTitle, descriptor.PlaylistHeader, _playlistWindowService.SharedWindow);
    }

    private void OnRequestSwitchDeck() => _shellViewModel.OpenCatalogCommand.Execute(null);
}