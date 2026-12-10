using System.Collections.Generic;
using Microsoft.Win32;

namespace MagicPlayer.Services;

public sealed class WpfFilePickerService : IFilePickerService
{
    public IReadOnlyList<string> PickAudioFiles()
    {
        var dialog = new OpenFileDialog
        {
            Title = "Обрати аудіофайли для «Весна-211»",
            Filter = "Аудіофайли|*.mp3;*.flac;*.wav;*.m4a;*.wma;*.aac|Всі файли|*.*",
            Multiselect = true
        };
        return dialog.ShowDialog() == true ? dialog.FileNames : [];
    }
}