using RetroPlayer.Audio.Abstractions;
using RetroPlayer.Audio.Models;
using RetroPlayer.Base.Services;
using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using RetroPlayer.Elements.Rendering.Widgets;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Threading;

namespace RetroPlayer.Base.ViewModels;

/// <summary>
/// Active simulated tape transport seek direction shared across reel and cassette decks.
/// </summary>
public enum DeckSeekMode
{
    None,
    Rewind,
    FastForward
}

/// <summary>
/// Reusable Template Method ViewModel base coordinating playback, playlists, simulated seeking, DSP controls, and render state snapshots.
/// </summary>
public abstract class DeckMainViewModelBase<TSettings> : ObservableObject, IDeckHostViewModel where TSettings : DeckSettingsBase, new()
{
    private readonly IDeckSettingsService<TSettings> _settingsService;
    private readonly IAudioPlayerService _audioService;
    private readonly IFilePickerService _filePickerService;
    private readonly SharedPlaybackContext _sharedContext;
    private readonly bool _ownsAudioService;
    private readonly bool _ownsSharedContext;
    private readonly DispatcherTimer _animationTimer;

    private IDeckDefinition _activeDeck;
    private DeckRotation _rotation;
    private DeckRenderState _renderState;

    private float _reelAngle;
    private int _counterOffset;
    private bool _isPowered = true;
    private bool _isDisposed;
    private string _searchQuery = string.Empty;
    private DeckSeekMode _seekMode = DeckSeekMode.None;
    private DateTime _seekEndUtc;
    private const float ReelPlaybackSpeedMultiplier = 1.36f;
    private readonly bool _isReelDeck;

    public ObservableCollection<TrackItem> Playlist => _sharedContext.Playlist;

    public IDeckDefinition ActiveDeck { get => _activeDeck; protected set => SetProperty(ref _activeDeck, value); }
    public TrackItem? CurrentTrack { get => _sharedContext.CurrentTrack; set => _sharedContext.CurrentTrack = value; }
    public TrackItem? SelectedTrack { get => _sharedContext.SelectedTrack; set => _sharedContext.SelectedTrack = value; }
    public DeckRotation Rotation { get => _rotation; set => SetProperty(ref _rotation, value); }
    public DeckRenderState RenderState { get => _renderState; private set => SetProperty(ref _renderState, value); }
    public bool IsPlaylistOpen { get => _sharedContext.IsPlaylistOpen; set => _sharedContext.IsPlaylistOpen = value; }
    public string CurrentPlaylistPath { get => _sharedContext.CurrentPlaylistPath; private set => _sharedContext.CurrentPlaylistPath = value; }
    public bool IsPlaylistDirty { get => _sharedContext.IsPlaylistDirty; private set => _sharedContext.IsPlaylistDirty = value; }
    public string CurrentPlaylistTitle => _sharedContext.CurrentPlaylistTitle;
    public bool IsShuffleEnabled { get => _sharedContext.IsShuffleEnabled; set => _sharedContext.IsShuffleEnabled = value; }
    public PlaylistRepeatMode RepeatMode { get => _sharedContext.RepeatMode; set => _sharedContext.RepeatMode = value; }
    public string PlaylistSummary => BuildPlaylistSummary();

    public string SearchQuery
    {
        get => _searchQuery;
        set
        {
            string normalized = value ?? string.Empty;
            if (SetProperty(ref _searchQuery, normalized))
            {
                OnPropertyChanged(nameof(HasSearchQuery));
                ApplyPlaylistFilter();
            }
        }
    }

    public bool HasSearchQuery => !string.IsNullOrEmpty(_searchQuery);

    protected IAudioPlayerService AudioService => _audioService;
    protected SharedPlaybackContext SharedContext => _sharedContext;
    protected bool IsPowered { get => _isPowered; set => _isPowered = value; }
    protected DeckSeekMode SeekMode => _seekMode;
    protected virtual bool RequiresPowerForPlayback => true;
    protected virtual float SeekReelAngleStep => 16.0f;
    protected virtual double SimulatedSeekSeconds => 3.0;

    public RelayCommand PlayCommand { get; }
    public RelayCommand PauseCommand { get; }
    public RelayCommand StopCommand { get; }
    public RelayCommand NextTrackCommand { get; }
    public RelayCommand PreviousTrackCommand { get; }
    public RelayCommand<TrackItem> PlayTrackCommand { get; }
    public RelayCommand AddFilesCommand { get; }
    public RelayCommand AddFolderCommand { get; }
    public RelayCommand<TrackItem> RemoveTrackCommand { get; }
    public RelayCommand ClearPlaylistCommand { get; }
    public RelayCommand NewPlaylistCommand { get; }
    public RelayCommand OpenPlaylistCommand { get; }
    public RelayCommand SavePlaylistCommand { get; }
    public RelayCommand SavePlaylistAsCommand { get; }
    public RelayCommand<TrackItem> MoveTrackUpCommand { get; }
    public RelayCommand<TrackItem> MoveTrackDownCommand { get; }
    public RelayCommand<TrackItem> OpenTrackLocationCommand { get; }
    public RelayCommand<TrackItem> CopyTrackPathCommand { get; }
    public RelayCommand ClearSearchCommand { get; }
    public RelayCommand ToggleShuffleCommand { get; }
    public RelayCommand CycleRepeatModeCommand { get; }
    public RelayCommand SortByTitleCommand { get; }
    public RelayCommand SortByPathCommand { get; }
    public RelayCommand ReversePlaylistCommand { get; }
    public RelayCommand RandomizePlaylistCommand { get; }
    public RelayCommand RemoveDuplicatesCommand { get; }
    public RelayCommand RemoveMissingTracksCommand { get; }
    public RelayCommand TogglePlaylistCommand { get; }
    public RelayCommand RotateDeckCommand { get; }

