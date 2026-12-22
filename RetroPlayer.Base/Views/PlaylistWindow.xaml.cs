using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using RetroPlayer.Audio.Models;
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

        ApplySearchFilter();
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

    private void OnTrackDoubleClicked(object sender, MouseButtonEventArgs e)
    {
        if (sender is ListBox listBox && listBox.SelectedItem is TrackItem track && DataContext is IPlaylistViewModel vm)
        {
            vm.PlayTrack(track);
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

    private void OnWindowPreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (DataContext is not IPlaylistViewModel vm)
        {
            return;
        }

        Key key = e.Key == Key.System ? e.SystemKey : e.Key;
        ModifierKeys modifiers = Keyboard.Modifiers;

        if (modifiers == (ModifierKeys.Control | ModifierKeys.Shift) && key == Key.S)
        {
            vm.SavePlaylistAsCommand.Execute(null);
            e.Handled = true;
            return;
        }

        if (modifiers == ModifierKeys.Control)
        {
            switch (key)
            {
                case Key.N:
                    vm.NewPlaylistCommand.Execute(null);
                    e.Handled = true;
                    return;

                case Key.O:
                    vm.OpenPlaylistCommand.Execute(null);
                    e.Handled = true;
                    return;

                case Key.S:
                    vm.SavePlaylistCommand.Execute(null);
                    e.Handled = true;
                    return;
            }
        }

        if (modifiers == ModifierKeys.Alt)
        {
            if (key == Key.Up)
            {
                vm.MoveTrackUpCommand.Execute(vm.SelectedTrack);
                e.Handled = true;
                return;
            }

            if (key == Key.Down)
            {
                vm.MoveTrackDownCommand.Execute(vm.SelectedTrack);
                e.Handled = true;
                return;
            }
        }

        if (SearchTextBox.IsKeyboardFocusWithin)
        {
            if (key == Key.Escape)
            {
                SearchTextBox.Text = string.Empty;
                TracksListBox.Focus();
                e.Handled = true;
            }

            return;
        }

        if (key == Key.Delete && vm.SelectedTrack is not null)
        {
            vm.RemoveTrackCommand.Execute(vm.SelectedTrack);
            e.Handled = true;
        }
        else if (key == Key.Enter && TracksListBox.IsKeyboardFocusWithin && vm.SelectedTrack is not null)
        {
            vm.PlayTrack(vm.SelectedTrack);
            e.Handled = true;
        }
    }

    private void OnSortMenuButtonClick(object sender, RoutedEventArgs e)
    {
        if (SortMenuButton.ContextMenu is ContextMenu menu)
        {
            menu.PlacementTarget = SortMenuButton;
            menu.Placement = PlacementMode.Bottom;
            menu.DataContext = DataContext;
            menu.IsOpen = true;
        }
    }

    private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        ClearSearchButton.Visibility = string.IsNullOrEmpty(SearchTextBox.Text) ? Visibility.Collapsed : Visibility.Visible;
        ApplySearchFilter();
    }

    private void OnClearSearchClicked(object sender, RoutedEventArgs e)
    {
        SearchTextBox.Text = string.Empty;
        SearchTextBox.Focus();
    }

    private void ApplySearchFilter()
    {
        if (DataContext is not IPlaylistViewModel vm)
        {
            return;
        }

        ICollectionView view = CollectionViewSource.GetDefaultView(vm.Playlist);
        if (view is null)
        {
            return;
        }

        string query = SearchTextBox.Text.Trim();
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

    private void OnContextMenuPlayClicked(object sender, RoutedEventArgs e)
    {
        if (DataContext is IPlaylistViewModel vm && ResolveTrackFromMenuItem(sender) is TrackItem track)
        {
            vm.PlayTrack(track);
        }
    }

    private void OnContextMenuOpenLocationClicked(object sender, RoutedEventArgs e)
    {
        if (ResolveTrackFromMenuItem(sender) is TrackItem track && File.Exists(track.FilePath))
        {
            Process.Start(new ProcessStartInfo("explorer.exe", $"/select,\"{track.FilePath}\"") { UseShellExecute = true });
        }
    }

    private void OnContextMenuCopyPathClicked(object sender, RoutedEventArgs e)
    {
        if (ResolveTrackFromMenuItem(sender) is TrackItem track)
        {
            Clipboard.SetText(track.FilePath);
        }
    }

    private static TrackItem? ResolveTrackFromMenuItem(object sender)
    {
        if (sender is MenuItem menuItem && menuItem.Parent is ContextMenu menu && menu.PlacementTarget is FrameworkElement element && element.DataContext is TrackItem track)
        {
            return track;
        }

        return null;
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