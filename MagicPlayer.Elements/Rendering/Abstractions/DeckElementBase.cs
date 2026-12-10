using MagicPlayer.Elements.Models;
using MagicPlayer.Elements.Rendering.Core;
using SkiaSharp;

namespace MagicPlayer.Elements.Rendering.Abstractions;

/// <summary>
/// Abstract base class for all visual deck components, providing hit-testing, state, and label rendering.
/// </summary>
public abstract class DeckElementBase : IDeckElement
{
    public string Id { get; init; } = string.Empty;
    public SKRect Bounds { get; init; }
    public int ZIndex { get; init; }
    public virtual bool IsInteractive => false;
    public bool IsHovered { get; set; }
    public bool IsPressed { get; set; }

    public string? Label { get; init; }
    public LabelPlacement LabelPlacement { get; init; } = LabelPlacement.Bottom;
    public SKColor LabelColor { get; init; } = new SKColor(220, 220, 220);
    public float LabelFontSize { get; init; } = 10.0f;
    public float LabelOffset { get; init; } = 5.0f;
    public bool LabelBold { get; init; } = true;

    /// <summary>
    /// Determines whether the given local point lies within this element.
    /// </summary>
    public virtual bool HitTest(SKPoint point) => Bounds.Contains(point);

    /// <summary>
    /// Template method that renders the component body and its optional label.
    /// </summary>
    public void Render(SKCanvas canvas, DeckRenderState state)
    {
        RenderCore(canvas, state);
        RenderLabel(canvas, state);
    }

    /// <summary>
    /// Renders the visual body of the component.
    /// </summary>
    protected abstract void RenderCore(SKCanvas canvas, DeckRenderState state);

    /// <summary>
    /// Renders the optional label around the element bounds.
    /// </summary>
    protected virtual void RenderLabel(SKCanvas canvas, DeckRenderState state)
    {
        if (string.IsNullOrWhiteSpace(Label) || LabelPlacement == LabelPlacement.None)
        {
            return;
        }

        SKFont font = DeckFonts.GetSans(LabelFontSize, LabelBold);
        SKFontMetrics metrics = font.Metrics;
        float textHeight = metrics.Descent - metrics.Ascent;

        switch (LabelPlacement)
        {
            case LabelPlacement.Top:
                DeckFonts.DrawText(canvas, Label, Bounds.MidX, Bounds.Top - LabelOffset - metrics.Descent, font, LabelColor, SKTextAlign.Center);
                break;

            case LabelPlacement.Bottom:
                DeckFonts.DrawText(canvas, Label, Bounds.MidX, Bounds.Bottom + LabelOffset - metrics.Ascent, font, LabelColor, SKTextAlign.Center);
                break;

            case LabelPlacement.Left:
                DeckFonts.DrawText(canvas, Label, Bounds.Left - LabelOffset, Bounds.MidY + textHeight * 0.5f - metrics.Descent, font, LabelColor, SKTextAlign.Right);
                break;

            case LabelPlacement.Right:
                DeckFonts.DrawText(canvas, Label, Bounds.Right + LabelOffset, Bounds.MidY + textHeight * 0.5f - metrics.Descent, font, LabelColor, SKTextAlign.Left);
                break;
        }
    }

    public virtual bool OnPointerDown(SKPoint point, bool isRightButton) => false;

    public virtual bool OnPointerMove(SKPoint point, DeckRenderState state) => false;

    public virtual bool OnPointerUp(SKPoint point, bool isRightButton) => false;
}