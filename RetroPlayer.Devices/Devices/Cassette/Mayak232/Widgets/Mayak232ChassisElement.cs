using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Devices.Devices.Cassette.Mayak232.Widgets;

/// <summary>
/// Authentic Mayak-232 front fascia chassis featuring charcoal matte finish, perimeter bevels, side end-caps, and low-profile feet.
/// </summary>
public class Mayak232ChassisElement : ChassisElement
{
    public float EndCapWidth { get; init; } = 28.0f;
    public SKColor EndCapColor { get; init; } = new SKColor(20, 21, 24);
    public SKColor FaceplateColor { get; init; } = new SKColor(34, 36, 40);

    /// <summary>
    /// Renders the soft drop shadow, bottom rubber feet, faceplate, left/right plastic end-caps, and outer chamfer.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        if (HasDropShadow)
        {
            RenderDropShadow(canvas);
        }

        if (HasRubberFeet)
        {
            RenderRubberFeet(canvas);
        }

        RenderFaceplate(canvas);
        RenderEndCaps(canvas);
        RenderBorderHighlight(canvas);
    }

    private void RenderDropShadow(SKCanvas canvas)
    {
        SKRect shadowRect = new(Bounds.Left + 4.0f, Bounds.Top + 6.0f, Bounds.Right + 4.0f, Bounds.Bottom + 12.0f);
        using SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 130), MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 8.0f), IsAntialias = true };
        canvas.DrawRoundRect(shadowRect, CornerRadius, CornerRadius, shadowPaint);
    }

    private void RenderRubberFeet(SKCanvas canvas)
    {
        float footW = 56.0f;
        float footH = 6.0f;
        float footInset = 70.0f;

        SKRect leftFoot = new(Bounds.Left + footInset, Bounds.Bottom - 1.0f, Bounds.Left + footInset + footW, Bounds.Bottom + footH);
        SKRect rightFoot = new(Bounds.Right - footInset - footW, Bounds.Bottom - 1.0f, Bounds.Right - footInset, Bounds.Bottom + footH);

        using SKPaint footPaint = new() { Color = new SKColor(16, 17, 19), IsAntialias = true };
        canvas.DrawRoundRect(leftFoot, 2.0f, 2.0f, footPaint);
        canvas.DrawRoundRect(rightFoot, 2.0f, 2.0f, footPaint);
    }

    private void RenderFaceplate(SKCanvas canvas)
    {
        SKColor top = ShiftColor(FaceplateColor, 8);
        SKColor bot = ShiftColor(FaceplateColor, -10);

        using (SKShader bgShader = SKShader.CreateLinearGradient(new SKPoint(Bounds.Left, Bounds.Top), new SKPoint(Bounds.Left, Bounds.Bottom), new[] { top, FaceplateColor, bot }, new[] { 0.0f, 0.45f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint bgPaint = new() { Shader = bgShader, IsAntialias = true })
        {
            canvas.DrawRoundRect(Bounds, CornerRadius, CornerRadius, bgPaint);
        }

        // Fine horizontal matte texture lines across the metal faceplate
        canvas.Save();
        using (SKRoundRect clip = new(Bounds, CornerRadius, CornerRadius))
        {
            canvas.ClipRoundRect(clip);
        }

        using (SKPaint streakPaint = new() { Color = new SKColor(255, 255, 255, 6), StrokeWidth = 1.0f })
        {
            for (float y = Bounds.Top + 2.0f; y < Bounds.Bottom; y += 3.0f)
            {
                canvas.DrawLine(Bounds.Left, y, Bounds.Right, y, streakPaint);
            }
        }

        canvas.Restore();
    }

    private void RenderEndCaps(SKCanvas canvas, float corner = 8.0f)
    {
        SKRect leftCap = new(Bounds.Left, Bounds.Top, Bounds.Left + EndCapWidth, Bounds.Bottom);
        SKRect rightCap = new(Bounds.Right - EndCapWidth, Bounds.Top, Bounds.Right, Bounds.Bottom);

        SKColor topCap = ShiftColor(EndCapColor, 12);
        SKColor botCap = ShiftColor(EndCapColor, -10);

        // Left vertical cap
        using (SKShader capShader = SKShader.CreateLinearGradient(new SKPoint(leftCap.Left, leftCap.Top), new SKPoint(leftCap.Right, leftCap.Top), new[] { topCap, EndCapColor, botCap }, SKShaderTileMode.Clamp))
        using (SKPaint capPaint = new() { Shader = capShader, IsAntialias = true })
        {
            canvas.Save();
            canvas.ClipRect(leftCap);
            canvas.DrawRoundRect(Bounds, corner, corner, capPaint);
            canvas.Restore();
        }

        // Right vertical cap
        using (SKShader capShader = SKShader.CreateLinearGradient(new SKPoint(rightCap.Left, rightCap.Top), new SKPoint(rightCap.Right, rightCap.Top), new[] { botCap, EndCapColor, topCap }, SKShaderTileMode.Clamp))
        using (SKPaint capPaint = new() { Shader = capShader, IsAntialias = true })
        {
            canvas.Save();
            canvas.ClipRect(rightCap);
            canvas.DrawRoundRect(Bounds, corner, corner, capPaint);
            canvas.Restore();
        }

        // Vertical dividing seam lines between the faceplate and end-caps
        using SKPaint seamDark = new() { Color = new SKColor(10, 11, 13), StrokeWidth = 1.4f };
        using SKPaint seamLight = new() { Color = new SKColor(65, 68, 76), StrokeWidth = 0.9f };

        canvas.DrawLine(leftCap.Right, Bounds.Top + 2.0f, leftCap.Right, Bounds.Bottom - 2.0f, seamDark);
        canvas.DrawLine(leftCap.Right + 1.0f, Bounds.Top + 2.0f, leftCap.Right + 1.0f, Bounds.Bottom - 2.0f, seamLight);

        canvas.DrawLine(rightCap.Left, Bounds.Top + 2.0f, rightCap.Left, Bounds.Bottom - 2.0f, seamDark);
        canvas.DrawLine(rightCap.Left - 1.0f, Bounds.Top + 2.0f, rightCap.Left - 1.0f, Bounds.Bottom - 2.0f, seamLight);
    }

    private void RenderBorderHighlight(SKCanvas canvas)
    {
        // Top lighting chamfer highlight
        using (SKPaint topHighlight = new() { Color = new SKColor(255, 255, 255, 45), StrokeWidth = 1.2f, IsAntialias = true })
        {
            canvas.DrawLine(Bounds.Left + CornerRadius, Bounds.Top + 1.0f, Bounds.Right - CornerRadius, Bounds.Top + 1.0f, topHighlight);
        }

        using (SKPaint rimPaint = new() { Color = BevelColor, Style = SKPaintStyle.Stroke, StrokeWidth = 1.2f, IsAntialias = true })
        {
            canvas.DrawRoundRect(Bounds, CornerRadius, CornerRadius, rimPaint);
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