using System.Collections.ObjectModel;
using System.Windows.Threading;
using RetroPlayer.Audio.Abstractions;
using RetroPlayer.Audio.Models;
using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using RetroPlayer.Jupiter203.Decks;
using RetroPlayer.Jupiter203.Services;
using RetroPlayer.Jupiter203.Widgets;

namespace RetroPlayer.Jupiter203.ViewModels;

/// <summary>
/// Main player ViewModel coordinating dual-channel audio playback, playlist management, power state, and deck telemetry.
/// </summary>
public sealed class MainViewModel : ObservableObject, IDisposable
{
    private readonly IDeckSettingsService _settingsService;
    private readonly IAudioPlayerService _audioService;
    private readonly IFilePickerService _filePickerService;
    private readonly DispatcherTimer _animationTimer;

    private IDeckDefinition _activeDeck;
    private TrackItem? _currentTrack;
    private DeckRotation _rotation;
    private DeckRenderState _renderState;

    private float _reelAngle;
    private int _counterOffset;
    private bool _isPowered;
    private bool _isPlaylistOpen;
    private bool _isDisposed;
    private DateTime _seekEndUtc;

    public ObservableCollection<TrackItem> Playlist { get; } = new();

    public IDeckDefinition ActiveDeck { get => _activeDeck; set => SetProperty(ref _activeDeck, value); }
    public TrackItem? CurrentTrack { get => _currentTrack; set => SetProperty(ref _currentTrack, value); }
    public DeckRotation Rotation { get => _rotation; set => SetProperty(ref _rotation, value); }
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
    public RelayCommand RotateDeckCommand { get; }

    public event Action? RequestClose;
    public event Action? RequestMinimize;
    public event Action? RequestTogglePlaylist;
    public event Action? RenderInvalidated;

    public MainViewModel(IAudioPlayerService audioService, IFilePickerService filePickerService, IDeckSettingsService settingsService)
    {
        _audioService = audioService ?? throw new ArgumentNullException(nameof(audioService));
        _filePickerService = filePickerService ?? throw new ArgumentNullException(nameof(filePickerService));
        _settingsService = settingsService ?? throw new ArgumentNullException(nameof(settingsService));

        Nota203DeckDefinition notaDeck = new();
        _activeDeck = notaDeck;
        _audioService.VolumeMode = AudioVolumeMode.DualChannels;

        DeckSettings settings = _settingsService.Load();
        _rotation = settings.Rotation;
        _isPowered = settings.IsPowered;
        _audioService.VolumeLeft = settings.VolumeLeft;
        _audioService.VolumeRight = settings.VolumeRight;
        _audioService.Bass = settings.Bass;
        _audioService.Treble = settings.Treble;
        _audioService.NoiseReductionAmount = settings.NoiseReductionAmount;
        _audioService.IsNoiseReductionEnabled = settings.IsNoiseReductionEnabled;
        _audioService.IsMono = settings.IsMono;

        notaDeck.SpeedState.TapeSpeed = settings.TapeSpeed == 19 ? 19 : 9;
        notaDeck.TrackState.ApplyMonoState(settings.IsMono);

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
        RotateDeckCommand = new RelayCommand(CycleRotation);

        _animationTimer = new DispatcherTimer(DispatcherPriority.Render) { Interval = TimeSpan.FromMilliseconds(20) };
        _animationTimer.Tick += OnAnimationTick;
        _animationTimer.Start();
    }

