using MagicPlayer.Elements.Models;
using MagicPlayer.Elements.Rendering.Abstractions;
using MagicPlayer.Elements.Rendering.Core;
using SkiaSharp;

namespace MagicPlayer.Elements.Rendering.Widgets;

/// <summary>
/// Brand and model badge widget supporting framed metallic plates and direct silkscreen lettering.
/// </summary>
public class BadgeElement : DeckElementBase
{
    public string BrandText { get; init; } = "ВЕСНА";
    public string? ModelTag { get; init; }
    public string? SubtitleText { get; init; }
    public bool HasPlateBackground { get; init; } = true;
    public bool HasEmblemMark { get; init; }
    public float CornerRadius { get; init; } = 3.0f;

    public float BrandFontSize { get; init; } = 14.0f;
    public float SubtitleFontSize { get; init; } = 8.5f;

    public SKColor BackgroundColor { get; init; } = new SKColor(22, 24, 28);
    public SKColor BorderColor { get; init; } = new SKColor(188, 192, 200);
    public SKColor TextColor { get; init; } = new SKColor(235, 238, 242);

    /// <summary>
    /// Renders the badge frame, brand title, optional boxed model tag, and subtitle.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        if (HasPlateBackground)
        {
            using SKShader bgShader = SKShader.CreateLinearGradient(new SKPoint(Bounds.Left, Bounds.Top), new SKPoint(Bounds.Left, Bounds.Bottom), new[] { ShiftColor(BackgroundColor, 14), ShiftColor(BackgroundColor, -10) }, SKShaderTileMode.Clamp);
            using SKPaint bgPaint = new() { Shader = bgShader, IsAntialias = true };
            canvas.DrawRoundRect(Bounds, CornerRadius, CornerRadius, bgPaint);

            using SKPaint borderPaint = new() { Color = BorderColor, Style = SKPaintStyle.Stroke, StrokeWidth = 1.2f, IsAntialias = true };
            canvas.DrawRoundRect(Bounds, CornerRadius, CornerRadius, borderPaint);
        }

        bool hasSub = !string.IsNullOrWhiteSpace(SubtitleText);
        float topRowCenterY = hasSub ? Bounds.Top + Bounds.Height * 0.40f : Bounds.MidY;

        SKFont brandFont = DeckFonts.GetSans(BrandFontSize, true);
        float brandWidth = brandFont.MeasureText(BrandText);
        float tagWidth = string.IsNullOrWhiteSpace(ModelTag) ? 0.0f : DeckFonts.GetSans(BrandFontSize * 0.72f, true).MeasureText(ModelTag!) + 10.0f;
        float emblemWidth = HasEmblemMark ? 16.0f : 0.0f;
        float spacing = 5.0f;

        float totalWidth = emblemWidth + brandWidth + (tagWidth > 0.0f ? spacing + tagWidth : 0.0f);
        float cursorX = Bounds.MidX - totalWidth * 0.5f;

        if (HasEmblemMark)
        {
            SKRect emblemRect = new(cursorX, topRowCenterY - 5.5f, cursorX + 11.0f, topRowCenterY + 5.5f);
            using SKPaint emblemPaint = new() { Color = TextColor, Style = SKPaintStyle.Stroke, StrokeWidth = 1.1f, IsAntialias = true };
            canvas.DrawRoundRect(emblemRect, 2.0f, 2.0f, emblemPaint);
            canvas.DrawCircle(emblemRect.MidX, emblemRect.MidY, 2.2f, emblemPaint);
            cursorX += emblemWidth;
        }

        SKFontMetrics brandMetrics = brandFont.Metrics;
        float brandBaseline = topRowCenterY - (brandMetrics.Ascent + brandMetrics.Descent) * 0.5f;
        DeckFonts.DrawText(canvas, BrandText, cursorX, brandBaseline, brandFont, TextColor, SKTextAlign.Left);
        cursorX += brandWidth + spacing;

        if (!string.IsNullOrWhiteSpace(ModelTag))
        {
            SKFont tagFont = DeckFonts.GetSans(BrandFontSize * 0.72f, true);
            SKRect tagRect = new(cursorX, topRowCenterY - 7.0f, cursorX + tagWidth, topRowCenterY + 7.0f);
            using (SKPaint tagBg = new() { Color = TextColor, IsAntialias = true })
            {
                canvas.DrawRoundRect(tagRect, 1.5f, 1.5f, tagBg);
            }

            DeckFonts.DrawCenteredText(canvas, ModelTag!, tagRect, tagFont, BackgroundColor);
        }

        if (hasSub)
        {
            SKFont subFont = DeckFonts.GetSans(SubtitleFontSize, false);
            SKFontMetrics subMetrics = subFont.Metrics;
            float subY = Bounds.Top + Bounds.Height * 0.78f - (subMetrics.Ascent + subMetrics.Descent) * 0.5f;
            DeckFonts.DrawText(canvas, SubtitleText!, Bounds.MidX, subY, subFont, TextColor, SKTextAlign.Center);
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