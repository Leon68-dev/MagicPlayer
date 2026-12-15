using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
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

    public PlaylistWindow()
    {
        InitializeComponent();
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

    private void OnSliderMouseDown(object sender, MouseButtonEventArgs e) => _isDraggingSlider = true;

    private void OnSliderMouseUp(object sender, MouseButtonEventArgs e)
    {
        if (!_isDraggingSlider)
        {
            return;
        }

        _isDraggingSlider = false;
        if (sender is Slider slider && DataContext is IPlaylistViewModel vm && vm.CurrentTrack is not null)
        {
            double targetSeconds = slider.Value * vm.RenderState.Duration.TotalSeconds;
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
}