using RetroPlayer.Devices.Models;

namespace RetroPlayer.Devices.Services;

/// <summary>
/// Registry-based catalog managing all available tape deck modules with case-insensitive lookup and filtering.
/// </summary>
public sealed class DeviceCatalog : IDeviceCatalog
{
    private readonly List<IDeviceModule> _modules = new();
    private readonly Dictionary<string, IDeviceModule> _modulesById = new(StringComparer.OrdinalIgnoreCase);

    public DeviceCatalog(IEnumerable<IDeviceModule> modules)
    {
        ArgumentNullException.ThrowIfNull(modules);

        foreach (IDeviceModule module in modules)
        {
            ArgumentNullException.ThrowIfNull(module);
            string id = module.Descriptor.Id;
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("Device module descriptor Id cannot be empty.", nameof(modules));
            }

            if (!_modulesById.TryAdd(id, module))
            {
                throw new InvalidOperationException($"Duplicate device module Id '{id}'.");
            }

            _modules.Add(module);
        }

        if (_modules.Count == 0)
        {
            throw new InvalidOperationException("DeviceCatalog requires at least one registered device module.");
        }
    }

    /// <summary>
    /// Returns all registered device modules in registration order.
    /// </summary>
    public IReadOnlyList<IDeviceModule> GetAll() => _modules;

    /// <summary>
    /// Returns device modules matching the optional category and rendering mode filters.
    /// </summary>
    public IReadOnlyList<IDeviceModule> Filter(DeviceCategory? category = null, DeviceRenderMode? renderMode = null)
    {
        IEnumerable<IDeviceModule> query = _modules;

        if (category.HasValue)
        {
            query = query.Where(m => m.Descriptor.Category == category.Value);
        }

        if (renderMode.HasValue)
        {
            query = query.Where(m => m.Descriptor.RenderMode == renderMode.Value);
        }

        return query.ToList();
    }

    /// <summary>
    /// Finds a registered device module by identifier or returns null when absent.
    /// </summary>
    public IDeviceModule? FindById(string? deviceId)
    {
        if (string.IsNullOrWhiteSpace(deviceId))
        {
            return null;
        }

        return _modulesById.GetValueOrDefault(deviceId);
    }

    /// <summary>
    /// Resolves the requested device module by identifier, falling back to the first registered module.
    /// </summary>
    public IDeviceModule ResolveOrDefault(string? deviceId) => FindById(deviceId) ?? _modules[0];
}