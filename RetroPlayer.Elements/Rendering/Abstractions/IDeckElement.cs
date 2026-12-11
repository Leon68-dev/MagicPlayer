using RetroPlayer.Elements.Models;
using SkiaSharp;

namespace RetroPlayer.Elements.Rendering.Abstractions;

/// <summary>
/// Base contract for any visual component on a tape deck.
/// </summary>
public interface IDeckElement
{
    string Id { get; }
    SKRect Bounds { get; }
    int ZIndex { get; }
    bool IsInteractive { get; }
    bool IsHovered { get; set; }
    bool IsPressed { get; set; }

    bool HitTest(SKPoint point);
    void Render(SKCanvas canvas, DeckRenderState state);
    bool OnPointerDown(SKPoint point, bool isRightButton);
    bool OnPointerMove(SKPoint point, DeckRenderState state);
    bool OnPointerUp(SKPoint point, bool isRightButton);
}

/// <summary>
/// Contract for clickable deck elements such as buttons, mechanical keys, or switches.
/// </summary>
public interface IActionDeckElement : IDeckElement
{
    DeckButtonAction Action { get; }
    event Action<DeckButtonAction, bool>? ActionTriggered;
}

/// <summary>
/// Contract for continuous adjustable elements such as sliders or rotary knobs.
/// </summary>
public interface IAdjustableDeckElement : IDeckElement
{
    DeckControlTarget Target { get; }
    event Action<DeckControlTarget, float>? ValueChanged;
}