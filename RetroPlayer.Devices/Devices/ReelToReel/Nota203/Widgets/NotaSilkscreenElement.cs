using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using RetroPlayer.Elements.Rendering.Core;
using SkiaSharp;

namespace RetroPlayer.Nota203.Widgets;

/// <summary>
/// Silkscreen labels, pure vector icons, DIN-5 headphone socket, and sub-section dividers for the Nota-203 front panel.
/// </summary>
public class NotaSilkscreenElement : DeckElementBase
{
    public SKColor InkColor { get; init; } = new SKColor(228, 230, 234);

    /// <summary>
    /// Returns false so decorative silkscreen never intercepts chassis dragging or control clicks.
    /// </summary>
    public override bool HitTest(SKPoint point) => false;

    /// <summary>
    /// Renders all panel typography, pure vector icons, and the recessed 5-pin DIN socket.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        using SKPaint linePaint = new() { Color = InkColor, Style = SKPaintStyle.Stroke, StrokeWidth = 1.4f, StrokeCap = SKStrokeCap.Round, StrokeJoin = SKStrokeJoin.Round, IsAntialias = true };

        RenderPowerLabel(canvas);
        RenderLeftTrackLabels(canvas, linePaint);
        RenderKnobSectionLabels(canvas);
        RenderCenterLowerSection(canvas, linePaint);
    }

    private void RenderPowerLabel(SKCanvas canvas)
    {
        SKFont labelFont = DeckFonts.GetSans(10.0f, true);
        DeckFonts.DrawText(canvas, "СЕТЬ", 980.0f, 734.0f, labelFont, InkColor, SKTextAlign.Center);
    }

    private void RenderLeftTrackLabels(SKCanvas canvas, SKPaint paint)
    {
        SKFont labelFont = DeckFonts.GetSans(10.5f, true);
        DeckFonts.DrawText(canvas, "1-4", 136.0f, 892.0f, labelFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "3-2", 136.0f, 968.0f, labelFont, InkColor, SKTextAlign.Center);

        // Pure vector interlocking double-circle stereo icon above the 3rd button
        float cx = 136.0f;
        float cy = 1040.0f;
        canvas.DrawCircle(cx - 4.5f, cy, 5.5f, paint);
        canvas.DrawCircle(cx + 4.5f, cy, 5.5f, paint);
    }

    private void RenderKnobSectionLabels(SKCanvas canvas)
    {
        SKFont channelFont = DeckFonts.GetSans(10.0f, true);
        SKFont groupFont = DeckFonts.GetSans(10.5f, true);

        // Section 2: ЗАПИСЬ (Recording)
        DeckFonts.DrawText(canvas, "I КАНАЛ", 293.0f, 850.0f, channelFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "ЗАПИСЬ", 293.0f, 998.0f, groupFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "II КАНАЛ", 293.0f, 1148.0f, channelFont, InkColor, SKTextAlign.Center);

        // Section 4: ВОСПРОИЗВЕДЕНИЕ (Playback)
        DeckFonts.DrawText(canvas, "I КАНАЛ", 807.0f, 850.0f, channelFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "ВОСПРОИЗВЕДЕНИЕ", 807.0f, 998.0f, groupFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "II КАНАЛ", 807.0f, 1148.0f, channelFont, InkColor, SKTextAlign.Center);

        // Section 5: СШП МАЯК (Noise Reduction)
        DeckFonts.DrawText(canvas, "СШП МАЯК", 964.0f, 998.0f, groupFont, InkColor, SKTextAlign.Center);
    }

    private void RenderCenterLowerSection(SKCanvas canvas, SKPaint paint)
    {
        // Vertical groove separating DIN-5 headphone socket from the 4 small buttons
        using (SKPaint darkLine = new() { Color = new SKColor(10, 11, 14, 180), StrokeWidth = 2.0f })
        using (SKPaint lightLine = new() { Color = new SKColor(108, 112, 120, 80), StrokeWidth = 1.0f })
        {
            canvas.DrawLine(476.0f, 1002.0f, 476.0f, 1166.0f, darkLine);
            canvas.DrawLine(478.0f, 1002.0f, 478.0f, 1166.0f, lightLine);
        }

        // Vector headphones icon above DIN-5 socket
        RenderHeadphonesIcon(canvas, 432.0f, 1044.0f, paint);
        RenderDin5Socket(canvas, 432.0f, 1098.0f);

        // Four vector input icons above the 4 small round buttons
        float iconY = 1044.0f;
        RenderInputIconDeck(canvas, 514.0f, iconY, paint);
        RenderInputIconMic(canvas, 568.0f, iconY, paint);
        RenderInputIconRadio(canvas, 622.0f, iconY, paint);
        RenderInputIconLine(canvas, 676.0f, iconY, paint);
    }

    private static void RenderHeadphonesIcon(SKCanvas canvas, float cx, float cy, SKPaint paint)
    {
        canvas.DrawArc(new SKRect(cx - 7.5f, cy - 7.5f, cx + 7.5f, cy + 7.5f), 180.0f, 180.0f, false, paint);
        canvas.DrawRect(cx - 8.5f, cy - 1.0f, 3.8f, 7.0f, paint);
        canvas.DrawRect(cx + 4.7f, cy - 1.0f, 3.8f, 7.0f, paint);
    }

    private static void RenderDin5Socket(SKCanvas canvas, float cx, float cy)
    {
        using (SKPaint outerRing = new() { Color = new SKColor(68, 72, 78), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, 22.0f, outerRing);
        }

        using (SKPaint rimHighlight = new() { Color = new SKColor(115, 120, 128, 140), Style = SKPaintStyle.Stroke, StrokeWidth = 1.2f, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, 22.0f, rimHighlight);
        }

        using (SKPaint socketWell = new() { Color = new SKColor(12, 13, 16), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, 17.0f, socketWell);
        }

        using (SKPaint pinPaint = new() { Color = new SKColor(185, 190, 196), IsAntialias = true })
        {
            for (int i = 0; i < 5; i++)
            {
                float deg = -180.0f + i * 45.0f;
                float rad = deg * (MathF.PI / 180.0f);
                canvas.DrawCircle(cx + MathF.Cos(rad) * 9.0f, cy + MathF.Sin(rad) * 9.0f, 2.1f, pinPaint);
            }
        }
    }

    private static void RenderInputIconDeck(SKCanvas canvas, float cx, float cy, SKPaint paint)
    {
        canvas.DrawLine(cx - 6.0f, cy - 5.0f, cx - 6.0f, cy + 5.0f, paint);
        canvas.DrawLine(cx - 6.0f, cy, cx - 2.0f, cy, paint);
        canvas.DrawCircle(cx + 3.0f, cy, 4.8f, paint);
    }

    private static void RenderInputIconMic(SKCanvas canvas, float cx, float cy, SKPaint paint)
    {
        using SKPath tri = new();
        tri.MoveTo(cx - 5.0f, cy - 6.0f);
        tri.LineTo(cx + 5.0f, cy - 6.0f);
        tri.LineTo(cx, cy + 1.0f);
        tri.Close();
        canvas.DrawPath(tri, paint);
        canvas.DrawLine(cx, cy + 1.0f, cx, cy + 6.0f, paint);
        canvas.DrawLine(cx - 5.0f, cy + 6.0f, cx + 5.0f, cy + 6.0f, paint);
    }

    private static void RenderInputIconRadio(SKCanvas canvas, float cx, float cy, SKPaint paint)
    {
        canvas.DrawCircle(cx, cy, 5.5f, paint);
        canvas.DrawLine(cx - 5.5f, cy, cx - 7.5f, cy - 4.0f, paint);
    }

    private static void RenderInputIconLine(SKCanvas canvas, float cx, float cy, SKPaint paint)
    {
        canvas.DrawCircle(cx, cy, 5.5f, paint);
        canvas.DrawLine(cx - 6.0f, cy, cx + 6.0f, cy, paint);
    }
}