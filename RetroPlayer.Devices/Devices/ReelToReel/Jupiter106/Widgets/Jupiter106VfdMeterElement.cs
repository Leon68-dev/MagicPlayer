using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using RetroPlayer.Elements.Rendering.Core;
using SkiaSharp;

namespace RetroPlayer.Devices.Devices.ReelToReel.Jupiter106.Widgets;

/// <summary>
/// Dual-channel vacuum fluorescent display (VFD) level meter (ИЛТ4-30М style) for the Jupiter MK-106S.
/// </summary>
public class Jupiter106VfdMeterElement : DeckElementBase
{
    private const int SegmentCount = 28;
    private const int OverloadStartIndex = 20;

    public SKColor BezelColor { get; init; } = new SKColor(16, 17, 19);

    /// <summary>
    /// Renders the recessed VFD glass housing, pin headers, dual L/R bar rows, center dB scale, and glass glare.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        RenderHousingBezel(canvas);

        SKRect glassRect = new(Bounds.Left + 6.0f, Bounds.Top + 6.0f, Bounds.Right - 6.0f, Bounds.Bottom - 6.0f);
        if (glassRect.Width <= 20.0f || glassRect.Height <= 20.0f)
        {
            return;
        }

        canvas.Save();
        using (SKRoundRect clip = new(glassRect, 2.0f, 2.0f))
        {
            canvas.ClipRoundRect(clip);
        }

        using (SKPaint vfdBg = new() { Color = new SKColor(15, 19, 18) })
        {
            canvas.DrawRect(glassRect, vfdBg);
        }

        RenderGlassPinsAndFrames(canvas, glassRect);

        float padLeft = 18.0f;
        float padRight = 24.0f;
        float barLeft = glassRect.Left + padLeft;
        float barRight = glassRect.Right - padRight;
        float barWidth = barRight - barLeft;

        float topBarTop = glassRect.Top + 14.0f;
        float topBarBot = topBarTop + 16.0f;

        float scaleMidY = glassRect.MidY - 2.0f;

        float botBarTop = glassRect.Bottom - 36.0f;
        float botBarBot = botBarTop + 16.0f;

        float levelL = state.IsPowered ? Math.Clamp(state.VuLeft, 0.0f, 1.0f) : 0.0f;
        float levelR = state.IsPowered ? Math.Clamp(state.VuRight, 0.0f, 1.0f) : 0.0f;

        RenderSegmentRow(canvas, barLeft, topBarTop, barWidth, topBarBot - topBarTop, levelL, state.IsPowered);
        RenderSegmentRow(canvas, barLeft, botBarTop, barWidth, botBarBot - botBarTop, levelR, state.IsPowered);
        RenderCenterDbScale(canvas, barLeft, barRight, scaleMidY, topBarBot, botBarTop, state.IsPowered);
        RenderChannelMarkers(canvas, barRight + 6.0f, topBarTop, topBarBot, botBarTop, botBarBot, state.IsPowered);
        RenderGlassGlare(canvas, glassRect);