    ICommand IPlaylistViewModel.AddFilesCommand => AddFilesCommand;
    ICommand IPlaylistViewModel.ClearPlaylistCommand => ClearPlaylistCommand;
    ICommand IPlaylistViewModel.NewPlaylistCommand => NewPlaylistCommand;
    ICommand IPlaylistViewModel.OpenPlaylistCommand => OpenPlaylistCommand;
    ICommand IPlaylistViewModel.SavePlaylistCommand => SavePlaylistCommand;
    ICommand IPlaylistViewModel.SavePlaylistAsCommand => SavePlaylistAsCommand;
    ICommand IPlaylistViewModel.AddFolderCommand => AddFolderCommand;
    ICommand IPlaylistViewModel.RemoveTrackCommand => RemoveTrackCommand;
    ICommand IPlaylistViewModel.MoveTrackUpCommand => MoveTrackUpCommand;
    ICommand IPlaylistViewModel.MoveTrackDownCommand => MoveTrackDownCommand;
    ICommand IPlaylistViewModel.ToggleShuffleCommand => ToggleShuffleCommand;
    ICommand IPlaylistViewModel.CycleRepeatModeCommand => CycleRepeatModeCommand;
    ICommand IPlaylistViewModel.SortByTitleCommand => SortByTitleCommand;
    ICommand IPlaylistViewModel.SortByPathCommand => SortByPathCommand;
    ICommand IPlaylistViewModel.ReversePlaylistCommand => ReversePlaylistCommand;
    ICommand IPlaylistViewModel.RandomizePlaylistCommand => RandomizePlaylistCommand;
    ICommand IPlaylistViewModel.RemoveDuplicatesCommand => RemoveDuplicatesCommand;
    ICommand IPlaylistViewModel.RemoveMissingTracksCommand => RemoveMissingTracksCommand;
    ICommand IPlaylistViewModel.ClearSearchCommand => ClearSearchCommand;
    ICommand IPlaylistViewModel.PlayTrackCommand => PlayTrackCommand;
    ICommand IPlaylistViewModel.OpenTrackLocationCommand => OpenTrackLocationCommand;
    ICommand IPlaylistViewModel.CopyTrackPathCommand => CopyTrackPathCommand;

    public event Action? RequestClose;
    public event Action? RequestMinimize;
    public event Action? RequestTogglePlaylist;
    public event Action? RequestSwitchDeck;
    public event Action? RenderInvalidated;

    protected DeckMainViewModelBase(IAudioPlayerService audioService, IFilePickerService filePickerService, IDeckSettingsService<TSettings> settingsService, IPlaylistFileService? playlistFileService = null, IScreenSaverInhibitor? screenSaverInhibitor = null) : this(audioService, filePickerService, settingsService, new SharedPlaybackContext(playlistFileService, screenSaverInhibitor), ownsAudioService: true, ownsSharedContext: true)
    {
    }

    protected DeckMainViewModelBase(IAudioPlayerService audioService, IFilePickerService filePickerService, IDeckSettingsService<TSettings> settingsService, SharedPlaybackContext sharedContext, bool ownsAudioService = false) : this(audioService, filePickerService, settingsService, sharedContext ?? throw new ArgumentNullException(nameof(sharedContext)), ownsAudioService, ownsSharedContext: false)
    {
    }

    private DeckMainViewModelBase(IAudioPlayerService audioService, IFilePickerService filePickerService, IDeckSettingsService<TSettings> settingsService, SharedPlaybackContext sharedContext, bool ownsAudioService, bool ownsSharedContext)
    {
        _audioService = audioService ?? throw new ArgumentNullException(nameof(audioService));
        _filePickerService = filePickerService ?? throw new ArgumentNullException(nameof(filePickerService));
        _settingsService = settingsService ?? throw new ArgumentNullException(nameof(settingsService));
        _sharedContext = sharedContext ?? throw new ArgumentNullException(nameof(sharedContext));
        _ownsAudioService = ownsAudioService;
        _ownsSharedContext = ownsSharedContext;

        _activeDeck = CreateDeck();
        _isReelDeck = _activeDeck.Elements.OfType<ReelToReelElement>().Any();
        _audioService.VolumeMode = _activeDeck.VolumeMode == DeckVolumeMode.DualChannels ? AudioVolumeMode.DualChannels : AudioVolumeMode.MasterAndBalance;

        TSettings settings = _settingsService.Load();
        ApplyBaseSettings(settings);
        OnSettingsLoaded(settings);

        if (_ownsSharedContext)
        {
            RestorePlaylist(settings);
        }
        else
        {
            ApplyPlaylistFilter();
        }

        _sharedContext.PropertyChanged += OnSharedContextPropertyChanged;
        _sharedContext.PlaylistSummaryChanged += OnSharedPlaylistSummaryChanged;
        _audioService.PlaybackEnded += OnPlaybackEnded;
        _renderState = BuildRenderState();

        PlayCommand = new RelayCommand(Play);
        PauseCommand = new RelayCommand(Pause);
        StopCommand = new RelayCommand(Stop);
        NextTrackCommand = new RelayCommand(PlayNextTrack);
        PreviousTrackCommand = new RelayCommand(PlayPreviousTrack);
        PlayTrackCommand = new RelayCommand<TrackItem>(PlayTrack);
        AddFilesCommand = new RelayCommand(PickAndAddFiles);
        AddFolderCommand = new RelayCommand(PickAndAddFolder);
        RemoveTrackCommand = new RelayCommand<TrackItem>(RemoveTrack);
        ClearPlaylistCommand = new RelayCommand(ClearPlaylist);
        NewPlaylistCommand = new RelayCommand(NewPlaylist);
        OpenPlaylistCommand = new RelayCommand(OpenPlaylist);
        SavePlaylistCommand = new RelayCommand(SavePlaylist);
        SavePlaylistAsCommand = new RelayCommand(SavePlaylistAs);
        MoveTrackUpCommand = new RelayCommand<TrackItem>(MoveTrackUp);
        MoveTrackDownCommand = new RelayCommand<TrackItem>(MoveTrackDown);
        OpenTrackLocationCommand = new RelayCommand<TrackItem>(OpenTrackLocation);
        CopyTrackPathCommand = new RelayCommand<TrackItem>(CopyTrackPath);
        ClearSearchCommand = new RelayCommand(ClearSearch);
        ToggleShuffleCommand = new RelayCommand(ToggleShuffle);
        CycleRepeatModeCommand = new RelayCommand(CycleRepeatMode);
        SortByTitleCommand = new RelayCommand(SortByTitle);
        SortByPathCommand = new RelayCommand(SortByPath);
        ReversePlaylistCommand = new RelayCommand(ReversePlaylist);
        RandomizePlaylistCommand = new RelayCommand(RandomizePlaylist);
        RemoveDuplicatesCommand = new RelayCommand(RemoveDuplicates);
        RemoveMissingTracksCommand = new RelayCommand(RemoveMissingTracks);
        TogglePlaylistCommand = new RelayCommand(TogglePlaylist);
        RotateDeckCommand = new RelayCommand(CycleRotation);

        _animationTimer = new DispatcherTimer(DispatcherPriority.Render) { Interval = TimeSpan.FromMilliseconds(20) };
        _animationTimer.Tick += OnAnimationTick;
        _animationTimer.Start();
    }

