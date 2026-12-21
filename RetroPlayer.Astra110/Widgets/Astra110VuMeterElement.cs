using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Core;
using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Astra110.Widgets;

/// <summary>
/// Authentic white-face Astra-110-1 analog VU meter with segmented black/red dB scale and lower ribbed lens.
/// </summary>
public class Astra110VuMeterElement : VuMeterElement
{
    /// <summary>
    /// Renders the recessed meter housing, white dial scale, moving red needle, and ribbed lower acrylic prism.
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
        RenderNeedle(canvas, faceRect, level);
        RenderLowerRibbedPrism(canvas, faceRect);
        RenderGlassOverlay(canvas, faceRect);

        canvas.Restore();
    }

    private static void RenderAstraScale(SKCanvas canvas, SKRect faceRect)
    {
        SKColor blackInk = new(32, 34, 38);
        SKColor redInk = new(206, 44, 36);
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
            (0.05f, "20", false),
            (0.25f, "10", false),
            (0.42f, "5", false),
            (0.55f, "2", false),
            (0.67f, "0", true),
            (0.77f, "2", true),
            (0.87f, "4", true),
            (0.96f, "5", true)
        };

        foreach ((float ratio, string text, bool isRed) in marks)
        {
            float x = barLeft + barWidth * ratio;
            DeckFonts.DrawText(canvas, text, x, numY, numFont, isRed ? redInk : blackInk, SKTextAlign.Center);
        }

        // Left black scale segments (20 to 2)
        using (SKPaint blackBlock = new() { Color = blackInk, IsAntialias = true })
        {
            float[] blackStarts = { 0.03f, 0.20f, 0.37f, 0.50f };
            float[] blackEnds = { 0.17f, 0.34f, 0.47f, 0.62f };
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
            float[] redStarts = { 0.65f, 0.74f, 0.83f, 0.92f };
            float[] redEnds = { 0.72f, 0.81f, 0.90f, 0.98f };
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

        // Signature centered red rectangular emblem bar below the dB scale
        SKRect redMarker = new(faceRect.MidX - 16.0f, faceRect.Top + 44.0f, faceRect.MidX + 16.0f, faceRect.Top + 54.0f);
        using SKPaint markerPaint = new() { Color = redInk, IsAntialias = true };
        canvas.DrawRect(redMarker, markerPaint);
    }

    private static void RenderNeedle(SKCanvas canvas, SKRect faceRect, float level)
    {
        float pivotX = faceRect.MidX;
        float pivotY = faceRect.Bottom - 2.0f;
        float needleLen = faceRect.Height * 0.95f;

        // Swings from -130 deg (at 0 signal, resting over "20") to -48 deg (at full +5 dB)
        float angleDeg = -130.0f + level * 82.0f;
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
        float prismTop = faceRect.Bottom - faceRect.Height * 0.34f;
        SKRect prismRect = new(faceRect.Left, prismTop, faceRect.Right, faceRect.Bottom);

        using (SKPaint frostBase = new() { Color = new SKColor(196, 198, 200, 125) })
        {
            canvas.DrawRect(prismRect, frostBase);
        }

        using SKPaint darkRib = new() { Color = new SKColor(72, 76, 82, 68), StrokeWidth = 1.1f };
        using SKPaint lightRib = new() { Color = new SKColor(255, 255, 255, 110), StrokeWidth = 1.0f };

        for (float y = prismTop; y < faceRect.Bottom; y += 3.0f)
        {
            canvas.DrawLine(faceRect.Left, y, faceRect.Right, y, darkRib);
            canvas.DrawLine(faceRect.Left, y + 1.2f, faceRect.Right, y + 1.2f, lightRib);
        }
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