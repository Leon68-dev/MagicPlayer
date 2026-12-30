namespace RetroPlayer.Devices.Models;

/// <summary>
/// Display projection representing a registered device module inside the catalog selection list.
/// </summary>
public sealed class DeviceCatalogItem
{
    public IDeviceModule Module { get; }
    public bool IsActive { get; }
    public string DisplayName => Module.Descriptor.DisplayName;
    public string CategoryLabel => Module.Descriptor.Category == DeviceCategory.Cassette ? "Cassette" : "Reel-to-Reel";
    public string RenderModeLabel => Module.Descriptor.RenderMode == DeviceRenderMode.Mode3D ? "3D" : "2D";
    public string DimensionsLabel => $"{Module.Descriptor.WindowWidth:0} × {Module.Descriptor.WindowHeight:0}";

    public DeviceCatalogItem(IDeviceModule module, bool isActive)
    {
        Module = module ?? throw new ArgumentNullException(nameof(module));
        IsActive = isActive;
    }
}