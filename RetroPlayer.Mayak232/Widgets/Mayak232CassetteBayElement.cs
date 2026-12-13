using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Core;
using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Mayak232.Widgets;

/// <summary>
/// Authentic Mayak-232 open cassette well with silver contour pinstripe, side finger cutouts, spindle mechanism, and realistic compact cassette.
/// </summary>
public class Mayak232CassetteBayElement : CassetteBayElement
{
    public SKColor ContourColor { get; init; } = new SKColor(198, 202, 210);
    public SKColor WellColor { get; init; } = new SKColor(22, 23, 26);

    /// <summary>
    /// Renders the open contoured pocket frame, recessed transport cavity, empty spindles or loaded compact cassette, and azimuth hole.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        RenderPocketContourAndWell(canvas);

        SKRect wellRect = new(Bounds.Left + 10.0f, Bounds.Top + 10.0f, Bounds.Right - 10.0f, Bounds.Bottom - 10.0f);
        if (wellRect.Width <= 20.0f || wellRect.Height <= 20.0f)
        {
            return;
        }

        canvas.Save();
        using (SKRoundRect clip = new(wellRect, 14.0f, 14.0f))
        {
            canvas.ClipRoundRect(clip);
        }

        RenderEmptyMechanism(canvas, wellRect, state.ReelAngle);

        if (state.HasTrack)
        {
            RenderLoadedCassette(canvas, wellRect, state);
        }

        canvas.Restore();

