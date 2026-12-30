using RetroPlayer.Audio.Abstractions;
using RetroPlayer.Audio.Models;
using RetroPlayer.Audio.Services;
using RetroPlayer.Base.Services;
using RetroPlayer.Base.ViewModels;
using RetroPlayer.Devices.Models;
using System.IO;

namespace RetroPlayer.Devices.Services;

/// <summary>
/// Owns shared audio playback, file dialogs, playlist context, and application-level settings across all devices.
/// </summary>
public sealed class SharedPlaybackSession : IDisposable
{
    public const string AppFolderName = "RetroPlayer.Devices";

    private readonly IDeckSettingsService<DevicesAppSettings> _appSettingsService;
    private bool _isDisposed;

    public IAudioPlayerService AudioService { get; }
    public IFilePickerService FilePickerService { get; }
    public IPlaylistFileService PlaylistFileService { get; }
    public IScreenSaverInhibitor ScreenSaverInhibitor { get; }
    public SharedPlaybackContext Context { get; }
    public string LastDeviceId { get; set; } = string.Empty;

    public SharedPlaybackSession()
    {
        _appSettingsService = new JsonDeckSettingsService<DevicesAppSettings>(AppFolderName);
        AudioService = new NAudioPlayerService { IsExclusiveMode = false };
        FilePickerService = new WpfFilePickerService();
        PlaylistFileService = new WinampPlaylistFileService();
        ScreenSaverInhibitor = new WindowsScreenSaverInhibitor();
        Context = new SharedPlaybackContext(PlaylistFileService, ScreenSaverInhibitor);
    }

    /// <summary>
    /// Creates an isolated JSON settings service for the specified device identifier.
    /// </summary>
    public IDeckSettingsService<TSettings> CreateDeviceSettingsService<TSettings>(string deviceId) where TSettings : class, new()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(deviceId);
        return new JsonDeckSettingsService<TSettings>(Path.Combine(AppFolderName, deviceId));
    }

    /// <summary>
    /// Restores the last selected device identifier and shared playlist state from disk.
    /// </summary>
    public void Restore()
    {
        DevicesAppSettings settings = _appSettingsService.Load();
        LastDeviceId = settings.LastDeviceId ?? string.Empty;
        Context.IsShuffleEnabled = settings.IsShuffleEnabled;
        Context.RepeatMode = settings.RepeatMode;
        Context.CurrentPlaylistPath = settings.CurrentPlaylistPath ?? string.Empty;

        Context.Playlist.Clear();
        foreach (SavedPlaylistTrack saved in settings.SavedPlaylistTracks)
        {
            if (string.IsNullOrWhiteSpace(saved.FilePath) || !File.Exists(saved.FilePath) || !FilePickerService.IsSupportedAudioFile(saved.FilePath))
            {
                continue;
            }

            TimeSpan duration = saved.DurationSeconds > 0 ? TimeSpan.FromSeconds(saved.DurationSeconds) : AudioService.ReadDuration(saved.FilePath);
            Context.Playlist.Add(new TrackItem
            {
                FilePath = Path.GetFullPath(saved.FilePath),
                Title = saved.Title ?? string.Empty,
                Duration = duration
            });
        }

        if (Context.Playlist.Count > 0)
        {
            int index = settings.CurrentTrackIndex >= 0 && settings.CurrentTrackIndex < Context.Playlist.Count ? settings.CurrentTrackIndex : 0;
            TrackItem restoredTrack = Context.Playlist[index];
            Context.CurrentTrack = restoredTrack;
            Context.SelectedTrack = restoredTrack;

            try
            {
                AudioService.Load(restoredTrack.FilePath);
            }
            catch
            {
                // Ignore corrupted or inaccessible audio files during startup restoration.
            }
        }

        Context.IsPlaylistDirty = false;
        Context.NotifyPlaylistSummaryChanged();
    }

    /// <summary>
    /// Persists the last selected device identifier and shared playlist state to disk.
    /// </summary>
    public void Save()
    {
        DevicesAppSettings settings = new()
        {
            LastDeviceId = LastDeviceId,
            CurrentPlaylistPath = Context.CurrentPlaylistPath,
            CurrentTrackIndex = Context.CurrentTrack is not null ? Context.Playlist.IndexOf(Context.CurrentTrack) : -1,
            IsShuffleEnabled = Context.IsShuffleEnabled,
            RepeatMode = Context.RepeatMode,
            SavedPlaylistTracks = Context.Playlist.Select(t => new SavedPlaylistTrack
            {
                FilePath = t.FilePath,
                Title = t.Title,
                DurationSeconds = t.Duration.TotalSeconds
            }).ToList()
        };

        _appSettingsService.Save(settings);
    }

    /// <summary>
    /// Saves shared session state and disposes all owned audio and OS resources on application shutdown.
    /// </summary>
    public void Dispose()
    {
        if (_isDisposed)
        {
            return;
        }

        _isDisposed = true;
        Save();
        Context.Dispose();
        ScreenSaverInhibitor.Dispose();
        AudioService.Dispose();
    }
}