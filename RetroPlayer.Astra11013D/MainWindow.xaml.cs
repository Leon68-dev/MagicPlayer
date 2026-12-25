using System.Windows;
using RetroPlayer.Astra11013D.Services;
using RetroPlayer.Astra11013D.ViewModels;
using RetroPlayer.Audio.Services;
using RetroPlayer.Base.Services;

namespace RetroPlayer.Astra11013D;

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
        JsonDeckSettingsService<Astra110Settings> settingsService = new("Astra110");

        MainViewModel viewModel = new(audioService, filePicker, settingsService);
        DeckViewportView.Attach(this, viewModel, "Reel-to-Reel Tape • Playlist", "TAPE PLAYLIST");
    }
}