    /// <summary>
    /// Creates the concrete IDeckDefinition blueprint for the model.
    /// </summary>
    protected abstract IDeckDefinition CreateDeck();

    /// <summary>
    /// Applies model-specific settings after base audio and orientation settings have been restored.
    /// </summary>
    protected virtual void OnSettingsLoaded(TSettings settings)
    {
    }

    /// <summary>
    /// Populates model-specific properties onto the settings object before persisting to disk.
    /// </summary>
    protected virtual void OnSavingSettings(TSettings settings)
    {
    }

    /// <summary>
    /// Returns the reel angle increment per animation tick during playback.
    /// </summary>
    protected virtual float GetReelRotationStep() => 2.8f;

    /// <summary>
    /// Notifies subclasses whenever simulated seek mode starts, changes, or clears.
    /// </summary>
    protected virtual void OnSeekModeChanged(DeckSeekMode seekMode)
    {
    }

    /// <summary>
    /// Allows subclasses to handle custom or extended button actions after standard handling.
    /// </summary>
    protected virtual void OnAfterDeckAction(DeckButtonAction action, bool isRightButton)
    {
    }

    /// <summary>
    /// Allows subclasses to react to control value adjustments after standard DSP updates.
    /// </summary>
    protected virtual void OnAfterControlValueChanged(DeckControlTarget target, float value)
    {
    }

    /// <summary>
    /// Starts or resumes playback of the active track or the first track in the playlist.
    /// </summary>
    public void Play()
    {
        if (RequiresPowerForPlayback && !_isPowered)
        {
            return;
        }

        ClearSeekMode();

        if (_sharedContext.CurrentTrack is null && Playlist.Count > 0)
        {
            PlayTrack(Playlist[0]);
            return;
        }

        if (_sharedContext.CurrentTrack is not null && _audioService.Status != AudioPlaybackStatus.Playing)
        {
            _audioService.Play();
        }
    }

    /// <summary>
    /// Pauses active playback.
    /// </summary>
    public void Pause() => _audioService.Pause();

    /// <summary>
    /// Stops playback and cancels any active seek simulation.
    /// </summary>
    public void Stop()
    {
        ClearSeekMode();
        _audioService.Stop();
    }

    /// <summary>
    /// Skips to the next track in the playlist, respecting shuffle mode when enabled.
    /// </summary>
    public void PlayNextTrack()
    {
        if (Playlist.Count == 0)
        {
            return;
        }

        int currentIndex = _sharedContext.CurrentTrack is null ? -1 : Playlist.IndexOf(_sharedContext.CurrentTrack);
        int nextIndex;
        if (_sharedContext.IsShuffleEnabled && Playlist.Count > 1)
        {
            nextIndex = PickRandomIndex(currentIndex);
        }
        else
        {
            nextIndex = currentIndex < 0 ? 0 : (currentIndex + 1) % Playlist.Count;
        }

        PlayTrack(Playlist[nextIndex]);
    }

    /// <summary>
    /// Skips to the previous track in the playlist, respecting shuffle mode when enabled.
    /// </summary>
    public void PlayPreviousTrack()
    {
        if (Playlist.Count == 0)
        {
            return;
        }

        int currentIndex = _sharedContext.CurrentTrack is null ? -1 : Playlist.IndexOf(_sharedContext.CurrentTrack);
        int prevIndex;
        if (_sharedContext.IsShuffleEnabled && Playlist.Count > 1)
        {
            prevIndex = PickRandomIndex(currentIndex);
        }
        else
        {
            prevIndex = currentIndex < 0 ? 0 : (currentIndex - 1 + Playlist.Count) % Playlist.Count;
        }

        PlayTrack(Playlist[prevIndex]);
    }

    /// <summary>
    /// Loads and plays the specified track from the playlist when playback is permitted.
    /// </summary>
    public void PlayTrack(TrackItem? track)
    {
        if (track is null || !File.Exists(track.FilePath))
        {
            return;
        }

        ClearSeekMode();
        CurrentTrack = track;
        SelectedTrack = track;
        _audioService.Load(track.FilePath);

        if (!RequiresPowerForPlayback || _isPowered)
        {
            _audioService.Play();
        }
    }

