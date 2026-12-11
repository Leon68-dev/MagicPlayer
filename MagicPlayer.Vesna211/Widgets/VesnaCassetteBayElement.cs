using MagicPlayer.Elements.Models;
using MagicPlayer.Elements.Rendering.Core;
using MagicPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace MagicPlayer.Vesna211.Widgets;

/// <summary>
/// Vesna-211 specific cassette bay door inheriting CassetteBayElement with brushed aluminum door, stepped bezel, and authentic empty mechanism view.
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
        using (SKShader plateShader = SKShader.CreateLinearGradient(new SKPoint(windowRect.Left, windowRect.Top), new SKPoint(windowRect.Left, windowRect.Bottom), new[] { new SKColor(164, 169, 176), new SKColor(134, 139, 147) }, SKShaderTileMode.Clamp))
        using (SKPaint platePaint = new() { Shader = plateShader })
        {
            canvas.DrawRect(windowRect, platePaint);
        }

        using (SKPaint brushPaint = new() { Color = new SKColor(255, 255, 255, 16), StrokeWidth = 1.0f })
        {
            for (float y = windowRect.Top + 1.5f; y < windowRect.Bottom; y += 2.5f)
            {
                canvas.DrawLine(windowRect.Left, y, windowRect.Right, y, brushPaint);
            }
        }

        // Subtle stamped steel guide cutout in the center like real Vesna-211 deck plate
        SKRect centerPlate = new(windowRect.Left + windowRect.Width * 0.22f, windowRect.Top + windowRect.Height * 0.18f, windowRect.Right - windowRect.Width * 0.22f, windowRect.Bottom - windowRect.Height * 0.18f);
        using (SKPaint recessPaint = new() { Color = new SKColor(92, 96, 104, 110), IsAntialias = true })
        {
            canvas.DrawRoundRect(centerPlate, 4.0f, 4.0f, recessPaint);
        }

        // Center dark circular flywheel/capstan opening seen inside the Vesna-211 window
        using (SKPaint capstanHole = new() { Color = new SKColor(42, 45, 50), IsAntialias = true })
        {
            canvas.DrawCircle(windowRect.MidX, windowRect.MidY, 7.5f, capstanHole);
        }

        using (SKPaint capstanPin = new() { Color = new SKColor(185, 190, 196), IsAntialias = true })
        {
            canvas.DrawCircle(windowRect.MidX, windowRect.MidY, 2.2f, capstanPin);
        }

        float hubOffset = windowRect.Width * 0.27f;
        RenderReelSpindle(canvas, windowRect.MidX - hubOffset, windowRect.MidY, reelAngle);
        RenderReelSpindle(canvas, windowRect.MidX + hubOffset, windowRect.MidY, reelAngle);

        // Dark top/bottom head-bridge recesses inside the compartment
        using SKPaint headShadow = new() { Color = new SKColor(22, 24, 28, 120) };
        canvas.DrawRect(windowRect.Left, windowRect.Top, windowRect.Width, 5.0f, headShadow);
        canvas.DrawRect(windowRect.Left, windowRect.Bottom - 5.0f, windowRect.Width, 5.0f, headShadow);
    }

    private void RenderLoadedCassette(SKCanvas canvas, SKRect windowRect, DeckRenderState state)
    {
        using (SKPaint shellPaint = new() { Color = CassetteShellColor })
        {
            canvas.DrawRect(windowRect, shellPaint);
        }

        float stripH = MathF.Max(10.0f, windowRect.Height * 0.24f);
        float hubOffset = windowRect.Width * 0.26f;
        float spoolCenterY = windowRect.MidY + stripH * 0.24f;
        float maxTapeRadius = MathF.Min(windowRect.Width * 0.21f, windowRect.Height * 0.34f);
        float minHubRadius = MathF.Max(6.0f, maxTapeRadius * 0.42f);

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

        SKRect labelStrip = new(windowRect.Left + 5.0f, windowRect.Top + 4.0f, windowRect.Right - 5.0f, windowRect.Top + 4.0f + stripH);
        using (SKPaint labelBg = new() { Color = new SKColor(226, 221, 206), IsAntialias = true })
        {
            canvas.DrawRoundRect(labelStrip, 1.5f, 1.5f, labelBg);
        }

        string caption = !string.IsNullOrWhiteSpace(state.CurrentTrackTitle) ? state.CurrentTrackTitle : EmptyText;
        SKFont labelFont = DeckFonts.GetSans(Math.Clamp(stripH * 0.58f, 6.5f, 9.5f), true);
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

        using SKPaint toothPaint = new() { Color = new SKColor(232, 232, 228), StrokeWidth = 1.6f, IsAntialias = true };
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