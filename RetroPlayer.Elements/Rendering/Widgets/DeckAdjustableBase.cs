using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using SkiaSharp;

namespace RetroPlayer.Elements.Rendering.Widgets;

/// <summary>
/// Abstract base class for continuous adjustable controls such as sliders and rotary knobs.
/// </summary>
public abstract class DeckAdjustableBase : DeckElementBase, IAdjustableDeckElement
{
    public override bool IsInteractive => true;

    public DeckControlTarget Target { get; init; } = DeckControlTarget.None;
    public float DefaultValue { get; init; } = 0.5f;
    public bool ResetOnRightClick { get; init; } = true;
    public SKColor AccentColor { get; init; } = new SKColor(225, 145, 50);
    public SKColor ScaleColor { get; init; } = new SKColor(200, 200, 200);

    public event Action<DeckControlTarget, float>? ValueChanged;

    /// <summary>
    /// Starts dragging on left-click or resets to DefaultValue on right-click.
    /// </summary>
    public override bool OnPointerDown(SKPoint point, bool isRightButton)
    {
        if (!HitTest(point))
        {
            return false;
        }

        if (isRightButton)
        {
            if (ResetOnRightClick)
            {
                EmitValue(DefaultValue);
            }

            return true;
        }

        IsPressed = true;
        BeginDrag(point);
        return true;
    }

    /// <summary>
    /// Updates the control value while the pointer is being dragged.
    /// </summary>
    public override bool OnPointerMove(SKPoint point, DeckRenderState state)
    {
        if (!IsPressed)
        {
            return false;
        }

        UpdateDrag(point, state);
        return true;
    }

    /// <summary>
    /// Ends dragging when the mouse button is released.
    /// </summary>
    public override bool OnPointerUp(SKPoint point, bool isRightButton)
    {
        if (!IsPressed)
        {
            return false;
        }

        IsPressed = false;
        EndDrag(point);
        return true;
    }

    /// <summary>
    /// Reads the current normalized value (0..1) from the render state snapshot.
    /// </summary>
    protected float GetNormalizedValue(DeckRenderState state) => Math.Clamp(state.GetControlValue(Target), 0.0f, 1.0f);

    /// <summary>
    /// Clamps and emits a normalized control value (0..1) to listeners.
    /// </summary>
    protected void EmitValue(float normalized)
    {
        if (Target == DeckControlTarget.None)
        {
            return;
        }

        ValueChanged?.Invoke(Target, Math.Clamp(normalized, 0.0f, 1.0f));
    }

    protected virtual void BeginDrag(SKPoint point)
    {
    }

    protected abstract void UpdateDrag(SKPoint point, DeckRenderState state);

    protected virtual void EndDrag(SKPoint point)
    {
    }
}