    /// <summary>
    /// Seeks playback position forwards or backwards by the specified number of seconds.
    /// </summary>
    public void SeekRelative(double seconds)
    {
        TimeSpan target = _audioService.CurrentPosition + TimeSpan.FromSeconds(seconds);
        _audioService.Seek(target);
    }

    /// <summary>
    /// Adds validated audio files, folders, or playlist files to the playlist and begins playback if stopped.
    /// </summary>
    public void AddFiles(IEnumerable<string> filePaths)
    {
        List<string> paths = filePaths.Where(p => !string.IsNullOrWhiteSpace(p)).ToList();
        if (paths.Count == 0)
        {
            return;
        }

        if (Playlist.Count == 0 && paths.Count == 1 && File.Exists(paths[0]) && _sharedContext.PlaylistFileService.IsSupportedPlaylistFile(paths[0]))
        {
            LoadPlaylistFile(paths[0]);
            return;
        }

        bool wasEmpty = Playlist.Count == 0;
        int initialCount = Playlist.Count;

        foreach (string path in paths)
        {
            if (Directory.Exists(path))
            {
                foreach (string nestedFile in Directory.EnumerateFiles(path, "*.*", SearchOption.AllDirectories).OrderBy(p => p, StringComparer.OrdinalIgnoreCase))
                {
                    AddTrackFromFile(nestedFile);
                }
            }
            else if (File.Exists(path) && _sharedContext.PlaylistFileService.IsSupportedPlaylistFile(path))
            {
                AppendPlaylistEntries(path);
            }
            else if (File.Exists(path))
            {
                AddTrackFromFile(path);
            }
        }

        if (Playlist.Count != initialCount)
        {
            NotifyPlaylistChanged(markDirty: true);
        }

        if (wasEmpty && Playlist.Count > 0)
        {
            PlayTrack(Playlist[0]);
        }
    }

    /// <summary>
    /// Replaces the current playlist with entries loaded from a Winamp or standard playlist file.
    /// </summary>
    public void LoadPlaylistFile(string playlistFilePath)
    {
        if (string.IsNullOrWhiteSpace(playlistFilePath) || !File.Exists(playlistFilePath))
        {
            return;
        }

        IReadOnlyList<PlaylistFileEntry> entries = _sharedContext.PlaylistFileService.Load(playlistFilePath);
        Stop();
        Playlist.Clear();
        CurrentTrack = null;
        SelectedTrack = null;

        foreach (PlaylistFileEntry entry in entries)
        {
            if (File.Exists(entry.FilePath))
            {
                AddTrackFromFile(entry.FilePath, entry.Title, entry.Duration);
            }
        }

        CurrentPlaylistPath = Path.GetFullPath(playlistFilePath);
        NotifyPlaylistChanged(markDirty: false);

        if (Playlist.Count > 0)
        {
            PlayTrack(Playlist[0]);
        }
    }

    /// <summary>
    /// Removes the specified track from the playlist.
    /// </summary>
    public void RemoveTrack(TrackItem? track)
    {
        TrackItem? target = track ?? _sharedContext.SelectedTrack;
        if (target is null)
        {
            return;
        }

        int removedIndex = Playlist.IndexOf(target);
        if (removedIndex < 0)
        {
            return;
        }

        bool isCurrent = ReferenceEquals(target, _sharedContext.CurrentTrack);
        Playlist.RemoveAt(removedIndex);

        if (ReferenceEquals(target, _sharedContext.SelectedTrack))
        {
            SelectedTrack = Playlist.Count > 0 ? Playlist[Math.Clamp(removedIndex, 0, Playlist.Count - 1)] : null;
        }

        if (isCurrent)
        {
            Stop();
            CurrentTrack = Playlist.FirstOrDefault();
        }

        NotifyPlaylistChanged(markDirty: true);
    }

    /// <summary>
    /// Moves a track from one index to another within the playlist.
    /// </summary>
    public void MoveTrack(int oldIndex, int newIndex)
    {
        if (oldIndex < 0 || oldIndex >= Playlist.Count || newIndex < 0 || newIndex >= Playlist.Count || oldIndex == newIndex)
        {
            return;
        }

        TrackItem item = Playlist[oldIndex];
        Playlist.Move(oldIndex, newIndex);
        SelectedTrack = item;
        NotifyPlaylistChanged(markDirty: true);
    }

    /// <summary>
    /// Clears all tracks from the playlist and stops playback.
    /// </summary>
    public void ClearPlaylist()
    {
        Stop();
        Playlist.Clear();
        CurrentTrack = null;
        SelectedTrack = null;
        NotifyPlaylistChanged(markDirty: !string.IsNullOrWhiteSpace(_sharedContext.CurrentPlaylistPath));
    }

    /// <summary>
    /// Starts a new unsaved empty playlist.
    /// </summary>
    public void NewPlaylist()
    {
        Stop();
        Playlist.Clear();
        CurrentTrack = null;
        SelectedTrack = null;
        CurrentPlaylistPath = string.Empty;
        NotifyPlaylistChanged(markDirty: false);
    }

    /// <summary>
    /// Opens a file dialog to load a playlist file.
    /// </summary>
    public void OpenPlaylist()
    {
        string? path = _filePickerService.PickOpenPlaylistFile();
        if (!string.IsNullOrWhiteSpace(path))
        {
            LoadPlaylistFile(path);
        }
    }

    /// <summary>
    /// Saves the active playlist to its current path or prompts for a destination file.
    /// </summary>
    public void SavePlaylist()
    {
        if (string.IsNullOrWhiteSpace(_sharedContext.CurrentPlaylistPath))
        {
            SavePlaylistAs();
            return;
        }

        _sharedContext.PlaylistFileService.Save(_sharedContext.CurrentPlaylistPath, Playlist.ToList());
        IsPlaylistDirty = false;
    }

