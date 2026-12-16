using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using RetroPlayer.Elements.Rendering.Core;
using SkiaSharp;

namespace RetroPlayer.Jupiter203.Widgets;

/// <summary>
/// Central raised magnetic head block widget with ЮПИТЕР serif badge, vector bird emblem, tape head slit, and СТЕРЕО 203 cover.
/// </summary>
public class JupiterHeadBlockElement : DeckElementBase
{
    public string BrandText { get; init; } = "ЮПИТЕР";
    public string StereoText { get; init; } = "СТЕРЕО";
    public string ModelNumberText { get; init; } = "203";
    public SKColor HousingColor { get; init; } = new SKColor(26, 27, 30);

    /// <summary>
    /// Renders the drop shadow, upper brand plate with bird emblem, exposed magnetic head slit, and lower model shield.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        SKRect dropRect = new(Bounds.Left + 3.0f, Bounds.Top + 6.0f, Bounds.Right + 3.0f, Bounds.Bottom + 8.0f);
        using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 145), MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 5.5f), IsAntialias = true })
        {
            canvas.DrawRoundRect(dropRect, 6.0f, 6.0f, shadowPaint);
        }

        float upperTopY = Bounds.Top + 8.0f;
        float splitTopY = upperTopY + (Bounds.Bottom - upperTopY) * 0.34f;
        float slitHeight = 32.0f;
        float splitBottomY = splitTopY + slitHeight;

        RenderTopLipTab(canvas, upperTopY);

        SKRect upperPlate = new(Bounds.Left, upperTopY, Bounds.Right, splitTopY);
        SKRect slitRect = new(Bounds.Left + 2.0f, splitTopY, Bounds.Right - 2.0f, splitBottomY);
        SKRect lowerCover = new(Bounds.Left, splitBottomY, Bounds.Right, Bounds.Bottom);

        RenderUpperPlate(canvas, upperPlate);
        RenderTapeSlit(canvas, slitRect);
        RenderLowerCover(canvas, lowerCover);
    }

    private static void RenderTapeSlit(SKCanvas canvas, SKRect slitRect)
    {
        using (SKPaint cavityPaint = new() { Color = new SKColor(9, 10, 12) })
        {
            canvas.DrawRect(slitRect, cavityPaint);
        }

        // Left and right chrome tape guide posts inside the head block throat
        using (SKPaint postPaint = new() { Color = new SKColor(190, 195, 202), IsAntialias = true })
        {
            canvas.DrawRect(slitRect.Left + 8.0f, slitRect.Top + 4.0f, 7.0f, slitRect.Height - 8.0f, postPaint);
            canvas.DrawRect(slitRect.Right - 15.0f, slitRect.Top + 4.0f, 7.0f, slitRect.Height - 8.0f, postPaint);
        }

        // Central head shield bracket and brass magnetic head pole piece
        using (SKPaint barPaint = new() { Color = new SKColor(68, 72, 78), IsAntialias = true })
        {
            canvas.DrawRoundRect(new SKRect(slitRect.MidX - 88.0f, slitRect.Top + 6.0f, slitRect.MidX + 88.0f, slitRect.Top + 14.0f), 2.0f, 2.0f, barPaint);
        }

        using (SKPaint headCore = new() { Color = new SKColor(158, 144, 114), IsAntialias = true })
        {
            canvas.DrawRoundRect(new SKRect(slitRect.MidX - 46.0f, slitRect.Top + 9.0f, slitRect.MidX - 10.0f, slitRect.Bottom - 5.0f), 2.0f, 2.0f, headCore);
            canvas.DrawRoundRect(new SKRect(slitRect.MidX + 16.0f, slitRect.Top + 7.0f, slitRect.MidX + 54.0f, slitRect.Bottom - 4.0f), 2.0f, 2.0f, headCore);
        }

        using SKPaint screwPaint = new() { Color = new SKColor(210, 214, 220), IsAntialias = true };
        canvas.DrawCircle(slitRect.MidX + 35.0f, slitRect.MidY + 1.0f, 4.5f, screwPaint);
    }

    private void RenderTopLipTab(SKCanvas canvas, float upperTopY)
    {
        SKRect tabRect = new(Bounds.MidX - 78.0f, Bounds.Top, Bounds.MidX + 78.0f, upperTopY + 4.0f);
        using (SKShader shader = SKShader.CreateLinearGradient(new SKPoint(tabRect.Left, tabRect.Top), new SKPoint(tabRect.Left, tabRect.Bottom), new[] { ShiftColor(HousingColor, 18), ShiftColor(HousingColor, -4) }, SKShaderTileMode.Clamp))
        using (SKPaint paint = new() { Shader = shader, IsAntialias = true })
        {
            canvas.DrawRoundRect(tabRect, 3.0f, 3.0f, paint);
        }

        using SKPaint rimPaint = new() { Color = new SKColor(78, 82, 90, 120), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true };
        canvas.DrawRoundRect(tabRect, 3.0f, 3.0f, rimPaint);
    }

    private void RenderUpperPlate(SKCanvas canvas, SKRect plateRect)
    {
        using (SKShader shader = SKShader.CreateLinearGradient(new SKPoint(plateRect.Left, plateRect.Top), new SKPoint(plateRect.Left, plateRect.Bottom), new[] { ShiftColor(HousingColor, 14), ShiftColor(HousingColor, -6) }, SKShaderTileMode.Clamp))
        using (SKPaint paint = new() { Shader = shader, IsAntialias = true })
        {
            canvas.DrawRoundRect(plateRect, 4.0f, 4.0f, paint);
        }

        using (SKPaint rimPaint = new() { Color = new SKColor(90, 94, 102, 140), Style = SKPaintStyle.Stroke, StrokeWidth = 1.2f, IsAntialias = true })
        {
            canvas.DrawRoundRect(plateRect, 4.0f, 4.0f, rimPaint);
        }

        using (SKPaint topBevel = new() { Color = new SKColor(150, 155, 162, 110), StrokeWidth = 1.2f, IsAntialias = true })
        {
            canvas.DrawLine(plateRect.Left + 6.0f, plateRect.Top + 2.0f, plateRect.Right - 6.0f, plateRect.Top + 2.0f, topBevel);
        }

        using SKTypeface serifBold = SKTypeface.FromFamilyName("Georgia", SKFontStyle.Bold);
        using SKFont brandFont = new(serifBold, 22.0f) { Subpixel = true };
        SKFontMetrics metrics = brandFont.Metrics;
        float baselineY = plateRect.MidY - (metrics.Ascent + metrics.Descent) * 0.5f + 1.0f;

        DrawSpacedText(canvas, BrandText, plateRect.Left + 26.0f, baselineY, 6.0f, brandFont, new SKColor(238, 240, 244));
        RenderPlantBirdEmblem(canvas, plateRect.Right - 46.0f, plateRect.MidY, 34.0f);
    }

    private static void RenderPlantBirdEmblem(SKCanvas canvas, float cx, float cy, float size)
    {
        float half = size * 0.5f;
        SKRect frame = new(cx - half, cy - half, cx + half, cy + half);

        using (SKPaint borderPaint = new() { Color = new SKColor(232, 235, 240), Style = SKPaintStyle.Stroke, StrokeWidth = 1.6f, IsAntialias = true })
        {
            canvas.DrawRoundRect(frame, 2.0f, 2.0f, borderPaint);
        }

        // Stylized Kiev Kommunist plant bird emblem drawn purely with vector primitives
        using SKPath birdPath = new();
        birdPath.MoveTo(cx - half * 0.52f, cy - half * 0.62f);
        birdPath.QuadTo(cx - half * 0.16f, cy - half * 0.66f, cx - half * 0.12f, cy - half * 0.36f);
        birdPath.QuadTo(cx + half * 0.08f, cy + half * 0.04f, cx + half * 0.56f, cy - half * 0.16f);
        birdPath.QuadTo(cx + half * 0.44f, cy + half * 0.48f, cx - half * 0.06f, cy + half * 0.48f);
        birdPath.QuadTo(cx - half * 0.44f, cy + half * 0.46f, cx - half * 0.48f, cy - half * 0.04f);
        birdPath.LineTo(cx - half * 0.56f, cy - half * 0.34f);
        birdPath.Close();

        using SKPaint birdFill = new() { Color = new SKColor(235, 238, 242), IsAntialias = true };
        canvas.DrawPath(birdPath, birdFill);

        // Beak accent notch
        using SKPath eyeCut = new();
        eyeCut.AddCircle(cx - half * 0.28f, cy - half * 0.38f, 1.8f);
        using SKPaint cutPaint = new() { Color = new SKColor(26, 27, 30), IsAntialias = true };
        canvas.DrawPath(eyeCut, cutPaint);
    }

    private static void RenderTapeSlit(SKCanvas canvas, SKRect slitRect, bool hasTrack)
    {
        using (SKPaint cavityPaint = new() { Color = new SKColor(9, 10, 12) })
        {
            canvas.DrawRect(slitRect, cavityPaint);
        }

        // Left and right chrome tape guide posts inside the head block throat
        using (SKPaint postPaint = new() { Color = new SKColor(190, 195, 202), IsAntialias = true })
        {
            canvas.DrawRect(slitRect.Left + 8.0f, slitRect.Top + 4.0f, 7.0f, slitRect.Height - 8.0f, postPaint);
            canvas.DrawRect(slitRect.Right - 15.0f, slitRect.Top + 4.0f, 7.0f, slitRect.Height - 8.0f, postPaint);
        }

        // Central head shield bracket and brass magnetic head pole piece
        using (SKPaint barPaint = new() { Color = new SKColor(68, 72, 78), IsAntialias = true })
        {
            canvas.DrawRoundRect(new SKRect(slitRect.MidX - 88.0f, slitRect.Top + 6.0f, slitRect.MidX + 88.0f, slitRect.Top + 14.0f), 2.0f, 2.0f, barPaint);
        }

        using (SKPaint headCore = new() { Color = new SKColor(158, 144, 114), IsAntialias = true })
        {
            canvas.DrawRoundRect(new SKRect(slitRect.MidX - 46.0f, slitRect.Top + 9.0f, slitRect.MidX - 10.0f, slitRect.Bottom - 5.0f), 2.0f, 2.0f, headCore);
            canvas.DrawRoundRect(new SKRect(slitRect.MidX + 16.0f, slitRect.Top + 7.0f, slitRect.MidX + 54.0f, slitRect.Bottom - 4.0f), 2.0f, 2.0f, headCore);
        }

        using (SKPaint screwPaint = new() { Color = new SKColor(210, 214, 220), IsAntialias = true })
        {
            canvas.DrawCircle(slitRect.MidX + 35.0f, slitRect.MidY + 1.0f, 4.5f, screwPaint);
        }

        if (hasTrack)
        {
            using SKPaint tapeLine = new() { Color = new SKColor(88, 52, 30), StrokeWidth = 2.4f };
            canvas.DrawLine(slitRect.Left, slitRect.MidY + 2.0f, slitRect.Right, slitRect.MidY + 2.0f, tapeLine);
        }
    }

    private void RenderLowerCover(SKCanvas canvas, SKRect coverRect)
    {
        using (SKShader shader = SKShader.CreateLinearGradient(new SKPoint(coverRect.Left, coverRect.Top), new SKPoint(coverRect.Left, coverRect.Bottom), new[] { ShiftColor(HousingColor, 12), ShiftColor(HousingColor, -10) }, SKShaderTileMode.Clamp))
        using (SKPaint paint = new() { Shader = shader, IsAntialias = true })
        {
            canvas.DrawRoundRect(coverRect, 5.0f, 5.0f, paint);
        }

        using (SKPaint topRim = new() { Color = new SKColor(170, 175, 182, 160), StrokeWidth = 1.4f, IsAntialias = true })
        {
            canvas.DrawLine(coverRect.Left + 4.0f, coverRect.Top + 2.0f, coverRect.Right - 4.0f, coverRect.Top + 2.0f, topRim);
        }

        using (SKPaint borderPaint = new() { Color = new SKColor(82, 86, 94, 145), Style = SKPaintStyle.Stroke, StrokeWidth = 1.2f, IsAntialias = true })
        {
            canvas.DrawRoundRect(coverRect, 5.0f, 5.0f, borderPaint);
        }

        SKFont labelFont = DeckFonts.GetSans(18.5f, true);
        SKFontMetrics metrics = labelFont.Metrics;
        float baselineY = coverRect.Bottom - 16.0f - metrics.Descent * 0.5f;
        SKColor inkColor = new(236, 238, 242);

        DrawSpacedText(canvas, StereoText, coverRect.Left + 24.0f, baselineY, 2.2f, labelFont, inkColor);
        DeckFonts.DrawText(canvas, ModelNumberText, coverRect.Right - 24.0f, baselineY, labelFont, inkColor, SKTextAlign.Right);
    }

    private static void DrawSpacedText(SKCanvas canvas, string text, float startX, float baselineY, float extraSpacing, SKFont font, SKColor color)
    {
        using SKPaint paint = new() { Color = color, IsAntialias = true };
        float x = startX;
        foreach (char ch in text)
        {
            string s = ch.ToString();
            canvas.DrawText(s, x, baselineY, SKTextAlign.Left, font, paint);
            x += font.MeasureText(s) + extraSpacing;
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