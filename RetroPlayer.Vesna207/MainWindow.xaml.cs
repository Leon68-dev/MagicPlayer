using System.Windows;
using RetroPlayer.Audio.Services;
using RetroPlayer.Base.Services;
using RetroPlayer.Vesna207.Services;
using RetroPlayer.Vesna207.ViewModels;

namespace RetroPlayer.Vesna207;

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
        JsonDeckSettingsService<Vesna207Settings> settingsService = new("Vesna207");

        MainViewModel viewModel = new(audioService, filePicker, settingsService);
        DeckCanvas.Attach(this, viewModel, "Playlist", "TAPE PLAYLIST");
    }
}