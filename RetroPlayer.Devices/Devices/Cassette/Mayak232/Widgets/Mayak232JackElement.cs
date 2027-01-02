using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using SkiaSharp;

namespace RetroPlayer.Devices.Devices.Cassette.Mayak232.Widgets;

/// <summary>
/// Pure vector icon variants drawn above Mayak-232 DIN-5 audio sockets without relying on fonts.
/// </summary>
public enum Mayak232JackIcon
{
    None,
    Headphones,
    RemoteControl
}

/// <summary>
/// Authentic Mayak-232 dark recessed 5-pin DIN (СГ-5) audio socket with vector legend icon.
/// </summary>
public class Mayak232JackElement : DeckElementBase
{
    public Mayak232JackIcon TopIcon { get; init; } = Mayak232JackIcon.None;
    public float TopIconOffset { get; init; } = 12.0f;
    public SKColor TopIconColor { get; init; } = new SKColor(220, 224, 232);

    public SKColor RingColor { get; init; } = new SKColor(26, 28, 32);
    public SKColor InsertColor { get; init; } = new SKColor(15, 16, 19);
    public SKColor PinHoleColor { get; init; } = new SKColor(6, 7, 8);
    public SKColor PinRimColor { get; init; } = new SKColor(78, 82, 90);

    /// <summary>
    /// Renders the dark recessed DIN-5 socket housing, inner pin contacts, and optional vector icon above it.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        float cx = Bounds.MidX;
        float cy = Bounds.MidY;
        float radius = MathF.Min(Bounds.Width, Bounds.Height) * 0.5f;

        RenderSocket(canvas, cx, cy, radius);

