using System.IO;
using System.Text.Json;

namespace RetroPlayer.Vesna207.Services;

/// <summary>
/// JSON file-based implementation of IDeckSettingsService storing settings in LocalApplicationData.
/// </summary>
public sealed class JsonDeckSettingsService : IDeckSettingsService
{
    private readonly string _filePath;

    public JsonDeckSettingsService()
    {
        string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Vesna207");
        _filePath = Path.Combine(folder, "settings.json");
    }

    /// <summary>
    /// Loads saved Vesna-207 deck settings or returns defaults if unavailable.
    /// </summary>
    public DeckSettings Load()
    {
        try
        {
            if (!File.Exists(_filePath))
            {
                return new DeckSettings();
            }

            string json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<DeckSettings>(json) ?? new DeckSettings();
        }
        catch
        {
            return new DeckSettings();
        }
    }

    /// <summary>
    /// Saves the current Vesna-207 deck settings to disk.
    /// </summary>
    public void Save(DeckSettings settings)
    {
        try
        {
            string? directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }
        catch
        {
            // Silently ignore settings write errors to prevent interrupting application shutdown
        }
    }
}