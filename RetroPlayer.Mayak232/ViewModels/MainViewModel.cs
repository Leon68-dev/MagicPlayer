using System.Collections.ObjectModel;
using System.Windows.Threading;
using RetroPlayer.Audio.Abstractions;
using RetroPlayer.Audio.Models;
using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using RetroPlayer.Mayak232.Decks;
using RetroPlayer.Mayak232.Services;
using RetroPlayer.Mayak232.Widgets;

namespace RetroPlayer.Mayak232.ViewModels;

/// <summary>
/// Main player ViewModel coordinating audio playback, playlist management, Mayak-232 telemetry, and UI commands.
/// </summary>
public sealed class MainViewModel : ObservableObject, IDisposable
{
    private readonly IDeckSettingsService _settingsService;
    private readonly IAudioPlayerService _audioService;
    private readonly IFilePickerService _filePickerService;
    private readonly DispatcherTimer _animationTimer;
    private readonly Mayak232DeckDefinition _mayak232Deck;

    private IDeckDefinition _activeDeck;
    private TrackItem? _currentTrack;
    private DeckRenderState _renderState;

    private float _reelAngle;
    private int _counterOffset;
    private bool _isPlaylistOpen;
    private bool _isDisposed;

    public ObservableCollection<TrackItem> Playlist { get; } = new();

    public IDeckDefinition ActiveDeck { get => _activeDeck; set => SetProperty(ref _activeDeck, value); }
    public TrackItem? CurrentTrack { get => _currentTrack; set => SetProperty(ref _currentTrack, value); }
    public DeckRotation Rotation => DeckRotation.Deg0;
    public DeckRenderState RenderState { get => _renderState; private set => SetProperty(ref _renderState, value); }
    public bool IsPlaylistOpen { get => _isPlaylistOpen; set => SetProperty(ref _isPlaylistOpen, value); }

    public RelayCommand PlayCommand { get; }
    public RelayCommand PauseCommand { get; }
    public RelayCommand StopCommand { get; }
    public RelayCommand NextTrackCommand { get; }
    public RelayCommand PreviousTrackCommand { get; }
    public RelayCommand AddFilesCommand { get; }
    public RelayCommand<TrackItem> RemoveTrackCommand { get; }
    public RelayCommand ClearPlaylistCommand { get; }
    public RelayCommand TogglePlaylistCommand { get; }

    public event Action? RequestClose;
    public event Action? RequestMinimize;
    public event Action? RequestTogglePlaylist;
    public event Action? RenderInvalidated;

    public MainViewModel(IAudioPlayerService audioService, IFilePickerService filePickerService, IDeckSettingsService settingsService)
    {
        _audioService = audioService ?? throw new ArgumentNullException(nameof(audioService));
        _filePickerService = filePickerService ?? throw new ArgumentNullException(nameof(filePickerService));
        _settingsService = settingsService ?? throw new ArgumentNullException(nameof(settingsService));

        _mayak232Deck = new Mayak232DeckDefinition();
        _activeDeck = _mayak232Deck;
        _audioService.VolumeMode = AudioVolumeMode.DualChannels;

        DeckSettings settings = _settingsService.Load();
        _audioService.VolumeLeft = settings.VolumeLeft;
        _audioService.VolumeRight = settings.VolumeRight;
        _audioService.Bass = settings.Bass;
        _audioService.Treble = settings.Treble;
        _audioService.IsMono = settings.IsMono;
        _audioService.IsNoiseReductionEnabled = settings.IsNoiseReductionEnabled;
        _mayak232Deck.AuxState.SelectedTapeType = (Mayak232TapeType)settings.TapeTypeIndex;
        _mayak232Deck.AuxState.IsMemoryEnabled = settings.IsMemoryEnabled;

        _audioService.PlaybackEnded += OnPlaybackEnded;
        _renderState = BuildRenderState();

        PlayCommand = new RelayCommand(Play);
        PauseCommand = new RelayCommand(Pause);
        StopCommand = new RelayCommand(Stop);
        NextTrackCommand = new RelayCommand(PlayNextTrack);
        PreviousTrackCommand = new RelayCommand(PlayPreviousTrack);
        AddFilesCommand = new RelayCommand(PickAndAddFiles);
        RemoveTrackCommand = new RelayCommand<TrackItem>(RemoveTrack);
        ClearPlaylistCommand = new RelayCommand(ClearPlaylist);
        TogglePlaylistCommand = new RelayCommand(TogglePlaylist);

        _animationTimer = new DispatcherTimer(DispatcherPriority.Render) { Interval = TimeSpan.FromMilliseconds(20) };
        _animationTimer.Tick += OnAnimationTick;
        _animationTimer.Start();
    }

