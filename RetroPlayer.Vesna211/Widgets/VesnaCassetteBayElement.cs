using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Core;
using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Vesna211.Widgets;

/// <summary>
/// Vesna-211 specific cassette bay door inheriting CassetteBayElement with brushed aluminum door,
/// stepped bezel, authentic empty mechanism view, and a full-scale SONY CHF 60 cassette partially visible through the window.
/// </summary>
public class VesnaCassetteBayElement : CassetteBayElement
{
    /// <summary>
    /// Renders the brushed aluminum cassette door, deep stepped black bezel, empty mechanism or loaded cassette, and glass glare.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        RenderBrushedDoor(canvas);

        float winW = Bounds.Width * Math.Clamp(WindowWidthRatio, 0.3f, 0.9f);
        float winH = Bounds.Height * Math.Clamp(WindowHeightRatio, 0.3f, 0.85f);
        SKRect bezelRect = new(Bounds.MidX - winW * 0.5f, Bounds.MidY - winH * 0.5f, Bounds.MidX + winW * 0.5f, Bounds.MidY + winH * 0.5f);

        RenderSteppedBezel(canvas, bezelRect);

        SKRect windowRect = new(bezelRect.Left + 6.5f, bezelRect.Top + 6.5f, bezelRect.Right - 6.5f, bezelRect.Bottom - 6.5f);
        if (windowRect.Width <= 10.0f || windowRect.Height <= 10.0f)
        {
            return;
        }

        canvas.Save();
        using (SKRoundRect clip = new(windowRect, 2.0f, 2.0f))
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
        using (SKShader doorShader = SKShader.CreateLinearGradient(new SKPoint(Bounds.Left, Bounds.Top), new SKPoint(Bounds.Left, Bounds.Bottom), new[] { ShiftColor(DoorColor, 14), ShiftColor(DoorColor, -14) }, SKShaderTileMode.Clamp))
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

        using (SKPaint topBevel = new() { Color = new SKColor(255, 255, 255, 80), StrokeWidth = 1.0f, IsAntialias = true })
        {
            canvas.DrawLine(Bounds.Left + CornerRadius, Bounds.Top + 1.0f, Bounds.Right - CornerRadius, Bounds.Top + 1.0f, topBevel);
        }

