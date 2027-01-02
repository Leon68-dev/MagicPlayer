using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using RetroPlayer.Elements.Rendering.Core;
using SkiaSharp;

namespace RetroPlayer.Devices.Devices.Cassette.Mayak232.Widgets;

/// <summary>
/// Authentic Soviet ILT2-22M vacuum fluorescent display (VFD) with dark tinted glass filter, center dB scale, dual horizontal phosphor bars, and tape-type indicators.
/// </summary>
public class Mayak232VfdElement : DeckElementBase
{
    public Mayak232AuxState? AuxState { get; init; }
    public SKColor BezelColor { get; init; } = new SKColor(20, 22, 26);
    public SKColor PhosphorGreen { get; init; } = new SKColor(92, 255, 165);
    public SKColor PhosphorOrangeRed { get; init; } = new SKColor(255, 86, 48);
    public SKColor PhosphorDimGreen { get; init; } = new SKColor(22, 34, 28);
    public SKColor PhosphorDimRed { get; init; } = new SKColor(38, 22, 20);

    /// <summary>
    /// Renders the stepped outer bezel, dark tinted acrylic filter, center dB scale, upper/lower phosphor bars, cathode filaments, and glare.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        bool isPowered = state.IsPowered && (AuxState?.IsPowerOn ?? true);
        RenderRecessedBezel(canvas, Bounds);

        SKRect glassRect = new(Bounds.Left + 7.0f, Bounds.Top + 7.0f, Bounds.Right - 7.0f, Bounds.Bottom - 7.0f);
        if (glassRect.Width <= 20.0f || glassRect.Height <= 20.0f)
        {
            return;
        }

        canvas.Save();
        using (SKRoundRect clip = new(glassRect, 3.0f, 3.0f))
        {
            canvas.ClipRoundRect(clip);
        }

        RenderTubeBackdrop(canvas, glassRect, isPowered);

        float barLeft = glassRect.Left + 22.0f;
        float barRight = glassRect.Right - 72.0f;
        float barHeight = 7.5f;

        float centerY = glassRect.MidY;
        float topBarY = centerY - 17.5f;
        float botBarY = centerY + 10.0f;

        SKRect barArea = new(barLeft, topBarY, barRight, botBarY + barHeight);
        SKRect topBarRect = new(barLeft, topBarY, barRight, topBarY + barHeight);
        SKRect botBarRect = new(barLeft, botBarY, barRight, botBarY + barHeight);

        RenderCenterScaleAndTapeLabels(canvas, glassRect, barArea, centerY, topBarRect.MidY, botBarRect.MidY, isPowered);

        float leftLevel = isPowered ? Math.Clamp(state.VuLeft, 0.0f, 1.0f) : 0.0f;
        float rightLevel = isPowered ? Math.Clamp(state.VuRight, 0.0f, 1.0f) : 0.0f;

        RenderChannelSegments(canvas, topBarRect, leftLevel, state.PeakLeft, isPowered);
        RenderChannelSegments(canvas, botBarRect, rightLevel, state.PeakRight, isPowered);

