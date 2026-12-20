using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using RetroPlayer.Elements.Rendering.Core;
using SkiaSharp;

namespace RetroPlayer.Jupiter203.Widgets;

/// <summary>
/// Silkscreen typography, dividing lines, headphone jack cap, and pure vector icons for the Jupiter-203 Stereo front panel.
/// </summary>
public class JupiterSilkscreenElement : DeckElementBase
{
    public SKColor InkColor { get; init; } = new SKColor(230, 232, 236);

    /// <summary>
    /// Returns false so decorative silkscreen never intercepts chassis dragging or control clicks.
    /// </summary>
    public override bool HitTest(SKPoint point) => false;

    /// <summary>
    /// Renders all panel typography, divider lines, headphone socket cap, and pure vector icons.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        using SKPaint linePaint = new() { Color = InkColor, Style = SKPaintStyle.Stroke, StrokeWidth = 1.4f, StrokeCap = SKStrokeCap.Round, StrokeJoin = SKStrokeJoin.Round, IsAntialias = true };

        RenderPausePinIcon(canvas, linePaint);
        RenderToneAndVolumeLabels(canvas, linePaint);
        RenderLowerLeftDividersAndCaps(canvas, linePaint);
        RenderTrackAndRecordLabels(canvas, linePaint);
        RenderVuAndRecordLevelLabels(canvas);
    }

    private static void RenderPausePinIcon(SKCanvas canvas, SKPaint paint)
    {
        float cx = 1004.0f;
        float cy = 766.0f;
        float r = 7.0f;
        canvas.DrawCircle(cx, cy, r, paint);

        using SKPath pauseIcon = new();
        pauseIcon.MoveTo(cx - r, cy);
        pauseIcon.LineTo(cx - r * 0.5f, cy);
        pauseIcon.LineTo(cx, cy + r);

        pauseIcon.MoveTo(cx + r, cy);
        pauseIcon.LineTo(cx + r * 0.5f, cy);
        pauseIcon.LineTo(cx, cy + r);
        canvas.DrawPath(pauseIcon, paint);
    }

    private void RenderToneAndVolumeLabels(SKCanvas canvas, SKPaint paint)
    {
        SKFont labelFont = DeckFonts.GetSans(10.5f, true);
        float y = 840.0f;

        DeckFonts.DrawText(canvas, "ГРОМКОСТЬ", 144.0f, y, labelFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "ВЧ", 272.0f, y, labelFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "ТЕМБР", 336.0f, y, labelFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "НЧ", 400.0f, y, labelFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "БАЛАНС", 528.0f, y, labelFont, InkColor, SKTextAlign.Center);

        float dashY = y - 4.0f;
        canvas.DrawLine(287.0f, dashY, 307.0f, dashY, paint);
        canvas.DrawLine(365.0f, dashY, 385.0f, dashY, paint);
    }

    private void RenderLowerLeftDividersAndCaps(SKCanvas canvas, SKPaint paint)
    {
        // Horizontal and vertical white lines separating the bottom headphone/mute/autostop strip
        canvas.DrawLine(82.0f, 998.0f, 576.0f, 998.0f, paint);
        canvas.DrawLine(374.0f, 998.0f, 374.0f, 1080.0f, paint);

        // Black rubber cap over the ТФ headphone socket
        float capCx = 132.0f;
        float capCy = 1044.0f;
        float capR = 20.0f;

        using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 140), IsAntialias = true })
        {
            canvas.DrawCircle(capCx + 1.0f, capCy + 2.5f, capR + 1.0f, shadowPaint);
        }

        using (SKShader capShader = SKShader.CreateRadialGradient(new SKPoint(capCx - 5.0f, capCy - 5.0f), capR * 1.4f, new[] { new SKColor(42, 44, 48), new SKColor(18, 19, 22) }, SKShaderTileMode.Clamp))
        using (SKPaint capPaint = new() { Shader = capShader, IsAntialias = true })
        {
            canvas.DrawCircle(capCx, capCy, capR, capPaint);
        }

        using (SKPaint capRim = new() { Color = new SKColor(78, 82, 90), Style = SKPaintStyle.Stroke, StrokeWidth = 1.1f, IsAntialias = true })
        {
            canvas.DrawCircle(capCx, capCy, capR, capRim);
        }

        SKFont labelFont = DeckFonts.GetSans(10.0f, true);
        DeckFonts.DrawText(canvas, "ТФ", 176.0f, 1048.0f, labelFont, InkColor, SKTextAlign.Center);
        DrawSpeakerIcon(canvas, 266.0f, 1044.0f, paint);
        DeckFonts.DrawText(canvas, "АВТОСТОП", 460.0f, 1048.0f, labelFont, InkColor, SKTextAlign.Center);
    }

    private void RenderTrackAndRecordLabels(SKCanvas canvas, SKPaint paint)
    {
        SKFont labelFont = DeckFonts.GetSans(10.5f, true);
        DeckFonts.DrawText(canvas, "1-4", 676.0f, 852.0f, labelFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "3-2", 676.0f, 894.0f, labelFont, InkColor, SKTextAlign.Center);

        // Pure vector interlocking double-circle stereo icon beside the 3rd track button
        float cx = 676.0f;
        float cy = 932.0f;
        canvas.DrawCircle(cx - 4.5f, cy, 5.2f, paint);
        canvas.DrawCircle(cx + 4.5f, cy, 5.2f, paint);

        DeckFonts.DrawText(canvas, "ЗАПИСЬ", 661.0f, 1004.0f, labelFont, InkColor, SKTextAlign.Center);
    }

    private void RenderVuAndRecordLevelLabels(SKCanvas canvas)
    {
        SKFont romanFont = DeckFonts.GetSans(10.5f, true);
        SKFont capFont = DeckFonts.GetSans(10.5f, true);

        DeckFonts.DrawText(canvas, "I", 817.0f, 932.0f, romanFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "II", 967.0f, 932.0f, romanFont, InkColor, SKTextAlign.Center);

        DeckFonts.DrawText(canvas, "УРОВЕНЬ", 817.0f, 954.0f, capFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "ЗАПИСИ", 967.0f, 954.0f, capFont, InkColor, SKTextAlign.Center);
    }

    private static void DrawSpeakerIcon(SKCanvas canvas, float cx, float cy, SKPaint paint)
    {
        using SKPath speaker = new();
        speaker.MoveTo(cx - 5.5f, cy - 3.0f);
        speaker.LineTo(cx - 1.5f, cy - 3.0f);
        speaker.LineTo(cx + 4.5f, cy - 7.0f);
        speaker.LineTo(cx + 4.5f, cy + 7.0f);
        speaker.LineTo(cx - 1.5f, cy + 3.0f);
        speaker.LineTo(cx - 5.5f, cy + 3.0f);
        speaker.Close();
        canvas.DrawPath(speaker, paint);
    }
}