        SKColor outerBorder = IsHovered ? AccentColor : DoorBorderColor;
        using SKPaint borderPaint = new() { Color = outerBorder, Style = SKPaintStyle.Stroke, StrokeWidth = IsHovered ? 1.5f : 1.1f, IsAntialias = true };
        canvas.DrawRoundRect(Bounds, CornerRadius, CornerRadius, borderPaint);
    }

    private void RenderSteppedBezel(SKCanvas canvas, SKRect bezelRect)
    {
        SKRect outerShadow = new(bezelRect.Left - 1.0f, bezelRect.Top - 1.0f, bezelRect.Right + 1.0f, bezelRect.Bottom + 1.5f);
        using (SKPaint shadowPaint = new() { Color = new SKColor(12, 13, 16), IsAntialias = true })
        {
            canvas.DrawRoundRect(outerShadow, 4.5f, 4.5f, shadowPaint);
        }

        using (SKShader bezelShader = SKShader.CreateLinearGradient(new SKPoint(bezelRect.Left, bezelRect.Top), new SKPoint(bezelRect.Left, bezelRect.Bottom), new[] { ShiftColor(WindowBezelColor, 10), ShiftColor(WindowBezelColor, -8) }, SKShaderTileMode.Clamp))
        using (SKPaint bezelPaint = new() { Shader = bezelShader, IsAntialias = true })
        {
            canvas.DrawRoundRect(bezelRect, 4.0f, 4.0f, bezelPaint);
        }

        SKRect stepRim = new(bezelRect.Left + 3.0f, bezelRect.Top + 3.0f, bezelRect.Right - 3.0f, bezelRect.Bottom - 3.0f);
        using SKPaint rimPaint = new() { Color = new SKColor(72, 76, 84, 140), Style = SKPaintStyle.Stroke, StrokeWidth = 0.85f, IsAntialias = true };
        canvas.DrawRoundRect(stepRim, 2.5f, 2.5f, rimPaint);
    }

    private static void RenderEmptyMechanism(SKCanvas canvas, SKRect windowRect, float reelAngle)
    {
        using (SKShader plateShader = SKShader.CreateLinearGradient(new SKPoint(windowRect.Left, windowRect.Top), new SKPoint(windowRect.Left, windowRect.Bottom), new[] { new SKColor(196, 200, 205), new SKColor(172, 176, 182) }, SKShaderTileMode.Clamp))
        using (SKPaint platePaint = new() { Shader = plateShader })
        {
            canvas.DrawRect(windowRect, platePaint);
        }

        using (SKPaint brushPaint = new() { Color = new SKColor(255, 255, 255, 18), StrokeWidth = 1.0f })
        {
            for (float y = windowRect.Top + 1.5f; y < windowRect.Bottom; y += 2.5f)
            {
                canvas.DrawLine(windowRect.Left, y, windowRect.Right, y, brushPaint);
            }
        }

        // Shift LPM spindle assembly right inside the stationary window to match the real Vesna-211 view
        float shiftX = windowRect.Width * 0.18f;
        float hubOffset = windowRect.Width * 0.33f;
        float leftHubX = windowRect.MidX + shiftX - hubOffset;
        float rightHubX = windowRect.MidX + shiftX + hubOffset;

        SKRect recessPlate = new(leftHubX - 18.0f, windowRect.Top + windowRect.Height * 0.18f, rightHubX + 18.0f, windowRect.Bottom - windowRect.Height * 0.18f);
        using (SKPaint recessPaint = new() { Color = new SKColor(138, 142, 148, 55), IsAntialias = true })
        {
            canvas.DrawRoundRect(recessPlate, 4.0f, 4.0f, recessPaint);
        }

        RenderReelSpindle(canvas, leftHubX, windowRect.MidY, reelAngle);
        RenderReelSpindle(canvas, rightHubX, windowRect.MidY, reelAngle + 40.0f);

        using SKPaint headShadow = new() { Color = new SKColor(22, 24, 28, 110) };
        canvas.DrawRect(windowRect.Left, windowRect.Top, windowRect.Width, 4.5f, headShadow);
        canvas.DrawRect(windowRect.Left, windowRect.Bottom - 4.5f, windowRect.Width, 4.5f, headShadow);
    }

    private void RenderLoadedCassette(SKCanvas canvas, SKRect windowRect, DeckRenderState state)
    {
        // Full physical scale of the cassette shifted inside the stationary Vesna-211 window
        float cassetteW = Bounds.Width * 0.82f;
        float cassetteH = cassetteW / 1.58f;
        float s = cassetteW / 215.0f;
        float shiftX = windowRect.Width * 0.18f;

        float cyHub = windowRect.MidY;
        float shellLeft = windowRect.MidX + shiftX - cassetteW * 0.5f;
        float shellTop = cyHub - cassetteH * 0.435f;
        SKRect shellRect = new(shellLeft, shellTop, shellLeft + cassetteW, shellTop + cassetteH);

        // 1. Translucent smoky-amber SONY CHF 90 shell background
        using (SKShader shellShader = SKShader.CreateLinearGradient(new SKPoint(shellRect.Left, shellRect.Top), new SKPoint(shellRect.Left, shellRect.Bottom), new[] { new SKColor(126, 110, 78), new SKColor(92, 80, 56), new SKColor(72, 62, 42) }, new[] { 0.0f, 0.5f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint shellPaint = new() { Shader = shellShader })
        {
            canvas.DrawRect(windowRect, shellPaint);
        }

        // Subtle molded interior dark shadow visible through the translucent amber shell
        using (SKPaint innerMold = new() { Color = new SKColor(34, 28, 20, 90) })
        {
            canvas.DrawRect(windowRect.Left, windowRect.Top, windowRect.Width, 5.0f * s, innerMold);
            canvas.DrawRect(windowRect.Left, windowRect.Bottom - 6.0f * s, windowRect.Width, 6.0f * s, innerMold);
        }

        float hubOffset = cassetteW * 0.205f;
        float hubR = 14.5f * s;
        float progress = Math.Clamp(state.TapeProgress, 0.0f, 1.0f);
        float minTapeR = hubR + 2.0f * s;
        float maxTapeR = hubR * 2.75f;
        float leftTapeR = MathF.Sqrt(maxTapeR * maxTapeR * (1.0f - progress) + minTapeR * minTapeR * progress);
        float rightTapeR = MathF.Sqrt(minTapeR * minTapeR * (1.0f - progress) + maxTapeR * maxTapeR * progress);

        // Faint tape spools peeking through the translucent smoky shell behind the sticker
        using (SKPaint translucentRoll = new() { Color = new SKColor(28, 22, 16, 120), IsAntialias = true })
        {
            canvas.DrawCircle(shellRect.MidX - hubOffset, cyHub, leftTapeR, translucentRoll);
            canvas.DrawCircle(shellRect.MidX + hubOffset, cyHub, rightTapeR, translucentRoll);
        }

        // 2. Full-scale SONY CHF 90 tri-band sticker
        float labelW = cassetteW * 0.85f;
        float labelTop = shellRect.Top + cassetteH * 0.16f;
        float labelBot = shellRect.Top + cassetteH * 0.71f;
        float labelH = labelBot - labelTop;
        SKRect labelRect = new(shellRect.MidX - labelW * 0.5f, labelTop, shellRect.MidX + labelW * 0.5f, labelBot);

        float topH = labelH * 0.27f;
        float midH = labelH * 0.46f;
        float botH = labelH - topH - midH;

        SKRect topBand = new(labelRect.Left, labelRect.Top, labelRect.Right, labelRect.Top + topH);
        SKRect midBand = new(labelRect.Left, topBand.Bottom, labelRect.Right, topBand.Bottom + midH);
        SKRect botBand = new(labelRect.Left, midBand.Bottom, labelRect.Right, labelRect.Bottom);

        SKColor paperWhite = new(246, 244, 236);
        SKColor sonyOrange = new(240, 82, 16);
        SKColor inkBlack = new(24, 26, 30);

        using (SKPaint whitePaint = new() { Color = paperWhite })
        using (SKPaint orangePaint = new() { Color = sonyOrange })
        {
            canvas.DrawRect(topBand, whitePaint);
            canvas.DrawRect(midBand, orangePaint);
            canvas.DrawRect(botBand, whitePaint);
        }

        // Top white INDEX band with ruling lines and track title
        using (SKPaint rulePaint = new() { Color = new SKColor(168, 174, 172, 185), StrokeWidth = 0.75f * s })
        {
            float line1Y = topBand.Top + topH * 0.40f;
            float line2Y = topBand.Top + topH * 0.66f;
            float line3Y = topBand.Top + topH * 0.90f;
            canvas.DrawLine(labelRect.Left, line1Y, labelRect.Right, line1Y, rulePaint);
            canvas.DrawLine(labelRect.Left, line2Y, labelRect.Right, line2Y, rulePaint);
            canvas.DrawLine(labelRect.Left, line3Y, labelRect.Right, line3Y, rulePaint);
        }

        float visibleLeft = MathF.Max(labelRect.Left, windowRect.Left) + 4.0f * s;
        float visibleRight = MathF.Min(labelRect.Right, windowRect.Right) - 4.0f * s;

        SKFont indexFont = DeckFonts.GetSans(4.3f * s, false);
        DeckFonts.DrawText(canvas, "INDEX", visibleLeft, topBand.Top + topH * 0.33f, indexFont, new SKColor(68, 72, 78), SKTextAlign.Left);

        string title = !string.IsNullOrWhiteSpace(state.CurrentTrackTitle) ? state.CurrentTrackTitle : "SONY CHF 90";
        SKFont titleFont = DeckFonts.GetSans(6.6f * s, true);
        SKFontMetrics titleMetrics = titleFont.Metrics;
        float titleCenterY = topBand.Top + topH * 0.64f;
        float titleBaseline = titleCenterY - (titleMetrics.Ascent + titleMetrics.Descent) * 0.5f;

        canvas.Save();
        canvas.ClipRect(new SKRect(visibleLeft, topBand.Top + topH * 0.32f, visibleRight, topBand.Bottom));
        DeckFonts.DrawText(canvas, title, visibleLeft, titleBaseline, titleFont, inkBlack, SKTextAlign.Left);
        canvas.Restore();

        // 3. Central dark cassette bridge & warm translucent center tape viewing slot
        float innerWinW = cassetteW * 0.50f;
        float innerWinH = midH * 0.84f;
        SKRect innerWin = new(shellRect.MidX - innerWinW * 0.5f, midBand.MidY - innerWinH * 0.5f, shellRect.MidX + innerWinW * 0.5f, midBand.MidY + innerWinH * 0.5f);

        // Side "A" mark centered on the left orange wing
        float sideACenterX = (labelRect.Left + innerWin.Left) * 0.5f;
        SKFont sideAFont = DeckFonts.GetSans(11.5f * s, true);
        SKFontMetrics sideAMetrics = sideAFont.Metrics;
        float sideABaseline = midBand.MidY - (sideAMetrics.Ascent + sideAMetrics.Descent) * 0.5f;
        DeckFonts.DrawText(canvas, "A", sideACenterX, sideABaseline, sideAFont, inkBlack, SKTextAlign.Center);

        using (SKPaint winBg = new() { Color = new SKColor(34, 32, 30), IsAntialias = true })
        {
            canvas.DrawRoundRect(innerWin, 3.0f * s, 3.0f * s, winBg);
        }

        float hubY = innerWin.MidY;
        float slotHalfW = MathF.Max(6.0f * s, hubOffset - hubR * 0.92f);
        SKRect centerSlot = new(innerWin.MidX - slotHalfW, innerWin.Top + 2.5f * s, innerWin.MidX + slotHalfW, innerWin.Bottom - 2.5f * s);
        using (SKShader slotShader = SKShader.CreateLinearGradient(new SKPoint(centerSlot.Left, centerSlot.Top), new SKPoint(centerSlot.Left, centerSlot.Bottom), new[] { new SKColor(218, 212, 192), new SKColor(194, 186, 164) }, SKShaderTileMode.Clamp))
        using (SKPaint slotBg = new() { Shader = slotShader, IsAntialias = true })
        {
            canvas.DrawRoundRect(centerSlot, 2.0f * s, 2.0f * s, slotBg);
        }

        canvas.Save();
        using (SKRoundRect slotClip = new(centerSlot, 2.0f * s, 2.0f * s))
        {
            canvas.ClipRoundRect(slotClip);
        }

        RenderTapeRoll(canvas, innerWin.MidX - hubOffset, hubY, leftTapeR, s);
        RenderTapeRoll(canvas, innerWin.MidX + hubOffset, hubY, rightTapeR, s);

        using (SKPaint tickPaint = new() { Color = new SKColor(72, 66, 56, 185), StrokeWidth = 0.85f * s, IsAntialias = true })
        {
            float rx = centerSlot.MidX;
            canvas.DrawLine(rx, centerSlot.Top + 3.0f * s, rx, centerSlot.Bottom - 3.0f * s, tickPaint);
            for (float ty = centerSlot.Top + 4.5f * s; ty <= centerSlot.Bottom - 4.5f * s; ty += 4.0f * s)
            {
                canvas.DrawLine(rx - 2.5f * s, ty, rx + 2.5f * s, ty, tickPaint);
            }
        }
        canvas.Restore();

        RenderSonyHub(canvas, innerWin.MidX - hubOffset, hubY, hubR, state.ReelAngle, s);
        RenderSonyHub(canvas, innerWin.MidX + hubOffset, hubY, hubR, state.ReelAngle + 35.0f, s);

        using (SKPaint winRim = new() { Color = new SKColor(84, 78, 70), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f * s, IsAntialias = true })
        {
            canvas.DrawRoundRect(innerWin, 3.0f * s, 3.0f * s, winRim);
        }

        // 4. Bottom white band: SONY / TYPE I (NORMAL) POSITION, orange arrow, Compact Cassette mark, CHF 90
        float leftTextX = innerWin.Left + 2.0f * s;
        SKFont sonyFont = DeckFonts.GetSans(8.8f * s, true);
        SKFontMetrics sonyMetrics = sonyFont.Metrics;
        float sonyBaseline = botBand.Top + botH * 0.40f - (sonyMetrics.Ascent + sonyMetrics.Descent) * 0.5f;
        DeckFonts.DrawText(canvas, "SONY", leftTextX, sonyBaseline, sonyFont, inkBlack, SKTextAlign.Left);

        SKFont typeFont = DeckFonts.GetSans(3.4f * s, false);
        DeckFonts.DrawText(canvas, "TYPE I (NORMAL) POSITION", leftTextX, botBand.Bottom - 2.6f * s, typeFont, inkBlack, SKTextAlign.Left);

        RenderRedDirectionArrow(canvas, shellRect.MidX - 2.0f * s, botBand.MidY, 12.0f * s, 7.2f * s, sonyOrange);

        float rightTextX = innerWin.Right;
        SKFont chfFont = DeckFonts.GetSans(9.6f * s, true);
        SKFont ninetyFont = DeckFonts.GetSans(9.6f * s, false);
        float ninetyW = ninetyFont.MeasureText("90");
        float chfX = rightTextX - ninetyW;
        SKFontMetrics chfMetrics = chfFont.Metrics;
        float chfBaseline = botBand.MidY - (chfMetrics.Ascent + chfMetrics.Descent) * 0.5f;

        DeckFonts.DrawText(canvas, "90", rightTextX, chfBaseline, ninetyFont, sonyOrange, SKTextAlign.Right);
        DeckFonts.DrawText(canvas, "CHF", chfX, chfBaseline, chfFont, sonyOrange, SKTextAlign.Right);

        float chfW = chfFont.MeasureText("CHF");
        SKRect ccBox = new(chfX - chfW - 12.0f * s, botBand.MidY - 2.7f * s, chfX - chfW - 2.2f * s, botBand.MidY + 2.7f * s);
        if (ccBox.Left > shellRect.MidX + 6.5f * s)
        {
            using SKPaint ccStroke = new() { Color = inkBlack, Style = SKPaintStyle.Stroke, StrokeWidth = 0.75f * s, IsAntialias = true };
            canvas.DrawRoundRect(ccBox, 0.9f * s, 0.9f * s, ccStroke);
            canvas.DrawLine(ccBox.Left + 1.8f * s, ccBox.MidY, ccBox.Right - 1.8f * s, ccBox.MidY, ccStroke);
        }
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
            canvas.DrawCircle(cx, cy, 11.5f, ringWell);
        }

        using (SKPaint collar = new() { Color = new SKColor(214, 216, 218), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, 8.2f, collar);
        }

        using (SKPaint core = new() { Color = new SKColor(28, 30, 34), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, 4.6f, core);
        }

        using (SKPaint toothPaint = new() { Color = new SKColor(235, 236, 238), StrokeWidth = 1.6f, StrokeCap = SKStrokeCap.Round, IsAntialias = true })
        {
            for (int i = 0; i < 3; i++)
            {
                float rad = (angleDeg + i * 120.0f) * (MathF.PI / 180.0f);
                canvas.DrawLine(cx + MathF.Cos(rad) * 2.4f, cy + MathF.Sin(rad) * 2.4f, cx + MathF.Cos(rad) * 6.0f, cy + MathF.Sin(rad) * 6.0f, toothPaint);
            }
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

        using SKPaint glarePaint = new() { Color = new SKColor(255, 255, 255, 28), IsAntialias = true };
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