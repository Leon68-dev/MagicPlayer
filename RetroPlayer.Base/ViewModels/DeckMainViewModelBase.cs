using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Windows.Threading;
using RetroPlayer.Audio.Abstractions;
using RetroPlayer.Audio.Models;
using RetroPlayer.Base.Services;
using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;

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
    private readonly DispatcherTimer _animationTimer;

    private IDeckDefinition _activeDeck;
    private TrackItem? _currentTrack;
    private DeckRotation _rotation;
    private DeckRenderState _renderState;

    private float _reelAngle;
    private int _counterOffset;
    private bool _isPowered = true;
    private bool _isPlaylistOpen;
    private bool _isDisposed;
    private DeckSeekMode _seekMode = DeckSeekMode.None;
    private DateTime _seekEndUtc;

    public ObservableCollection<TrackItem> Playlist { get; } = new();

    public IDeckDefinition ActiveDeck { get => _activeDeck; protected set => SetProperty(ref _activeDeck, value); }
    public TrackItem? CurrentTrack { get => _currentTrack; set => SetProperty(ref _currentTrack, value); }
    public DeckRotation Rotation { get => _rotation; set => SetProperty(ref _rotation, value); }
    public DeckRenderState RenderState { get => _renderState; private set => SetProperty(ref _renderState, value); }
    public bool IsPlaylistOpen { get => _isPlaylistOpen; set => SetProperty(ref _isPlaylistOpen, value); }

    protected IAudioPlayerService AudioService => _audioService;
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
    public RelayCommand AddFilesCommand { get; }
    public RelayCommand<TrackItem> RemoveTrackCommand { get; }
    public RelayCommand ClearPlaylistCommand { get; }
    public RelayCommand TogglePlaylistCommand { get; }
    public RelayCommand RotateDeckCommand { get; }

    ICommand IPlaylistViewModel.AddFilesCommand => AddFilesCommand;
    ICommand IPlaylistViewModel.ClearPlaylistCommand => ClearPlaylistCommand;

    public event Action? RequestClose;
    public event Action? RequestMinimize;
    public event Action? RequestTogglePlaylist;
    public event Action? RenderInvalidated;

    protected DeckMainViewModelBase(IAudioPlayerService audioService, IFilePickerService filePickerService, IDeckSettingsService<TSettings> settingsService)
    {
        _audioService = audioService ?? throw new ArgumentNullException(nameof(audioService));
        _filePickerService = filePickerService ?? throw new ArgumentNullException(nameof(filePickerService));
        _settingsService = settingsService ?? throw new ArgumentNullException(nameof(settingsService));

        _activeDeck = CreateDeck();
        _audioService.VolumeMode = _activeDeck.VolumeMode == DeckVolumeMode.DualChannels ? AudioVolumeMode.DualChannels : AudioVolumeMode.MasterAndBalance;

        TSettings settings = _settingsService.Load();
        ApplyBaseSettings(settings);
        OnSettingsLoaded(settings);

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
    /// Loads and plays the specified track from the playlist when playback is permitted.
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
    /// Adds validated audio files to the playlist and begins playback if stopped.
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

        OnAfterControlValueChanged(target, value);
    }

    /// <summary>
    /// Saves current audio, switch, and orientation settings to persistent storage.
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

        OnSavingSettings(settings);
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

    private void OnPlaybackEnded(object? sender, EventArgs e) => PlayNextTrack();

    private void OnAnimationTick(object? sender, EventArgs e)
    {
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
        else if ((!RequiresPowerForPlayback || _isPowered) && _audioService.Status == AudioPlaybackStatus.Playing)
        {
            float angleStep = GetReelRotationStep();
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