    /// <summary>
    /// Starts or resumes playback of the active track when the deck is powered on.
    /// </summary>
    public void Play()
    {
        if (!_isPowered)
        {
            return;
        }

        ClearSeekMode();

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
    /// Stops playback and cancels any active seek simulation.
    /// </summary>
    public void Stop()
    {
        ClearSeekMode();
        _audioService.Stop();
    }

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
    /// Loads and plays the specified track if the deck is powered on.
    /// </summary>
    public void PlayTrack(TrackItem? track)
    {
        if (track is null)
        {
            return;
        }

        ClearSeekMode();
        CurrentTrack = track;
        _audioService.Load(track.FilePath);

        if (_isPowered)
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
    /// Adds validated audio files to the playlist and begins playback if stopped and powered on.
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
    /// Toggles the visibility state of the external reel playlist window.
    /// </summary>
    public void TogglePlaylist()
    {
        IsPlaylistOpen = !IsPlaylistOpen;
        RequestTogglePlaylist?.Invoke();
    }

    /// <summary>
    /// Toggles the physical canvas rotation between 180 degrees and 0 degrees.
    /// </summary>
    public void CycleRotation() => Rotation = Rotation == DeckRotation.Deg180 ? DeckRotation.Deg0 : DeckRotation.Deg180;

    /// <summary>
    /// Resets the mechanical tape counter offset to the current track progress.
    /// </summary>
    public void ResetCounter() => _counterOffset = (int)_audioService.CurrentPosition.TotalSeconds;

    /// <summary>
    /// Toggles main power; powering off stops playback and extinguishes deck lamps and meter illumination.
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
                    BeginSimulatedSeek(NotaSeekMode.Rewind);
                }
                break;

            case DeckButtonAction.FastForward:
                if (isRightButton)
                {
                    SeekRelative(5.0);
                }
                else
                {
                    BeginSimulatedSeek(NotaSeekMode.FastForward);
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

            case DeckButtonAction.RotateDeck:
                CycleRotation();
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

            case DeckControlTarget.NoiseReduction:
                _audioService.NoiseReductionAmount = value;
                break;
        }
    }

    /// <summary>
    /// Saves current channel levels, fixed tone profile, noise reduction, speed, power, and orientation settings.
    /// </summary>
    public void SaveSettings()
    {
        int speed = (_activeDeck as Nota203DeckDefinition)?.SpeedState.TapeSpeed ?? 9;

        DeckSettings settings = new()
        {
            VolumeLeft = _audioService.VolumeLeft,
            VolumeRight = _audioService.VolumeRight,
            Bass = _audioService.Bass,
            Treble = _audioService.Treble,
            NoiseReductionAmount = _audioService.NoiseReductionAmount,
            TapeSpeed = speed,
            IsMono = _audioService.IsMono,
            IsNoiseReductionEnabled = _audioService.IsNoiseReductionEnabled,
            IsPowered = _isPowered,
            Rotation = _rotation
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

    private void BeginSimulatedSeek(NotaSeekMode mode)
    {
        if (!_isPowered || Playlist.Count == 0)
        {
            return;
        }

        if (_activeDeck is not Nota203DeckDefinition notaDeck)
        {
            if (mode == NotaSeekMode.Rewind)
            {
                PlayPreviousTrack();
            }
            else
            {
                PlayNextTrack();
            }
            return;
        }

        if (_audioService.Status == AudioPlaybackStatus.Playing)
        {
            _audioService.Pause();
        }

        notaDeck.TransportState.SeekMode = mode;
        _seekEndUtc = DateTime.UtcNow.AddSeconds(3.0);
    }

    private void ClearSeekMode()
    {
        if (_activeDeck is Nota203DeckDefinition notaDeck)
        {
            notaDeck.TransportState.SeekMode = NotaSeekMode.None;
        }
    }

    private void PickAndAddFiles() => AddFiles(_filePickerService.PickAudioFiles());

    private void OnPlaybackEnded(object? sender, EventArgs e) => PlayNextTrack();

    private void OnAnimationTick(object? sender, EventArgs e)
    {
        if (_activeDeck is Nota203DeckDefinition notaDeck && notaDeck.TransportState.SeekMode != NotaSeekMode.None)
        {
            if (DateTime.UtcNow >= _seekEndUtc)
            {
                NotaSeekMode completedMode = notaDeck.TransportState.SeekMode;
                notaDeck.TransportState.SeekMode = NotaSeekMode.None;

                if (completedMode == NotaSeekMode.Rewind)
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
                float seekStep = notaDeck.TransportState.SeekMode == NotaSeekMode.Rewind ? 16.0f : -16.0f;
                _reelAngle = (_reelAngle + seekStep + 360.0f) % 360.0f;
            }
        }
        else if (_isPowered && _audioService.Status == AudioPlaybackStatus.Playing)
        {
            int speed = (_activeDeck as Nota203DeckDefinition)?.SpeedState.TapeSpeed ?? 9;
            float angleStep = speed == 19 ? 5.4f : 2.8f;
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
            HasTrack = _currentTrack is not null,
            IsPlaylistOpen = _isPlaylistOpen,
            CurrentTrackTitle = _currentTrack?.DisplayTitle ?? string.Empty,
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