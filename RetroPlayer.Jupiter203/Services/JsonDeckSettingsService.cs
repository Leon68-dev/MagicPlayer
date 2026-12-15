using System.IO;
using System.Text.Json;

namespace RetroPlayer.Jupiter203.Services;

/// <summary>
/// JSON file-based implementation of IDeckSettingsService storing settings in LocalApplicationData.
/// </summary>
public sealed class JsonDeckSettingsService : IDeckSettingsService
{
    private readonly string _filePath;

    public JsonDeckSettingsService()
    {
        string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Nota203");
        _filePath = Path.Combine(folder, "settings.json");
    }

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