        RenderFilamentWires(canvas, glassRect);
        RenderGlassGlare(canvas, glassRect);
        canvas.Restore();
    }

    private void RenderRecessedBezel(SKCanvas canvas, SKRect bezelRect)
    {
        using (SKPaint outerPaint = new() { Color = BezelColor, IsAntialias = true })
        {
            canvas.DrawRoundRect(bezelRect, 5.0f, 5.0f, outerPaint);
        }

        using (SKPaint outerRim = new() { Color = new SKColor(62, 66, 74), Style = SKPaintStyle.Stroke, StrokeWidth = 1.2f, IsAntialias = true })
        {
            canvas.DrawRoundRect(bezelRect, 5.0f, 5.0f, outerRim);
        }

        SKRect stepRect = new(bezelRect.Left + 4.0f, bezelRect.Top + 4.0f, bezelRect.Right - 4.0f, bezelRect.Bottom - 4.0f);
        using SKPaint stepRim = new() { Color = new SKColor(10, 11, 13), Style = SKPaintStyle.Stroke, StrokeWidth = 1.5f, IsAntialias = true };
        canvas.DrawRoundRect(stepRect, 3.5f, 3.5f, stepRim);
    }

    private void RenderTubeBackdrop(SKCanvas canvas, SKRect glassRect, bool isPowered)
    {
        SKColor topBg = isPowered ? new SKColor(12, 18, 15) : new SKColor(12, 13, 14);
        SKColor botBg = isPowered ? new SKColor(8, 12, 10) : new SKColor(8, 9, 10);

        using (SKShader bgShader = SKShader.CreateLinearGradient(new SKPoint(glassRect.Left, glassRect.Top), new SKPoint(glassRect.Left, glassRect.Bottom), new[] { topBg, botBg }, SKShaderTileMode.Clamp))
        using (SKPaint bgPaint = new() { Shader = bgShader })
        {
            canvas.DrawRect(glassRect, bgPaint);
        }

        using SKPaint innerShadow = new() { Color = new SKColor(0, 0, 0, 175), Style = SKPaintStyle.Stroke, StrokeWidth = 3.5f };
        canvas.DrawRect(glassRect, innerShadow);
    }

    private void RenderCenterScaleAndTapeLabels(SKCanvas canvas, SKRect glassRect, SKRect barArea, float centerY, float topBarMidY, float botBarMidY, bool isPowered)
    {
        (float PosRatio, string Label, bool IsHot)[] marks =
        {
            (0.03f, "-20", false),
            (0.16f, "10", false),
            (0.29f, "5", false),
            (0.41f, "3", false),
            (0.52f, "1", false),
            (0.61f, "0", false),
            (0.71f, "1", true),
            (0.81f, "2", true),
            (0.90f, "3", true),
            (0.99f, "6", true)
        };

        SKFont scaleFont = DeckFonts.GetSans(8.0f, true);
        SKFontMetrics metrics = scaleFont.Metrics;
        float textBaseline = centerY - (metrics.Ascent + metrics.Descent) * 0.5f;

        using SKPaint dotPaint = new() { IsAntialias = true };

        for (int i = 0; i < marks.Length; i++)
        {
            float x = barArea.Left + marks[i].PosRatio * barArea.Width;
            SKColor color = isPowered ? PhosphorGreen : PhosphorDimGreen;
            DeckFonts.DrawText(canvas, marks[i].Label, x, textBaseline, scaleFont, color, SKTextAlign.Center);

            if (i < marks.Length - 1)
            {
                float nextX = barArea.Left + marks[i + 1].PosRatio * barArea.Width;
                float midX = (x + nextX) * 0.5f;
                dotPaint.Color = color;
                canvas.DrawCircle(midX, centerY, 0.9f, dotPaint);
            }
        }

        // Right-side VFD annunciators: dB, 1К, 2К, and tape type (Fe / Cr / FeCr)
        float rightInfoX = barArea.Right + 10.0f;
        SKColor activeGreen = isPowered ? PhosphorGreen : PhosphorDimGreen;

        DeckFonts.DrawText(canvas, "dB", rightInfoX + 5.0f, textBaseline, scaleFont, activeGreen, SKTextAlign.Left);

        SKFont chFont = DeckFonts.GetSans(7.4f, true);
        SKFontMetrics chMetrics = chFont.Metrics;
        float chOffset = (chMetrics.Ascent + chMetrics.Descent) * 0.5f;
        DeckFonts.DrawText(canvas, "1К", rightInfoX + 5.0f, topBarMidY - chOffset, chFont, activeGreen, SKTextAlign.Left);
        DeckFonts.DrawText(canvas, "2К", rightInfoX + 5.0f, botBarMidY - chOffset, chFont, activeGreen, SKTextAlign.Left);

        // Tape formulation indicator at far right of the VFD window
        Mayak232TapeType tape = AuxState?.SelectedTapeType ?? Mayak232TapeType.Fe;
        string tapeLabel = tape switch
        {
            Mayak232TapeType.Cr => "Cr",
            Mayak232TapeType.FeCr => "FeCr",
            _ => "Fe"
        };

        SKFont tapeFont = DeckFonts.GetSans(7.6f, true);
        DeckFonts.DrawText(canvas, tapeLabel, glassRect.Right - 10.0f, textBaseline, tapeFont, activeGreen, SKTextAlign.Right);
    }

    private void RenderChannelSegments(SKCanvas canvas, SKRect barRect, float level, bool isPeak, bool isPowered)
    {
        int segmentCount = 16;
        float gap = 3.2f;
        float segWidth = (barRect.Width - gap * (segmentCount - 1)) / segmentCount;

        for (int i = 0; i < segmentCount; i++)
        {
            float segLeft = barRect.Left + i * (segWidth + gap);
            SKRect segRect = new(segLeft, barRect.Top, segLeft + segWidth, barRect.Bottom);

            bool isOverload = i >= 11;
            float threshold = (float)i / segmentCount;

            // Segment 0 acts as the classic always-lit power-on reference dash on ILT2-22M
            bool isLit = isPowered && (i == 0 || level > threshold || (isPeak && i == segmentCount - 1));

            SKColor activeColor = isOverload ? PhosphorOrangeRed : PhosphorGreen;
            SKColor dimColor = isOverload ? PhosphorDimRed : PhosphorDimGreen;

            if (isLit)
            {
                using (SKPaint glowPaint = new() { Color = activeColor.WithAlpha(95), MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 3.0f), IsAntialias = true })
                {
                    canvas.DrawRoundRect(segRect, 1.0f, 1.0f, glowPaint);
                }

                using (SKPaint corePaint = new() { Color = activeColor, IsAntialias = true })
                {
                    canvas.DrawRoundRect(segRect, 1.0f, 1.0f, corePaint);
                }
            }
            else
            {
                using SKPaint dimPaint = new() { Color = dimColor, IsAntialias = true };
                canvas.DrawRoundRect(segRect, 1.0f, 1.0f, dimPaint);
            }
        }
    }

    private void RenderFilamentWires(SKCanvas canvas, SKRect glassRect)
    {
        using SKPaint wirePaint = new() { Color = new SKColor(255, 255, 255, 14), StrokeWidth = 0.65f };
        canvas.DrawLine(glassRect.Left + 4.0f, glassRect.Top + glassRect.Height * 0.28f, glassRect.Right - 4.0f, glassRect.Top + glassRect.Height * 0.28f, wirePaint);
        canvas.DrawLine(glassRect.Left + 4.0f, glassRect.Top + glassRect.Height * 0.72f, glassRect.Right - 4.0f, glassRect.Top + glassRect.Height * 0.72f, wirePaint);
    }

    private void RenderGlassGlare(SKCanvas canvas, SKRect glassRect)
    {
        using SKShader glareShader = SKShader.CreateLinearGradient(new SKPoint(glassRect.Left, glassRect.Top), new SKPoint(glassRect.Left, glassRect.Top + glassRect.Height * 0.45f), new[] { new SKColor(255, 255, 255, 22), new SKColor(255, 255, 255, 0) }, SKShaderTileMode.Clamp);
        using SKPaint glarePaint = new() { Shader = glareShader };
        canvas.DrawRect(new SKRect(glassRect.Left, glassRect.Top, glassRect.Right, glassRect.Top + glassRect.Height * 0.45f), glarePaint);
    }
}