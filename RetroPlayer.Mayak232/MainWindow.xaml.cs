using System.Windows;
using RetroPlayer.Audio.Services;
using RetroPlayer.Base.Services;
using RetroPlayer.Mayak232.Services;
using RetroPlayer.Mayak232.ViewModels;

namespace RetroPlayer.Mayak232;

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
        JsonDeckSettingsService<Mayak232Settings> settingsService = new("Mayak232");

        MainViewModel viewModel = new(audioService, filePicker, settingsService);
        DeckCanvas.Attach(this, viewModel, "Playlist", "TAPE PLAYLIST");
    }
}