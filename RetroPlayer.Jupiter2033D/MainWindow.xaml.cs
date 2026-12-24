using System.Windows;
using RetroPlayer.Audio.Services;
using RetroPlayer.Base.Services;
using RetroPlayer.Jupiter2033D.Services;
using RetroPlayer.Jupiter2033D.ViewModels;

namespace RetroPlayer.Jupiter2033D;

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
        JsonDeckSettingsService<Jupiter2033DSettings> settingsService = new("Jupiter2033D");

        MainViewModel viewModel = new(audioService, filePicker, settingsService);
        DeckViewportView.Attach(this, viewModel, "Reel-to-Reel Tape • Playlist", "TAPE PLAYLIST");
    }
}