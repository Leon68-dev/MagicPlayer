using System.Windows;
using RetroPlayer.Audio.Services;
using RetroPlayer.Base.Services;
using RetroPlayer.Mayak205.Services;
using RetroPlayer.Mayak205.ViewModels;

namespace RetroPlayer.Mayak205;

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
        JsonDeckSettingsService<Mayak205Settings> settingsService = new("Mayak205");

        MainViewModel viewModel = new(audioService, filePicker, settingsService);
        DeckCanvas.Attach(this, viewModel, "Playlist", "TAPE PLAYLIST");
    }
}