using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Core;
using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Devices.Devices.Cassette.Mayak232.Widgets;

/// <summary>
/// Authentic Mayak-232 open cassette well with silver contour pinstripe, side finger cutouts, spindle mechanism,
/// and panoramic silver-grey MK-60 (CrO2) compact cassette.
/// </summary>
public class Mayak232CassetteBayElement : CassetteBayElement
{
    public SKColor ContourColor { get; init; } = new SKColor(198, 202, 210);
    public SKColor WellColor { get; init; } = new SKColor(22, 23, 26);

    /// <summary>
    /// Renders the open contoured pocket frame, recessed transport cavity, empty spindles or loaded MK-60 cassette, and azimuth hole.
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
        using (SKShader wellShader = SKShader.CreateLinearGradient(
            new SKPoint(innerWell.Left, innerWell.Top),
            new SKPoint(innerWell.Left, innerWell.Bottom),
            new[] { new SKColor(18, 19, 22), WellColor, new SKColor(14, 15, 17) },
            new[] { 0.0f, 0.45f, 1.0f },
            SKShaderTileMode.Clamp))
        using (SKPaint wellPaint = new() { Shader = wellShader, IsAntialias = true })
        {
            canvas.DrawRoundRect(innerWell, 14.0f, 14.0f, wellPaint);
        }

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
        SKRect subPlate = new(wellRect.Left + 62.0f, wellRect.Top + wellRect.Height * 0.56f, wellRect.Right - 62.0f, wellRect.Bottom - 16.0f);
        using (SKPaint platePaint = new() { Color = new SKColor(30, 32, 36), IsAntialias = true })
        {
            canvas.DrawRoundRect(subPlate, 10.0f, 10.0f, platePaint);
        }

        using (SKPaint plateRim = new() { Color = new SKColor(52, 55, 62), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true })
        {
            canvas.DrawRoundRect(subPlate, 10.0f, 10.0f, plateRim);
        }

        SKRect slotRect = new(wellRect.Left + 46.0f, wellRect.Bottom - 22.0f, wellRect.Right - 46.0f, wellRect.Bottom - 4.0f);
        using (SKPaint slotPaint = new() { Color = new SKColor(10, 11, 13), IsAntialias = true })
        {
            canvas.DrawRoundRect(slotRect, 3.0f, 3.0f, slotPaint);
        }

        SKRect headBlock = new(wellRect.MidX - 16.0f, slotRect.Top + 3.0f, wellRect.MidX + 16.0f, slotRect.Bottom - 2.0f);
        using (SKPaint headPaint = new() { Color = new SKColor(175, 180, 188), IsAntialias = true })
        {
            canvas.DrawRoundRect(headBlock, 2.0f, 2.0f, headPaint);
        }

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
        float s = cassetteW / 302.6f;