        if (TopIcon != Mayak232JackIcon.None)
        {
            RenderTopIcon(canvas, cx, Bounds.Top - TopIconOffset);
        }
    }

    private void RenderSocket(SKCanvas canvas, float cx, float cy, float radius)
    {
        // Outer recessed well shadow
        using (SKPaint wellPaint = new() { Color = new SKColor(10, 11, 13), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, radius + 2.2f, wellPaint);
        }

        // Matte black outer threaded sleeve
        SKColor topCol = ShiftColor(RingColor, 14);
        SKColor botCol = ShiftColor(RingColor, -10);
        using (SKShader ringShader = SKShader.CreateLinearGradient(new SKPoint(cx, cy - radius), new SKPoint(cx, cy + radius), new[] { topCol, botCol }, SKShaderTileMode.Clamp))
        using (SKPaint ringPaint = new() { Shader = ringShader, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, radius, ringPaint);
        }

        using (SKPaint rimStroke = new() { Color = new SKColor(64, 68, 76), Style = SKPaintStyle.Stroke, StrokeWidth = 0.9f, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, radius, rimStroke);
        }

        // Inner recessed socket disc
        float innerRadius = radius * 0.68f;
        using (SKPaint insertPaint = new() { Color = InsertColor, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, innerRadius, insertPaint);
        }

        using (SKPaint innerRim = new() { Color = new SKColor(46, 50, 56), Style = SKPaintStyle.Stroke, StrokeWidth = 0.8f, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, innerRadius, innerRim);
        }

        // Bottom alignment keyway notch
        SKRect notchRect = new(cx - 2.0f, cy + innerRadius - 4.0f, cx + 2.0f, cy + innerRadius + 0.5f);
        using (SKPaint notchPaint = new() { Color = PinHoleColor, IsAntialias = true })
        {
            canvas.DrawRoundRect(notchRect, 0.8f, 0.8f, notchPaint);
        }

        RenderPinHoles(canvas, cx, cy, innerRadius);
    }

    private void RenderPinHoles(SKCanvas canvas, float cx, float cy, float radius)
    {
        using SKPaint holePaint = new() { Color = PinHoleColor, IsAntialias = true };
        using SKPaint pinRim = new() { Color = PinRimColor, Style = SKPaintStyle.Stroke, StrokeWidth = 0.7f, IsAntialias = true };

        float pinDistance = radius * 0.56f;
        float[] pinAngles = { -160.0f, -125.0f, -90.0f, -55.0f, -20.0f };

        foreach (float angle in pinAngles)
        {
            float rad = angle * (MathF.PI / 180.0f);
            float px = cx + MathF.Cos(rad) * pinDistance;
            float py = cy + MathF.Sin(rad) * pinDistance;

            canvas.DrawCircle(px, py, 1.9f, holePaint);
            canvas.DrawCircle(px, py, 1.9f, pinRim);
        }

        // Central metal shield hole
        canvas.DrawCircle(cx, cy + 1.0f, 1.5f, holePaint);
        canvas.DrawCircle(cx, cy + 1.0f, 1.5f, pinRim);
    }

    private void RenderTopIcon(SKCanvas canvas, float cx, float cy)
    {
        using SKPaint strokePaint = new() { Color = TopIconColor, Style = SKPaintStyle.Stroke, StrokeWidth = 1.15f, StrokeCap = SKStrokeCap.Round, StrokeJoin = SKStrokeJoin.Round, IsAntialias = true };
        using SKPaint fillPaint = new() { Color = TopIconColor, Style = SKPaintStyle.Fill, IsAntialias = true };

        if (TopIcon == Mayak232JackIcon.Headphones)
        {
            SKRect arcRect = new(cx - 4.8f, cy - 5.0f, cx + 4.8f, cy + 4.0f);
            canvas.DrawArc(arcRect, 180.0f, 180.0f, false, strokePaint);
            canvas.DrawRoundRect(new SKRect(cx - 5.6f, cy - 0.5f, cx - 3.4f, cy + 4.2f), 1.0f, 1.0f, fillPaint);
            canvas.DrawRoundRect(new SKRect(cx + 3.4f, cy - 0.5f, cx + 5.6f, cy + 4.2f), 1.0f, 1.0f, fillPaint);
            return;
        }

        if (TopIcon == Mayak232JackIcon.RemoteControl)
        {
            // Pure vector framed "ДУ" emblem without font dependencies
            SKRect box = new(cx - 8.5f, cy - 4.5f, cx + 8.5f, cy + 4.5f);
            canvas.DrawRoundRect(box, 1.2f, 1.2f, strokePaint);

            // Vector letter "Д"
            using (SKPath letterD = new())
            {
                letterD.MoveTo(cx - 5.5f, cy + 2.4f);
                letterD.LineTo(cx - 4.8f, cy + 1.4f);
                letterD.LineTo(cx - 4.2f, cy - 2.2f);
                letterD.LineTo(cx - 1.8f, cy - 2.2f);
                letterD.LineTo(cx - 1.2f, cy + 1.4f);
                letterD.LineTo(cx - 0.5f, cy + 2.4f);
                letterD.MoveTo(cx - 5.2f, cy + 1.4f);
                letterD.LineTo(cx - 0.8f, cy + 1.4f);
                canvas.DrawPath(letterD, strokePaint);
            }

            // Vector letter "У"
            using (SKPath letterU = new())
            {
                letterU.MoveTo(cx + 1.4f, cy - 2.2f);
                letterU.LineTo(cx + 3.1f, cy + 0.2f);
                letterU.LineTo(cx + 4.8f, cy - 2.2f);
                letterU.MoveTo(cx + 3.1f, cy + 0.2f);
                letterU.LineTo(cx + 2.1f, cy + 2.2f);
                canvas.DrawPath(letterU, strokePaint);
            }
        }
    }

    private static SKColor ShiftColor(SKColor color, int delta)
    {
        byte r = (byte)Math.Clamp(color.Red + delta, 0, 255);
        byte g = (byte)Math.Clamp(color.Green + delta, 0, 255);
        byte b = (byte)Math.Clamp(color.Blue + delta, 0, 255);
        return new SKColor(r, g, b, color.Alpha);
    }
}