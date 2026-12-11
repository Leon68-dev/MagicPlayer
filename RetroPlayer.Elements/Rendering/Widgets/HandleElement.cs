using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using SkiaSharp;

namespace RetroPlayer.Elements.Rendering.Widgets;

/// <summary>
/// Carry handle widget with transparent inner cutout and optional metallic hinge mounts.
/// </summary>
public class HandleElement : DeckElementBase
{
    public bool IsBottomAttached { get; init; }
    public float ArmWidth { get; init; } = 15.0f;
    public float BarThickness { get; init; } = 16.0f;
    public float CornerRadius { get; init; } = 6.0f;
    public bool HasGripRibs { get; init; } = true;
    public bool HasMetallicMounts { get; init; } = true;

    public SKColor HandleColor { get; init; } = new SKColor(28, 30, 34);
    public SKColor MountColor { get; init; } = new SKColor(155, 160, 168);

    /// <summary>
    /// Returns true only on the solid handle arms and crossbar, keeping the inner hole click-through.
    /// </summary>
    public override bool HitTest(SKPoint point)
    {
        if (!Bounds.Contains(point))
        {
            return false;
        }

        SKRect barRect = GetBarRect();
        SKRect leftArm = new(Bounds.Left, Bounds.Top, Bounds.Left + ArmWidth, Bounds.Bottom);
        SKRect rightArm = new(Bounds.Right - ArmWidth, Bounds.Top, Bounds.Right, Bounds.Bottom);
        return barRect.Contains(point) || leftArm.Contains(point) || rightArm.Contains(point);
    }

    /// <summary>
    /// Renders the U-shaped handle frame, grip ribs, and hinge mounts.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        SKRect leftArm = new(Bounds.Left, Bounds.Top, Bounds.Left + ArmWidth, Bounds.Bottom);
        SKRect rightArm = new(Bounds.Right - ArmWidth, Bounds.Top, Bounds.Right, Bounds.Bottom);
        SKRect barRect = GetBarRect();

        using (SKShader armShader = SKShader.CreateLinearGradient(new SKPoint(leftArm.Left, leftArm.Top), new SKPoint(leftArm.Right, leftArm.Top), new[] { ShiftColor(HandleColor, 18), ShiftColor(HandleColor, -14) }, SKShaderTileMode.Clamp))
        using (SKPaint armPaint = new() { Shader = armShader, IsAntialias = true })
        {
            canvas.DrawRoundRect(leftArm, 4.0f, 4.0f, armPaint);
            canvas.DrawRoundRect(rightArm, 4.0f, 4.0f, armPaint);
        }

        using (SKShader barShader = SKShader.CreateLinearGradient(new SKPoint(barRect.Left, barRect.Top), new SKPoint(barRect.Left, barRect.Bottom), new[] { ShiftColor(HandleColor, 24), ShiftColor(HandleColor, -18) }, SKShaderTileMode.Clamp))
        using (SKPaint barPaint = new() { Shader = barShader, IsAntialias = true })
        {
            canvas.DrawRoundRect(barRect, CornerRadius, CornerRadius, barPaint);
        }

        using (SKPaint edgePaint = new() { Color = new SKColor(110, 114, 122, 130), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true })
        {
            canvas.DrawRoundRect(barRect, CornerRadius, CornerRadius, edgePaint);
        }

        if (HasGripRibs)
        {
            RenderGripRibs(canvas, barRect);
        }

        if (HasMetallicMounts)
        {
            RenderMounts(canvas);
        }
    }

    private SKRect GetBarRect()
    {
        if (IsBottomAttached)
        {
            return new SKRect(Bounds.Left, Bounds.Bottom - BarThickness, Bounds.Right, Bounds.Bottom);
        }

        return new SKRect(Bounds.Left, Bounds.Top, Bounds.Right, Bounds.Top + BarThickness);
    }

    private void RenderGripRibs(SKCanvas canvas, SKRect barRect)
    {
        float gripWidth = MathF.Min(barRect.Width * 0.42f, 180.0f);
        float startX = barRect.MidX - gripWidth * 0.5f;
        float endX = barRect.MidX + gripWidth * 0.5f;

        using SKPaint darkRib = new() { Color = new SKColor(0, 0, 0, 100), StrokeWidth = 1.2f };
        using SKPaint lightRib = new() { Color = new SKColor(255, 255, 255, 25), StrokeWidth = 1.0f };

        for (float y = barRect.Top + 4.0f; y < barRect.Bottom - 3.0f; y += 3.5f)
        {
            canvas.DrawLine(startX, y, endX, y, darkRib);
            canvas.DrawLine(startX, y + 1.0f, endX, y + 1.0f, lightRib);
        }
    }

    private void RenderMounts(SKCanvas canvas)
    {
        float mountY = IsBottomAttached ? Bounds.Top + 3.0f : Bounds.Bottom - 7.0f;
        SKRect leftMount = new(Bounds.Left - 2.0f, mountY, Bounds.Left + ArmWidth + 2.0f, mountY + 5.0f);
        SKRect rightMount = new(Bounds.Right - ArmWidth - 2.0f, mountY, Bounds.Right + 2.0f, mountY + 5.0f);

        using SKPaint mountPaint = new() { Color = MountColor, IsAntialias = true };
        canvas.DrawRoundRect(leftMount, 1.5f, 1.5f, mountPaint);
        canvas.DrawRoundRect(rightMount, 1.5f, 1.5f, mountPaint);
    }

    private static SKColor ShiftColor(SKColor color, int delta)
    {
        byte r = (byte)Math.Clamp(color.Red + delta, 0, 255);
        byte g = (byte)Math.Clamp(color.Green + delta, 0, 255);
        byte b = (byte)Math.Clamp(color.Blue + delta, 0, 255);
        return new SKColor(r, g, b, color.Alpha);
    }
}