        // Drop shadow inside the open cassette bay
        SKRect shadowRect = new(shellRect.Left + 2.0f * s, shellRect.Top + 4.0f * s, shellRect.Right + 2.0f * s, shellRect.Bottom + 5.0f * s);
        using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 170), MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 4.5f), IsAntialias = true })
        {
            canvas.DrawRoundRect(shadowRect, 7.0f * s, 7.0f * s, shadowPaint);
        }

        // 1. Silver-grey metallic outer cassette shell
        float cornerR = 7.0f * s;
        using (SKShader shellShader = SKShader.CreateLinearGradient(
            new SKPoint(shellRect.Left, shellRect.Top),
            new SKPoint(shellRect.Left, shellRect.Bottom),
            new[] { new SKColor(188, 194, 202), new SKColor(156, 162, 170), new SKColor(138, 144, 152) },
            new[] { 0.0f, 0.55f, 1.0f },
            SKShaderTileMode.Clamp))
        using (SKPaint shellPaint = new() { Shader = shellShader, IsAntialias = true })
        {
            canvas.DrawRoundRect(shellRect, cornerR, cornerR, shellPaint);
        }

        // Subtle metallic stipple/texture lines across the silver body
        canvas.Save();
        using (SKRoundRect shellClip = new(shellRect, cornerR, cornerR))
        {
            canvas.ClipRoundRect(shellClip);
        }

        using (SKPaint grainPaint = new() { Color = new SKColor(255, 255, 255, 11), StrokeWidth = 0.8f * s })
        {
            for (float y = shellRect.Top + 2.0f * s; y < shellRect.Bottom; y += 2.6f * s)
            {
                canvas.DrawLine(shellRect.Left, y, shellRect.Right, y, grainPaint);
            }
        }
        canvas.Restore();

        // Outer shell chamfer highlight and rim
        using (SKPaint topHighlight = new() { Color = new SKColor(242, 246, 250, 190), Style = SKPaintStyle.Stroke, StrokeWidth = 1.1f * s, IsAntialias = true })
        {
            canvas.DrawRoundRect(shellRect, cornerR, cornerR, topHighlight);
        }

        // 2. Two translucent red write-protect tabs at top corners
        RenderWriteProtectTab(canvas, shellRect.Left + 24.0f * s, shellRect.Top + 3.0f * s, 12.5f * s, 11.5f * s, s);
        RenderWriteProtectTab(canvas, shellRect.Right - 36.5f * s, shellRect.Top + 3.0f * s, 12.5f * s, 11.5f * s, s);

        // 3. Panoramic figure-8 transparent window
        float hubOffset = shellRect.Width * 0.205f;
        float cxLeft = shellRect.MidX - hubOffset;
        float cxRight = shellRect.MidX + hubOffset;
        float cyHub = shellRect.Top + shellRect.Height * 0.435f;
        float windowR = shellRect.Width * 0.246f;

        using SKPath windowPath = BuildFigureEightPath(cxLeft, cxRight, cyHub, windowR);

        // Recessed inner silver-slate backing plate behind the tape pancakes
        using (SKShader cavityShader = SKShader.CreateLinearGradient(
            new SKPoint(shellRect.Left, cyHub - windowR),
            new SKPoint(shellRect.Left, cyHub + windowR),
            new[] { new SKColor(126, 132, 140), new SKColor(96, 102, 110), new SKColor(78, 83, 90) },
            new[] { 0.0f, 0.5f, 1.0f },
            SKShaderTileMode.Clamp))
        using (SKPaint cavityPaint = new() { Shader = cavityShader, IsAntialias = true })
        {
            canvas.DrawPath(windowPath, cavityPaint);
        }

        // 4. Tape pancakes, guide ribbons, scale ticks, hubs, and MK-60 label clipped inside the figure-8 window
        canvas.Save();
        canvas.ClipPath(windowPath);

        float hubR = 25.0f * s;
        float minTapeR = hubR + 3.5f * s;
        float maxTapeR = windowR * 0.87f;
        float progress = Math.Clamp(state.TapeProgress, 0.0f, 1.0f);

        // Area-preserving reel radii
        float leftTapeR = MathF.Sqrt(maxTapeR * maxTapeR * (1.0f - progress) + minTapeR * minTapeR * progress);
        float rightTapeR = MathF.Sqrt(minTapeR * minTapeR * (1.0f - progress) + maxTapeR * maxTapeR * progress);

        // Outer magnetic tape paths going down toward bottom guide pins
        RenderOuterTapePaths(canvas, cxLeft, cxRight, cyHub, leftTapeR, rightTapeR, shellRect.Bottom - 16.0f * s, s);

        // CrO2 dark navy-charcoal tape pancakes with conical sheen
        RenderTapePancake(canvas, cxLeft, cyHub, leftTapeR, hubR, s);
        RenderTapePancake(canvas, cxRight, cyHub, rightTapeR, hubR, s);

        // Horizontal molding rib across upper-middle of clear cover
        using (SKPaint ribPaint = new() { Color = new SKColor(235, 240, 246, 55), StrokeWidth = 1.0f * s })
        {
            canvas.DrawLine(shellRect.Left + 10.0f * s, cyHub - 16.0f * s, shellRect.Right - 10.0f * s, cyHub - 16.0f * s, ribPaint);
        }

        // Central horizontal scale ticks between the two hubs
        RenderCenterScaleTicks(canvas, shellRect.MidX, cyHub, 44.0f * s, s);

        // Rotating 6-tooth ivory-white hubs (constant phase offset avoids 360->0 jitter)
        RenderMk60Hub(canvas, cxLeft, cyHub, hubR, state.ReelAngle, s);
        RenderMk60Hub(canvas, cxRight, cyHub, hubR, state.ReelAngle + 35.0f, s);

        // Orange-terracotta MK-60 CrO2 strip label right above the trapezoid bridge
        SKRect labelRect = new(
            shellRect.MidX - 88.0f * s,
            shellRect.Top + shellRect.Height * 0.595f,
            shellRect.MidX + 88.0f * s,
            shellRect.Top + shellRect.Height * 0.745f);
        string title = !string.IsNullOrWhiteSpace(state.CurrentTrackTitle) ? state.CurrentTrackTitle : EmptyText;
        RenderMk60StripLabel(canvas, labelRect, title, s);

        // Glossy clear acrylic reflection across the panoramic cover
        using (SKShader glareShader = SKShader.CreateLinearGradient(
            new SKPoint(shellRect.Left, cyHub - windowR),
            new SKPoint(shellRect.Right, cyHub + windowR * 0.35f),
            new[] { new SKColor(255, 255, 255, 58), new SKColor(255, 255, 255, 10), new SKColor(255, 255, 255, 0) },
            new[] { 0.0f, 0.42f, 1.0f },
            SKShaderTileMode.Clamp))
        using (SKPaint glarePaint = new() { Shader = glareShader })
        {
            canvas.DrawPath(windowPath, glarePaint);
        }

        canvas.Restore();

        // Beveled rim around the figure-8 window
        using (SKPaint rimDark = new() { Color = new SKColor(52, 56, 62, 180), Style = SKPaintStyle.Stroke, StrokeWidth = 2.4f * s, IsAntialias = true })
        {
            canvas.DrawPath(windowPath, rimDark);
        }

        using (SKPaint rimLight = new() { Color = new SKColor(236, 242, 248, 200), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f * s, IsAntialias = true })
        {
            canvas.DrawPath(windowPath, rimLight);
        }

        // 5. Clear bottom trapezoid bridge (drawn over lower tape edge so tape shows faintly behind clear plastic)
        RenderClearTrapezoidBridge(canvas, shellRect, s);

        // 6. Six slotted screws (3 top including V-saddle, 3 bottom including bridge arch) + 2 white bushings
        float screwR = 4.9f * s;
        float sxEdge = 11.5f * s;
        float syTop = shellRect.Top + 11.5f * s;
        float syBot = shellRect.Bottom - 11.5f * s;

        RenderSlottedScrew(canvas, shellRect.Left + sxEdge, syTop, screwR, -22.0f);
        RenderSlottedScrew(canvas, shellRect.MidX, shellRect.Top + 14.0f * s, screwR, 18.0f);
        RenderSlottedScrew(canvas, shellRect.Right - sxEdge, syTop, screwR, 36.0f);

        RenderSlottedScrew(canvas, shellRect.Left + sxEdge, syBot, screwR, 28.0f);
        RenderSlottedScrew(canvas, shellRect.MidX, shellRect.Bottom - 26.5f * s, screwR, -16.0f);
        RenderSlottedScrew(canvas, shellRect.Right - sxEdge, syBot, screwR, -48.0f);

        // Two small white guide bushings and alignment dimples inboard of lower corner screws
        RenderLowerBushingAndDimple(canvas, shellRect.Left + 34.0f * s, shellRect.Bottom - 14.5f * s, s);
        RenderLowerBushingAndDimple(canvas, shellRect.Right - 34.0f * s, shellRect.Bottom - 14.5f * s, s);
    }

    private static SKPath BuildFigureEightPath(float cxLeft, float cxRight, float cy, float r)
    {
        float d = (cxRight - cxLeft) * 0.5f;
        float theta = MathF.Acos(Math.Clamp(d / r, -0.99f, 0.99f)) * (180.0f / MathF.PI);
        float sweep = 360.0f - 2.0f * theta;

        SKRect leftOval = new(cxLeft - r, cy - r, cxLeft + r, cy + r);
        SKRect rightOval = new(cxRight - r, cy - r, cxRight + r, cy + r);

        SKPath path = new();
        path.ArcTo(leftOval, theta, sweep, false);
        path.ArcTo(rightOval, 180.0f + theta, sweep, false);
        path.Close();
        return path;
    }

    private static void RenderOuterTapePaths(
        SKCanvas canvas, float cxL, float cxR, float cy, float rL, float rR, float bottomY, float s)
    {
        using SKPaint tapeRibbonPaint = new()
        {
            Color = new SKColor(18, 24, 34),
            Style = SKPaintStyle.Stroke,
            StrokeWidth = 1.4f * s,
            IsAntialias = true
        };
        canvas.DrawLine(cxL - rL + 1.0f * s, cy + 4.0f * s, cxL - 56.0f * s, bottomY, tapeRibbonPaint);
        canvas.DrawLine(cxR + rR - 1.0f * s, cy + 4.0f * s, cxR + 56.0f * s, bottomY, tapeRibbonPaint);
    }

    private static void RenderTapePancake(SKCanvas canvas, float cx, float cy, float outerR, float innerR, float s)
    {
        using (SKShader tapeShader = SKShader.CreateSweepGradient(
            new SKPoint(cx, cy),
            new[]
            {
                new SKColor(16, 23, 36),
                new SKColor(52, 68, 94),
                new SKColor(15, 20, 30),
                new SKColor(58, 76, 104),
                new SKColor(16, 23, 36)
            },
            new[] { 0.0f, 0.22f, 0.50f, 0.74f, 1.0f }))
        using (SKPaint tapePaint = new() { Shader = tapeShader, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, outerR, tapePaint);
        }

        // Subtle concentric tape layer lines
        using (SKPaint ringPaint = new() { Color = new SKColor(10, 14, 22, 175), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f * s, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, outerR, ringPaint);
            if (outerR - innerR > 12.0f * s)
            {
                ringPaint.Color = new SKColor(255, 255, 255, 16);
                canvas.DrawCircle(cx, cy, innerR + (outerR - innerR) * 0.55f, ringPaint);
            }
        }

        using SKPaint innerShadow = new() { Color = new SKColor(0, 0, 0, 120), Style = SKPaintStyle.Stroke, StrokeWidth = 2.6f * s, IsAntialias = true };
        canvas.DrawCircle(cx, cy, innerR + 1.2f * s, innerShadow);
    }

    private static void RenderMk60Hub(SKCanvas canvas, float cx, float cy, float hubR, float angleDeg, float s)
    {
        canvas.Save();
        canvas.Translate(cx, cy);
        canvas.RotateDegrees(angleDeg);

        // Outer ivory-white hub flange
        using (SKPaint hubPaint = new() { Color = new SKColor(234, 231, 220), IsAntialias = true })
        {
            canvas.DrawCircle(0.0f, 0.0f, hubR, hubPaint);
        }

        // Molded recessed ring step on hub face
        using (SKPaint stepRing = new() { Color = new SKColor(168, 165, 156), Style = SKPaintStyle.Stroke, StrokeWidth = 1.4f * s, IsAntialias = true })
        {
            canvas.DrawCircle(0.0f, 0.0f, hubR * 0.78f, stepRing);
        }

        using (SKPaint innerCollar = new() { Color = new SKColor(218, 215, 204), Style = SKPaintStyle.Stroke, StrokeWidth = 2.0f * s, IsAntialias = true })
        {
            canvas.DrawCircle(0.0f, 0.0f, hubR * 0.65f, innerCollar);
        }

        // Dark central drive spindle cutout
        float holeR = hubR * 0.54f;
        using (SKPaint holePaint = new() { Color = new SKColor(14, 16, 20), IsAntialias = true })
        {
            canvas.DrawCircle(0.0f, 0.0f, holeR, holePaint);
        }

        // 6 white rectangular drive teeth
        using (SKPaint toothPaint = new() { Color = new SKColor(236, 233, 222), IsAntialias = true })
        {
            float toothW = 3.2f * s;
            float toothH = 3.8f * s;
            for (int i = 0; i < 6; i++)
            {
                canvas.Save();
                canvas.RotateDegrees(i * 60.0f);
                canvas.DrawRoundRect(
                    new SKRect(-toothW * 0.5f, -holeR - 0.5f * s, toothW * 0.5f, -holeR + toothH),
                    0.6f * s, 0.6f * s, toothPaint);
                canvas.Restore();
            }
        }

        canvas.Restore();
    }

    private static void RenderCenterScaleTicks(SKCanvas canvas, float midX, float cy, float span, float s)
    {
        using SKPaint tickPaint = new()
        {
            Color = new SKColor(225, 230, 236, 175),
            Style = SKPaintStyle.Stroke,
            StrokeWidth = 1.0f * s,
            IsAntialias = true
        };

        const int count = 8;
        float step = span / (count - 1);
        float startX = midX - span * 0.5f;
        for (int i = 0; i < count; i++)
        {
            float x = startX + i * step;
            canvas.DrawLine(x, cy - 2.6f * s, x, cy + 2.6f * s, tickPaint);
        }
    }

    private static void RenderMk60StripLabel(SKCanvas canvas, SKRect rect, string trackTitle, float s)
    {
        SKColor orange = new(216, 102, 54);
        SKColor cream = new(244, 240, 230);

        // Orange-terracotta sticker base
        using (SKPaint bgPaint = new() { Color = orange, IsAntialias = true })
        {
            canvas.DrawRoundRect(rect, 1.5f * s, 1.5f * s, bgPaint);
        }

        using (SKPaint creamStroke = new() { Color = cream, Style = SKPaintStyle.Stroke, StrokeWidth = 0.9f * s, IsAntialias = true })
        using (SKPaint creamFill = new() { Color = cream, IsAntialias = true })
        {
            // Left emblem square with white leaf trademark
            SKRect emblemBox = new(rect.Left + 2.0f * s, rect.Top + 2.0f * s, rect.Left + 25.0f * s, rect.Bottom - 2.0f * s);
            canvas.DrawRect(emblemBox, creamStroke);
            RenderLeafEmblem(canvas, emblemBox.MidX, emblemBox.MidY, 7.8f * s, cream);

            // Right side numeral "1"
            SKRect sideBox = new(rect.Right - 22.0f * s, rect.Top + 2.0f * s, rect.Right - 2.0f * s, rect.Bottom - 2.0f * s);
            canvas.DrawRect(sideBox, creamStroke);

            SKFont sideFont = DeckFonts.GetSans(16.0f * s, false);
            SKFontMetrics sideMetrics = sideFont.Metrics;
            float sideBaseline = sideBox.MidY - (sideMetrics.Ascent + sideMetrics.Descent) * 0.5f;
            DeckFonts.DrawText(canvas, "1", sideBox.MidX, sideBaseline, sideFont, cream, SKTextAlign.Center);

            // Middle section: MK-60 / CrO2 on left + 2 white paper strips on right
            SKRect midArea = new(emblemBox.Right + 2.5f * s, rect.Top + 2.0f * s, sideBox.Left - 2.5f * s, rect.Bottom - 2.0f * s);
            float splitX = midArea.Left + 46.0f * s;

            SKRect mkBox = new(midArea.Left, midArea.Top + 0.5f * s, splitX - 2.5f * s, midArea.MidY - 1.0f * s);
            canvas.DrawRect(mkBox, creamFill);

            SKFont mkFont = DeckFonts.GetSans(6.8f * s, true);
            SKFontMetrics mkMetrics = mkFont.Metrics;
            float mkBaseline = mkBox.MidY - (mkMetrics.Ascent + mkMetrics.Descent) * 0.5f;
            DeckFonts.DrawText(canvas, "МК-60", mkBox.MidX, mkBaseline, mkFont, orange, SKTextAlign.Center);

            SKRect cro2Box = new(midArea.Left, midArea.MidY + 1.0f * s, splitX - 2.5f * s, midArea.Bottom - 0.5f * s);
            SKFont cro2Font = DeckFonts.GetSans(9.2f * s, true);
            SKFontMetrics cro2Metrics = cro2Font.Metrics;
            float cro2Baseline = cro2Box.MidY - (cro2Metrics.Ascent + cro2Metrics.Descent) * 0.5f;
            DeckFonts.DrawText(canvas, "CrO₂", cro2Box.MidX, cro2Baseline, cro2Font, cream, SKTextAlign.Center);

            // Two horizontal white paper strips for track title
            SKRect topLine = new(splitX, midArea.Top + 0.5f * s, midArea.Right, midArea.MidY - 1.0f * s);
            SKRect botLine = new(splitX, midArea.MidY + 1.0f * s, midArea.Right, midArea.Bottom - 0.5f * s);
            canvas.DrawRect(topLine, creamFill);
            canvas.DrawRect(botLine, creamFill);

            if (!string.IsNullOrWhiteSpace(trackTitle))
            {
                SKFont titleFont = DeckFonts.GetSans(6.8f * s, true);
                SKFontMetrics titleMetrics = titleFont.Metrics;
                float titleBaseline = topLine.MidY - (titleMetrics.Ascent + titleMetrics.Descent) * 0.5f;

                canvas.Save();
                canvas.ClipRect(new SKRect(topLine.Left + 2.0f * s, topLine.Top, topLine.Right - 2.0f * s, topLine.Bottom));
                DeckFonts.DrawText(canvas, trackTitle, topLine.Left + 3.0f * s, titleBaseline, titleFont, new SKColor(34, 38, 44), SKTextAlign.Left);
                canvas.Restore();
            }
        }
    }

    private static void RenderLeafEmblem(SKCanvas canvas, float cx, float cy, float r, SKColor color)
    {
        using SKPaint paint = new()
        {
            Color = color,
            Style = SKPaintStyle.StrokeAndFill,
            StrokeWidth = r * 0.14f,
            StrokeCap = SKStrokeCap.Round,
            IsAntialias = true
        };

        float[] angles = { -90.0f, -138.0f, -42.0f, -170.0f, -10.0f };
        float[] lengths = { 1.0f, 0.85f, 0.85f, 0.60f, 0.60f };

        float stemBaseY = cy + r * 0.28f;
        for (int i = 0; i < angles.Length; i++)
        {
            float rad = angles[i] * (MathF.PI / 180.0f);
            float len = r * lengths[i];
            float ex = cx + MathF.Cos(rad) * len;
            float ey = stemBaseY + MathF.Sin(rad) * len;
            float perp = rad + MathF.PI * 0.5f;
            float w = len * 0.22f;

            using SKPath lobe = new();
            lobe.MoveTo(cx, stemBaseY);
            lobe.QuadTo(
                cx + MathF.Cos(rad) * len * 0.55f + MathF.Cos(perp) * w,
                stemBaseY + MathF.Sin(rad) * len * 0.55f + MathF.Sin(perp) * w,
                ex, ey);
            lobe.QuadTo(
                cx + MathF.Cos(rad) * len * 0.55f - MathF.Cos(perp) * w,
                stemBaseY + MathF.Sin(rad) * len * 0.55f - MathF.Sin(perp) * w,
                cx, stemBaseY);
            canvas.DrawPath(lobe, paint);
        }

        canvas.DrawLine(cx, stemBaseY, cx, cy + r * 0.85f, paint);
    }

    private static void RenderClearTrapezoidBridge(SKCanvas canvas, SKRect shellRect, float s)
    {
        float topY = shellRect.Bottom - 40.0f * s;
        float botY = shellRect.Bottom - 1.5f * s;

        using SKPath bridgePath = new();
        bridgePath.MoveTo(shellRect.MidX - 88.0f * s, botY);
        bridgePath.LineTo(shellRect.MidX - 72.0f * s, topY);
        bridgePath.LineTo(shellRect.MidX + 72.0f * s, topY);
        bridgePath.LineTo(shellRect.MidX + 88.0f * s, botY);
        bridgePath.Close();

        // Translucent acrylic bridge fill
        using (SKPaint bridgeFill = new() { Color = new SKColor(225, 232, 240, 32), IsAntialias = true })
        {
            canvas.DrawPath(bridgePath, bridgeFill);
        }

        // Specular bevel highlight on the molded trapezoid ridge
        using (SKPaint bridgeEdge = new() { Color = new SKColor(240, 245, 250, 175), Style = SKPaintStyle.Stroke, StrokeWidth = 1.1f * s, IsAntialias = true })
        {
            canvas.DrawPath(bridgePath, bridgeEdge);
        }

        // Silver arched boss around bottom-center screw
        SKRect screwBoss = new(shellRect.MidX - 10.5f * s, shellRect.Bottom - 36.5f * s, shellRect.MidX + 10.5f * s, shellRect.Bottom - 16.5f * s);
        using (SKPaint bossFill = new() { Color = new SKColor(152, 158, 166, 210), IsAntialias = true })
        {
            canvas.DrawOval(screwBoss, bossFill);
        }

        // Red felt pressure pad in the bottom-center head cutout
        using (SKPaint padPaint = new() { Color = new SKColor(186, 40, 36), IsAntialias = true })
        {
            canvas.DrawRoundRect(
                new SKRect(shellRect.MidX - 8.5f * s, shellRect.Bottom - 10.5f * s, shellRect.MidX + 8.5f * s, shellRect.Bottom - 4.5f * s),
                1.5f * s, 1.5f * s, padPaint);
        }

        // Capstan and guide alignment holes along the bottom bridge
        using SKPaint holePaint = new() { Color = new SKColor(14, 16, 20), IsAntialias = true };
        using SKPaint holeRim = new() { Color = new SKColor(215, 222, 230, 165), Style = SKPaintStyle.Stroke, StrokeWidth = 0.9f * s, IsAntialias = true };

        float holeY = shellRect.Bottom - 13.5f * s;
        float[] capstanX = { shellRect.MidX - 58.0f * s, shellRect.MidX + 58.0f * s };
        foreach (float x in capstanX)
        {
            canvas.DrawCircle(x, holeY, 4.4f * s, holePaint);
            canvas.DrawCircle(x, holeY, 4.4f * s, holeRim);
        }

        float[] guideX = { shellRect.MidX - 34.0f * s, shellRect.MidX + 34.0f * s };
        foreach (float x in guideX)
        {
            SKRect gRect = new(x - 5.4f * s, holeY - 4.6f * s, x + 5.4f * s, holeY + 4.6f * s);
            canvas.DrawRoundRect(gRect, 3.2f * s, 3.2f * s, holePaint);
            canvas.DrawRoundRect(gRect, 3.2f * s, 3.2f * s, holeRim);
        }
    }

    private static void RenderWriteProtectTab(SKCanvas canvas, float x, float y, float w, float h, float s)
    {
        using (SKPaint tabFill = new() { Color = new SKColor(196, 56, 54, 215), IsAntialias = true })
        {
            canvas.DrawRoundRect(new SKRect(x, y, x + w, y + h), 1.6f * s, 1.6f * s, tabFill);
        }

        using SKPaint tabHighlight = new() { Color = new SKColor(245, 160, 155, 150), Style = SKPaintStyle.Stroke, StrokeWidth = 0.8f * s, IsAntialias = true };
        canvas.DrawRoundRect(new SKRect(x, y, x + w, y + h), 1.6f * s, 1.6f * s, tabHighlight);
    }

    private static void RenderSlottedScrew(SKCanvas canvas, float cx, float cy, float r, float slotAngleDeg)
    {
        using (SKPaint wellPaint = new() { Color = new SKColor(48, 52, 58), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, r + 0.8f, wellPaint);
        }

        using (SKShader headShader = SKShader.CreateLinearGradient(
            new SKPoint(cx - r, cy - r),
            new SKPoint(cx + r, cy + r),
            new[] { new SKColor(228, 232, 236), new SKColor(142, 148, 156) },
            SKShaderTileMode.Clamp))
        using (SKPaint headPaint = new() { Shader = headShader, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, r, headPaint);
        }

        canvas.Save();
        canvas.Translate(cx, cy);
        canvas.RotateDegrees(slotAngleDeg);
        using (SKPaint slotPaint = new() { Color = new SKColor(32, 34, 38), StrokeWidth = r * 0.34f, IsAntialias = true })
        {
            canvas.DrawLine(-r * 0.78f, 0.0f, r * 0.78f, 0.0f, slotPaint);
        }
        canvas.Restore();
    }

    private static void RenderLowerBushingAndDimple(SKCanvas canvas, float cx, float cy, float s)
    {
        float r = 4.2f * s;
        using (SKPaint outer = new() { Color = new SKColor(224, 222, 212), IsAntialias = true })
        using (SKPaint inner = new() { Color = new SKColor(58, 62, 68), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, r, outer);
            canvas.DrawCircle(cx, cy, r * 0.44f, inner);
            // Small alignment hole slightly above the white bushing
            canvas.DrawCircle(cx, cy - 11.5f * s, 2.0f * s, inner);
        }
    }

    private static void RenderSpindleHub(SKCanvas canvas, float cx, float cy, float angleDeg)
    {
        using (SKPaint collarPaint = new() { Color = new SKColor(14, 15, 18), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, 16.5f, collarPaint);
        }

        using (SKPaint whiteHub = new() { Color = new SKColor(225, 228, 232), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, 11.5f, whiteHub);
        }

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

}