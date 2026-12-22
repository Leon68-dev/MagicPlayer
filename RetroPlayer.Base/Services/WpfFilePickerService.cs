using Microsoft.Win32;
using System.IO;

namespace RetroPlayer.Base.Services;

/// <summary>
/// WPF implementation of IFilePickerService using OpenFileDialog, SaveFileDialog, and OpenFolderDialog.
/// </summary>
public sealed class WpfFilePickerService : IFilePickerService
{
    private static readonly HashSet<string> SupportedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".mp3", ".wav", ".flac", ".m4a", ".wma", ".aac", ".ogg"
    };

    private static readonly HashSet<string> SupportedPlaylistExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".m3u", ".m3u8", ".pls", ".xspf", ".wpl"
    };

    /// <summary>
    /// Displays a system open-file dialog and returns all selected audio file paths.
    /// </summary>
    public IReadOnlyList<string> PickAudioFiles()
    {
        OpenFileDialog dialog = new()
        {
            Title = "Select audio files for playback",
            Multiselect = true,
            Filter = "Audio Files (*.mp3;*.wav;*.flac;*.m4a;*.wma;*.aac;*.ogg)|*.mp3;*.wav;*.flac;*.m4a;*.wma;*.aac;*.ogg|All Files (*.*)|*.*"
        };

        return dialog.ShowDialog() == true ? dialog.FileNames : Array.Empty<string>();
    }

    /// <summary>
    /// Displays a folder selection dialog and returns the selected directory path.
    /// </summary>
    public string? PickFolder()
    {
        OpenFolderDialog dialog = new()
        {
            Title = "Select folder with audio files",
            Multiselect = false
        };

        return dialog.ShowDialog() == true ? dialog.FolderName : null;
    }

    /// <summary>
    /// Displays an open-file dialog for selecting a Winamp or standard playlist file.
    /// </summary>
    public string? PickOpenPlaylistFile()
    {
        OpenFileDialog dialog = new()
        {
            Title = "Open playlist",
            Multiselect = false,
            Filter = "Playlist Files (*.m3u;*.m3u8;*.pls;*.xspf;*.wpl)|*.m3u;*.m3u8;*.pls;*.xspf;*.wpl|M3U8 UTF-8 Playlist (*.m3u8)|*.m3u8|M3U Playlist (*.m3u)|*.m3u|Winamp PLS Playlist (*.pls)|*.pls|XSPF Playlist (*.xspf)|*.xspf|Windows Media Playlist (*.wpl)|*.wpl|All Files (*.*)|*.*"
        };

        return dialog.ShowDialog() == true ? dialog.FileName : null;
    }

    /// <summary>
    /// Displays a save-file dialog for exporting the current playlist.
    /// </summary>
    public string? PickSavePlaylistFile(string? defaultFileName = null)
    {
        SaveFileDialog dialog = new()
        {
            Title = "Save playlist",
            FileName = string.IsNullOrWhiteSpace(defaultFileName) ? "Playlist" : Path.GetFileNameWithoutExtension(defaultFileName),
            DefaultExt = ".m3u8",
            AddExtension = true,
            Filter = "M3U8 UTF-8 Playlist (*.m3u8)|*.m3u8|M3U Playlist (*.m3u)|*.m3u|Winamp PLS Playlist (*.pls)|*.pls|XSPF Playlist (*.xspf)|*.xspf|Windows Media Playlist (*.wpl)|*.wpl"
        };

        return dialog.ShowDialog() == true ? dialog.FileName : null;
    }

    /// <summary>
    /// Checks whether the specified file has a recognized audio extension.
    /// </summary>
    public bool IsSupportedAudioFile(string filePath) => !string.IsNullOrWhiteSpace(filePath) && SupportedExtensions.Contains(Path.GetExtension(filePath));

    /// <summary>
    /// Checks whether the specified file has a recognized playlist extension.
    /// </summary>
    public bool IsSupportedPlaylistFile(string filePath) => !string.IsNullOrWhiteSpace(filePath) && SupportedPlaylistExtensions.Contains(Path.GetExtension(filePath));
}
