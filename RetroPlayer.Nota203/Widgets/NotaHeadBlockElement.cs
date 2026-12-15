using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using RetroPlayer.Elements.Rendering.Core;
using SkiaSharp;

namespace RetroPlayer.Nota203.Widgets;

/// <summary>
/// Central raised magnetic head block widget with МОДЕЛЬ 203-1 СТЕРЕО plate, tape channel slit, and outlined НОТА badge.
/// </summary>
public class NotaHeadBlockElement : DeckElementBase
{
    public string LeftText { get; init; } = "МОДЕЛЬ";
    public string ModelNumberText { get; init; } = "203-1";
    public string RightText { get; init; } = "СТЕРЕО";
    public string BrandText { get; init; } = "НОТА";
    public SKColor HousingColor { get; init; } = new SKColor(34, 36, 40);

    /// <summary>
    /// Renders the drop shadow, upper model housing, tape head slit, and lower brand shield.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        SKRect dropRect = new(Bounds.Left + 3.0f, Bounds.Top + 6.0f, Bounds.Right + 3.0f, Bounds.Bottom + 7.0f);
        using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 125), MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 5.0f), IsAntialias = true })
        {
            canvas.DrawRoundRect(dropRect, 6.0f, 6.0f, shadowPaint);
        }

        float splitTopY = Bounds.Top + Bounds.Height * 0.36f;
        float slitHeight = 28.0f;
        float splitBottomY = splitTopY + slitHeight;

        SKRect upperPlate = new(Bounds.Left, Bounds.Top, Bounds.Right, splitTopY);
        SKRect slitRect = new(Bounds.Left + 2.0f, splitTopY, Bounds.Right - 2.0f, splitBottomY);
        SKRect lowerCover = new(Bounds.Left, splitBottomY, Bounds.Right, Bounds.Bottom);

        RenderUpperPlate(canvas, upperPlate);
        RenderTapeSlit(canvas, slitRect, state.HasTrack);
        RenderLowerCover(canvas, lowerCover);
    }

    private void RenderUpperPlate(SKCanvas canvas, SKRect plateRect)
    {
        using (SKShader shader = SKShader.CreateLinearGradient(new SKPoint(plateRect.Left, plateRect.Top), new SKPoint(plateRect.Left, plateRect.Bottom), new[] { ShiftColor(HousingColor, 14), ShiftColor(HousingColor, -6) }, SKShaderTileMode.Clamp))
        using (SKPaint paint = new() { Shader = shader, IsAntialias = true })
        {
            canvas.DrawRoundRect(plateRect, 4.0f, 4.0f, paint);
        }

        using (SKPaint rimPaint = new() { Color = new SKColor(88, 92, 100, 140), Style = SKPaintStyle.Stroke, StrokeWidth = 1.2f, IsAntialias = true })
        {
            canvas.DrawRoundRect(plateRect, 4.0f, 4.0f, rimPaint);
        }

        SKFont labelFont = DeckFonts.GetSans(14.5f, true);
        SKFontMetrics metrics = labelFont.Metrics;
        float baselineY = plateRect.MidY - (metrics.Ascent + metrics.Descent) * 0.5f;
        SKColor inkColor = new(232, 234, 238);

        DeckFonts.DrawText(canvas, LeftText, plateRect.Left + 26.0f, baselineY, labelFont, inkColor, SKTextAlign.Left);
        DeckFonts.DrawText(canvas, ModelNumberText, plateRect.MidX, baselineY, labelFont, inkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, RightText, plateRect.Right - 26.0f, baselineY, labelFont, inkColor, SKTextAlign.Right);
    }

    private static void RenderTapeSlit(SKCanvas canvas, SKRect slitRect, bool hasTrack)
    {
        using (SKPaint cavityPaint = new() { Color = new SKColor(12, 13, 16) })
        {
            canvas.DrawRect(slitRect, cavityPaint);
        }

        // Brushed steel inner head shield bar
        SKRect shieldRect = new(slitRect.Left + 18.0f, slitRect.Top + 6.0f, slitRect.Right - 18.0f, slitRect.Bottom - 6.0f);
        using (SKShader metalShader = SKShader.CreateLinearGradient(new SKPoint(shieldRect.Left, shieldRect.Top), new SKPoint(shieldRect.Left, shieldRect.Bottom), new[] { new SKColor(186, 190, 196), new SKColor(118, 122, 128) }, SKShaderTileMode.Clamp))
        using (SKPaint metalPaint = new() { Shader = metalShader, IsAntialias = true })
        {
            canvas.DrawRoundRect(shieldRect, 2.0f, 2.0f, metalPaint);
        }

        // Brass magnetic heads and mounting screws
        using (SKPaint headPaint = new() { Color = new SKColor(168, 152, 118), IsAntialias = true })
        {
            canvas.DrawRoundRect(new SKRect(slitRect.MidX - 66.0f, slitRect.Top + 7.0f, slitRect.MidX - 30.0f, slitRect.Bottom - 6.0f), 2.0f, 2.0f, headPaint);
            canvas.DrawRoundRect(new SKRect(slitRect.MidX + 26.0f, slitRect.Top + 7.0f, slitRect.MidX + 64.0f, slitRect.Bottom - 6.0f), 2.0f, 2.0f, headPaint);
        }

        using (SKPaint screwPaint = new() { Color = new SKColor(42, 44, 48), IsAntialias = true })
        {
            canvas.DrawCircle(shieldRect.Left + 12.0f, shieldRect.MidY, 3.0f, screwPaint);
            canvas.DrawCircle(shieldRect.Right - 12.0f, shieldRect.MidY, 3.0f, screwPaint);
        }
    }

    private void RenderLowerCover(SKCanvas canvas, SKRect coverRect)
    {
        using (SKShader shader = SKShader.CreateLinearGradient(new SKPoint(coverRect.Left, coverRect.Top), new SKPoint(coverRect.Left, coverRect.Bottom), new[] { ShiftColor(HousingColor, 12), ShiftColor(HousingColor, -10) }, SKShaderTileMode.Clamp))
        using (SKPaint paint = new() { Shader = shader, IsAntialias = true })
        {
            canvas.DrawRoundRect(coverRect, 4.0f, 4.0f, paint);
        }

        using (SKPaint borderPaint = new() { Color = new SKColor(82, 86, 94, 140), Style = SKPaintStyle.Stroke, StrokeWidth = 1.2f, IsAntialias = true })
        {
            canvas.DrawRoundRect(coverRect, 4.0f, 4.0f, borderPaint);
        }

        // Embossed factory emblem on the upper-left corner of the lower cover
        RenderFactoryEmblem(canvas, coverRect.Left + 26.0f, coverRect.Top + 20.0f);

        // Recessed pill frame around the НОТА logo
        SKRect logoPlate = new(coverRect.MidX - 78.0f, coverRect.MidY - 19.0f, coverRect.MidX + 78.0f, coverRect.MidY + 19.0f);
        using (SKPaint platePaint = new() { Color = new SKColor(22, 24, 27), IsAntialias = true })
        {
            canvas.DrawRoundRect(logoPlate, 5.0f, 5.0f, platePaint);
        }

        using (SKPaint plateEdge = new() { Color = new SKColor(72, 76, 82), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true })
        {
            canvas.DrawRoundRect(logoPlate, 5.0f, 5.0f, plateEdge);
        }

        // Outlined НОТА lettering matching the authentic badge
        using SKTypeface serifBold = SKTypeface.FromFamilyName("Georgia", SKFontStyle.Bold);
        using SKFont logoFont = new(serifBold, 27.0f) { Subpixel = true };
        SKFontMetrics metrics = logoFont.Metrics;
        float baselineY = logoPlate.MidY - (metrics.Ascent + metrics.Descent) * 0.5f;

        using SKPaint outlinePaint = new() { Color = new SKColor(235, 238, 242), Style = SKPaintStyle.Stroke, StrokeWidth = 1.8f, StrokeJoin = SKStrokeJoin.Round, IsAntialias = true };
        using SKPaint innerPaint = new() { Color = new SKColor(24, 26, 30), Style = SKPaintStyle.Fill, IsAntialias = true };

        canvas.DrawText(BrandText, logoPlate.MidX, baselineY, SKTextAlign.Center, logoFont, outlinePaint);
        canvas.DrawText(BrandText, logoPlate.MidX, baselineY, SKTextAlign.Center, logoFont, innerPaint);
    }

    private static void RenderFactoryEmblem(SKCanvas canvas, float cx, float cy)
    {
        using SKPaint paint = new() { Color = new SKColor(92, 96, 104, 150), Style = SKPaintStyle.Stroke, StrokeWidth = 1.4f, IsAntialias = true };
        SKRect box = new(cx - 10.0f, cy - 10.0f, cx + 10.0f, cy + 10.0f);
        canvas.DrawRoundRect(box, 2.0f, 2.0f, paint);
        canvas.DrawLine(cx - 4.0f, cy - 6.0f, cx - 4.0f, cy + 5.0f, paint);
        canvas.DrawLine(cx + 4.0f, cy - 6.0f, cx + 4.0f, cy + 5.0f, paint);
        canvas.DrawLine(cx - 4.0f, cy + 5.0f, cx + 4.0f, cy + 5.0f, paint);
    }

    private static SKColor ShiftColor(SKColor color, int delta)
    {
        byte r = (byte)Math.Clamp(color.Red + delta, 0, 255);
        byte g = (byte)Math.Clamp(color.Green + delta, 0, 255);
        byte b = (byte)Math.Clamp(color.Blue + delta, 0, 255);
        return new SKColor(r, g, b, color.Alpha);
    }
}