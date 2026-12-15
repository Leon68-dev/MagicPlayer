using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using RetroPlayer.Elements.Rendering.Core;
using SkiaSharp;

namespace RetroPlayer.Mayak205.Widgets;

/// <summary>
/// Central raised magnetic head block widget with МАЯК МОДЕЛЬ 205 badge, tape channel slit, and warm incandescent pilot lamp.
/// </summary>
public class MayakHeadBlockElement : DeckElementBase
{
    public string BrandText { get; init; } = "МАЯК";
    public string ModelText { get; init; } = "МОДЕЛЬ 205";
    public SKColor HousingColor { get; init; } = new SKColor(34, 36, 40);
    public SKColor LampGlowColor { get; init; } = new SKColor(255, 165, 55);

    /// <summary>
    /// Renders the 3D head housing, brand plate, tape head slit, lower shield, and glowing pilot lamp.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        SKRect dropRect = new(Bounds.Left + 3.0f, Bounds.Top + 6.0f, Bounds.Right + 3.0f, Bounds.Bottom + 7.0f);
        using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 125), MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 5.0f), IsAntialias = true })
        {
            canvas.DrawRoundRect(dropRect, 4.0f, 4.0f, shadowPaint);
        }

        float splitTopY = Bounds.Top + Bounds.Height * 0.34f;
        float slitHeight = 14.0f;
        float splitBottomY = splitTopY + slitHeight;

        SKRect topPlate = new(Bounds.Left + 6.0f, Bounds.Top, Bounds.Right - 6.0f, splitTopY);
        SKRect slitRect = new(Bounds.Left + 4.0f, splitTopY, Bounds.Right - 4.0f, splitBottomY);
        SKRect lowerCover = new(Bounds.Left, splitBottomY, Bounds.Right, Bounds.Bottom - 6.0f);
        SKRect bottomBevel = new(Bounds.Left + 2.0f, Bounds.Bottom - 7.0f, Bounds.Right - 2.0f, Bounds.Bottom);

        RenderBottomLip(canvas, bottomBevel);
        RenderTopNameplate(canvas, topPlate);
        RenderTapeSlit(canvas, slitRect);
        RenderLowerCover(canvas, lowerCover);
        RenderPilotLamp(canvas, lowerCover, state.IsPowered);
    }

    private static void RenderTapeSlit(SKCanvas canvas, SKRect slitRect)
    {
        using (SKPaint cavityPaint = new() { Color = new SKColor(10, 11, 13) })
        {
            canvas.DrawRect(slitRect, cavityPaint);
        }

        using (SKPaint brassHead = new() { Color = new SKColor(168, 152, 118), IsAntialias = true })
        {
            canvas.DrawRoundRect(new SKRect(slitRect.MidX - 38.0f, slitRect.Top + 4.0f, slitRect.MidX - 12.0f, slitRect.Bottom - 3.0f), 2.0f, 2.0f, brassHead);
            canvas.DrawRoundRect(new SKRect(slitRect.MidX + 12.0f, slitRect.Top + 4.0f, slitRect.MidX + 42.0f, slitRect.Bottom - 3.0f), 2.0f, 2.0f, brassHead);
        }
    }


    private void RenderBottomLip(SKCanvas canvas, SKRect lipRect)
    {
        using SKShader shader = SKShader.CreateLinearGradient(new SKPoint(lipRect.Left, lipRect.Top), new SKPoint(lipRect.Left, lipRect.Bottom), new[] { ShiftColor(HousingColor, -14), ShiftColor(HousingColor, -24) }, SKShaderTileMode.Clamp);
        using SKPaint paint = new() { Shader = shader, IsAntialias = true };
        canvas.DrawRoundRect(lipRect, 3.0f, 3.0f, paint);
    }

    private void RenderTopNameplate(SKCanvas canvas, SKRect plateRect)
    {
        using (SKShader shader = SKShader.CreateLinearGradient(new SKPoint(plateRect.Left, plateRect.Top), new SKPoint(plateRect.Left, plateRect.Bottom), new[] { ShiftColor(HousingColor, 16), ShiftColor(HousingColor, -6) }, SKShaderTileMode.Clamp))
        using (SKPaint paint = new() { Shader = shader, IsAntialias = true })
        {
            canvas.DrawRoundRect(plateRect, 3.0f, 3.0f, paint);
        }

        using (SKPaint rimPaint = new() { Color = new SKColor(96, 100, 108, 130), Style = SKPaintStyle.Stroke, StrokeWidth = 1.1f, IsAntialias = true })
        {
            canvas.DrawRoundRect(plateRect, 3.0f, 3.0f, rimPaint);
        }

        SKFont brandFont = DeckFonts.GetSans(28.0f, true);
        SKFont modelFont = DeckFonts.GetSans(14.5f, true);

        float brandW = brandFont.MeasureText(BrandText);
        float modelW = modelFont.MeasureText(ModelText);
        float gap = 16.0f;
        float startX = plateRect.MidX - (brandW + gap + modelW) * 0.5f;

        SKFontMetrics brandMetrics = brandFont.Metrics;
        float brandY = plateRect.MidY - (brandMetrics.Ascent + brandMetrics.Descent) * 0.5f;
        SKColor inkColor = new(236, 238, 242);

        DeckFonts.DrawText(canvas, BrandText, startX, brandY, brandFont, inkColor, SKTextAlign.Left);
        DeckFonts.DrawText(canvas, ModelText, startX + brandW + gap, brandY - 1.5f, modelFont, inkColor, SKTextAlign.Left);
    }

    private static void RenderTapeSlit(SKCanvas canvas, SKRect slitRect, bool hasTrack)
    {
        using (SKPaint cavityPaint = new() { Color = new SKColor(10, 11, 13) })
        {
            canvas.DrawRect(slitRect, cavityPaint);
        }

        float headCenterY = slitRect.MidY;
        using (SKPaint brassHead = new() { Color = new SKColor(168, 152, 118), IsAntialias = true })
        {
            canvas.DrawRoundRect(new SKRect(slitRect.MidX - 38.0f, slitRect.Top + 4.0f, slitRect.MidX - 12.0f, slitRect.Bottom - 3.0f), 2.0f, 2.0f, brassHead);
            canvas.DrawRoundRect(new SKRect(slitRect.MidX + 12.0f, slitRect.Top + 4.0f, slitRect.MidX + 42.0f, slitRect.Bottom - 3.0f), 2.0f, 2.0f, brassHead);
        }

        if (hasTrack)
        {
            using SKPaint tapeLine = new() { Color = new SKColor(92, 56, 36), StrokeWidth = 2.6f };
            canvas.DrawLine(slitRect.Left, headCenterY, slitRect.Right, headCenterY, tapeLine);
        }
    }

    private void RenderLowerCover(SKCanvas canvas, SKRect coverRect)
    {
        using (SKShader shader = SKShader.CreateLinearGradient(new SKPoint(coverRect.Left, coverRect.Top), new SKPoint(coverRect.Left, coverRect.Bottom), new[] { ShiftColor(HousingColor, 10), ShiftColor(HousingColor, -10) }, SKShaderTileMode.Clamp))
        using (SKPaint paint = new() { Shader = shader, IsAntialias = true })
        {
            canvas.DrawRoundRect(coverRect, 3.0f, 3.0f, paint);
        }

        using (SKPaint topHighlight = new() { Color = new SKColor(110, 114, 122, 120), StrokeWidth = 1.2f, IsAntialias = true })
        {
            canvas.DrawLine(coverRect.Left + 2.0f, coverRect.Top + 1.0f, coverRect.Right - 2.0f, coverRect.Top + 1.0f, topHighlight);
        }

        using SKPaint borderPaint = new() { Color = new SKColor(68, 72, 78), Style = SKPaintStyle.Stroke, StrokeWidth = 1.1f, IsAntialias = true };
        canvas.DrawRoundRect(coverRect, 3.0f, 3.0f, borderPaint);
    }

    private void RenderPilotLamp(SKCanvas canvas, SKRect coverRect, bool isPowered)
    {
        float size = 30.0f;
        float lx = coverRect.Left + 46.0f;
        float ly = coverRect.MidY - size * 0.5f;
        SKRect bezelRect = new(lx, ly, lx + size, ly + size);
        SKRect jewelRect = new(lx + 4.0f, ly + 4.0f, lx + size - 4.0f, ly + size - 4.0f);

        using (SKPaint bezelPaint = new() { Color = new SKColor(16, 17, 20), IsAntialias = true })
        {
            canvas.DrawRoundRect(bezelRect, 2.5f, 2.5f, bezelPaint);
        }

        if (isPowered)
        {
            float cx = jewelRect.MidX;
            float cy = jewelRect.MidY;
            float glowR = size * 1.45f;
            using (SKShader glowShader = SKShader.CreateRadialGradient(new SKPoint(cx, cy), glowR, new[] { LampGlowColor.WithAlpha(160), LampGlowColor.WithAlpha(0) }, SKShaderTileMode.Clamp))
            using (SKPaint glowPaint = new() { Shader = glowShader, IsAntialias = true })
            {
                canvas.DrawCircle(cx, cy, glowR, glowPaint);
            }

            using (SKShader bulbShader = SKShader.CreateRadialGradient(new SKPoint(cx, cy), size * 0.55f, new[] { new SKColor(255, 248, 210), LampGlowColor, new SKColor(215, 92, 18) }, new[] { 0.0f, 0.55f, 1.0f }, SKShaderTileMode.Clamp))
            using (SKPaint bulbPaint = new() { Shader = bulbShader, IsAntialias = true })
            {
                canvas.DrawRoundRect(jewelRect, 2.0f, 2.0f, bulbPaint);
            }
            return;
        }

        using (SKPaint offPaint = new() { Color = new SKColor(82, 78, 72), IsAntialias = true })
        {
            canvas.DrawRoundRect(jewelRect, 2.0f, 2.0f, offPaint);
        }

        using SKPaint glarePaint = new() { Color = new SKColor(255, 255, 255, 55), IsAntialias = true };
        canvas.DrawCircle(jewelRect.MidX - 4.0f, jewelRect.MidY - 4.0f, 5.0f, glarePaint);
    }

    private static SKColor ShiftColor(SKColor color, int delta)
    {
        byte r = (byte)Math.Clamp(color.Red + delta, 0, 255);
        byte g = (byte)Math.Clamp(color.Green + delta, 0, 255);
        byte b = (byte)Math.Clamp(color.Blue + delta, 0, 255);
        return new SKColor(r, g, b, color.Alpha);
    }
}