    /// <summary>
    /// Prompts for a target file and saves the active playlist using absolute paths.
    /// </summary>
    public void SavePlaylistAs()
    {
        string? targetPath = _filePickerService.PickSavePlaylistFile(_sharedContext.CurrentPlaylistPath);
        if (string.IsNullOrWhiteSpace(targetPath))
        {
            return;
        }

        _sharedContext.PlaylistFileService.Save(targetPath, Playlist.ToList());
        CurrentPlaylistPath = Path.GetFullPath(targetPath);
        IsPlaylistDirty = false;
    }

    /// <summary>
    /// Toggles shuffle playback order.
    /// </summary>
    public void ToggleShuffle() => IsShuffleEnabled = !IsShuffleEnabled;

    /// <summary>
    /// Cycles playlist repeat mode between Off, All, and One.
    /// </summary>
    public void CycleRepeatMode()
    {
        RepeatMode = _sharedContext.RepeatMode switch
        {
            PlaylistRepeatMode.Off => PlaylistRepeatMode.All,
            PlaylistRepeatMode.All => PlaylistRepeatMode.One,
            _ => PlaylistRepeatMode.Off
        };
    }

    /// <summary>
    /// Toggles the visibility state of the external playlist window.
    /// </summary>
    public void TogglePlaylist()
    {
        IsPlaylistOpen = !IsPlaylistOpen;
        RequestTogglePlaylist?.Invoke();
    }

    /// <summary>
    /// Toggles physical canvas rotation between 180 degrees and 0 degrees.
    /// </summary>
    public void CycleRotation() => Rotation = Rotation == DeckRotation.Deg180 ? DeckRotation.Deg0 : DeckRotation.Deg180;

    /// <summary>
    /// Resets the mechanical tape counter offset to the current track progress.
    /// </summary>
    public void ResetCounter() => _counterOffset = (int)_audioService.CurrentPosition.TotalSeconds;

    /// <summary>
    /// Toggles main deck power and stops playback when powered off.
    /// </summary>
    public void TogglePower()
    {
        _isPowered = !_isPowered;
        if (!_isPowered)
        {
            Stop();
        }
    }

    /// <summary>
    /// Handles visual deck button triggers and executes corresponding player commands.
    /// </summary>
    public virtual void HandleDeckAction(DeckButtonAction action, bool isRightButton)
    {
        switch (action)
        {
            case DeckButtonAction.Play:
                Play();
                break;

            case DeckButtonAction.Pause:
                if (_audioService.Status == AudioPlaybackStatus.Paused)
                {
                    Play();
                }
                else if (_audioService.Status == AudioPlaybackStatus.Playing)
                {
                    Pause();
                }
                break;

            case DeckButtonAction.PlayPause:
                if (_audioService.Status == AudioPlaybackStatus.Playing)
                {
                    Pause();
                }
                else
                {
                    Play();
                }
                break;

            case DeckButtonAction.Stop:
                Stop();
                break;

            case DeckButtonAction.Previous:
                if (isRightButton)
                {
                    SeekRelative(-5.0);
                }
                else
                {
                    PlayPreviousTrack();
                }
                break;

            case DeckButtonAction.Next:
                if (isRightButton)
                {
                    SeekRelative(5.0);
                }
                else
                {
                    PlayNextTrack();
                }
                break;

            case DeckButtonAction.Rewind:
                if (isRightButton)
                {
                    SeekRelative(-5.0);
                }
                else
                {
                    BeginSimulatedSeek(DeckSeekMode.Rewind);
                }
                break;

            case DeckButtonAction.FastForward:
                if (isRightButton)
                {
                    SeekRelative(5.0);
                }
                else
                {
                    BeginSimulatedSeek(DeckSeekMode.FastForward);
                }
                break;

            case DeckButtonAction.Eject:
            case DeckButtonAction.OpenPlaylist:
                TogglePlaylist();
                break;

            case DeckButtonAction.ResetCounter:
                ResetCounter();
                break;

            case DeckButtonAction.TogglePower:
                TogglePower();
                break;

            case DeckButtonAction.ToggleNoiseReduction:
                _audioService.IsNoiseReductionEnabled = !_audioService.IsNoiseReductionEnabled;
                break;

            case DeckButtonAction.SetStereo:
                _audioService.IsMono = false;
                break;

            case DeckButtonAction.SetMono:
                _audioService.IsMono = true;
                break;

            case DeckButtonAction.ToggleMute:
                _audioService.IsMuted = !_audioService.IsMuted;
                break;

            case DeckButtonAction.RotateDeck:
                CycleRotation();
                break;

            case DeckButtonAction.SwitchDeck:
                RequestSwitchDeck?.Invoke();
                break;

            case DeckButtonAction.MinimizeWindow:
                RequestMinimize?.Invoke();
                break;

            case DeckButtonAction.CloseWindow:
                RequestClose?.Invoke();
                break;
        }

        OnAfterDeckAction(action, isRightButton);
    }

    /// <summary>
    /// Handles continuous slider and knob adjustments from the interactive deck canvas.
    /// </summary>
    public virtual void HandleControlValueChanged(DeckControlTarget target, float value)
    {
        bool syncDualVolume = _activeDeck.VolumeMode == DeckVolumeMode.DualChannels
            && (target == DeckControlTarget.VolumeLeft || target == DeckControlTarget.VolumeRight)
            && (Keyboard.Modifiers & ModifierKeys.Control) != 0;

        if (syncDualVolume)
        {
            // Holding Ctrl synchronizes left and right channel volume controls to the same value.
            _audioService.VolumeLeft = value;
            _audioService.VolumeRight = value;
            RenderState = BuildRenderState();
            OnAfterControlValueChanged(DeckControlTarget.VolumeLeft, value);
            OnAfterControlValueChanged(DeckControlTarget.VolumeRight, value);
            return;
        }

        switch (target)
        {
            case DeckControlTarget.MasterVolume:
                _audioService.MasterVolume = value;
                break;

            case DeckControlTarget.VolumeLeft:
                _audioService.VolumeLeft = value;
                break;

            case DeckControlTarget.VolumeRight:
                _audioService.VolumeRight = value;
                break;

            case DeckControlTarget.Balance:
                _audioService.Balance = value;
                break;

            case DeckControlTarget.Bass:
                _audioService.Bass = value;
                break;

            case DeckControlTarget.Treble:
                _audioService.Treble = value;
                break;

            case DeckControlTarget.NoiseReduction:
                _audioService.NoiseReductionAmount = value;
                break;
        }

        RenderState = BuildRenderState();
        OnAfterControlValueChanged(target, value);
    }

