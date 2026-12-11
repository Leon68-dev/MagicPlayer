namespace RetroPlayer.Vesna211.Services;

/// <summary>
/// Contract for selecting and validating supported audio files.
/// </summary>
public interface IFilePickerService
{
    IReadOnlyList<string> PickAudioFiles();
    bool IsSupportedAudioFile(string filePath);
}