using System.Windows;
using RetroPlayer.Base.Views;

namespace RetroPlayer.Devices.Services;

/// <summary>
/// WPF service owning the single shared PlaylistWindow instance and safely assigning its owner window.
/// </summary>
public sealed class WpfPlaylistWindowService : IPlaylistWindowService
{
    public PlaylistWindow SharedWindow { get; }

    public WpfPlaylistWindowService()
    {
        SharedWindow = new PlaylistWindow("Playlist", "PLAYLIST");
        SharedWindow.IsVisibleChanged += OnSharedWindowVisibilityChanged;
    }

    /// <summary>
    /// Updates the shared playlist window title and ensures its owner is bound once the main window is loaded.
    /// </summary>
    public void UpdateTitle(string title)
    {
        EnsureOwnerAssigned();

        if (!string.IsNullOrWhiteSpace(title))
        {
            SharedWindow.Title = title;
        }
    }

    private void OnSharedWindowVisibilityChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (e.NewValue is true)
        {
            EnsureOwnerAssigned();
        }
    }

    private void EnsureOwnerAssigned()
    {
        if (SharedWindow.Owner is not null)
        {
            return;
        }

        Window? owner = Application.Current?.MainWindow;
        if (owner is not null && owner.IsLoaded)
        {
            SharedWindow.Owner = owner;
        }
    }
}