    /// <summary>
    /// Saves current audio, switch, playlist, and orientation settings to persistent storage.
    /// </summary>
    public void SaveSettings()
    {
        TSettings settings = new()
        {
            MasterVolume = _audioService.MasterVolume,
            VolumeLeft = _audioService.VolumeLeft,
            VolumeRight = _audioService.VolumeRight,
            Balance = _audioService.Balance,
            Bass = _audioService.Bass,
            Treble = _audioService.Treble,
            NoiseReductionAmount = _audioService.NoiseReductionAmount,
            IsMono = _audioService.IsMono,
            IsNoiseReductionEnabled = _audioService.IsNoiseReductionEnabled,
            IsMuted = _audioService.IsMuted,
            IsPowered = _isPowered,
            Rotation = _rotation
        };

        if (_ownsSharedContext)
        {
            settings.CurrentPlaylistPath = _sharedContext.CurrentPlaylistPath;
            settings.CurrentTrackIndex = _sharedContext.CurrentTrack is not null ? Playlist.IndexOf(_sharedContext.CurrentTrack) : -1;
            settings.IsShuffleEnabled = _sharedContext.IsShuffleEnabled;
            settings.RepeatMode = _sharedContext.RepeatMode;
            settings.SavedPlaylistTracks = Playlist.Select(t => new SavedPlaylistTrack
            {
                FilePath = t.FilePath,
                Title = t.Title,
                DurationSeconds = t.Duration.TotalSeconds
            }).ToList();
        }

        OnSavingSettings(settings);
        _settingsService.Save(settings);
    }

    /// <summary>
    /// Disposes ViewModel resources, saves settings, unsubscribes events, and releases owned shared services.
    /// </summary>
    public void Dispose()
    {
        if (_isDisposed)
        {
            return;
        }

        _isDisposed = true;
        SaveSettings();
        _animationTimer.Stop();
        _animationTimer.Tick -= OnAnimationTick;
        _audioService.PlaybackEnded -= OnPlaybackEnded;
        _sharedContext.PropertyChanged -= OnSharedContextPropertyChanged;
        _sharedContext.PlaylistSummaryChanged -= OnSharedPlaylistSummaryChanged;

        if (_ownsSharedContext)
        {
            _sharedContext.Dispose();
        }

        if (_ownsAudioService)
        {
            _audioService.Dispose();
        }
    }

    private void ApplyBaseSettings(TSettings settings)
    {
        _rotation = settings.Rotation;
        _isPowered = settings.IsPowered;
        _audioService.MasterVolume = settings.MasterVolume;
        _audioService.VolumeLeft = settings.VolumeLeft;
        _audioService.VolumeRight = settings.VolumeRight;
        _audioService.Balance = settings.Balance;
        _audioService.Bass = settings.Bass;
        _audioService.Treble = settings.Treble;
        _audioService.NoiseReductionAmount = settings.NoiseReductionAmount;
        _audioService.IsNoiseReductionEnabled = settings.IsNoiseReductionEnabled;
        _audioService.IsMono = settings.IsMono;
        _audioService.IsMuted = settings.IsMuted;

        if (_ownsSharedContext)
        {
            _sharedContext.IsShuffleEnabled = settings.IsShuffleEnabled;
            _sharedContext.RepeatMode = settings.RepeatMode;
            _sharedContext.CurrentPlaylistPath = settings.CurrentPlaylistPath ?? string.Empty;
        }
    }

    private void RestorePlaylist(TSettings settings)
    {
        Playlist.Clear();
        foreach (SavedPlaylistTrack saved in settings.SavedPlaylistTracks)
        {
            if (string.IsNullOrWhiteSpace(saved.FilePath) || !File.Exists(saved.FilePath) || !_filePickerService.IsSupportedAudioFile(saved.FilePath))
            {
                continue;
            }

            TimeSpan duration = saved.DurationSeconds > 0 ? TimeSpan.FromSeconds(saved.DurationSeconds) : _audioService.ReadDuration(saved.FilePath);
            Playlist.Add(new TrackItem
            {
                FilePath = Path.GetFullPath(saved.FilePath),
                Title = saved.Title ?? string.Empty,
                Duration = duration
            });
        }

        if (Playlist.Count > 0)
        {
            int index = settings.CurrentTrackIndex >= 0 && settings.CurrentTrackIndex < Playlist.Count ? settings.CurrentTrackIndex : 0;
            TrackItem restoredTrack = Playlist[index];
            CurrentTrack = restoredTrack;
            SelectedTrack = restoredTrack;

            try
            {
                _audioService.Load(restoredTrack.FilePath);
            }
            catch
            {
                // Ignore corrupted or inaccessible audio files during startup restoration.
            }
        }

        IsPlaylistDirty = false;
        OnPropertyChanged(nameof(PlaylistSummary));
    }