        canvas.Restore();
    }

    private void RenderHousingBezel(SKCanvas canvas)
    {
        using (SKPaint bezelPaint = new() { Color = BezelColor, IsAntialias = true })
        {
            canvas.DrawRoundRect(Bounds, 3.5f, 3.5f, bezelPaint);
        }

        using SKPaint rimPaint = new() { Color = new SKColor(115, 118, 122, 130), Style = SKPaintStyle.Stroke, StrokeWidth = 1.2f, IsAntialias = true };
        canvas.DrawRoundRect(Bounds, 3.5f, 3.5f, rimPaint);
    }

    private static void RenderGlassPinsAndFrames(SKCanvas canvas, SKRect glassRect)
    {
        // Subtle metallic VFD cathode lead pins visible along the bottom glass edge
        using SKPaint pinPaint = new() { Color = new SKColor(135, 140, 145, 95), StrokeWidth = 1.5f };
        for (float x = glassRect.Left + 20.0f; x < glassRect.Right - 14.0f; x += 9.5f)
        {
            canvas.DrawLine(x, glassRect.Bottom - 9.0f, x, glassRect.Bottom - 2.0f, pinPaint);
        }

        using SKPaint railPaint = new() { Color = new SKColor(52, 62, 58, 140), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f };
        canvas.DrawRect(new SKRect(glassRect.Left + 10.0f, glassRect.Top + 8.0f, glassRect.Right - 8.0f, glassRect.Bottom - 12.0f), railPaint);
    }

    private static void RenderSegmentRow(SKCanvas canvas, float startX, float topY, float totalWidth, float height, float level, bool isPowered)
    {
        float gap = 2.6f;
        float segW = (totalWidth - gap * (SegmentCount - 1)) / SegmentCount;
        int litCount = isPowered ? (int)MathF.Round(level * SegmentCount) : 0;

        for (int i = 0; i < SegmentCount; i++)
        {
            float left = startX + i * (segW + gap);
            SKRect segRect = new(left, topY, left + segW, topY + height);
            bool isOverload = i >= OverloadStartIndex;
            bool isLit = i < litCount;

            SKColor segColor;
            if (isLit)
            {
                segColor = isOverload ? new SKColor(255, 178, 56) : new SKColor(148, 248, 198);
            }
            else if (isPowered)
            {
                segColor = isOverload ? new SKColor(78, 62, 34) : new SKColor(46, 62, 54);
            }
            else
            {
                segColor = isOverload ? new SKColor(52, 44, 34) : new SKColor(34, 42, 38);
            }

            if (isLit)
            {
                using SKPaint glowPaint = new() { Color = segColor.WithAlpha(75), MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 2.5f) };
                canvas.DrawRect(segRect, glowPaint);
            }

            using SKPaint segPaint = new() { Color = segColor, IsAntialias = false };
            canvas.DrawRect(segRect, segPaint);
        }
    }

    private static void RenderCenterDbScale(SKCanvas canvas, float barLeft, float barRight, float midY, float topBarBot, float botBarTop, bool isPowered)
    {
        SKColor greenInk = isPowered ? new SKColor(168, 246, 206) : new SKColor(68, 86, 76);
        SKColor amberInk = isPowered ? new SKColor(246, 176, 64) : new SKColor(82, 64, 42);
        SKColor frameLine = isPowered ? new SKColor(68, 118, 96, 150) : new SKColor(40, 52, 46, 120);

        using (SKPaint railPaint = new() { Color = frameLine, StrokeWidth = 1.0f })
        {
            canvas.DrawLine(barLeft, topBarBot + 2.5f, barRight, topBarBot + 2.5f, railPaint);
            canvas.DrawLine(barLeft, botBarTop - 2.5f, barRight, botBarTop - 2.5f, railPaint);
        }

        SKFont numFont = DeckFonts.GetSans(9.5f, true);
        SKFontMetrics fm = numFont.Metrics;
        float baselineY = midY - (fm.Ascent + fm.Descent) * 0.5f;

        (float Ratio, string Text, bool IsHot)[] labels =
        {
            (0.06f, "-20", false),
            (0.21f, "10", false),
            (0.35f, "5", false),
            (0.47f, "3", false),
            (0.58f, "1", false),
            (0.64f, "0", false),
            (0.70f, "1", false),
            (0.89f, "6", true),
            (0.97f, "+", true)
        };

        float width = barRight - barLeft;
        foreach ((float ratio, string text, bool isHot) in labels)
        {
            float x = barLeft + width * ratio;
            DeckFonts.DrawText(canvas, text, x, baselineY, numFont, isHot ? amberInk : greenInk, SKTextAlign.Center);
        }

        // Solid amber dB zone indicator bar between "1" and "6" matching the ILT4-30M faceplate
        SKRect amberBlock = new(barLeft + width * 0.74f, midY - 4.5f, barLeft + width * 0.84f, midY + 4.5f);
        using SKPaint blockPaint = new() { Color = amberInk, IsAntialias = false };
        canvas.DrawRect(amberBlock, blockPaint);
    }

    private static void RenderChannelMarkers(SKCanvas canvas, float x, float topBarTop, float topBarBot, float botBarTop, float botBarBot, bool isPowered)
    {
        SKColor ink = isPowered ? new SKColor(175, 246, 210) : new SKColor(68, 86, 76);
        SKFont chFont = DeckFonts.GetSans(9.5f, true);
        SKFontMetrics fm = chFont.Metrics;
        float vOffset = -(fm.Ascent + fm.Descent) * 0.5f;

        DeckFonts.DrawText(canvas, "Л", x, (topBarTop + topBarBot) * 0.5f + vOffset, chFont, ink, SKTextAlign.Left);
        DeckFonts.DrawText(canvas, "П", x, (botBarTop + botBarBot) * 0.5f + vOffset, chFont, ink, SKTextAlign.Left);
    }

    private static void RenderGlassGlare(SKCanvas canvas, SKRect rect)
    {
        using (SKPaint innerShadow = new() { Color = new SKColor(0, 0, 0, 110), Style = SKPaintStyle.Stroke, StrokeWidth = 3.5f })
        {
            canvas.DrawRect(rect, innerShadow);
        }

        using SKShader glareShader = SKShader.CreateLinearGradient(new SKPoint(rect.Left, rect.Top), new SKPoint(rect.Right, rect.Top + rect.Height * 0.48f), new[] { new SKColor(255, 255, 255, 36), new SKColor(255, 255, 255, 0) }, SKShaderTileMode.Clamp);
        using SKPaint glarePaint = new() { Shader = glareShader };
        canvas.DrawRect(new SKRect(rect.Left, rect.Top, rect.Right, rect.Top + rect.Height * 0.48f), glarePaint);
    }
}