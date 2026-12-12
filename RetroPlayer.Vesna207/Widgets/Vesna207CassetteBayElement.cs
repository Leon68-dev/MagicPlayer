using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Core;
using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Vesna207.Widgets;

/// <summary>
/// Vesna-207 specific cassette bay door inheriting CassetteBayElement with aluminum outer wings, full-height black center bridge, and authentic window.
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

        // Molded horizontal grip bar near the top of the black insert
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

        // Embossed waffle reflector grid visible inside the empty Vesna-207 window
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
        using (SKPaint shellPaint = new() { Color = CassetteShellColor })
        {
            canvas.DrawRect(windowRect, shellPaint);
        }

        float stripH = MathF.Max(10.0f, windowRect.Height * 0.24f);
        float hubOffset = windowRect.Width * 0.25f;
        float spoolCenterY = windowRect.MidY + stripH * 0.24f;
        float maxTapeRadius = MathF.Min(windowRect.Width * 0.21f, windowRect.Height * 0.34f);
        float minHubRadius = MathF.Max(5.5f, maxTapeRadius * 0.42f);

        float progress = Math.Clamp(state.TapeProgress, 0.0f, 1.0f);
        float leftTapeRadius = minHubRadius + (maxTapeRadius - minHubRadius) * (1.0f - progress * 0.8f);
        float rightTapeRadius = minHubRadius + (maxTapeRadius - minHubRadius) * (0.2f + progress * 0.8f);

        RenderSpool(canvas, windowRect.MidX - hubOffset, spoolCenterY, minHubRadius, leftTapeRadius, state.ReelAngle);
        RenderSpool(canvas, windowRect.MidX + hubOffset, spoolCenterY, minHubRadius, rightTapeRadius, state.ReelAngle * 1.06f);

        SKRect tapeWindow = new(windowRect.MidX - hubOffset * 0.44f, spoolCenterY - minHubRadius * 0.62f, windowRect.MidX + hubOffset * 0.44f, spoolCenterY + minHubRadius * 0.62f);
        using (SKPaint tapeWindowBg = new() { Color = new SKColor(14, 15, 18), IsAntialias = true })
        {
            canvas.DrawRoundRect(tapeWindow, 2.0f, 2.0f, tapeWindowBg);
        }

        using (SKPaint tapeStrip = new() { Color = TapeColor, StrokeWidth = 2.5f })
        {
            canvas.DrawLine(tapeWindow.Left + 2.0f, tapeWindow.MidY, tapeWindow.Right - 2.0f, tapeWindow.MidY, tapeStrip);
        }

        SKRect labelStrip = new(windowRect.Left + 4.0f, windowRect.Top + 4.0f, windowRect.Right - 4.0f, windowRect.Top + 4.0f + stripH);
        using (SKPaint labelBg = new() { Color = new SKColor(226, 221, 206), IsAntialias = true })
        {
            canvas.DrawRoundRect(labelStrip, 1.5f, 1.5f, labelBg);
        }

        string caption = !string.IsNullOrWhiteSpace(state.CurrentTrackTitle) ? state.CurrentTrackTitle : EmptyText;
        SKFont labelFont = DeckFonts.GetSans(Math.Clamp(stripH * 0.56f, 6.2f, 9.0f), true);
        SKFontMetrics metrics = labelFont.Metrics;
        float baselineY = labelStrip.MidY - (metrics.Ascent + metrics.Descent) * 0.5f;

        canvas.Save();
        canvas.ClipRect(labelStrip);
        DeckFonts.DrawText(canvas, caption, labelStrip.Left + 4.0f, baselineY, labelFont, new SKColor(32, 34, 38), SKTextAlign.Left);
        canvas.Restore();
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

    private static void RenderSpool(SKCanvas canvas, float cx, float cy, float hubRadius, float tapeRadius, float angleDeg)
    {
        using (SKPaint tapePaint = new() { Color = new SKColor(58, 36, 22), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, tapeRadius, tapePaint);
        }

        using (SKPaint tapeRing = new() { Color = new SKColor(85, 56, 36, 90), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, (hubRadius + tapeRadius) * 0.5f, tapeRing);
        }

        using (SKPaint hubPaint = new() { Color = new SKColor(232, 232, 228), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, hubRadius, hubPaint);
        }

        float innerHole = hubRadius * 0.52f;
        using (SKPaint holePaint = new() { Color = new SKColor(22, 24, 28), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, innerHole, holePaint);
        }

        using SKPaint toothPaint = new() { Color = new SKColor(232, 232, 228), StrokeWidth = 1.5f, IsAntialias = true };
        for (int i = 0; i < 6; i++)
        {
            float rad = (angleDeg + i * 60.0f) * (MathF.PI / 180.0f);
            float cos = MathF.Cos(rad);
            float sin = MathF.Sin(rad);
            canvas.DrawLine(cx + cos * (innerHole * 0.42f), cy + sin * (innerHole * 0.42f), cx + cos * innerHole, cy + sin * innerHole, toothPaint);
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