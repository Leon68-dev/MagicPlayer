using System.IO;

namespace RetroPlayer.Audio.Models;

/// <summary>
/// Represents an audio track entry in the player playlist.
/// </summary>
public sealed class TrackItem
{
    public required string FilePath { get; init; }
    public string Title { get; init; } = string.Empty;
    public TimeSpan Duration { get; init; }

    public string DisplayTitle => string.IsNullOrWhiteSpace(Title) ? Path.GetFileNameWithoutExtension(FilePath) : Title;
    public string DurationFormatted => Duration.TotalHours >= 1.0 ? Duration.ToString(@"hh\:mm\:ss") : Duration.ToString(@"mm\:ss");

    /// <summary>
    /// Returns the display title of the track.
    /// </summary>
    public override string ToString() => DisplayTitle;
}