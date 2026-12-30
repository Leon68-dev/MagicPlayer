using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;

namespace RetroPlayer.Base.ViewModels;

/// <summary>
/// Contract consumed by the shared SkiaSharp WPF deck host control to drive rendering, input, and window lifecycle.
/// </summary>
public interface IDeckHostViewModel : IPlaylistViewModel, IDisposable
{
    IDeckDefinition ActiveDeck { get; }
    DeckRotation Rotation { get; }

    event Action? RequestClose;
    event Action? RequestMinimize;
    event Action? RequestTogglePlaylist;
    event Action? RequestSwitchDeck;
    event Action? RenderInvalidated;

    void HandleDeckAction(DeckButtonAction action, bool isRightButton);
    void HandleControlValueChanged(DeckControlTarget target, float value);
    void AddFiles(IEnumerable<string> filePaths);
    void CycleRotation();
    void Play();
    void Pause();
}