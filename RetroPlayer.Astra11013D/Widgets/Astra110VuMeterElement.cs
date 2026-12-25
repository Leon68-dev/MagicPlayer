using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Core;
using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Astra11013D.Widgets;

/// <summary>
/// Authentic white-face Astra-110-1 analog VU meter with segmented black/red dB scale, round pivot housing, and lower frosted lens.
/// </summary>
public class Astra110VuMeterElement : VuMeterElement
{
    /// <summary>
    /// Renders the recessed meter housing, white dial scale, round pivot assembly, moving red needle, and frosted lower prism.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        float level = state.IsPowered ? Math.Clamp(state.GetIndicatorLevel(Source), 0.0f, 1.0f) : 0.0f;

        // Outer silver-rimmed bezel shadow
        using (SKPaint outerFrame = new() { Color = new SKColor(28, 30, 34), IsAntialias = true })
        {
            canvas.DrawRoundRect(Bounds, 3.0f, 3.0f, outerFrame);
        }

        using (SKPaint innerBezel = new() { Color = new SKColor(156, 160, 166), Style = SKPaintStyle.Stroke, StrokeWidth = 1.6f, IsAntialias = true })
        {
            canvas.DrawRoundRect(new SKRect(Bounds.Left + 1.5f, Bounds.Top + 1.5f, Bounds.Right - 1.5f, Bounds.Bottom - 1.5f), 2.5f, 2.5f, innerBezel);
        }

        SKRect faceRect = new(Bounds.Left + 4.0f, Bounds.Top + 4.0f, Bounds.Right - 4.0f, Bounds.Bottom - 4.0f);
        if (faceRect.Width <= 10.0f || faceRect.Height <= 10.0f)
        {
            return;
        }

        canvas.Save();
        canvas.ClipRect(faceRect);

        // White/warm ivory dial background (subtly warmer when powered)
        SKColor topBg = state.IsPowered ? new SKColor(238, 236, 228) : new SKColor(198, 198, 194);
        SKColor botBg = state.IsPowered ? new SKColor(214, 212, 204) : new SKColor(174, 174, 170);
        using (SKShader bgShader = SKShader.CreateLinearGradient(new SKPoint(faceRect.Left, faceRect.Top), new SKPoint(faceRect.Left, faceRect.Bottom), new[] { topBg, botBg }, SKShaderTileMode.Clamp))
        using (SKPaint bgPaint = new() { Shader = bgShader })
        {
            canvas.DrawRect(faceRect, bgPaint);
        }

        // Subtle warm lamp glow at the top edge when powered on
        if (state.IsPowered)
        {
            using SKShader lampGlow = SKShader.CreateRadialGradient(new SKPoint(faceRect.MidX, faceRect.Top + 8.0f), faceRect.Width * 0.65f, new[] { new SKColor(255, 240, 200, 75), new SKColor(255, 240, 200, 0) }, SKShaderTileMode.Clamp);
            using SKPaint lampPaint = new() { Shader = lampGlow };
            canvas.DrawRect(faceRect, lampPaint);
        }

        RenderAstraScale(canvas, faceRect);
        RenderPivotHousing(canvas, faceRect);
        RenderNeedle(canvas, faceRect, level);
        RenderLowerRibbedPrism(canvas, faceRect);
        RenderGlassOverlay(canvas, faceRect);

