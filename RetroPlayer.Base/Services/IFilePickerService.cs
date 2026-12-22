namespace RetroPlayer.Base.Services;

/// <summary>
/// Contract for selecting and validating supported audio and playlist files.
/// </summary>
public interface IFilePickerService
{
    IReadOnlyList<string> PickAudioFiles();
    string? PickFolder();
    string? PickOpenPlaylistFile();
    string? PickSavePlaylistFile(string? defaultFileName = null);
    bool IsSupportedAudioFile(string filePath);
    bool IsSupportedPlaylistFile(string filePath);
}