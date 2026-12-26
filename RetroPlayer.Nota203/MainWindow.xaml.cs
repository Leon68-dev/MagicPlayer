using System.Windows;
using RetroPlayer.Audio.Services;
using RetroPlayer.Base.Services;
using RetroPlayer.Nota203.Services;
using RetroPlayer.Nota203.ViewModels;

namespace RetroPlayer.Nota203;

/// <summary>
/// Interaction logic for MainWindow delegating SkiaSharp rendering and input to DeckCanvasView.
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        NAudioPlayerService audioService = new() { IsExclusiveMode = false };
        WpfFilePickerService filePicker = new();
        JsonDeckSettingsService<Nota203Settings> settingsService = new("Nota203");

        MainViewModel viewModel = new(audioService, filePicker, settingsService);
        DeckCanvas.Attach(this, viewModel, "Playlist", "TAPE PLAYLIST");
    }
}