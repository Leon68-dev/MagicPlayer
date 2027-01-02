using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Core;
using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Devices.Devices.Cassette.Mayak232.Widgets;

/// <summary>
/// Mayak-232 specific nameplate badge displaying the Kyiv Mayak plant chestnut-leaf emblem and "МАЯК-232 СТЕРЕО" lettering.
/// </summary>
public class Mayak232BadgeElement : BadgeElement
{
    /// <summary>
    /// Renders the vector Mayak plant trademark icon on the left alongside the "МАЯК-232" title and "СТЕРЕО" subtitle.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        float emblemSize = MathF.Min(Bounds.Height * 0.72f, 26.0f);
        float spacing = 10.0f;

        SKFont brandFont = DeckFonts.GetSans(BrandFontSize, true);
        float brandWidth = brandFont.MeasureText(BrandText);
        float totalWidth = (HasEmblemMark ? emblemSize + spacing : 0.0f) + brandWidth;
        float startX = Bounds.MidX - totalWidth * 0.5f;

        if (HasEmblemMark)
        {
            SKRect boxRect = new(startX, Bounds.MidY - emblemSize * 0.5f, startX + emblemSize, Bounds.MidY + emblemSize * 0.5f);
            RenderMayakPlantEmblem(canvas, boxRect);
            startX += emblemSize + spacing;
        }

        SKFontMetrics brandMetrics = brandFont.Metrics;
        float brandY = Bounds.Top + Bounds.Height * 0.38f - (brandMetrics.Ascent + brandMetrics.Descent) * 0.5f;
        DeckFonts.DrawText(canvas, BrandText, startX, brandY, brandFont, TextColor, SKTextAlign.Left);

        if (!string.IsNullOrWhiteSpace(SubtitleText))
        {
            SKFont subFont = DeckFonts.GetSans(SubtitleFontSize, false);
            SKFontMetrics subMetrics = subFont.Metrics;
            float subY = Bounds.Top + Bounds.Height * 0.76f - (subMetrics.Ascent + subMetrics.Descent) * 0.5f;
            DeckFonts.DrawText(canvas, SubtitleText!, startX + 1.0f, subY, subFont, TextColor, SKTextAlign.Left);
        }
    }

    private void RenderMayakPlantEmblem(SKCanvas canvas, SKRect boxRect)
    {
        using SKPaint borderPaint = new() { Color = TextColor, Style = SKPaintStyle.Stroke, StrokeWidth = 1.4f, IsAntialias = true };
        using SKPaint fillPaint = new() { Color = TextColor, Style = SKPaintStyle.Fill, IsAntialias = true };

        canvas.DrawRoundRect(boxRect, 2.5f, 2.5f, borderPaint);

        float cx = boxRect.MidX;
        float baseY = boxRect.Bottom - boxRect.Height * 0.22f;
        float s = boxRect.Width * 0.38f;

        // Central stem
        canvas.DrawLine(cx, baseY, cx, boxRect.Bottom - 2.5f, borderPaint);

        // Stylized 5-lobe Kyiv chestnut leaf trademark of the Mayak plant
        (float AngleDeg, float LengthScale, float WidthScale)[] lobes =
        {
            (-66.0f, 0.56f, 0.24f),
            (-33.0f, 0.80f, 0.28f),
            (0.0f, 0.96f, 0.30f),
            (33.0f, 0.80f, 0.28f),
            (66.0f, 0.56f, 0.24f)
        };

        foreach ((float angleDeg, float lenScale, float widScale) in lobes)
        {
            canvas.Save();
            canvas.Translate(cx, baseY);
            canvas.RotateDegrees(angleDeg);

            float len = s * lenScale * 1.65f;
            float wid = s * widScale * 1.40f;

            using SKPath lobePath = new();
            lobePath.MoveTo(0.0f, 0.0f);
            lobePath.CubicTo(-wid, -len * 0.38f, -wid * 0.75f, -len * 0.82f, 0.0f, -len);
            lobePath.CubicTo(wid * 0.75f, -len * 0.82f, wid, -len * 0.38f, 0.0f, 0.0f);
            lobePath.Close();

            canvas.DrawPath(lobePath, fillPaint);
            canvas.Restore();
        }
    }
}