    /// <summary>
    /// Starts or resumes playback of the active track or the first track in the playlist.
    /// </summary>
    public void Play()
    {
        if (!_mayak232Deck.AuxState.IsPowerOn)
        {
            return;
        }

        if (_currentTrack is null && Playlist.Count > 0)
        {
            PlayTrack(Playlist[0]);
            return;
        }

        if (_currentTrack is not null && _audioService.Status != AudioPlaybackStatus.Playing)
        {
            _audioService.Play();
        }
    }

    /// <summary>
    /// Pauses active playback.
    /// </summary>
    public void Pause() => _audioService.Pause();

    /// <summary>
    /// Stops playback and rewinds to the start of the current track.
    /// </summary>
    public void Stop() => _audioService.Stop();

    /// <summary>
    /// Skips to the next track in the playlist.
    /// </summary>
    public void PlayNextTrack()
    {
        if (Playlist.Count == 0)
        {
            return;
        }

        int nextIndex = _currentTrack is null ? 0 : (Playlist.IndexOf(_currentTrack) + 1) % Playlist.Count;
        PlayTrack(Playlist[nextIndex]);
    }

    /// <summary>
    /// Skips to the previous track in the playlist.
    /// </summary>
    public void PlayPreviousTrack()
    {
        if (Playlist.Count == 0)
        {
            return;
        }

        int prevIndex = _currentTrack is null ? 0 : (Playlist.IndexOf(_currentTrack) - 1 + Playlist.Count) % Playlist.Count;
        PlayTrack(Playlist[prevIndex]);
    }

