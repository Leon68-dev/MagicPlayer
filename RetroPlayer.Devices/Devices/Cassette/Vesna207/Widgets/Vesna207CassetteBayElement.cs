using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Core;
using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Devices.Devices.Cassette.Vesna207.Widgets;

/// <summary>
/// Vesna-207 specific cassette bay door inheriting CassetteBayElement with aluminum outer wings,
/// full-height black center bridge, and an upside-down (180° heads-up) full-scale SONY CHF 60 cassette.
/// </summary>
public class Vesna207CassetteBayElement : CassetteBayElement
{
    /// <summary>
    /// Renders the aluminum cassette door wings, central black bridge with grip notch, viewing window, and cassette or empty mechanism.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        RenderBrushedDoor(canvas);

        float bridgeW = Bounds.Width * 0.54f;
        float bridgeBottom = Bounds.Top + Bounds.Height * 0.78f;
        SKRect bridgeRect = new(Bounds.MidX - bridgeW * 0.5f, Bounds.Top - 1.0f, Bounds.MidX + bridgeW * 0.5f, bridgeBottom);
        RenderCenterBridge(canvas, bridgeRect);

        float winW = bridgeW - 22.0f;
        float winTop = Bounds.Top + Bounds.Height * 0.27f;
        float winBottom = bridgeBottom - 10.0f;
        SKRect windowRect = new(Bounds.MidX - winW * 0.5f, winTop, Bounds.MidX + winW * 0.5f, winBottom);
        if (windowRect.Width <= 10.0f || windowRect.Height <= 10.0f)
        {
            return;
        }

        // Stepped 3D chamfer frame around the viewing window inside the black insert
        SKRect outerBevelRect = new(windowRect.Left - 5.0f, windowRect.Top - 5.0f, windowRect.Right + 5.0f, windowRect.Bottom + 5.0f);
        using (SKPaint bevelPaint = new() { Color = new SKColor(52, 56, 62, 165), Style = SKPaintStyle.Stroke, StrokeWidth = 0.9f, IsAntialias = true })
        {
            canvas.DrawRect(outerBevelRect, bevelPaint);
            canvas.DrawLine(outerBevelRect.Left, outerBevelRect.Top, windowRect.Left, windowRect.Top, bevelPaint);
            canvas.DrawLine(outerBevelRect.Right, outerBevelRect.Top, windowRect.Right, windowRect.Top, bevelPaint);
            canvas.DrawLine(outerBevelRect.Left, outerBevelRect.Bottom, windowRect.Left, windowRect.Bottom, bevelPaint);
            canvas.DrawLine(outerBevelRect.Right, outerBevelRect.Bottom, windowRect.Right, windowRect.Bottom, bevelPaint);
        }

        canvas.Save();
        using (SKRoundRect clip = new(windowRect, 1.5f, 1.5f))
        {
            canvas.ClipRoundRect(clip);
        }

        if (state.HasTrack)
        {
            RenderLoadedCassette(canvas, windowRect, state);
        }
        else
        {
            RenderEmptyMechanism(canvas, windowRect, state.ReelAngle);
        }

