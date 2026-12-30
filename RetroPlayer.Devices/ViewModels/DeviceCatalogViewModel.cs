using System.Collections.ObjectModel;
using System.Windows.Input;
using RetroPlayer.Base.ViewModels;
using RetroPlayer.Devices.Models;
using RetroPlayer.Devices.Services;

namespace RetroPlayer.Devices.ViewModels;

/// <summary>
/// ViewModel driving device catalog filtering, active model indication, and selection confirmation.
/// </summary>
public sealed class DeviceCatalogViewModel : ObservableObject
{
    private readonly IDeviceCatalog _catalog;
    private readonly string _activeDeviceId;

    private DeviceCatalogItem? _selectedItem;
    private bool _isCategoryAll = true;
    private bool _isCategoryCassette;
    private bool _isCategoryReel;
    private bool _isModeAll = true;
    private bool _isMode2D;
    private bool _isMode3D;

    public ObservableCollection<DeviceCatalogItem> Items { get; } = new();

    public DeviceCatalogItem? SelectedItem
    {
        get => _selectedItem;
        set
        {
            if (SetProperty(ref _selectedItem, value))
            {
                CommandManager.InvalidateRequerySuggested();
            }
        }
    }

    public bool IsCategoryAll
    {
        get => _isCategoryAll;
        set
        {
            if (SetProperty(ref _isCategoryAll, value) && value)
            {
                RefreshDevices();
            }
        }
    }

    public bool IsCategoryCassette
    {
        get => _isCategoryCassette;
        set
        {
            if (SetProperty(ref _isCategoryCassette, value) && value)
            {
                RefreshDevices();
            }
        }
    }

    public bool IsCategoryReel
    {
        get => _isCategoryReel;
        set
        {
            if (SetProperty(ref _isCategoryReel, value) && value)
            {
                RefreshDevices();
            }
        }
    }

    public bool IsModeAll
    {
        get => _isModeAll;
        set
        {
            if (SetProperty(ref _isModeAll, value) && value)
            {
                RefreshDevices();
            }
        }
    }

    public bool IsMode2D
    {
        get => _isMode2D;
        set
        {
            if (SetProperty(ref _isMode2D, value) && value)
            {
                RefreshDevices();
            }
        }
    }

    public bool IsMode3D
    {
        get => _isMode3D;
        set
        {
            if (SetProperty(ref _isMode3D, value) && value)
            {
                RefreshDevices();
            }
        }
    }

    public IDeviceModule? SelectedModule { get; private set; }
    public RelayCommand SelectCommand { get; }
    public RelayCommand CancelCommand { get; }

    public event Action<bool>? RequestClose;

    public DeviceCatalogViewModel(IDeviceCatalog catalog, string activeDeviceId)
    {
        _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
        _activeDeviceId = activeDeviceId ?? string.Empty;

        SelectCommand = new RelayCommand(ConfirmSelection, CanConfirmSelection);
        CancelCommand = new RelayCommand(Cancel);

        RefreshDevices();
    }

    private void RefreshDevices()
    {
        DeviceCategory? category = _isCategoryCassette
            ? DeviceCategory.Cassette
            : _isCategoryReel ? DeviceCategory.ReelToReel : null;

        DeviceRenderMode? renderMode = _isMode2D
            ? DeviceRenderMode.Mode2D
            : _isMode3D ? DeviceRenderMode.Mode3D : null;

        Items.Clear();
        foreach (IDeviceModule module in _catalog.Filter(category, renderMode))
        {
            bool isActive = string.Equals(module.Descriptor.Id, _activeDeviceId, StringComparison.OrdinalIgnoreCase);
            Items.Add(new DeviceCatalogItem(module, isActive));
        }

        SelectedItem = Items.FirstOrDefault(item => item.IsActive) ?? Items.FirstOrDefault();
    }

    private bool CanConfirmSelection() => _selectedItem is not null;

    private void ConfirmSelection()
    {
        if (_selectedItem is null)
        {
            return;
        }

        SelectedModule = _selectedItem.Module;
        RequestClose?.Invoke(true);
    }

    private void Cancel() => RequestClose?.Invoke(false);
}