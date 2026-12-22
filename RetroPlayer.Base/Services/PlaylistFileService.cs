using System.Globalization;
using System.IO;
using System.Text;
using System.Xml.Linq;
using RetroPlayer.Audio.Models;

namespace RetroPlayer.Base.Services;

/// <summary>
/// Represents a parsed playlist entry before audio metadata validation.
/// </summary>
public sealed record PlaylistFileEntry(string FilePath, string Title, TimeSpan Duration);

/// <summary>
/// Contract for reading and writing Winamp and standard audio playlist formats.
/// </summary>
public interface IPlaylistFileService
{
    bool IsSupportedPlaylistFile(string filePath);
    IReadOnlyList<PlaylistFileEntry> Load(string playlistFilePath);
    void Save(string playlistFilePath, IReadOnlyList<TrackItem> tracks);
}

/// <summary>
/// Handles reading and writing M3U, M3U8, PLS, XSPF, and WPL playlists using absolute track paths.
/// </summary>
public sealed class WinampPlaylistFileService : IPlaylistFileService
{
    private static readonly HashSet<string> SupportedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".m3u", ".m3u8", ".pls", ".xspf", ".wpl"
    };

    /// <summary>
    /// Checks whether the specified file has a supported playlist extension.
    /// </summary>
    public bool IsSupportedPlaylistFile(string filePath) => !string.IsNullOrWhiteSpace(filePath) && SupportedExtensions.Contains(Path.GetExtension(filePath));

    /// <summary>
    /// Parses entries from the specified playlist file.
    /// </summary>
    public IReadOnlyList<PlaylistFileEntry> Load(string playlistFilePath)
    {
        if (string.IsNullOrWhiteSpace(playlistFilePath) || !File.Exists(playlistFilePath))
        {
            return Array.Empty<PlaylistFileEntry>();
        }

        string baseDir = Path.GetDirectoryName(Path.GetFullPath(playlistFilePath)) ?? string.Empty;
        string extension = Path.GetExtension(playlistFilePath).ToLowerInvariant();

        return extension switch
        {
            ".m3u" or ".m3u8" => LoadM3u(playlistFilePath, baseDir),
            ".pls" => LoadPls(playlistFilePath, baseDir),
            ".xspf" => LoadXspf(playlistFilePath, baseDir),
            ".wpl" => LoadWpl(playlistFilePath, baseDir),
            _ => Array.Empty<PlaylistFileEntry>()
        };
    }

    /// <summary>
    /// Saves all tracks to the specified playlist file using absolute file paths.
    /// </summary>
    public void Save(string playlistFilePath, IReadOnlyList<TrackItem> tracks)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(playlistFilePath);
        ArgumentNullException.ThrowIfNull(tracks);

        string fullTarget = Path.GetFullPath(playlistFilePath);
        string? directory = Path.GetDirectoryName(fullTarget);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        string extension = Path.GetExtension(fullTarget).ToLowerInvariant();
        switch (extension)
        {
            case ".pls":
                SavePls(fullTarget, tracks);
                break;

            case ".xspf":
                SaveXspf(fullTarget, tracks);
                break;

            case ".wpl":
                SaveWpl(fullTarget, tracks);
                break;

            case ".m3u":
            case ".m3u8":
            default:
                SaveM3u(fullTarget, tracks, new UTF8Encoding(false));
                break;
        }
    }

    private static IReadOnlyList<PlaylistFileEntry> LoadM3u(string playlistFilePath, string baseDir)
    {
        List<PlaylistFileEntry> entries = new();
        string pendingTitle = string.Empty;
        TimeSpan pendingDuration = TimeSpan.Zero;

        foreach (string rawLine in File.ReadLines(playlistFilePath, Encoding.UTF8))
        {
            string line = rawLine.Trim();
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            if (line.StartsWith("#EXTINF:", StringComparison.OrdinalIgnoreCase))
            {
                TryParseExtInf(line, out pendingDuration, out pendingTitle);
                continue;
            }

            if (line.StartsWith('#'))
            {
                continue;
            }

            string resolved = ResolvePath(line, baseDir);
            if (!string.IsNullOrWhiteSpace(resolved))
            {
                entries.Add(new PlaylistFileEntry(resolved, pendingTitle, pendingDuration));
            }

            pendingTitle = string.Empty;
            pendingDuration = TimeSpan.Zero;
        }

        return entries;
    }

    private static IReadOnlyList<PlaylistFileEntry> LoadPls(string playlistFilePath, string baseDir)
    {
        Dictionary<int, string> files = new();
        Dictionary<int, string> titles = new();
        Dictionary<int, TimeSpan> durations = new();

        foreach (string rawLine in File.ReadLines(playlistFilePath, Encoding.UTF8))
        {
            string line = rawLine.Trim();
            if (string.IsNullOrWhiteSpace(line) || line.StartsWith('[') || line.StartsWith(';') || line.StartsWith('#'))
            {
                continue;
            }

            int equalsIndex = line.IndexOf('=');
            if (equalsIndex <= 0)
            {
                continue;
            }

            string key = line[..equalsIndex].Trim();
            string value = line[(equalsIndex + 1)..].Trim();

            if (TryParseIndexedKey(key, "File", out int fileIndex))
            {
                files[fileIndex] = ResolvePath(value, baseDir);
            }
            else if (TryParseIndexedKey(key, "Title", out int titleIndex))
            {
                titles[titleIndex] = value;
            }
            else if (TryParseIndexedKey(key, "Length", out int lengthIndex) && int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int seconds) && seconds > 0)
            {
                durations[lengthIndex] = TimeSpan.FromSeconds(seconds);
            }
        }

        List<PlaylistFileEntry> entries = new(files.Count);
        foreach (KeyValuePair<int, string> pair in files.OrderBy(p => p.Key))
        {
            if (string.IsNullOrWhiteSpace(pair.Value))
            {
                continue;
            }

            titles.TryGetValue(pair.Key, out string? title);
            durations.TryGetValue(pair.Key, out TimeSpan duration);
            entries.Add(new PlaylistFileEntry(pair.Value, title ?? string.Empty, duration));
        }

        return entries;
    }

    private static IReadOnlyList<PlaylistFileEntry> LoadXspf(string playlistFilePath, string baseDir)
    {
        List<PlaylistFileEntry> entries = new();
        XDocument doc = XDocument.Load(playlistFilePath);
        IEnumerable<XElement> trackElements = doc.Descendants().Where(e => e.Name.LocalName.Equals("track", StringComparison.OrdinalIgnoreCase));

        foreach (XElement trackElement in trackElements)
        {
            string? location = trackElement.Elements().FirstOrDefault(e => e.Name.LocalName.Equals("location", StringComparison.OrdinalIgnoreCase))?.Value.Trim();
            if (string.IsNullOrWhiteSpace(location))
            {
                continue;
            }

            string resolved = ResolvePath(location, baseDir);
            if (string.IsNullOrWhiteSpace(resolved))
            {
                continue;
            }

            string title = trackElement.Elements().FirstOrDefault(e => e.Name.LocalName.Equals("title", StringComparison.OrdinalIgnoreCase))?.Value.Trim() ?? string.Empty;
            TimeSpan duration = TimeSpan.Zero;
            string? durationText = trackElement.Elements().FirstOrDefault(e => e.Name.LocalName.Equals("duration", StringComparison.OrdinalIgnoreCase))?.Value.Trim();
            if (long.TryParse(durationText, NumberStyles.Integer, CultureInfo.InvariantCulture, out long ms) && ms > 0)
            {
                duration = TimeSpan.FromMilliseconds(ms);
            }

            entries.Add(new PlaylistFileEntry(resolved, title, duration));
        }

        return entries;
    }

    private static IReadOnlyList<PlaylistFileEntry> LoadWpl(string playlistFilePath, string baseDir)
    {
        List<PlaylistFileEntry> entries = new();
        XDocument doc = XDocument.Load(playlistFilePath);
        IEnumerable<XElement> mediaElements = doc.Descendants().Where(e => e.Name.LocalName.Equals("media", StringComparison.OrdinalIgnoreCase));

        foreach (XElement mediaElement in mediaElements)
        {
            string? src = mediaElement.Attribute("src")?.Value.Trim();
            if (string.IsNullOrWhiteSpace(src))
            {
                continue;
            }

            string resolved = ResolvePath(src, baseDir);
            if (!string.IsNullOrWhiteSpace(resolved))
            {
                entries.Add(new PlaylistFileEntry(resolved, string.Empty, TimeSpan.Zero));
            }
        }

        return entries;
    }

    private static void SaveM3u(string playlistFilePath, IReadOnlyList<TrackItem> tracks, Encoding encoding)
    {
        using StreamWriter writer = new(playlistFilePath, false, encoding);
        writer.WriteLine("#EXTM3U");

        foreach (TrackItem track in tracks)
        {
            int seconds = track.Duration.TotalSeconds > 0 ? (int)Math.Round(track.Duration.TotalSeconds) : -1;
            writer.WriteLine($"#EXTINF:{seconds},{track.DisplayTitle}");
            writer.WriteLine(Path.GetFullPath(track.FilePath));
        }
    }

    private static void SavePls(string playlistFilePath, IReadOnlyList<TrackItem> tracks)
    {
        using StreamWriter writer = new(playlistFilePath, false, new UTF8Encoding(false));
        writer.WriteLine("[playlist]");

        for (int i = 0; i < tracks.Count; i++)
        {
            TrackItem track = tracks[i];
            int index = i + 1;
            int seconds = track.Duration.TotalSeconds > 0 ? (int)Math.Round(track.Duration.TotalSeconds) : -1;

            writer.WriteLine($"File{index}={Path.GetFullPath(track.FilePath)}");
            writer.WriteLine($"Title{index}={track.DisplayTitle}");
            writer.WriteLine($"Length{index}={seconds}");
        }

        writer.WriteLine($"NumberOfEntries={tracks.Count}");
        writer.WriteLine("Version=2");
    }

    private static void SaveXspf(string playlistFilePath, IReadOnlyList<TrackItem> tracks)
    {
        XNamespace ns = "http://xspf.org/ns/0/";
        XElement trackList = new(ns + "trackList");

        foreach (TrackItem track in tracks)
        {
            string fullPath = Path.GetFullPath(track.FilePath);
            string location = new Uri(fullPath).AbsoluteUri;
            XElement trackNode = new(ns + "track", new XElement(ns + "location", location), new XElement(ns + "title", track.DisplayTitle));

            if (track.Duration.TotalMilliseconds > 0)
            {
                trackNode.Add(new XElement(ns + "duration", (long)Math.Round(track.Duration.TotalMilliseconds)));
            }

            trackList.Add(trackNode);
        }

        XDocument doc = new(
            new XDeclaration("1.0", "UTF-8", null),
            new XElement(ns + "playlist", new XAttribute("version", "1"), new XElement(ns + "title", Path.GetFileNameWithoutExtension(playlistFilePath)), trackList));

        doc.Save(playlistFilePath);
    }

    private static void SaveWpl(string playlistFilePath, IReadOnlyList<TrackItem> tracks)
    {
        XElement seq = new("seq");
        foreach (TrackItem track in tracks)
        {
            seq.Add(new XElement("media", new XAttribute("src", Path.GetFullPath(track.FilePath))));
        }

        XDocument doc = new(
            new XProcessingInstruction("wpl", "version=\"1.0\""),
            new XElement("smil",
                new XElement("head",
                    new XElement("meta", new XAttribute("name", "Generator"), new XAttribute("content", "RetroPlayer")),
                    new XElement("title", Path.GetFileNameWithoutExtension(playlistFilePath))),
                new XElement("body", seq)));

        doc.Save(playlistFilePath);
    }

    private static string ResolvePath(string rawPath, string baseDir)
    {
        string trimmed = rawPath.Trim().Trim('"');
        if (string.IsNullOrWhiteSpace(trimmed))
        {
            return string.Empty;
        }

        if (Uri.TryCreate(trimmed, UriKind.Absolute, out Uri? uri))
        {
            if (uri.IsFile)
            {
                return Path.GetFullPath(uri.LocalPath);
            }

            if (uri.Scheme.Equals("http", StringComparison.OrdinalIgnoreCase) || uri.Scheme.Equals("https", StringComparison.OrdinalIgnoreCase))
            {
                return string.Empty;
            }
        }

        try
        {
            return Path.IsPathRooted(trimmed) ? Path.GetFullPath(trimmed) : Path.GetFullPath(trimmed, baseDir);
        }
        catch
        {
            return string.Empty;
        }
    }

    private static bool TryParseExtInf(string line, out TimeSpan duration, out string title)
    {
        duration = TimeSpan.Zero;
        title = string.Empty;

        string payload = line["#EXTINF:".Length..].Trim();
        int commaIndex = payload.IndexOf(',');
        if (commaIndex < 0)
        {
            return false;
        }

        string durationPart = payload[..commaIndex].Trim();
        int spaceIndex = durationPart.IndexOf(' ');
        if (spaceIndex > 0)
        {
            durationPart = durationPart[..spaceIndex];
        }

        if (double.TryParse(durationPart, NumberStyles.Float, CultureInfo.InvariantCulture, out double seconds) && seconds > 0)
        {
            duration = TimeSpan.FromSeconds(seconds);
        }

        title = payload[(commaIndex + 1)..].Trim();
        return true;
    }

    private static bool TryParseIndexedKey(string key, string prefix, out int index)
    {
        index = 0;
        return key.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) && int.TryParse(key[prefix.Length..], NumberStyles.Integer, CultureInfo.InvariantCulture, out index) && index > 0;
    }
}