    private void AddTrackFromFile(string filePath, string title = "", TimeSpan duration = default)
    {
        if (!_filePickerService.IsSupportedAudioFile(filePath) || !File.Exists(filePath))
        {
            return;
        }

        string fullPath = Path.GetFullPath(filePath);
        TimeSpan resolvedDuration = duration > TimeSpan.Zero ? duration : _audioService.ReadDuration(fullPath);
        Playlist.Add(new TrackItem
        {
            FilePath = fullPath,
            Title = title,
            Duration = resolvedDuration
        });
    }

    private void AppendPlaylistEntries(string playlistFilePath)
    {
        foreach (PlaylistFileEntry entry in _sharedContext.PlaylistFileService.Load(playlistFilePath))
        {
            if (File.Exists(entry.FilePath))
            {
                AddTrackFromFile(entry.FilePath, entry.Title, entry.Duration);
            }
        }
    }

    private void MoveTrackUp(TrackItem? track)
    {
        TrackItem? target = track ?? _sharedContext.SelectedTrack;
        if (target is null)
        {
            return;
        }

        int index = Playlist.IndexOf(target);
        if (index > 0)
        {
            MoveTrack(index, index - 1);
        }
    }

    private void MoveTrackDown(TrackItem? track)
    {
        TrackItem? target = track ?? _sharedContext.SelectedTrack;
        if (target is null)
        {
            return;
        }

        int index = Playlist.IndexOf(target);
        if (index >= 0 && index < Playlist.Count - 1)
        {
            MoveTrack(index, index + 1);
        }
    }

    private void OpenTrackLocation(TrackItem? track)
    {
        TrackItem? target = track ?? _sharedContext.SelectedTrack;
        if (target is not null && File.Exists(target.FilePath))
        {
            Process.Start(new ProcessStartInfo("explorer.exe", $"/select,\"{target.FilePath}\"") { UseShellExecute = true });
        }
    }

    private void CopyTrackPath(TrackItem? track)
    {
        TrackItem? target = track ?? _sharedContext.SelectedTrack;
        if (target is not null)
        {
            Clipboard.SetText(target.FilePath);
        }
    }

    private void ClearSearch() => SearchQuery = string.Empty;

    private void ApplyPlaylistFilter()
    {
        ICollectionView? view = CollectionViewSource.GetDefaultView(Playlist);
        if (view is null)
        {
            return;
        }

        string query = _searchQuery.Trim();
        if (string.IsNullOrWhiteSpace(query))
        {
            view.Filter = null;
        }
        else
        {
            view.Filter = item => item is TrackItem track && (track.DisplayTitle.Contains(query, StringComparison.OrdinalIgnoreCase) || track.FilePath.Contains(query, StringComparison.OrdinalIgnoreCase));
        }

        view.Refresh();
    }

    private void SortByTitle()
    {
        if (Playlist.Count < 2)
        {
            return;
        }

        ReorderPlaylist(Playlist.OrderBy(t => t.DisplayTitle, StringComparer.CurrentCultureIgnoreCase).ToList());
    }

    private void SortByPath()
    {
        if (Playlist.Count < 2)
        {
            return;
        }

        ReorderPlaylist(Playlist.OrderBy(t => t.FilePath, StringComparer.OrdinalIgnoreCase).ToList());
    }

    private void ReversePlaylist()
    {
        if (Playlist.Count < 2)
        {
            return;
        }

        ReorderPlaylist(Playlist.Reverse().ToList());
    }

    private void RandomizePlaylist()
    {
        if (Playlist.Count < 2)
        {
            return;
        }

        List<TrackItem> list = Playlist.ToList();
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Shared.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }

