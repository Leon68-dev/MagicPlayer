using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using RetroPlayer.Base.ViewModels;

namespace RetroPlayer.Base.Views;

/// <summary>
/// Shared playlist and track-seeking window bound to IPlaylistViewModel.
/// </summary>
public partial class PlaylistWindow : Window
{
    private bool _isDraggingSlider;
    private bool _isThumbDragging;
    private INotifyPropertyChanged? _subscribedViewModel;

    public PlaylistWindow()
    {
        InitializeComponent();
        DataContextChanged += OnDataContextChanged;
    }

    public PlaylistWindow(string title, string playlistHeader) : this()
    {
        if (!string.IsNullOrWhiteSpace(title))
        {
            Title = title;
        }

        if (!string.IsNullOrWhiteSpace(playlistHeader))
        {
            PlaylistHeaderTextBlock.Text = playlistHeader;
        }
    }

    /// <summary>
    /// Intercepts window closing to hide the window instead of destroying it.
    /// </summary>
    protected override void OnClosing(CancelEventArgs e)
    {
        e.Cancel = true;
        Hide();
        if (DataContext is IPlaylistViewModel vm)
        {
            vm.IsPlaylistOpen = false;
        }
    }

    private void OnDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (_subscribedViewModel is not null)
        {
            _subscribedViewModel.PropertyChanged -= OnViewModelPropertyChanged;
            _subscribedViewModel = null;
        }

        if (e.NewValue is INotifyPropertyChanged notifyViewModel)
        {
            _subscribedViewModel = notifyViewModel;
            _subscribedViewModel.PropertyChanged += OnViewModelPropertyChanged;
        }

        SyncSliderFromViewModel();
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (!_isDraggingSlider && (e.PropertyName == nameof(IPlaylistViewModel.RenderState) || string.IsNullOrEmpty(e.PropertyName)))
        {
            SyncSliderFromViewModel();
        }
    }

    private void SyncSliderFromViewModel()
    {
        if (DataContext is IPlaylistViewModel vm && vm.CurrentTrack is not null && vm.RenderState.Duration.TotalSeconds > 0.0)
        {
            TrackSlider.Value = Math.Clamp(vm.RenderState.TapeProgress, 0.0, 1.0);
            return;
        }

        TrackSlider.Value = 0.0;
    }

    private void OnSliderMouseDown(object sender, MouseButtonEventArgs e)
    {
        _isDraggingSlider = true;

        if (TrackSlider.Template.FindName("PART_Track", TrackSlider) is Track track && (track.Thumb is null || !track.Thumb.IsMouseOver))
        {
            TrackSlider.CaptureMouse();
        }
    }

    private void OnSliderMouseMove(object sender, MouseEventArgs e)
    {
        if (!_isDraggingSlider || _isThumbDragging || e.LeftButton != MouseButtonState.Pressed)
        {
            return;
        }

        if (TrackSlider.Template.FindName("PART_Track", TrackSlider) is Track track)
        {
            double value = track.ValueFromPoint(e.GetPosition(track));
            TrackSlider.Value = Math.Clamp(value, TrackSlider.Minimum, TrackSlider.Maximum);
        }
    }

    private void OnSliderMouseUp(object sender, MouseButtonEventArgs e) => CommitSliderSeek();

    private void OnSliderDragStarted(object sender, DragStartedEventArgs e)
    {
        _isDraggingSlider = true;
        _isThumbDragging = true;
    }

    private void OnSliderDragCompleted(object sender, DragCompletedEventArgs e)
    {
        _isThumbDragging = false;
        CommitSliderSeek();
    }

    private void CommitSliderSeek()
    {
        if (!_isDraggingSlider)
        {
            return;
        }

        _isDraggingSlider = false;
        _isThumbDragging = false;

        if (TrackSlider.IsMouseCaptured)
        {
            TrackSlider.ReleaseMouseCapture();
        }

        if (DataContext is IPlaylistViewModel vm && vm.CurrentTrack is not null && vm.RenderState.Duration.TotalSeconds > 0.0)
        {
            double targetSeconds = TrackSlider.Value * vm.RenderState.Duration.TotalSeconds;
            vm.SeekRelative(targetSeconds - vm.RenderState.Position.TotalSeconds);
        }
    }

    private void OnWindowDragOver(object sender, DragEventArgs e)
    {
        if (e.Data.GetDataPresent(DataFormats.FileDrop))
        {
            e.Effects = DragDropEffects.Copy;
            e.Handled = true;
        }
    }

    private void OnWindowDrop(object sender, DragEventArgs e)
    {
        if (DataContext is IPlaylistViewModel vm && e.Data.GetDataPresent(DataFormats.FileDrop) && e.Data.GetData(DataFormats.FileDrop) is string[] files && files.Length > 0)
        {
            vm.AddFiles(files);
            e.Handled = true;
        }
    }
}

/// <summary>
/// Compares two track references to highlight the currently playing item in the playlist.
/// </summary>
public sealed class TrackMatchConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture) => values.Length >= 2 && values[0] is not null && ReferenceEquals(values[0], values[1]);

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture) => throw new NotSupportedException();
}