        RenderWindowInnerShadow(canvas, windowRect);
        RenderGlassReflection(canvas, windowRect);
        canvas.Restore();
    }

    private void RenderBrushedDoor(SKCanvas canvas)
    {
        using (SKShader doorShader = SKShader.CreateLinearGradient(new SKPoint(Bounds.Left, Bounds.Top), new SKPoint(Bounds.Left, Bounds.Bottom), new[] { ShiftColor(DoorColor, 16), ShiftColor(DoorColor, -14) }, SKShaderTileMode.Clamp))
        using (SKPaint doorPaint = new() { Shader = doorShader, IsAntialias = true })
        {
            canvas.DrawRoundRect(Bounds, CornerRadius, CornerRadius, doorPaint);
        }

        canvas.Save();
        using (SKRoundRect clip = new(Bounds, CornerRadius, CornerRadius))
        {
            canvas.ClipRoundRect(clip);
        }

        using (SKPaint streakPaint = new() { Color = new SKColor(255, 255, 255, 16), StrokeWidth = 1.0f })
        {
            for (float y = Bounds.Top + 2.0f; y < Bounds.Bottom; y += 3.0f)
            {
                canvas.DrawLine(Bounds.Left, y, Bounds.Right, y, streakPaint);
            }
        }
        canvas.Restore();

        using (SKPaint topBevel = new() { Color = new SKColor(255, 255, 255, 95), StrokeWidth = 1.0f, IsAntialias = true })
        {
            canvas.DrawLine(Bounds.Left + CornerRadius, Bounds.Top + 1.0f, Bounds.Right - CornerRadius, Bounds.Top + 1.0f, topBevel);
        }

        SKColor outerBorder = IsHovered ? AccentColor : DoorBorderColor;
        using SKPaint borderPaint = new() { Color = outerBorder, Style = SKPaintStyle.Stroke, StrokeWidth = IsHovered ? 1.5f : 1.1f, IsAntialias = true };
        canvas.DrawRoundRect(Bounds, CornerRadius, CornerRadius, borderPaint);
    }

    private void RenderCenterBridge(SKCanvas canvas, SKRect bridgeRect)
    {
        using (SKShader bridgeShader = SKShader.CreateLinearGradient(new SKPoint(bridgeRect.Left, bridgeRect.Top), new SKPoint(bridgeRect.Left, bridgeRect.Bottom), new[] { ShiftColor(WindowBezelColor, 14), WindowBezelColor, ShiftColor(WindowBezelColor, -8) }, new[] { 0.0f, 0.25f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint bridgePaint = new() { Shader = bridgeShader, IsAntialias = true })
        {
            canvas.DrawRoundRect(bridgeRect, 2.0f, 2.0f, bridgePaint);
        }

        SKColor rimColor = IsHovered ? AccentColor : new SKColor(78, 82, 90);
        using (SKPaint rimPaint = new() { Color = rimColor, Style = SKPaintStyle.Stroke, StrokeWidth = IsHovered ? 1.2f : 0.9f, IsAntialias = true })
        {
            canvas.DrawRoundRect(bridgeRect, 2.0f, 2.0f, rimPaint);
        }

        float notchW = bridgeRect.Width * 0.24f;
        SKRect notchRect = new(bridgeRect.MidX - notchW * 0.5f, bridgeRect.Top + 12.0f, bridgeRect.MidX + notchW * 0.5f, bridgeRect.Top + 15.0f);
        using (SKPaint notchPaint = new() { Color = new SKColor(12, 13, 16), IsAntialias = true })
        {
            canvas.DrawRoundRect(notchRect, 1.2f, 1.2f, notchPaint);
        }

        using SKPaint notchHighlight = new() { Color = new SKColor(255, 255, 255, 42), StrokeWidth = 0.8f, IsAntialias = true };
        canvas.DrawLine(notchRect.Left + 1.0f, notchRect.Bottom + 0.6f, notchRect.Right - 1.0f, notchRect.Bottom + 0.6f, notchHighlight);
    }

    private static void RenderEmptyMechanism(SKCanvas canvas, SKRect windowRect, float reelAngle)
    {
        using (SKShader plateShader = SKShader.CreateLinearGradient(new SKPoint(windowRect.Left, windowRect.Top), new SKPoint(windowRect.Left, windowRect.Bottom), new[] { new SKColor(198, 200, 202), new SKColor(156, 158, 162) }, SKShaderTileMode.Clamp))
        using (SKPaint platePaint = new() { Shader = plateShader })
        {
            canvas.DrawRect(windowRect, platePaint);
        }

        using (SKPaint gridDark = new() { Color = new SKColor(72, 74, 78, 64), StrokeWidth = 0.85f })
        using (SKPaint gridLight = new() { Color = new SKColor(255, 255, 255, 62), StrokeWidth = 0.7f })
        {
            for (float y = windowRect.Top + 3.0f; y < windowRect.Bottom; y += 4.2f)
            {
                canvas.DrawLine(windowRect.Left, y, windowRect.Right, y, gridDark);
                canvas.DrawLine(windowRect.Left, y + 0.9f, windowRect.Right, y + 0.9f, gridLight);
            }

            for (float x = windowRect.Left + 3.0f; x < windowRect.Right; x += 4.2f)
            {
                canvas.DrawLine(x, windowRect.Top, x, windowRect.Bottom, gridDark);
                canvas.DrawLine(x + 0.9f, windowRect.Top, x + 0.9f, windowRect.Bottom, gridLight);
            }
        }

        float hubOffset = windowRect.Width * 0.27f;
        float spindleY = windowRect.Top + windowRect.Height * 0.66f;
        RenderReelSpindle(canvas, windowRect.MidX - hubOffset, spindleY, reelAngle);
        RenderReelSpindle(canvas, windowRect.MidX + hubOffset, spindleY, reelAngle);

        using SKPaint topShadow = new() { Color = new SKColor(22, 24, 28, 115) };
        canvas.DrawRect(windowRect.Left, windowRect.Top, windowRect.Width, 4.5f, topShadow);
    }

    private void RenderLoadedCassette(SKCanvas canvas, SKRect windowRect, DeckRenderState state)
    {
        float w = windowRect.Width;
        float h = windowRect.Height;

        // Full physical scale of the cassette behind the door (heads are at the top on Vesna-207)
        float cassetteW = Bounds.Width * 0.82f; // ~210px inside 256px cassette door
        float cassetteH = cassetteW / 1.58f;  // ~133px
        float s = cassetteW / 215.0f;

        // Hub center sits slightly below window mid-height; cassette is rotated 180° around (MidX, cyHub)
        float cyHub = windowRect.Top + h * 0.52f;

        canvas.Save();
        canvas.Translate(windowRect.MidX, cyHub);
        canvas.RotateDegrees(180.0f);

        // Visible window bounds mapped into the 180°-rotated cassette coordinate space
        float visLeft = -w * 0.5f;
        float visRight = w * 0.5f;
        float visTop = -(windowRect.Bottom - cyHub);
        float visBottom = -(windowRect.Top - cyHub);
        SKRect visibleRect = new(visLeft, visTop, visRight, visBottom);

        float shellLeft = -cassetteW * 0.5f;
        float shellTop = -cassetteH * 0.435f;
        SKRect shellRect = new(shellLeft, shellTop, shellLeft + cassetteW, shellTop + cassetteH);

        // 1. Dark smoky ribbed/checkered SONY shell background
        using (SKShader shellShader = SKShader.CreateLinearGradient(
            new SKPoint(0.0f, visTop),
            new SKPoint(0.0f, visBottom),
            new[] { new SKColor(26, 28, 32), new SKColor(18, 20, 24), new SKColor(24, 26, 30) },
            SKShaderTileMode.Clamp))
        using (SKPaint shellPaint = new() { Shader = shellShader })
        {
            canvas.DrawRect(visibleRect, shellPaint);
        }

        using (SKPaint gridDark = new() { Color = new SKColor(8, 9, 11, 120), StrokeWidth = 0.7f * s })
        using (SKPaint gridLight = new() { Color = new SKColor(255, 255, 255, 20), StrokeWidth = 0.6f * s })
        {
            float step = 3.2f * s;
            for (float y = visTop; y < visBottom; y += step)
            {
                canvas.DrawLine(visLeft, y, visRight, y, gridDark);
                canvas.DrawLine(visLeft, y + 0.8f * s, visRight, y + 0.8f * s, gridLight);
            }

            for (float x = visLeft; x < visRight; x += step)
            {
                canvas.DrawLine(x, visTop, x, visBottom, gridDark);
                canvas.DrawLine(x + 0.8f * s, visTop, x + 0.8f * s, visBottom, gridLight);
            }
        }

        // 2. Full-scale SONY CHF 60 tri-band sticker (outer left/right sides extend behind the metal door)
        float labelW = cassetteW * 0.85f;
        float labelTop = shellRect.Top + cassetteH * 0.155f;
        float labelBot = shellRect.Top + cassetteH * 0.715f;
        float labelH = labelBot - labelTop;
        SKRect labelRect = new(-labelW * 0.5f, labelTop, labelW * 0.5f, labelBot);

        float topH = labelH * 0.25f;
        float midH = labelH * 0.48f;
        float botH = labelH - topH - midH;

        SKRect topBand = new(labelRect.Left, labelRect.Top, labelRect.Right, labelRect.Top + topH);
        SKRect midBand = new(labelRect.Left, topBand.Bottom, labelRect.Right, topBand.Bottom + midH);
        SKRect botBand = new(labelRect.Left, midBand.Bottom, labelRect.Right, labelRect.Bottom);

        SKColor paperWhite = new(245, 245, 241);
        SKColor sonyRed = new(224, 48, 28);
        SKColor inkBlack = new(24, 26, 30);

        using (SKPaint whitePaint = new() { Color = paperWhite })
        using (SKPaint redPaint = new() { Color = sonyRed })
        {
            canvas.DrawRect(topBand, whitePaint);
            canvas.DrawRect(midBand, redPaint);
            canvas.DrawRect(botBand, whitePaint);
        }

        // Top white INDEX band with ruling lines and track title inside the visible window
        using (SKPaint rulePaint = new() { Color = new SKColor(120, 142, 138, 175), StrokeWidth = 0.75f * s })
        {
            float line1Y = topBand.Top + topH * 0.46f;
            float line2Y = topBand.Top + topH * 0.82f;
            canvas.DrawLine(visLeft, line1Y, visRight, line1Y, rulePaint);
            canvas.DrawLine(visLeft, line2Y, visRight, line2Y, rulePaint);
        }

        float visibleLeft = MathF.Max(labelRect.Left, visLeft) + 4.0f * s;
        float visibleRight = MathF.Min(labelRect.Right, visRight) - 4.0f * s;

        SKFont indexFont = DeckFonts.GetSans(4.6f * s, false);
        DeckFonts.DrawText(canvas, "INDEX", visibleLeft, topBand.Top + topH * 0.37f, indexFont, new SKColor(58, 64, 70), SKTextAlign.Left);

        string title = !string.IsNullOrWhiteSpace(state.CurrentTrackTitle) ? state.CurrentTrackTitle : "SONY CHF 60";
        SKFont titleFont = DeckFonts.GetSans(6.8f * s, true);
        SKFontMetrics titleMetrics = titleFont.Metrics;
        float titleCenterY = topBand.Top + topH * 0.64f;
        float titleBaseline = titleCenterY - (titleMetrics.Ascent + titleMetrics.Descent) * 0.5f;

        canvas.Save();
        canvas.ClipRect(new SKRect(visibleLeft, topBand.Top + topH * 0.32f, visibleRight, topBand.Bottom));
        DeckFonts.DrawText(canvas, title, visibleLeft, titleBaseline, titleFont, inkBlack, SKTextAlign.Left);
        canvas.Restore();

        // 3. Central recessed dark cassette window & hubs in true 1:1 cassette proportion
        float innerWinW = cassetteW * 0.50f;
        float innerWinH = midH * 0.82f;
        SKRect innerWin = new(
            -innerWinW * 0.5f,
            midBand.MidY - innerWinH * 0.5f,
            innerWinW * 0.5f,
            midBand.MidY + innerWinH * 0.5f);

        using (SKPaint winBg = new() { Color = new SKColor(18, 20, 24), IsAntialias = true })
        {
            canvas.DrawRoundRect(innerWin, 3.0f * s, 3.0f * s, winBg);
        }

        float hubOffset = cassetteW * 0.205f;
        float hubR = 14.5f * s;
        float hubY = innerWin.MidY;

        float slotHalfW = MathF.Max(6.0f * s, hubOffset - hubR * 0.92f);
        SKRect centerSlot = new(-slotHalfW, innerWin.Top + 2.5f * s, slotHalfW, innerWin.Bottom - 2.5f * s);
        using (SKPaint slotBg = new() { Color = new SKColor(12, 13, 16), IsAntialias = true })
        {
            canvas.DrawRoundRect(centerSlot, 2.0f * s, 2.0f * s, slotBg);
        }

        float progress = Math.Clamp(state.TapeProgress, 0.0f, 1.0f);
        float minTapeR = hubR + 2.0f * s;
        float maxTapeR = hubR * 2.75f;
        float leftTapeR = MathF.Sqrt(maxTapeR * maxTapeR * (1.0f - progress) + minTapeR * minTapeR * progress);
        float rightTapeR = MathF.Sqrt(minTapeR * minTapeR * (1.0f - progress) + maxTapeR * maxTapeR * progress);

        canvas.Save();
        using (SKRoundRect slotClip = new(centerSlot, 2.0f * s, 2.0f * s))
        {
            canvas.ClipRoundRect(slotClip);
        }

        RenderTapeRoll(canvas, -hubOffset, hubY, leftTapeR, s);
        RenderTapeRoll(canvas, hubOffset, hubY, rightTapeR, s);

        using (SKPaint tickPaint = new() { Color = new SKColor(235, 238, 242, 190), StrokeWidth = 0.85f * s, IsAntialias = true })
        {
            canvas.DrawLine(0.0f, centerSlot.Top + 3.0f * s, 0.0f, centerSlot.Bottom - 3.0f * s, tickPaint);
            for (float ty = centerSlot.Top + 4.5f * s; ty <= centerSlot.Bottom - 4.5f * s; ty += 4.0f * s)
            {
                canvas.DrawLine(-2.5f * s, ty, 2.5f * s, ty, tickPaint);
            }
        }
        canvas.Restore();

        // Two silver-rimmed 6-tooth white hubs
        RenderSonyHub(canvas, -hubOffset, hubY, hubR, state.ReelAngle, s);
        RenderSonyHub(canvas, hubOffset, hubY, hubR, state.ReelAngle + 35.0f, s);

        using (SKPaint winRim = new() { Color = new SKColor(68, 72, 78), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f * s, IsAntialias = true })
        {
            canvas.DrawRoundRect(innerWin, 3.0f * s, 3.0f * s, winRim);
        }

        // 4. Bottom white band: SONY / TYPE I (NORMAL), red arrow, Compact Cassette mark, CHF 60
        float leftTextX = innerWin.Left + 2.0f * s;
        SKFont sonyFont = DeckFonts.GetSans(9.2f * s, true);
        SKFontMetrics sonyMetrics = sonyFont.Metrics;
        float sonyBaseline = botBand.Top + botH * 0.40f - (sonyMetrics.Ascent + sonyMetrics.Descent) * 0.5f;
        DeckFonts.DrawText(canvas, "SONY", leftTextX, sonyBaseline, sonyFont, inkBlack, SKTextAlign.Left);

        SKFont typeFont = DeckFonts.GetSans(3.9f * s, false);
        DeckFonts.DrawText(canvas, "TYPE I (NORMAL)", leftTextX, botBand.Bottom - 3.0f * s, typeFont, inkBlack, SKTextAlign.Left);

        RenderRedDirectionArrow(canvas, -2.0f * s, botBand.MidY, 12.5f * s, 7.6f * s, sonyRed);

        float rightTextX = innerWin.Right;
        SKFont chfFont = DeckFonts.GetSans(10.0f * s, true);
        SKFont sixtyFont = DeckFonts.GetSans(10.0f * s, false);
        float sixtyW = sixtyFont.MeasureText("60");
        float chfX = rightTextX - sixtyW;
        SKFontMetrics chfMetrics = chfFont.Metrics;
        float chfBaseline = botBand.MidY - (chfMetrics.Ascent + chfMetrics.Descent) * 0.5f;

        DeckFonts.DrawText(canvas, "60", rightTextX, chfBaseline, sixtyFont, sonyRed, SKTextAlign.Right);
        DeckFonts.DrawText(canvas, "CHF", chfX, chfBaseline, chfFont, sonyRed, SKTextAlign.Right);

        float chfW = chfFont.MeasureText("CHF");
        SKRect ccBox = new(chfX - chfW - 12.5f * s, botBand.MidY - 2.8f * s, chfX - chfW - 2.5f * s, botBand.MidY + 2.8f * s);
        if (ccBox.Left > 7.0f * s)
        {
            using SKPaint ccStroke = new() { Color = inkBlack, Style = SKPaintStyle.Stroke, StrokeWidth = 0.75f * s, IsAntialias = true };
            canvas.DrawRoundRect(ccBox, 0.9f * s, 0.9f * s, ccStroke);
            canvas.DrawLine(ccBox.Left + 1.8f * s, ccBox.MidY, ccBox.Right - 1.8f * s, ccBox.MidY, ccStroke);
        }

        // Subtle clear trapezoid ridge edge near the head side (now at the top of the window)
        float bridgeEdgeY = labelBot + 3.5f * s;
        if (bridgeEdgeY < visBottom)
        {
            using SKPaint bridgeRidge = new()
            {
                Color = new SKColor(235, 240, 248, 85),
                Style = SKPaintStyle.Stroke,
                StrokeWidth = 1.0f * s,
                IsAntialias = true
            };
            canvas.DrawLine(visLeft + 6.0f * s, bridgeEdgeY, visRight - 6.0f * s, bridgeEdgeY, bridgeRidge);
        }

        canvas.Restore();
    }

    private static void RenderTapeRoll(SKCanvas canvas, float cx, float cy, float tapeR, float s)
    {
        using (SKShader tapeShader = SKShader.CreateSweepGradient(
            new SKPoint(cx, cy),
            new[]
            {
                new SKColor(28, 22, 18),
                new SKColor(72, 54, 42),
                new SKColor(24, 18, 14),
                new SKColor(78, 60, 48),
                new SKColor(28, 22, 18)
            },
            new[] { 0.0f, 0.24f, 0.50f, 0.76f, 1.0f }))
        using (SKPaint tapePaint = new() { Shader = tapeShader, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, tapeR, tapePaint);
        }

        using SKPaint groovePaint = new() { Color = new SKColor(255, 255, 255, 22), Style = SKPaintStyle.Stroke, StrokeWidth = 0.8f * s, IsAntialias = true };
        canvas.DrawCircle(cx, cy, tapeR * 0.78f, groovePaint);
        canvas.DrawCircle(cx, cy, tapeR * 0.92f, groovePaint);
    }

    private static void RenderSonyHub(SKCanvas canvas, float cx, float cy, float hubR, float angleDeg, float s)
    {
        using (SKPaint silverRim = new() { Color = new SKColor(196, 202, 210), Style = SKPaintStyle.Stroke, StrokeWidth = 1.6f * s, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, hubR + 0.9f * s, silverRim);
        }

        using (SKPaint hubPaint = new() { Color = new SKColor(238, 238, 234), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, hubR, hubPaint);
        }

        float holeR = hubR * 0.64f;
        using (SKPaint holePaint = new() { Color = new SKColor(16, 18, 22), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, holeR, holePaint);
        }

        canvas.Save();
        canvas.Translate(cx, cy);
        canvas.RotateDegrees(angleDeg);
        using (SKPaint toothPaint = new() { Color = new SKColor(240, 240, 236), IsAntialias = true })
        {
            float toothW = 2.4f * s;
            float toothH = 3.0f * s;
            for (int i = 0; i < 6; i++)
            {
                canvas.Save();
                canvas.RotateDegrees(i * 60.0f);
                canvas.DrawRect(-toothW * 0.5f, -holeR - 0.3f * s, toothW, toothH, toothPaint);
                canvas.Restore();
            }
        }
        canvas.Restore();
    }

    private static void RenderRedDirectionArrow(SKCanvas canvas, float cx, float cy, float width, float height, SKColor color)
    {
        float halfW = width * 0.5f;
        float stemHalfH = height * 0.24f;
        float headHalfH = height * 0.5f;
        float headStart = cx + halfW * 0.05f;

        using SKPath arrow = new();
        arrow.MoveTo(cx - halfW, cy - stemHalfH);
        arrow.LineTo(headStart, cy - stemHalfH);
        arrow.LineTo(headStart, cy - headHalfH);
        arrow.LineTo(cx + halfW, cy);
        arrow.LineTo(headStart, cy + headHalfH);
        arrow.LineTo(headStart, cy + stemHalfH);
        arrow.LineTo(cx - halfW, cy + stemHalfH);
        arrow.Close();

        using SKPaint paint = new() { Color = color, IsAntialias = true };
        canvas.DrawPath(arrow, paint);
    }

    private static void RenderReelSpindle(SKCanvas canvas, float cx, float cy, float angleDeg)
    {
        using (SKPaint ringWell = new() { Color = new SKColor(68, 72, 78), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, 10.0f, ringWell);
        }

        using (SKPaint collar = new() { Color = new SKColor(214, 216, 218), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, 7.2f, collar);
        }

        using (SKPaint core = new() { Color = new SKColor(28, 30, 34), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, 4.0f, core);
        }

        using SKPaint toothPaint = new() { Color = new SKColor(235, 236, 238), StrokeWidth = 1.5f, StrokeCap = SKStrokeCap.Round, IsAntialias = true };
        for (int i = 0; i < 3; i++)
        {
            float rad = (angleDeg + i * 120.0f) * (MathF.PI / 180.0f);
            canvas.DrawLine(cx + MathF.Cos(rad) * 2.1f, cy + MathF.Sin(rad) * 2.1f, cx + MathF.Cos(rad) * 5.2f, cy + MathF.Sin(rad) * 5.2f, toothPaint);
        }
    }

    private static void RenderWindowInnerShadow(SKCanvas canvas, SKRect windowRect)
    {
        using SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 85), Style = SKPaintStyle.Stroke, StrokeWidth = 3.0f };
        canvas.DrawRect(windowRect, shadowPaint);
    }

    private static void RenderGlassReflection(SKCanvas canvas, SKRect rect)
    {
        using SKPath glarePath = new();
        glarePath.MoveTo(rect.Left, rect.Top);
        glarePath.LineTo(rect.Left + rect.Width * 0.52f, rect.Top);
        glarePath.LineTo(rect.Left + rect.Width * 0.16f, rect.Bottom);
        glarePath.LineTo(rect.Left, rect.Bottom);
        glarePath.Close();

        using SKPaint glarePaint = new() { Color = new SKColor(255, 255, 255, 26), IsAntialias = true };
        canvas.DrawPath(glarePath, glarePaint);
    }

    private static SKColor ShiftColor(SKColor color, int delta)
    {
        byte r = (byte)Math.Clamp(color.Red + delta, 0, 255);
        byte g = (byte)Math.Clamp(color.Green + delta, 0, 255);
        byte b = (byte)Math.Clamp(color.Blue + delta, 0, 255);
        return new SKColor(r, g, b, color.Alpha);
    }
}