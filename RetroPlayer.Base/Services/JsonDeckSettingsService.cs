using System.IO;
using System.Text.Json;

namespace RetroPlayer.Base.Services;

/// <summary>
/// Generic JSON file-based implementation of IDeckSettingsService storing settings in LocalApplicationData.
/// </summary>
public sealed class JsonDeckSettingsService<TSettings> : IDeckSettingsService<TSettings> where TSettings : class, new()
{
    private static readonly JsonSerializerOptions SerializerOptions = new() { WriteIndented = true };
    private readonly string _filePath;

    public JsonDeckSettingsService(string appFolderName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(appFolderName);
        string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), appFolderName);
        _filePath = Path.Combine(folder, "settings.json");
    }

    /// <summary>
    /// Loads persisted deck settings from disk or returns defaults if unavailable.
    /// </summary>
    public TSettings Load()
    {
        try
        {
            if (!File.Exists(_filePath))
            {
                return new TSettings();
            }

            string json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<TSettings>(json) ?? new TSettings();
        }
        catch
        {
            return new TSettings();
        }
    }

    /// <summary>
    /// Persists deck settings to JSON on disk.
    /// </summary>
    public void Save(TSettings settings)
    {
        try
        {
            string? directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string json = JsonSerializer.Serialize(settings, SerializerOptions);
            File.WriteAllText(_filePath, json);
        }
        catch
        {
            // Silently ignore settings write errors to prevent interrupting application shutdown
        }
    }
}