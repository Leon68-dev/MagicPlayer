using System.Windows;
using RetroPlayer.Audio.Services;
using RetroPlayer.Base.Services;
using RetroPlayer.Jupiter203.Services;
using RetroPlayer.Jupiter203.ViewModels;

namespace RetroPlayer.Jupiter203;

/// <summary>
/// Interaction logic for MainWindow delegating SkiaSharp rendering and input to DeckCanvasView.
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        NAudioPlayerService audioService = new();
        WpfFilePickerService filePicker = new();
        JsonDeckSettingsService<Jupiter203Settings> settingsService = new("Jupiter203");

        MainViewModel viewModel = new(audioService, filePicker, settingsService);
        DeckCanvas.Attach(this, viewModel, "Reel-to-Reel Tape • Playlist", "TAPE PLAYLIST");
    }
}