        ReorderPlaylist(list);
    }

    private void ReorderPlaylist(IReadOnlyList<TrackItem> orderedTracks)
    {
        TrackItem? current = _sharedContext.CurrentTrack;
        TrackItem? selected = _sharedContext.SelectedTrack;

        Playlist.Clear();
        foreach (TrackItem track in orderedTracks)
        {
            Playlist.Add(track);
        }

        CurrentTrack = current;
        SelectedTrack = selected;
        NotifyPlaylistChanged(markDirty: true);
    }

    private void RemoveDuplicates()
    {
        if (Playlist.Count < 2)
        {
            return;
        }

        HashSet<string> seen = new(StringComparer.OrdinalIgnoreCase);
        List<TrackItem> unique = new(Playlist.Count);
        foreach (TrackItem track in Playlist)
        {
            if (seen.Add(track.FilePath))
            {
                unique.Add(track);
            }
        }

        if (unique.Count != Playlist.Count)
        {
            ReorderPlaylist(unique);
        }
    }

    private void RemoveMissingTracks()
    {
        List<TrackItem> missing = Playlist.Where(t => !File.Exists(t.FilePath)).ToList();
        if (missing.Count == 0)
        {
            return;
        }

        foreach (TrackItem track in missing)
        {
            if (ReferenceEquals(track, _sharedContext.CurrentTrack))
            {
                Stop();
                CurrentTrack = null;
            }

            Playlist.Remove(track);
        }

        if (_sharedContext.CurrentTrack is null)
        {
            CurrentTrack = Playlist.FirstOrDefault();
        }

        if (_sharedContext.SelectedTrack is not null && !Playlist.Contains(_sharedContext.SelectedTrack))
        {
            SelectedTrack = _sharedContext.CurrentTrack;
        }

        NotifyPlaylistChanged(markDirty: true);
    }

    private void NotifyPlaylistChanged(bool markDirty)
    {
        _sharedContext.IsPlaylistDirty = markDirty;
        _sharedContext.NotifyPlaylistSummaryChanged();
    }

    private void OnSharedContextPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (!string.IsNullOrEmpty(e.PropertyName))
        {
            OnPropertyChanged(e.PropertyName);
        }
    }

    private void OnSharedPlaylistSummaryChanged()
    {
        OnPropertyChanged(nameof(CurrentPlaylistTitle));
        OnPropertyChanged(nameof(PlaylistSummary));
    }

    private string BuildPlaylistSummary()
    {
        TimeSpan total = TimeSpan.FromTicks(Playlist.Sum(t => t.Duration.Ticks));
        string durationText = total.TotalHours >= 1.0 ? total.ToString(@"hh\:mm\:ss") : total.ToString(@"mm\:ss");
        string label = Playlist.Count == 1 ? "track" : "tracks";
        return $"{Playlist.Count} {label} • {durationText}";
    }

    private int PickRandomIndex(int excludedIndex)
    {
        int next = Random.Shared.Next(Playlist.Count);
        if (next == excludedIndex)
        {
            next = (next + 1) % Playlist.Count;
        }

        return next;
    }

    private void BeginSimulatedSeek(DeckSeekMode mode)
    {
        if ((RequiresPowerForPlayback && !_isPowered) || Playlist.Count == 0)
        {
            return;
        }

        if (_audioService.Status == AudioPlaybackStatus.Playing)
        {
            _audioService.Pause();
        }

        SetSeekMode(mode);
        _seekEndUtc = DateTime.UtcNow.AddSeconds(SimulatedSeekSeconds);
    }

    private void ClearSeekMode()
    {
        if (_seekMode != DeckSeekMode.None)
        {
            SetSeekMode(DeckSeekMode.None);
        }
    }

    private void SetSeekMode(DeckSeekMode mode)
    {
        _seekMode = mode;
        OnSeekModeChanged(mode);
    }

    private void PickAndAddFiles() => AddFiles(_filePickerService.PickAudioFiles());

    private void PickAndAddFolder()
    {
        string? folder = _filePickerService.PickFolder();
        if (!string.IsNullOrWhiteSpace(folder))
        {
            AddFiles(new[] { folder });
        }
    }

    private void OnPlaybackEnded(object? sender, EventArgs e)
    {
        if (_sharedContext.RepeatMode == PlaylistRepeatMode.One && _sharedContext.CurrentTrack is not null)
        {
            PlayTrack(_sharedContext.CurrentTrack);
            return;
        }

        if (_sharedContext.RepeatMode == PlaylistRepeatMode.Off && !_sharedContext.IsShuffleEnabled && _sharedContext.CurrentTrack is not null && Playlist.IndexOf(_sharedContext.CurrentTrack) >= Playlist.Count - 1)
        {
            Stop();
            return;
        }

        PlayNextTrack();
    }

    private void OnAnimationTick(object? sender, EventArgs e)
    {
        bool isActivelyPlaying = (!RequiresPowerForPlayback || _isPowered) && _audioService.Status == AudioPlaybackStatus.Playing;
        _sharedContext.ScreenSaverInhibitor.SetPreventScreenSaver(isActivelyPlaying);

        if (_seekMode != DeckSeekMode.None)
        {
            if (DateTime.UtcNow >= _seekEndUtc)
            {
                DeckSeekMode completedMode = _seekMode;
                ClearSeekMode();

                if (completedMode == DeckSeekMode.Rewind)
                {
                    PlayPreviousTrack();
                }
                else
                {
                    PlayNextTrack();
                }
            }
            else
            {
                float seekStep = _seekMode == DeckSeekMode.Rewind ? SeekReelAngleStep : -SeekReelAngleStep;
                _reelAngle = (_reelAngle + seekStep + 360.0f) % 360.0f;
            }
        }
        else if (isActivelyPlaying)
        {
            float angleStep = GetReelRotationStep();
            if (_isReelDeck)
            {
                // Apply unified speed boost across all reel-to-reel models without altering cassette decks.
                angleStep *= ReelPlaybackSpeedMultiplier;
            }

            _reelAngle = (_reelAngle - angleStep + 360.0f) % 360.0f;
        }

        RenderState = BuildRenderState();
        RenderInvalidated?.Invoke();
    }

    private DeckRenderState BuildRenderState()
    {
        TimeSpan pos = _audioService.CurrentPosition;
        TimeSpan dur = _audioService.TotalDuration;
        float progress = dur.TotalSeconds > 0 ? (float)Math.Clamp(pos.TotalSeconds / dur.TotalSeconds, 0.0, 1.0) : 0.0f;
        int rawCounter = (int)pos.TotalSeconds - _counterOffset;

        return new DeckRenderState
        {
            Status = _audioService.Status switch
            {
                AudioPlaybackStatus.Playing => PlaybackStatus.Playing,
                AudioPlaybackStatus.Paused => PlaybackStatus.Paused,
                _ => PlaybackStatus.Stopped
            },
            IsPowered = _isPowered,
            HasTrack = _sharedContext.CurrentTrack is not null,
            IsPlaylistOpen = _sharedContext.IsPlaylistOpen,
            CurrentTrackTitle = _sharedContext.CurrentTrack?.DisplayTitle ?? string.Empty,
            DeckDisplayName = _activeDeck.DisplayName,
            Rotation = _rotation,
            Position = pos,
            Duration = dur,
            ReelAngle = _reelAngle,
            TapeProgress = progress,
            CounterValue = rawCounter < 0 ? 0 : rawCounter,
            VuLeft = _audioService.VuLeft,
            VuRight = _audioService.VuRight,
            PeakLeft = _audioService.PeakLeft,
            PeakRight = _audioService.PeakRight,
            MasterVolume = _audioService.MasterVolume,
            VolumeLeft = _audioService.VolumeLeft,
            VolumeRight = _audioService.VolumeRight,
            Balance = _audioService.Balance,
            Bass = _audioService.Bass,
            Treble = _audioService.Treble,
            NoiseReduction = _audioService.NoiseReductionAmount,
            IsNoiseReductionEnabled = _audioService.IsNoiseReductionEnabled,
            IsMono = _audioService.IsMono,
            IsMuted = _audioService.IsMuted
        };
    }
}