    /// <summary>
    /// Plays the specified track from the playlist.
    /// </summary>
    public void PlayTrack(TrackItem? track)
    {
        if (track is null || !_mayak232Deck.AuxState.IsPowerOn)
        {
            return;
        }

        CurrentTrack = track;
        _audioService.Load(track.FilePath);
        _audioService.Play();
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
    /// Adds validated audio files to the playlist and begins playback if currently stopped.
    /// </summary>
    public void AddFiles(IEnumerable<string> filePaths)
    {
        bool wasEmpty = Playlist.Count == 0;
        foreach (string path in filePaths)
        {
            if (_filePickerService.IsSupportedAudioFile(path))
            {
                TimeSpan duration = _audioService.ReadDuration(path);
                Playlist.Add(new TrackItem { FilePath = path, Duration = duration });
            }
        }

        if (wasEmpty && Playlist.Count > 0)
        {
            PlayTrack(Playlist[0]);
        }
    }

    /// <summary>
    /// Removes the specified track from the playlist.
    /// </summary>
    public void RemoveTrack(TrackItem? track)
    {
        if (track is null)
        {
            return;
        }

        bool isCurrent = ReferenceEquals(track, _currentTrack);
        Playlist.Remove(track);
        if (isCurrent)
        {
            Stop();
            CurrentTrack = Playlist.FirstOrDefault();
        }
    }

    /// <summary>
    /// Clears all tracks from the playlist and stops playback.
    /// </summary>
    public void ClearPlaylist()
    {
        Stop();
        Playlist.Clear();
        CurrentTrack = null;
    }

    /// <summary>
    /// Toggles the visibility state of the external cassette playlist window.
    /// </summary>
    public void TogglePlaylist()
    {
        IsPlaylistOpen = !IsPlaylistOpen;
        RequestTogglePlaylist?.Invoke();
    }

    /// <summary>
    /// Resets the mechanical tape counter offset to the current track progress.
    /// </summary>
    public void ResetCounter() => _counterOffset = (int)_audioService.CurrentPosition.TotalSeconds;

    /// <summary>
    /// Handles visual deck button triggers and executes corresponding player commands.
    /// </summary>
    public void HandleDeckAction(DeckButtonAction action, bool isRightButton)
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
            case DeckButtonAction.Stop:
                Stop();
                break;
            case DeckButtonAction.Rewind:
                if (isRightButton)
                {
                    SeekRelative(-5.0);
                }
                else
                {
                    PlayPreviousTrack();
                }
                break;
            case DeckButtonAction.FastForward:
                if (isRightButton)
                {
                    SeekRelative(5.0);
                }
                else
                {
                    PlayNextTrack();
                }
                break;
            case DeckButtonAction.Eject:
            case DeckButtonAction.OpenPlaylist:
                TogglePlaylist();
                break;
            case DeckButtonAction.ResetCounter:
                ResetCounter();
                break;
            case DeckButtonAction.ToggleNoiseReduction:
                _audioService.IsNoiseReductionEnabled = !_audioService.IsNoiseReductionEnabled;
                break;
            case DeckButtonAction.ToggleMute:
                _audioService.IsMuted = !_audioService.IsMuted;
                break;
            case DeckButtonAction.TogglePower:
                _mayak232Deck.AuxState.IsPowerOn = !_mayak232Deck.AuxState.IsPowerOn;
                if (!_mayak232Deck.AuxState.IsPowerOn)
                {
                    Stop();
                }
                break;
            case DeckButtonAction.MinimizeWindow:
                RequestMinimize?.Invoke();
                break;
            case DeckButtonAction.CloseWindow:
                RequestClose?.Invoke();
                break;
        }
    }
    
    /// <summary>
    /// Handles continuous knob adjustments from the interactive deck canvas.
    /// </summary>
    public void HandleControlValueChanged(DeckControlTarget target, float value)
    {
        switch (target)
        {
            case DeckControlTarget.VolumeLeft:
                _audioService.VolumeLeft = value;
                break;
            case DeckControlTarget.VolumeRight:
                _audioService.VolumeRight = value;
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
    }

    /// <summary>
    /// Saves current dual channel volumes, tone controls, switch states, and tape type preference to disk.
    /// </summary>
    public void SaveSettings()
    {
        DeckSettings settings = new()
        {
            VolumeLeft = _audioService.VolumeLeft,
            VolumeRight = _audioService.VolumeRight,
            Bass = _audioService.Bass,
            Treble = _audioService.Treble,
            IsMono = _audioService.IsMono,
            IsNoiseReductionEnabled = _audioService.IsNoiseReductionEnabled,
            TapeTypeIndex = (int)_mayak232Deck.AuxState.SelectedTapeType,
            IsMemoryEnabled = _mayak232Deck.AuxState.IsMemoryEnabled
        };

        _settingsService.Save(settings);
    }

    /// <summary>
    /// Disposes ViewModel resources, timers, and playback pipelines.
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
        _audioService.PlaybackEnded -= OnPlaybackEnded;
        _audioService.Dispose();
    }

    private void PickAndAddFiles() => AddFiles(_filePickerService.PickAudioFiles());

    private void OnPlaybackEnded(object? sender, EventArgs e) => PlayNextTrack();

    private void OnAnimationTick(object? sender, EventArgs e)
    {
        if (_audioService.Status == AudioPlaybackStatus.Playing)
        {
            _reelAngle = (_reelAngle - 3.2f + 360.0f) % 360.0f;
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

        bool isPowerOn = _mayak232Deck.AuxState.IsPowerOn;

        return new DeckRenderState
        {
            Status = _audioService.Status switch
            {
                AudioPlaybackStatus.Playing => PlaybackStatus.Playing,
                AudioPlaybackStatus.Paused => PlaybackStatus.Paused,
                _ => PlaybackStatus.Stopped
            },
            IsPowered = isPowerOn,
            HasTrack = _currentTrack is not null,
            IsPlaylistOpen = _isPlaylistOpen,
            CurrentTrackTitle = _currentTrack?.DisplayTitle ?? string.Empty,
            DeckDisplayName = _activeDeck.DisplayName,
            Rotation = DeckRotation.Deg0,
            Position = pos,
            Duration = dur,
            ReelAngle = _reelAngle,
            TapeProgress = progress,
            CounterValue = rawCounter < 0 ? 0 : rawCounter,
            VuLeft = isPowerOn ? _audioService.VuLeft : 0.0f,
            VuRight = isPowerOn ? _audioService.VuRight : 0.0f,
            PeakLeft = isPowerOn && _audioService.PeakLeft,
            PeakRight = isPowerOn && _audioService.PeakRight,
            MasterVolume = (_audioService.VolumeLeft + _audioService.VolumeRight) * 0.5f,
            VolumeLeft = _audioService.VolumeLeft,
            VolumeRight = _audioService.VolumeRight,
            Balance = 0.5f,
            Bass = _audioService.Bass,
            Treble = _audioService.Treble,
            NoiseReduction = _audioService.NoiseReductionAmount,
            IsNoiseReductionEnabled = _audioService.IsNoiseReductionEnabled,
            IsMono = _audioService.IsMono,
            IsMuted = _audioService.IsMuted
        };
    }
}