using System.Windows;
using RetroPlayer.Audio.Services;
using RetroPlayer.Base.Services;
using RetroPlayer.Jupiter203_3D.Services;
using RetroPlayer.Jupiter203_3D.ViewModels;

namespace RetroPlayer.Jupiter203_3D;

/// <summary>
/// Interaction logic for MainWindow delegating 3D Viewport3D rendering and input to Deck3DViewportView.
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        NAudioPlayerService audioService = new();
        WpfFilePickerService filePicker = new();
        JsonDeckSettingsService<Jupiter203_3DSettings> settingsService = new("Jupiter203_3D");

        MainViewModel viewModel = new(audioService, filePicker, settingsService);
        DeckViewportView.Attach(this, viewModel, "Reel-to-Reel Tape • Playlist", "TAPE PLAYLIST");
    }
}