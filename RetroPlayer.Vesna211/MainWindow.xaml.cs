using System.Windows;
using RetroPlayer.Audio.Services;
using RetroPlayer.Base.Services;
using RetroPlayer.Vesna211.Services;
using RetroPlayer.Vesna211.ViewModels;

namespace RetroPlayer.Vesna211;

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
        JsonDeckSettingsService<Vesna211Settings> settingsService = new("Vesna211");

        MainViewModel viewModel = new(audioService, filePicker, settingsService);
        DeckCanvas.Attach(this, viewModel, "Playlist", "TAPE PLAYLIST");
    }
}