        canvas.Restore();
    }

    private static void RenderAstraScale(SKCanvas canvas, SKRect faceRect)
    {
        SKColor blackInk = new(32, 34, 38);
        SKColor redInk = new(206, 44, 36);
        SKColor symbolInk = new(244, 242, 236);
        SKFont numFont = DeckFonts.GetSans(8.0f, true);

        float padX = 12.0f;
        float barLeft = faceRect.Left + padX;
        float barRight = faceRect.Right - padX;
        float barWidth = barRight - barLeft;
        float numY = faceRect.Top + 21.0f;
        float blockTop = faceRect.Top + 26.0f;
        float blockBot = faceRect.Top + 34.0f;

        (float Ratio, string Text, bool IsRed)[] marks =
        {
            (0.09f, "20", false),
            (0.28f, "10", false),
            (0.43f, "5", false),
            (0.55f, "2", false),
            (0.68f, "0", true),
            (0.77f, "2", true),
            (0.865f, "4", true),
            (0.955f, "5", true)
        };

        foreach ((float ratio, string text, bool isRed) in marks)
        {
            float x = barLeft + barWidth * ratio;
            DeckFonts.DrawText(canvas, text, x, numY, numFont, isRed ? redInk : blackInk, SKTextAlign.Center);
        }

        // Left black scale segments (20 to 2) including the far-left "-" block
        using (SKPaint blackBlock = new() { Color = blackInk, IsAntialias = true })
        {
            float[] blackStarts = { 0.015f, 0.115f, 0.315f, 0.455f, 0.565f };
            float[] blackEnds = { 0.095f, 0.295f, 0.435f, 0.545f, 0.625f };
            for (int i = 0; i < blackStarts.Length; i++)
            {
                float x1 = barLeft + barWidth * blackStarts[i];
                float x2 = barLeft + barWidth * blackEnds[i];
                canvas.DrawRect(x1, blockTop, x2 - x1, blockBot - blockTop, blackBlock);
            }
        }

        // Right red slanted overload blocks (0 to +5 dB)
        using (SKPaint redBlock = new() { Color = redInk, IsAntialias = true })
        {
            float[] redStarts = { 0.645f, 0.735f, 0.825f, 0.915f };
            float[] redEnds = { 0.715f, 0.805f, 0.895f, 0.985f };
            for (int i = 0; i < redStarts.Length; i++)
            {
                float x1 = barLeft + barWidth * redStarts[i];
                float x2 = barLeft + barWidth * redEnds[i];
                using SKPath slant = new();
                slant.MoveTo(x1 + 2.0f, blockTop);
                slant.LineTo(x2 + 2.0f, blockTop);
                slant.LineTo(x2, blockBot);
                slant.LineTo(x1, blockBot);
                slant.Close();
                canvas.DrawPath(slant, redBlock);
            }
        }

        // White "-" inside the far-left black block and "+" inside the far-right red block
        using (SKPaint symbolPaint = new() { Color = symbolInk, StrokeWidth = 1.4f, StrokeCap = SKStrokeCap.Butt, IsAntialias = true })
        {
            float midY = (blockTop + blockBot) * 0.5f;
            float minusCx = barLeft + barWidth * 0.055f;
            canvas.DrawLine(minusCx - 2.3f, midY, minusCx + 2.3f, midY, symbolPaint);

            float plusCx = barLeft + barWidth * 0.950f + 1.0f;
            canvas.DrawLine(plusCx - 2.2f, midY, plusCx + 2.2f, midY, symbolPaint);
            canvas.DrawLine(plusCx, midY - 2.2f, plusCx, midY + 2.2f, symbolPaint);
        }

        // Signature centered red rectangular emblem bar below the dB scale
        SKRect redMarker = new(faceRect.MidX - 16.0f, faceRect.Top + 44.0f, faceRect.MidX + 16.0f, faceRect.Top + 54.0f);
        using SKPaint markerPaint = new() { Color = redInk, IsAntialias = true };
        canvas.DrawRect(redMarker, markerPaint);
    }

    private static void RenderPivotHousing(SKCanvas canvas, SKRect faceRect)
    {
        float cx = faceRect.MidX;
        float cy = faceRect.Bottom - faceRect.Height * 0.27f;
        float outerR = faceRect.Width * 0.165f;
        float brassR = outerR * 0.72f;
        float coreR = outerR * 0.34f;

        // Soft cast shadow behind the circular pivot coil housing
        using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 75), MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 2.5f), IsAntialias = true })
        {
            canvas.DrawCircle(cx + 1.0f, cy + 2.0f, outerR, shadowPaint);
        }

        // Dark charcoal outer ring whose top rim peeks cleanly above the frosted lower lens
        using (SKPaint outerRing = new() { Color = new SKColor(28, 30, 34), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, outerR, outerRing);
        }

        // Inner warm brass/gold cylindrical core collar
        using (SKShader brassShader = SKShader.CreateLinearGradient(new SKPoint(cx, cy - brassR), new SKPoint(cx, cy + brassR), new[] { new SKColor(232, 218, 172), new SKColor(178, 146, 86), new SKColor(94, 74, 40) }, new[] { 0.0f, 0.48f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint brassPaint = new() { Shader = brassShader, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, brassR, brassPaint);
        }

        using (SKPaint corePaint = new() { Color = new SKColor(46, 42, 36), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, coreR, corePaint);
        }
    }

    private static void RenderNeedle(SKCanvas canvas, SKRect faceRect, float level)
    {
        float pivotX = faceRect.MidX;
        float pivotY = faceRect.Bottom - faceRect.Height * 0.27f;
        float needleLen = faceRect.Height * 0.64f;

        // Swings from -127 deg (at 0 signal, resting over "20") to -53 deg (at full +5 dB)
        float angleDeg = -127.0f + level * 74.0f;
        float rad = angleDeg * (MathF.PI / 180.0f);
        float tipX = pivotX + MathF.Cos(rad) * needleLen;
        float tipY = pivotY + MathF.Sin(rad) * needleLen;

        using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 55), StrokeWidth = 2.0f, IsAntialias = true })
        {
            canvas.DrawLine(pivotX + 2.0f, pivotY, tipX + 2.0f, tipY + 1.5f, shadowPaint);
        }

        using SKPaint needlePaint = new() { Color = new SKColor(208, 42, 34), StrokeWidth = 1.75f, StrokeCap = SKStrokeCap.Round, IsAntialias = true };
        canvas.DrawLine(pivotX, pivotY, tipX, tipY, needlePaint);
    }

    private static void RenderLowerRibbedPrism(SKCanvas canvas, SKRect faceRect)
    {
        float prismTop = faceRect.Bottom - faceRect.Height * 0.36f;
        SKRect prismRect = new(faceRect.Left, prismTop, faceRect.Right, faceRect.Bottom);

        canvas.Save();
        canvas.ClipRect(prismRect);

        // Diffused blurred dark/brass round pivot detail seen through the frosted lower lens
        float pivotX = faceRect.MidX;
        float pivotY = faceRect.Bottom - faceRect.Height * 0.27f;
        float outerR = faceRect.Width * 0.175f;
        float brassR = outerR * 0.68f;

        using (SKMaskFilter blurFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 4.2f))
        {
            using SKPaint blurredRing = new() { Color = new SKColor(34, 34, 36, 155), MaskFilter = blurFilter, IsAntialias = true };
            canvas.DrawCircle(pivotX, pivotY + 2.0f, outerR, blurredRing);

            using SKPaint blurredBrass = new() { Color = new SKColor(186, 146, 78, 165), MaskFilter = blurFilter, IsAntialias = true };
            canvas.DrawCircle(pivotX, pivotY + 3.0f, brassR, blurredBrass);
        }

        using (SKPaint frostBase = new() { Color = new SKColor(214, 216, 214, 118) })
        {
            canvas.DrawRect(prismRect, frostBase);
        }

        // Fine cross-hatched micro-prism grid matching the frosted lower diffuser
        using SKPaint darkRib = new() { Color = new SKColor(78, 82, 88, 62), StrokeWidth = 1.0f };
        using SKPaint lightRib = new() { Color = new SKColor(255, 255, 255, 96), StrokeWidth = 1.0f };

        for (float y = prismTop; y < faceRect.Bottom; y += 2.8f)
        {
            canvas.DrawLine(faceRect.Left, y, faceRect.Right, y, darkRib);
            canvas.DrawLine(faceRect.Left, y + 1.2f, faceRect.Right, y + 1.2f, lightRib);
        }

        for (float x = faceRect.Left; x < faceRect.Right; x += 2.8f)
        {
            canvas.DrawLine(x, prismTop, x, faceRect.Bottom, darkRib);
        }

        using (SKPaint topSeam = new() { Color = new SKColor(255, 255, 255, 130), StrokeWidth = 1.0f })
        {
            canvas.DrawLine(faceRect.Left, prismTop + 0.5f, faceRect.Right, prismTop + 0.5f, topSeam);
        }

        canvas.Restore();
    }

    private static void RenderGlassOverlay(SKCanvas canvas, SKRect faceRect)
    {
        using (SKPaint innerShadow = new() { Color = new SKColor(0, 0, 0, 72), Style = SKPaintStyle.Stroke, StrokeWidth = 2.5f })
        {
            canvas.DrawRect(faceRect, innerShadow);
        }

        using SKShader glareShader = SKShader.CreateLinearGradient(new SKPoint(faceRect.Left, faceRect.Top), new SKPoint(faceRect.Right, faceRect.Top + faceRect.Height * 0.45f), new[] { new SKColor(255, 255, 255, 50), new SKColor(255, 255, 255, 0) }, SKShaderTileMode.Clamp);
        using SKPaint glarePaint = new() { Shader = glareShader };
        canvas.DrawRect(new SKRect(faceRect.Left, faceRect.Top, faceRect.Right, faceRect.Top + faceRect.Height * 0.45f), glarePaint);
    }
}