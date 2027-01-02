using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using SkiaSharp;

namespace RetroPlayer.Devices.Devices.Cassette.Vesna207.Widgets;

/// <summary>
/// Decorative headphone jack socket with vector headset icon for the Vesna-207 lower-left panel.
/// </summary>
public class Vesna207JackElement : DeckElementBase
{
    public SKColor RingColor { get; init; } = new SKColor(158, 162, 168);
    public SKColor InkColor { get; init; } = new SKColor(32, 34, 38);

    /// <summary>
    /// Renders the recessed metallic jack bushing and adjacent vector headphone icon.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        float jackX = Bounds.Left + 7.5f;
        float jackY = Bounds.MidY;

        using (SKPaint outerNut = new() { Color = RingColor, IsAntialias = true })
        {
            canvas.DrawCircle(jackX, jackY, 6.2f, outerNut);
        }

        using (SKPaint nutRim = new() { Color = new SKColor(68, 72, 78), Style = SKPaintStyle.Stroke, StrokeWidth = 0.9f, IsAntialias = true })
        {
            canvas.DrawCircle(jackX, jackY, 6.2f, nutRim);
        }

        using (SKPaint sleeve = new() { Color = new SKColor(218, 222, 226), IsAntialias = true })
        {
            canvas.DrawCircle(jackX, jackY, 4.3f, sleeve);
        }

        using (SKPaint hole = new() { Color = new SKColor(14, 16, 18), IsAntialias = true })
        {
            canvas.DrawCircle(jackX, jackY, 2.7f, hole);
        }

        // Vector headphone icon to the right of the jack socket
        float iconX = Bounds.Left + 24.0f;
        float iconY = Bounds.MidY + 0.5f;
        using SKPaint iconStroke = new() { Color = InkColor, Style = SKPaintStyle.Stroke, StrokeWidth = 1.15f, StrokeCap = SKStrokeCap.Round, IsAntialias = true };
        using SKPaint iconFill = new() { Color = InkColor, IsAntialias = true };

        SKRect arcRect = new(iconX - 4.2f, iconY - 4.5f, iconX + 4.2f, iconY + 3.5f);
        canvas.DrawArc(arcRect, 180.0f, 180.0f, false, iconStroke);
        canvas.DrawRoundRect(new SKRect(iconX - 5.0f, iconY - 0.5f, iconX - 3.0f, iconY + 3.8f), 1.0f, 1.0f, iconFill);
        canvas.DrawRoundRect(new SKRect(iconX + 3.0f, iconY - 0.5f, iconX + 5.0f, iconY + 3.8f), 1.0f, 1.0f, iconFill);
    }
}