        // Small azimuth adjustment hole centered directly below the cassette bay border
        using SKPaint holePaint = new() { Color = new SKColor(10, 11, 13), IsAntialias = true };
        canvas.DrawCircle(Bounds.MidX, Bounds.Bottom + 9.0f, 2.2f, holePaint);
    }

    private void RenderPocketContourAndWell(SKCanvas canvas)
    {
        // Outer white/silver pinstripe contour on the faceplate surrounding the cassette pocket
        SKColor rimColor = IsHovered ? AccentColor : ContourColor;
        using (SKPaint contourPaint = new() { Color = rimColor, Style = SKPaintStyle.Stroke, StrokeWidth = IsHovered ? 1.8f : 1.3f, IsAntialias = true })
        {
            canvas.DrawRoundRect(Bounds, 20.0f, 20.0f, contourPaint);
        }

        SKRect outerBevel = new(Bounds.Left + 4.0f, Bounds.Top + 4.0f, Bounds.Right - 4.0f, Bounds.Bottom - 4.0f);
        using (SKPaint outerWellPaint = new() { Color = new SKColor(14, 15, 18), IsAntialias = true })
        {
            canvas.DrawRoundRect(outerBevel, 16.0f, 16.0f, outerWellPaint);
        }

        SKRect innerWell = new(Bounds.Left + 10.0f, Bounds.Top + 10.0f, Bounds.Right - 10.0f, Bounds.Bottom - 10.0f);
        using (SKShader wellShader = SKShader.CreateLinearGradient(new SKPoint(innerWell.Left, innerWell.Top), new SKPoint(innerWell.Left, innerWell.Bottom), new[] { new SKColor(18, 19, 22), WellColor, new SKColor(14, 15, 17) }, new[] { 0.0f, 0.45f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint wellPaint = new() { Shader = wellShader, IsAntialias = true })
        {
            canvas.DrawRoundRect(innerWell, 14.0f, 14.0f, wellPaint);
        }

        // Top overhanging shelf and curved side finger-grip cheeks inside the open pocket
        SKRect topShelf = new(innerWell.Left + 34.0f, innerWell.Top, innerWell.Right - 34.0f, innerWell.Top + 26.0f);
        using (SKPaint shelfPaint = new() { Color = new SKColor(28, 30, 34), IsAntialias = true })
        {
            canvas.DrawRoundRect(topShelf, 4.0f, 4.0f, shelfPaint);
        }

        using (SKPaint sideWallPaint = new() { Color = new SKColor(26, 28, 32), IsAntialias = true })
        {
            SKRect leftGrip = new(innerWell.Left, innerWell.Top + 34.0f, innerWell.Left + 26.0f, innerWell.Bottom - 26.0f);
            SKRect rightGrip = new(innerWell.Right - 26.0f, innerWell.Top + 34.0f, innerWell.Right, innerWell.Bottom - 26.0f);
            canvas.DrawRoundRect(leftGrip, 10.0f, 10.0f, sideWallPaint);
            canvas.DrawRoundRect(rightGrip, 10.0f, 10.0f, sideWallPaint);
        }
    }

    private void RenderEmptyMechanism(SKCanvas canvas, SKRect wellRect, float reelAngle)
    {
        float hubOffset = wellRect.Width * 0.19f;
        float spindleY = wellRect.Top + wellRect.Height * 0.40f;

        RenderSpindleHub(canvas, wellRect.MidX - hubOffset, spindleY, reelAngle);
        RenderSpindleHub(canvas, wellRect.MidX + hubOffset, spindleY, reelAngle);

        RenderLowerHeadBridge(canvas, wellRect);
    }

    private void RenderLowerHeadBridge(SKCanvas canvas, SKRect wellRect)
    {
        // Molded inner sub-plate covering the lower half of the empty transport cavity
        SKRect subPlate = new(wellRect.Left + 62.0f, wellRect.Top + wellRect.Height * 0.56f, wellRect.Right - 62.0f, wellRect.Bottom - 16.0f);
        using (SKPaint platePaint = new() { Color = new SKColor(30, 32, 36), IsAntialias = true })
        {
            canvas.DrawRoundRect(subPlate, 10.0f, 10.0f, platePaint);
        }

        using (SKPaint plateRim = new() { Color = new SKColor(52, 55, 62), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true })
        {
            canvas.DrawRoundRect(subPlate, 10.0f, 10.0f, plateRim);
        }

        // Bottom head slot revealing capstan, roller, and magnetic head shield
        SKRect slotRect = new(wellRect.Left + 46.0f, wellRect.Bottom - 22.0f, wellRect.Right - 46.0f, wellRect.Bottom - 4.0f);
        using (SKPaint slotPaint = new() { Color = new SKColor(10, 11, 13), IsAntialias = true })
        {
            canvas.DrawRoundRect(slotRect, 3.0f, 3.0f, slotPaint);
        }

        // Magnetic head shield
        SKRect headBlock = new(wellRect.MidX - 16.0f, slotRect.Top + 3.0f, wellRect.MidX + 16.0f, slotRect.Bottom - 2.0f);
        using (SKPaint headPaint = new() { Color = new SKColor(175, 180, 188), IsAntialias = true })
        {
            canvas.DrawRoundRect(headBlock, 2.0f, 2.0f, headPaint);
        }

        // Capstan and guide pins
        using (SKPaint pinPaint = new() { Color = new SKColor(220, 224, 230), IsAntialias = true })
        {
            canvas.DrawCircle(wellRect.MidX + 56.0f, slotRect.MidY, 2.6f, pinPaint);
            canvas.DrawCircle(wellRect.MidX - 58.0f, slotRect.MidY, 2.2f, pinPaint);
        }
    }

    private void RenderLoadedCassette(SKCanvas canvas, SKRect wellRect, DeckRenderState state)
    {
        float cassetteW = wellRect.Width * 0.78f;
        float cassetteH = cassetteW / 1.58f;
        float left = wellRect.MidX - cassetteW * 0.5f;
        float top = wellRect.MidY - cassetteH * 0.5f + 4.0f;
        SKRect shellRect = new(left, top, left + cassetteW, top + cassetteH);

        // Drop shadow cast by the cassette inside the open pocket
        SKRect shadowRect = new(shellRect.Left + 2.0f, shellRect.Top + 4.0f, shellRect.Right + 2.0f, shellRect.Bottom + 5.0f);
        using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 160), MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 4.0f), IsAntialias = true })
        {
            canvas.DrawRoundRect(shadowRect, 6.0f, 6.0f, shadowPaint);
        }

        // Main molded compact cassette shell
        using (SKShader shellShader = SKShader.CreateLinearGradient(new SKPoint(shellRect.Left, shellRect.Top), new SKPoint(shellRect.Left, shellRect.Bottom), new[] { new SKColor(46, 48, 54), new SKColor(32, 34, 38), new SKColor(24, 26, 30) }, SKShaderTileMode.Clamp))
        using (SKPaint shellPaint = new() { Shader = shellShader, IsAntialias = true })
        {
            canvas.DrawRoundRect(shellRect, 6.0f, 6.0f, shellPaint);
        }

        using (SKPaint shellBorder = new() { Color = new SKColor(78, 82, 90), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true })
        {
            canvas.DrawRoundRect(shellRect, 6.0f, 6.0f, shellBorder);
        }

        // Bottom thickened trapezoidal bridge section of a compact cassette
        float bridgeH = shellRect.Height * 0.19f;
        using SKPath bridgePath = new();
        bridgePath.MoveTo(shellRect.Left + shellRect.Width * 0.16f, shellRect.Bottom);
        bridgePath.LineTo(shellRect.Left + shellRect.Width * 0.21f, shellRect.Bottom - bridgeH);
        bridgePath.LineTo(shellRect.Right - shellRect.Width * 0.21f, shellRect.Bottom - bridgeH);
        bridgePath.LineTo(shellRect.Right - shellRect.Width * 0.16f, shellRect.Bottom);
        bridgePath.Close();

        using (SKPaint bridgePaint = new() { Color = new SKColor(42, 44, 50), IsAntialias = true })
        {
            canvas.DrawPath(bridgePath, bridgePaint);
        }

        using (SKPaint bridgeLine = new() { Color = new SKColor(68, 72, 78), Style = SKPaintStyle.Stroke, StrokeWidth = 0.9f, IsAntialias = true })
        {
            canvas.DrawPath(bridgePath, bridgeLine);
        }

        // Bottom cassette guide holes
        using (SKPaint guideHole = new() { Color = new SKColor(12, 13, 15), IsAntialias = true })
        {
            canvas.DrawCircle(shellRect.Left + shellRect.Width * 0.28f, shellRect.Bottom - bridgeH * 0.45f, 3.8f, guideHole);
            canvas.DrawCircle(shellRect.Right - shellRect.Width * 0.28f, shellRect.Bottom - bridgeH * 0.45f, 3.8f, guideHole);
            canvas.DrawCircle(shellRect.Left + shellRect.Width * 0.36f, shellRect.Bottom - bridgeH * 0.55f, 2.4f, guideHole);
            canvas.DrawCircle(shellRect.Right - shellRect.Width * 0.36f, shellRect.Bottom - bridgeH * 0.55f, 2.4f, guideHole);
        }

        RenderCassetteScrews(canvas, shellRect);

        string title = !string.IsNullOrWhiteSpace(state.CurrentTrackTitle) ? state.CurrentTrackTitle : EmptyText;
        RenderCassetteLabel(canvas, shellRect, title, EmptyText);

        // Central tape spool window cutout inside the label
        SKRect centerWindow = new(shellRect.Left + shellRect.Width * 0.18f, shellRect.Top + shellRect.Height * 0.36f, shellRect.Right - shellRect.Width * 0.18f, shellRect.Top + shellRect.Height * 0.65f);
        using (SKPaint winBg = new() { Color = new SKColor(16, 17, 20), IsAntialias = true })
        {
            canvas.DrawRoundRect(centerWindow, 4.0f, 4.0f, winBg);
        }

        float hubOffset = shellRect.Width * 0.22f;
        float spoolCenterY = centerWindow.MidY;
        float maxTapeRadius = MathF.Min(centerWindow.Height * 0.72f, shellRect.Width * 0.14f);
        float minHubRadius = MathF.Max(10.0f, maxTapeRadius * 0.50f);

        float progress = Math.Clamp(state.TapeProgress, 0.0f, 1.0f);
        float leftRadius = minHubRadius + (maxTapeRadius - minHubRadius) * (1.0f - progress * 0.8f);
        float rightRadius = minHubRadius + (maxTapeRadius - minHubRadius) * (0.2f + progress * 0.8f);

        canvas.Save();
        using (SKRoundRect winClip = new(centerWindow, 4.0f, 4.0f))
        {
            canvas.ClipRoundRect(winClip);
        }

        RenderCassetteSpool(canvas, shellRect.MidX - hubOffset, spoolCenterY, minHubRadius, leftRadius, state.ReelAngle);
        RenderCassetteSpool(canvas, shellRect.MidX + hubOffset, spoolCenterY, minHubRadius, rightRadius, state.ReelAngle * 1.06f);
        canvas.Restore();

        // Center viewing strip between the two hubs
        SKRect meterStrip = new(shellRect.MidX - 28.0f, centerWindow.Top + 4.0f, shellRect.MidX + 28.0f, centerWindow.Bottom - 4.0f);
        using (SKPaint stripBg = new() { Color = new SKColor(22, 24, 28, 220), IsAntialias = true })
        {
            canvas.DrawRoundRect(meterStrip, 2.0f, 2.0f, stripBg);
        }

        using (SKPaint scaleTick = new() { Color = new SKColor(210, 214, 220, 160), StrokeWidth = 0.8f })
        {
            for (float x = meterStrip.Left + 8.0f; x <= meterStrip.Right - 8.0f; x += 6.0f)
            {
                canvas.DrawLine(x, meterStrip.Top + 3.0f, x, meterStrip.Top + 7.0f, scaleTick);
            }
        }

        using SKPaint winRim = new() { Color = new SKColor(92, 96, 104), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true };
        canvas.DrawRoundRect(centerWindow, 4.0f, 4.0f, winRim);
    }

    private static void RenderCassetteScrews(SKCanvas canvas, SKRect shellRect)
    {
        float padX = 11.0f;
        float padY = 11.0f;
        SKPoint[] screws =
        {
            new(shellRect.Left + padX, shellRect.Top + padY),
            new(shellRect.Right - padX, shellRect.Top + padY),
            new(shellRect.Left + padX, shellRect.Bottom - padY),
            new(shellRect.Right - padX, shellRect.Bottom - padY),
            new(shellRect.MidX, shellRect.Bottom - 10.0f)
        };

        using SKPaint screwPaint = new() { Color = new SKColor(115, 120, 128), IsAntialias = true };
        using SKPaint slotPaint = new() { Color = new SKColor(20, 22, 26), StrokeWidth = 0.9f, IsAntialias = true };

        foreach (SKPoint s in screws)
        {
            canvas.DrawCircle(s, 2.6f, screwPaint);
            canvas.DrawLine(s.X - 1.6f, s.Y, s.X + 1.6f, s.Y, slotPaint);
        }
    }

    private static void RenderCassetteLabel(SKCanvas canvas, SKRect shellRect, string title, string fallback)
    {
        SKRect labelRect = new(shellRect.Left + 20.0f, shellRect.Top + 12.0f, shellRect.Right - 20.0f, shellRect.Top + shellRect.Height * 0.72f);

        using (SKPaint labelBg = new() { Color = new SKColor(232, 228, 214), IsAntialias = true })
        {
            canvas.DrawRoundRect(labelRect, 4.0f, 4.0f, labelBg);
        }

        // Classic retro colored band across upper part of the paper label
        SKRect bandRect = new(labelRect.Left, labelRect.Top + 18.0f, labelRect.Right, labelRect.Top + 23.0f);
        using (SKPaint bandPaint = new() { Color = new SKColor(208, 92, 42) })
        {
            canvas.DrawRect(bandRect, bandPaint);
        }

        SKRect titleRect = new(labelRect.Left + 8.0f, labelRect.Top + 2.0f, labelRect.Right - 8.0f, labelRect.Top + 17.0f);
        SKFont font = DeckFonts.GetSans(8.8f, true);
        SKFontMetrics metrics = font.Metrics;
        float baseline = titleRect.MidY - (metrics.Ascent + metrics.Descent) * 0.5f;

        canvas.Save();
        canvas.ClipRect(titleRect);
        DeckFonts.DrawText(canvas, string.IsNullOrWhiteSpace(title) ? fallback : title, titleRect.Left, baseline, font, new SKColor(30, 32, 36), SKTextAlign.Left);
        canvas.Restore();
    }

    private static void RenderCassetteSpool(SKCanvas canvas, float cx, float cy, float hubRadius, float tapeRadius, float angleDeg)
    {
        using (SKPaint tapePaint = new() { Color = new SKColor(58, 36, 22), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, tapeRadius, tapePaint);
        }

        using (SKPaint hubPaint = new() { Color = new SKColor(236, 238, 240), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, hubRadius, hubPaint);
        }

        float holeR = hubRadius * 0.56f;
        using (SKPaint holePaint = new() { Color = new SKColor(18, 20, 24), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, holeR, holePaint);
        }

        using SKPaint toothPaint = new() { Color = new SKColor(236, 238, 240), StrokeWidth = 2.0f, IsAntialias = true };
        for (int i = 0; i < 6; i++)
        {
            float rad = (angleDeg + i * 60.0f) * (MathF.PI / 180.0f);
            canvas.DrawLine(cx + MathF.Cos(rad) * (holeR * 0.42f), cy + MathF.Sin(rad) * (holeR * 0.42f), cx + MathF.Cos(rad) * holeR, cy + MathF.Sin(rad) * holeR, toothPaint);
        }
    }

    private static void RenderSpindleHub(SKCanvas canvas, float cx, float cy, float angleDeg)
    {
        // Outer recessed black collar
        using (SKPaint collarPaint = new() { Color = new SKColor(14, 15, 18), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, 16.5f, collarPaint);
        }

        // White/silver plastic drive hub flange
        using (SKPaint whiteHub = new() { Color = new SKColor(225, 228, 232), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, 11.5f, whiteHub);
        }

        // Inner dark capstan center pin
        using (SKPaint centerCap = new() { Color = new SKColor(28, 30, 34), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, 6.2f, centerCap);
        }

        using SKPaint splinePaint = new() { Color = new SKColor(225, 228, 232), StrokeWidth = 1.8f, StrokeCap = SKStrokeCap.Round, IsAntialias = true };
        for (int i = 0; i < 3; i++)
        {
            float rad = (angleDeg + i * 120.0f) * (MathF.PI / 180.0f);
            canvas.DrawLine(cx + MathF.Cos(rad) * 3.0f, cy + MathF.Sin(rad) * 3.0f, cx + MathF.Cos(rad) * 9.5f, cy + MathF.Sin(rad) * 9.5f, splinePaint);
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