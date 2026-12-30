using RetroPlayer.Base.ViewModels;
using RetroPlayer.Devices.Models;
using RetroPlayer.Devices.Services;

namespace RetroPlayer.Devices.ViewModels;

/// <summary>
/// Shell ViewModel coordinating the active device module, dynamic window dimensions, catalog switching, and shared session lifecycle.
/// </summary>
public sealed class MainShellViewModel : ObservableObject, IDisposable
{
    private readonly IDeviceCatalog _catalog;
    private readonly SharedPlaybackSession _session;
    private readonly IDeviceCatalogDialogService _catalogDialogService;
    private readonly IPlaylistWindowService _playlistWindowService;

    private IDeviceModule? _activeModule;
    private IDeckHostViewModel? _activeViewModel;
    private double _windowWidth = 820.0;
    private double _windowHeight = 580.0;
    private string _windowTitle = "RetroPlayer.Devices";
    private bool _isDisposed;

    public IDeviceModule? ActiveModule { get => _activeModule; private set => SetProperty(ref _activeModule, value); }
    public IDeckHostViewModel? ActiveViewModel { get => _activeViewModel; private set => SetProperty(ref _activeViewModel, value); }
    public double WindowWidth { get => _windowWidth; private set => SetProperty(ref _windowWidth, value); }
    public double WindowHeight { get => _windowHeight; private set => SetProperty(ref _windowHeight, value); }
    public string WindowTitle { get => _windowTitle; private set => SetProperty(ref _windowTitle, value); }
    public RelayCommand OpenCatalogCommand { get; }
        
    public event Action? ActiveDeviceChanging;
    public event Action<IDeviceModule, IDeckHostViewModel>? ActiveDeviceChanged;

    public MainShellViewModel(IDeviceCatalog catalog, SharedPlaybackSession session, IDeviceCatalogDialogService catalogDialogService, IPlaylistWindowService playlistWindowService)
    {
        _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
        _session = session ?? throw new ArgumentNullException(nameof(session));
        _catalogDialogService = catalogDialogService ?? throw new ArgumentNullException(nameof(catalogDialogService));
        _playlistWindowService = playlistWindowService ?? throw new ArgumentNullException(nameof(playlistWindowService));

        OpenCatalogCommand = new RelayCommand(OpenCatalog);
    }

    /// <summary>
    /// Restores the shared playback session and activates the last used or default device module.
    /// </summary>
    public void Initialize()
    {
        _session.Restore();
        IDeviceModule startupModule = _catalog.ResolveOrDefault(_session.LastDeviceId);
        ActivateModule(startupModule);
    }

    /// <summary>
    /// Switches the active host surface to the selected device module without interrupting playback.
    /// </summary>
    public void SwitchToDevice(IDeviceModule? module)
    {
        if (module is null)
        {
            return;
        }

        if (_activeModule is not null && string.Equals(_activeModule.Descriptor.Id, module.Descriptor.Id, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        ActivateModule(module);
    }

    /// <summary>
    /// Releases the active device ViewModel and saves and disposes the shared playback session.
    /// </summary>
    public void Dispose()
    {
        if (_isDisposed)
        {
            return;
        }

        _isDisposed = true;
        ActiveDeviceChanging?.Invoke();
        _activeViewModel?.Dispose();
        _activeViewModel = null;
        _session.Dispose();
    }

    private void OpenCatalog()
    {
        string activeId = _activeModule?.Descriptor.Id ?? string.Empty;
        IDeviceModule? selectedModule = _catalogDialogService.ShowCatalog(_catalog, activeId);
        SwitchToDevice(selectedModule);
    }

    private void ActivateModule(IDeviceModule module)
    {
        ActiveDeviceChanging?.Invoke();
        _activeViewModel?.Dispose();

        ActiveModule = module;
        DeviceDescriptor descriptor = module.Descriptor;
        WindowWidth = descriptor.WindowWidth;
        WindowHeight = descriptor.WindowHeight;
        WindowTitle = $"RetroPlayer • {descriptor.DisplayName}";

        _session.LastDeviceId = descriptor.Id;
        _session.Save();
        _playlistWindowService.UpdateTitle(descriptor.PlaylistTitle);

        IDeckHostViewModel nextViewModel = module.CreateViewModel(_session);
        ActiveViewModel = nextViewModel;
        ActiveDeviceChanged?.Invoke(module, nextViewModel);
    }
}