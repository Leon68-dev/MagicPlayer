using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Devices.Devices.Cassette.Vesna207.Widgets;

/// <summary>
/// Vesna-207 raised VU bridge hood inheriting PanelPlateElement with a horizontal molded relief line curving down at both ends.
/// </summary>
public class Vesna207VuBridgeHoodElement : PanelPlateElement
{
    public float CreaseOffsetY { get; init; } = 20.0f;
    public float EndCornerRadius { get; init; } = 7.0f;
    public float EndDropHeight { get; init; } = 10.0f;

    /// <summary>
    /// Renders the base hood plate and adds the molded horizontal relief bevel curving downward at both edges.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        base.RenderCore(canvas, state);

        float leftX = Bounds.Left + 1.5f;
        float rightX = Bounds.Right - 1.5f;
        float y = Bounds.Top + CreaseOffsetY;
        float radius = MathF.Min(EndCornerRadius, (rightX - leftX) * 0.25f);

        using SKPath ridgePath = new();
        ridgePath.MoveTo(leftX, y + EndDropHeight);
        ridgePath.LineTo(leftX, y + radius);
        ridgePath.QuadTo(leftX, y, leftX + radius, y);
        ridgePath.LineTo(rightX - radius, y);
        ridgePath.QuadTo(rightX, y, rightX, y + radius);
        ridgePath.LineTo(rightX, y + EndDropHeight);

        using (SKPaint shadowPaint = new() { Color = BorderColor.WithAlpha(215), Style = SKPaintStyle.Stroke, StrokeWidth = 1.15f, StrokeCap = SKStrokeCap.Round, StrokeJoin = SKStrokeJoin.Round, IsAntialias = true })
        {
            canvas.DrawPath(ridgePath, shadowPaint);
        }

        using SKPaint highlightPaint = new() { Color = new SKColor(255, 255, 255, 95), Style = SKPaintStyle.Stroke, StrokeWidth = 0.9f, StrokeCap = SKStrokeCap.Round, StrokeJoin = SKStrokeJoin.Round, IsAntialias = true };
        canvas.Save();
        canvas.Translate(0.0f, 1.1f);
        canvas.DrawPath(ridgePath, highlightPaint);
        canvas.Restore();
    }
}