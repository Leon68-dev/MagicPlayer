using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using MagicPlayer.Audio.Models;
using MagicPlayer.Vesna211.ViewModels;

namespace MagicPlayer.Vesna211.Views;

/// <summary>
/// Interaction logic for the external CassetteWindow.
/// </summary>
public partial class CassetteWindow : Window
{
    private bool _isDraggingSlider;

    public CassetteWindow()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Intercepts window closing to hide the window instead of destroying it.
    /// </summary>
    protected override void OnClosing(CancelEventArgs e)
    {
        e.Cancel = true;
        Hide();
        if (DataContext is MainViewModel vm)
        {
            vm.IsPlaylistOpen = false;
        }
    }

    private void OnSliderMouseDown(object sender, MouseButtonEventArgs e) => _isDraggingSlider = true;

    private void OnSliderMouseUp(object sender, MouseButtonEventArgs e)
    {
        _isDraggingSlider = false;
        if (sender is Slider slider && DataContext is MainViewModel vm && vm.CurrentTrack is not null)
        {
            double targetSeconds = slider.Value * vm.RenderState.Duration.TotalSeconds;
            vm.SeekRelative(targetSeconds - vm.RenderState.Position.TotalSeconds);
        }
    }

    private void OnTrackDoubleClicked(object sender, MouseButtonEventArgs e)
    {
        if (sender is ListBox listBox && listBox.SelectedItem is TrackItem track && DataContext is MainViewModel vm)
        {
            vm.PlayTrack(track);
        }
    }
}