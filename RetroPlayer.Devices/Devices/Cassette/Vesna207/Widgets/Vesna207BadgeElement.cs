using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Core;
using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Devices.Devices.Cassette.Vesna207.Widgets;

/// <summary>
/// Vesna-207 specific nameplate badge inheriting BadgeElement with brushed silver plate, emblem, and model features text.
/// </summary>
public class Vesna207BadgeElement : BadgeElement
{
    public string FeaturesText { get; init; } = "ШУМОПОНИЖЕНИЕ   АВТОСТОП";
    public float FeaturesFontSize { get; init; } = 6.2f;

    /// <summary>
    /// Renders the recessed silver badge plate, emblem mark, ВЕСНА-207 title, СТЕРЕО subtitle, and feature caption.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        if (HasPlateBackground)
        {
            using (SKShader bgShader = SKShader.CreateLinearGradient(new SKPoint(Bounds.Left, Bounds.Top), new SKPoint(Bounds.Left, Bounds.Bottom), new[] { ShiftColor(BackgroundColor, 10), ShiftColor(BackgroundColor, -10) }, SKShaderTileMode.Clamp))
            using (SKPaint bgPaint = new() { Shader = bgShader, IsAntialias = true })
            {
                canvas.DrawRoundRect(Bounds, CornerRadius, CornerRadius, bgPaint);
            }

            using SKPaint borderPaint = new() { Color = BorderColor, Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true };
            canvas.DrawRoundRect(Bounds, CornerRadius, CornerRadius, borderPaint);
        }

        float topRowY = Bounds.Top + Bounds.Height * 0.28f;
        SKFont brandFont = DeckFonts.GetSans(BrandFontSize, true);
        float brandW = brandFont.MeasureText(BrandText);
        float emblemW = HasEmblemMark ? 18.0f : 0.0f;
        float totalW = emblemW + brandW;
        float cursorX = Bounds.MidX - totalW * 0.5f;

        if (HasEmblemMark)
        {
            RenderVesnaEmblem(canvas, cursorX, topRowY);
            cursorX += emblemW;
        }

        SKFontMetrics brandMetrics = brandFont.Metrics;
        float brandBaseline = topRowY - (brandMetrics.Ascent + brandMetrics.Descent) * 0.5f;
        DeckFonts.DrawText(canvas, BrandText, cursorX, brandBaseline, brandFont, TextColor, SKTextAlign.Left);

        if (!string.IsNullOrWhiteSpace(SubtitleText))
        {
            SKFont subFont = DeckFonts.GetSans(SubtitleFontSize, true);
            SKFontMetrics subMetrics = subFont.Metrics;
            float subY = Bounds.Top + Bounds.Height * 0.56f - (subMetrics.Ascent + subMetrics.Descent) * 0.5f;
            DeckFonts.DrawText(canvas, SubtitleText!, Bounds.MidX, subY, subFont, TextColor, SKTextAlign.Center);
        }

        if (!string.IsNullOrWhiteSpace(FeaturesText))
        {
            SKFont featFont = DeckFonts.GetSans(FeaturesFontSize, false);
            SKFontMetrics featMetrics = featFont.Metrics;
            float featY = Bounds.Top + Bounds.Height * 0.80f - (featMetrics.Ascent + featMetrics.Descent) * 0.5f;
            DeckFonts.DrawText(canvas, FeaturesText, Bounds.MidX, featY, featFont, TextColor, SKTextAlign.Center);
        }
    }

    private void RenderVesnaEmblem(SKCanvas canvas, float x, float centerY)
    {
        SKRect emblemRect = new(x, centerY - 5.5f, x + 13.5f, centerY + 5.5f);
        using SKPaint strokePaint = new() { Color = TextColor, Style = SKPaintStyle.Stroke, StrokeWidth = 1.15f, IsAntialias = true };
        canvas.DrawRoundRect(emblemRect, 2.2f, 2.2f, strokePaint);
        canvas.DrawCircle(emblemRect.Left + 4.4f, emblemRect.MidY, 2.1f, strokePaint);
        canvas.DrawCircle(emblemRect.Right - 4.4f, emblemRect.MidY, 2.1f, strokePaint);
    }

    private static SKColor ShiftColor(SKColor color, int delta)
    {
        byte r = (byte)Math.Clamp(color.Red + delta, 0, 255);
        byte g = (byte)Math.Clamp(color.Green + delta, 0, 255);
        byte b = (byte)Math.Clamp(color.Blue + delta, 0, 255);
        return new SKColor(r, g, b, color.Alpha);
    }
}