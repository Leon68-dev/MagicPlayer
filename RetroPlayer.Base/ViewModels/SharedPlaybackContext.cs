using System.Collections.ObjectModel;
using System.IO;
using RetroPlayer.Audio.Models;
using RetroPlayer.Base.Services;

namespace RetroPlayer.Base.ViewModels;

/// <summary>
/// Holds shared playlist state, playback mode flags, and OS screensaver inhibition across deck switches.
/// </summary>
public sealed class SharedPlaybackContext : ObservableObject, IDisposable
{
    private readonly bool _ownsScreenSaverInhibitor;
    private TrackItem? _currentTrack;
    private TrackItem? _selectedTrack;
    private string _currentPlaylistPath = string.Empty;
    private bool _isPlaylistDirty;
    private bool _isShuffleEnabled;
    private PlaylistRepeatMode _repeatMode = PlaylistRepeatMode.All;
    private bool _isPlaylistOpen;
    private bool _isDisposed;

    public ObservableCollection<TrackItem> Playlist { get; } = new();
    public IPlaylistFileService PlaylistFileService { get; }
    public IScreenSaverInhibitor ScreenSaverInhibitor { get; }

    public TrackItem? CurrentTrack { get => _currentTrack; set => SetProperty(ref _currentTrack, value); }
    public TrackItem? SelectedTrack { get => _selectedTrack; set => SetProperty(ref _selectedTrack, value); }

    public string CurrentPlaylistPath
    {
        get => _currentPlaylistPath;
        set
        {
            if (SetProperty(ref _currentPlaylistPath, value ?? string.Empty))
            {
                OnPropertyChanged(nameof(CurrentPlaylistTitle));
            }
        }
    }

    public bool IsPlaylistDirty
    {
        get => _isPlaylistDirty;
        set
        {
            if (SetProperty(ref _isPlaylistDirty, value))
            {
                OnPropertyChanged(nameof(CurrentPlaylistTitle));
            }
        }
    }

    public string CurrentPlaylistTitle => $"{(string.IsNullOrWhiteSpace(_currentPlaylistPath) ? "Untitled Playlist" : Path.GetFileName(_currentPlaylistPath))}{(_isPlaylistDirty ? " *" : string.Empty)}";
    public bool IsShuffleEnabled { get => _isShuffleEnabled; set => SetProperty(ref _isShuffleEnabled, value); }
    public PlaylistRepeatMode RepeatMode { get => _repeatMode; set => SetProperty(ref _repeatMode, value); }
    public bool IsPlaylistOpen { get => _isPlaylistOpen; set => SetProperty(ref _isPlaylistOpen, value); }

    public event Action? PlaylistSummaryChanged;

    public SharedPlaybackContext(IPlaylistFileService? playlistFileService = null, IScreenSaverInhibitor? screenSaverInhibitor = null)
    {
        _ownsScreenSaverInhibitor = screenSaverInhibitor is null;
        PlaylistFileService = playlistFileService ?? new WinampPlaylistFileService();
        ScreenSaverInhibitor = screenSaverInhibitor ?? new WindowsScreenSaverInhibitor();
    }

    /// <summary>
    /// Notifies active listeners that aggregate playlist metadata such as track count or total duration has changed.
    /// </summary>
    public void NotifyPlaylistSummaryChanged() => PlaylistSummaryChanged?.Invoke();

    /// <summary>
    /// Disposes the screensaver inhibitor when owned by this context instance.
    /// </summary>
    public void Dispose()
    {
        if (_isDisposed)
        {
            return;
        }

        _isDisposed = true;
        if (_ownsScreenSaverInhibitor)
        {
            ScreenSaverInhibitor.Dispose();
        }
    }
}