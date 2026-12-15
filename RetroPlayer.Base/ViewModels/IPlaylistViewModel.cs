using System.Collections.ObjectModel;
using System.Windows.Input;
using RetroPlayer.Audio.Models;
using RetroPlayer.Elements.Models;

namespace RetroPlayer.Base.ViewModels;

/// <summary>
/// Contract consumed by the shared playlist window without coupling to a concrete ViewModel.
/// </summary>
public interface IPlaylistViewModel
{
    ObservableCollection<TrackItem> Playlist { get; }
    TrackItem? CurrentTrack { get; set; }
    DeckRenderState RenderState { get; }
    bool IsPlaylistOpen { get; set; }

    ICommand AddFilesCommand { get; }
    ICommand ClearPlaylistCommand { get; }

    void PlayTrack(TrackItem? track);
    void SeekRelative(double seconds);
}