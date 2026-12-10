using System.Collections.Generic;

namespace MagicPlayer.Services;

public interface IFilePickerService
{
    IReadOnlyList<string> PickAudioFiles();
}