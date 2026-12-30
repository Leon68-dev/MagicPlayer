using RetroPlayer.Audio.Models;
using RetroPlayer.Base.Services;
using RetroPlayer.Elements.Models;
using System.Collections.ObjectModel;
using System.Windows.Input;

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

    TrackItem? SelectedTrack { get; set; }
    string CurrentPlaylistPath { get; }
    string CurrentPlaylistTitle { get; }
    bool IsPlaylistDirty { get; }
    bool IsShuffleEnabled { get; }
    PlaylistRepeatMode RepeatMode { get; }
    string PlaylistSummary { get; }

    string SearchQuery { get; set; }
    bool HasSearchQuery { get; }

    ICommand ClearSearchCommand { get; }
    ICommand PlayTrackCommand { get; }
    ICommand OpenTrackLocationCommand { get; }
    ICommand CopyTrackPathCommand { get; }

    ICommand NewPlaylistCommand { get; }
    ICommand OpenPlaylistCommand { get; }
    ICommand SavePlaylistCommand { get; }
    ICommand SavePlaylistAsCommand { get; }
    ICommand AddFolderCommand { get; }
    ICommand RemoveTrackCommand { get; }
    ICommand MoveTrackUpCommand { get; }
    ICommand MoveTrackDownCommand { get; }
    ICommand ToggleShuffleCommand { get; }
    ICommand CycleRepeatModeCommand { get; }
    ICommand SortByTitleCommand { get; }
    ICommand SortByPathCommand { get; }
    ICommand ReversePlaylistCommand { get; }
    ICommand RandomizePlaylistCommand { get; }
    ICommand RemoveDuplicatesCommand { get; }
    ICommand RemoveMissingTracksCommand { get; }

    void AddFiles(IEnumerable<string> filePaths);
    void LoadPlaylistFile(string playlistFilePath);
    void MoveTrack(int oldIndex, int newIndex);
}