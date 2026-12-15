using Microsoft.Win32;
using System.IO;

namespace RetroPlayer.Jupiter203.Services;

/// <summary>
/// WPF implementation of IFilePickerService using OpenFileDialog.
/// </summary>
public sealed class WpfFilePickerService : IFilePickerService
{
    private static readonly HashSet<string> SupportedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".mp3", ".wav", ".flac", ".m4a", ".wma", ".aac", ".ogg"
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
            Filter = "Audio Files (*.mp3;*.wav;*.flac;*.m4a;*.wma)|*.mp3;*.wav;*.flac;*.m4a;*.wma|All Files (*.*)|*.*"
        };

        return dialog.ShowDialog() == true ? dialog.FileNames : Array.Empty<string>();
    }

    /// <summary>
    /// Checks whether the specified file has a recognized audio extension.
    /// </summary>
    public bool IsSupportedAudioFile(string filePath) => !string.IsNullOrWhiteSpace(filePath) && SupportedExtensions.Contains(Path.GetExtension(filePath));

}