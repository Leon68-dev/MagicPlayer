using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Devices.Devices.ReelToReel.Jupiter106.Widgets;

/// <summary>
/// Jupiter MK-106S dark metallic graphite three-tier cabinet with side trim, top bezel, bottom feet, and recessed seams.
/// </summary>
public class Jupiter106ChassisElement : ChassisElement
{
    public float SideTrimWidth { get; init; } = 14.0f;
    public float MiddleTierTopY { get; init; } = 574.0f;
    public float LowerTierTopY { get; init; } = 794.0f;
    public SKColor SideTrimColor { get; init; } = new SKColor(62, 63, 62);
    public SKColor TopCapColor { get; init; } = new SKColor(34, 36, 38);

    /// <summary>
    /// Performs hit-testing across the main cabinet, top bezel cap, and bottom rubber feet.
    /// </summary>
    public override bool HitTest(SKPoint point)
    {
        if (Bounds.Contains(point) || GetTopCapRect().Contains(point))
        {
            return true;
        }

        return GetLeftFootRect().Contains(point) || GetRightFootRect().Contains(point);
    }

    /// <summary>
    /// Renders the cabinet shadow, bottom feet, top cap, metallic side rails, three-tier front panel, screws, and recessed pockets.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        if (HasDropShadow)
        {
            RenderCabinetShadow(canvas);
        }

        RenderBottomFeet(canvas);
        RenderTopCap(canvas);
        RenderSideRails(canvas);

