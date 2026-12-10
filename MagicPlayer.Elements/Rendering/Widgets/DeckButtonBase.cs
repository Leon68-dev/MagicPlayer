using MagicPlayer.Elements.Models;
using MagicPlayer.Elements.Rendering.Abstractions;
using SkiaSharp;

namespace MagicPlayer.Elements.Rendering.Widgets;

/// <summary>
/// Abstract base class for all clickable deck buttons, keys, and switches.
/// </summary>
public abstract class DeckButtonBase : DeckElementBase, IActionDeckElement
{
    public override bool IsInteractive => true;

    public DeckButtonAction Action { get; init; } = DeckButtonAction.None;
    public string? Symbol { get; init; }
    public bool SupportsLatchVisual { get; init; } = true;

    public SKColor BodyColor { get; init; } = new SKColor(52, 54, 58);
    public SKColor AccentColor { get; init; } = new SKColor(225, 145, 50);
    public SKColor SymbolColor { get; init; } = new SKColor(235, 235, 235);
    public float SymbolFontSize { get; init; } = 13.0f;

    public event Action<DeckButtonAction, bool>? ActionTriggered;

    /// <summary>
    /// Captures pointer press when inside the button bounds.
    /// </summary>
    public override bool OnPointerDown(SKPoint point, bool isRightButton)
    {
        if (!HitTest(point))
        {
            return false;
        }

        IsPressed = true;
        return true;
    }

    /// <summary>
    /// Releases pointer press and fires the bound action if released over the button.
    /// </summary>
    public override bool OnPointerUp(SKPoint point, bool isRightButton)
    {
        if (!IsPressed)
        {
            return false;
        }

        IsPressed = false;
        if (HitTest(point) && Action != DeckButtonAction.None)
        {
            ActionTriggered?.Invoke(Action, isRightButton);
        }

        return true;
    }

    /// <summary>
    /// Returns whether the button is visually latched based on current playback/toggle state.
    /// </summary>
    protected bool IsLatched(DeckRenderState state) => SupportsLatchVisual && state.IsActionActive(Action);

    /// <summary>
    /// Returns normalized physical depression depth (0 = idle, 0.65 = latched, 1 = actively pressed).
    /// </summary>
    protected float GetPressDepth(DeckRenderState state)
    {
        if (IsPressed)
        {
            return 1.0f;
        }

        return IsLatched(state) ? 0.65f : 0.0f;
    }
}