        SKRect faceRect = GetFrontFaceRect();
        RenderMetallicFrontPanel(canvas, faceRect);
        RenderTierSeams(canvas, faceRect);
        RenderUpperDeckHardware(canvas, faceRect);
        RenderLowerCornerRivets(canvas, faceRect);
    }

    private SKRect GetFrontFaceRect() => new(Bounds.Left + SideTrimWidth, Bounds.Top, Bounds.Right - SideTrimWidth, Bounds.Bottom);

    private SKRect GetTopCapRect() => new(Bounds.Left + 4.0f, Bounds.Top - 10.0f, Bounds.Right - 4.0f, Bounds.Top + 2.0f);

    private SKRect GetLeftFootRect() => new(Bounds.Left + 44.0f, Bounds.Bottom - 2.0f, Bounds.Left + 124.0f, Bounds.Bottom + 18.0f);

    private SKRect GetRightFootRect() => new(Bounds.Right - 124.0f, Bounds.Bottom - 2.0f, Bounds.Right - 44.0f, Bounds.Bottom + 18.0f);

    private void RenderCabinetShadow(SKCanvas canvas)
    {
        SKRect shadowRect = new(Bounds.Left + 4.0f, Bounds.Top + 6.0f, Bounds.Right + 8.0f, Bounds.Bottom + 16.0f);
        using SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 125), MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 9.0f), IsAntialias = true };
        canvas.DrawRoundRect(shadowRect, 6.0f, 6.0f, shadowPaint);
    }

    private void RenderBottomFeet(SKCanvas canvas)
    {
        DrawRubberFoot(canvas, GetLeftFootRect());
        DrawRubberFoot(canvas, GetRightFootRect());
    }

    private static void DrawRubberFoot(SKCanvas canvas, SKRect rect)
    {
        using (SKShader shader = SKShader.CreateLinearGradient(new SKPoint(rect.Left, rect.Top), new SKPoint(rect.Left, rect.Bottom), new[] { new SKColor(34, 35, 38), new SKColor(12, 13, 15) }, SKShaderTileMode.Clamp))
        using (SKPaint paint = new() { Shader = shader, IsAntialias = true })
        {
            canvas.DrawRoundRect(rect, 3.0f, 3.0f, paint);
        }

        using SKPaint edge = new() { Color = new SKColor(78, 80, 84, 110), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true };
        canvas.DrawRoundRect(rect, 3.0f, 3.0f, edge);
    }

    private void RenderTopCap(SKCanvas canvas)
    {
        SKRect cap = GetTopCapRect();
        using (SKShader shader = SKShader.CreateLinearGradient(new SKPoint(cap.Left, cap.Top), new SKPoint(cap.Left, cap.Bottom), new[] { ShiftColor(TopCapColor, 26), TopCapColor, ShiftColor(TopCapColor, -10) }, new[] { 0.0f, 0.4f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint paint = new() { Shader = shader, IsAntialias = true })
        {
            canvas.DrawRoundRect(cap, 2.0f, 2.0f, paint);
        }

        using SKPaint edgeLine = new() { Color = new SKColor(120, 122, 126, 130), StrokeWidth = 1.0f };
        canvas.DrawLine(cap.Left + 2.0f, cap.Top + 1.0f, cap.Right - 2.0f, cap.Top + 1.0f, edgeLine);
    }

    private void RenderSideRails(SKCanvas canvas)
    {
        SKRect leftRail = new(Bounds.Left, Bounds.Top, Bounds.Left + SideTrimWidth, Bounds.Bottom);
        SKRect rightRail = new(Bounds.Right - SideTrimWidth, Bounds.Top, Bounds.Right, Bounds.Bottom);

        DrawSideRail(canvas, leftRail, isLeft: true);
        DrawSideRail(canvas, rightRail, isLeft: false);
    }

    private void DrawSideRail(SKCanvas canvas, SKRect rect, bool isLeft)
    {
        SKColor outer = ShiftColor(SideTrimColor, 22);
        SKColor inner = ShiftColor(SideTrimColor, -18);
        SKColor[] colors = isLeft ? new[] { outer, SideTrimColor, inner } : new[] { inner, SideTrimColor, outer };

        using (SKShader shader = SKShader.CreateLinearGradient(new SKPoint(rect.Left, rect.Top), new SKPoint(rect.Right, rect.Top), colors, new[] { 0.0f, 0.45f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint paint = new() { Shader = shader, IsAntialias = true })
        {
            canvas.DrawRect(rect, paint);
        }

        using SKPaint border = new() { Color = new SKColor(20, 21, 22, 175), Style = SKPaintStyle.Stroke, StrokeWidth = 1.2f };
        canvas.DrawRect(rect, border);

        float hiX = isLeft ? rect.Left + 1.5f : rect.Right - 1.5f;
        using SKPaint bevel = new() { Color = new SKColor(165, 168, 170, 95), StrokeWidth = 1.1f };
        canvas.DrawLine(hiX, rect.Top + 2.0f, hiX, rect.Bottom - 2.0f, bevel);
    }

    private void RenderMetallicFrontPanel(SKCanvas canvas, SKRect faceRect)
    {
        using (SKShader bodyShader = SKShader.CreateLinearGradient(new SKPoint(faceRect.MidX, faceRect.Top), new SKPoint(faceRect.MidX, faceRect.Bottom), new[] { ShiftColor(BodyColor, 10), BodyColor, ShiftColor(BodyColor, -10) }, new[] { 0.0f, 0.50f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint bodyPaint = new() { Shader = bodyShader, IsAntialias = true })
        {
            canvas.DrawRoundRect(faceRect, CornerRadius, CornerRadius, bodyPaint);
        }

        // Subtle metallic hammer-tone horizontal micro-texture
        canvas.Save();
        using (SKRoundRect clip = new(faceRect, CornerRadius, CornerRadius))
        {
            canvas.ClipRoundRect(clip);
        }

        using (SKPaint darkLine = new() { Color = new SKColor(0, 0, 0, 10), StrokeWidth = 1.0f })
        using (SKPaint lightLine = new() { Color = new SKColor(255, 255, 255, 7), StrokeWidth = 1.0f })
        {
            for (float y = faceRect.Top + 2.0f; y < faceRect.Bottom; y += 3.0f)
            {
                canvas.DrawLine(faceRect.Left, y, faceRect.Right, y, ((int)y % 2 == 0) ? lightLine : darkLine);
            }
        }
        canvas.Restore();

        using SKPaint rimPaint = new() { Color = new SKColor(24, 25, 26, 200), Style = SKPaintStyle.Stroke, StrokeWidth = 1.6f, IsAntialias = true };
        canvas.DrawRoundRect(faceRect, CornerRadius, CornerRadius, rimPaint);

        using SKPaint innerHighlight = new() { Color = BevelColor, Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true };
        canvas.DrawRoundRect(new SKRect(faceRect.Left + 1.5f, faceRect.Top + 1.5f, faceRect.Right - 1.5f, faceRect.Bottom - 1.5f), CornerRadius, CornerRadius, innerHighlight);
    }

    private void RenderTierSeams(SKCanvas canvas, SKRect faceRect)
    {
        using SKPaint seamShadow = new() { Color = new SKColor(18, 19, 20), StrokeWidth = 3.2f };
        using SKPaint seamHighlight = new() { Color = new SKColor(128, 130, 130, 145), StrokeWidth = 1.2f };

        canvas.DrawLine(faceRect.Left + 1.0f, MiddleTierTopY, faceRect.Right - 1.0f, MiddleTierTopY, seamShadow);
        canvas.DrawLine(faceRect.Left + 1.0f, MiddleTierTopY + 2.4f, faceRect.Right - 1.0f, MiddleTierTopY + 2.4f, seamHighlight);

        canvas.DrawLine(faceRect.Left + 1.0f, LowerTierTopY, faceRect.Right - 1.0f, LowerTierTopY, seamShadow);
        canvas.DrawLine(faceRect.Left + 1.0f, LowerTierTopY + 2.4f, faceRect.Right - 1.0f, LowerTierTopY + 2.4f, seamHighlight);

        // Recessed upper edge bezel above the reels
        using SKPaint topBezelShadow = new() { Color = new SKColor(26, 27, 28, 180), StrokeWidth = 2.0f };
        canvas.DrawLine(faceRect.Left + 4.0f, faceRect.Top + 14.0f, faceRect.Right - 4.0f, faceRect.Top + 14.0f, topBezelShadow);
    }

    private static void RenderUpperDeckHardware(SKCanvas canvas, SKRect faceRect)
    {
        // Recessed counter pocket centered at the top
        SKRect counterPocket = new(faceRect.MidX - 88.0f, faceRect.Top + 20.0f, faceRect.MidX + 78.0f, faceRect.Top + 57.0f);
        using (SKPaint pocketFill = new() { Color = new SKColor(24, 25, 27), IsAntialias = true })
        {
            canvas.DrawRoundRect(counterPocket, 3.0f, 3.0f, pocketFill);
        }

        using (SKPaint pocketRim = new() { Color = new SKColor(125, 128, 130, 140), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true })
        {
            canvas.DrawRoundRect(counterPocket, 3.0f, 3.0f, pocketRim);
        }

        // Central dark pin/stud between the reels above the head block
        SKPoint centerStud = new(faceRect.MidX, 456.0f);
        using (SKPaint studWell = new() { Color = new SKColor(18, 19, 20), IsAntialias = true })
        {
            canvas.DrawCircle(centerStud, 9.5f, studWell);
        }

        using (SKShader studShader = SKShader.CreateRadialGradient(new SKPoint(centerStud.X - 2.0f, centerStud.Y - 2.0f), 9.0f, new[] { new SKColor(68, 70, 74), new SKColor(20, 22, 24) }, SKShaderTileMode.Clamp))
        using (SKPaint studPaint = new() { Shader = studShader, IsAntialias = true })
        {
            canvas.DrawCircle(centerStud, 7.5f, studPaint);
        }
    }

    private static void RenderLowerCornerRivets(SKCanvas canvas, SKRect faceRect)
    {
        SKPoint[] rivets =
        {
            new(faceRect.Left + 18.0f, faceRect.Bottom - 20.0f),
            new(faceRect.Right - 18.0f, faceRect.Bottom - 20.0f)
        };

        using SKPaint outerPaint = new() { Color = new SKColor(28, 30, 32), IsAntialias = true };
        using SKPaint innerPaint = new() { Color = new SKColor(82, 84, 88), IsAntialias = true };

        foreach (SKPoint p in rivets)
        {
            canvas.DrawCircle(p, 7.0f, outerPaint);
            canvas.DrawCircle(p, 5.0f, innerPaint);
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