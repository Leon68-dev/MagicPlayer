using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Astra11013D.Widgets;

/// <summary>
/// Astra-110-1 reel-to-reel widget with ribbed dark turntables, shared translucent spools, and tension-roller tape routing.
/// </summary>
public class Astra110ReelElement : TranslucentReelElementBase
{
    public bool UseTensionRoller { get; init; }
    public SKPoint TensionRollerPoint { get; init; } = new SKPoint(232.0f, 524.0f);

    /// <summary>
    /// Renders the recessed Astra-110-1 turntable mat with chrome outer bezel and concentric friction rings.
    /// </summary>
    protected override void RenderTurntable(SKCanvas canvas, float cx, float cy, float turntableRadius, float angleDeg)
    {
        using (SKPaint pocketWell = new() { Color = new SKColor(18, 19, 21), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, turntableRadius + 5.0f, pocketWell);
        }

        using (SKShader outerBevel = SKShader.CreateLinearGradient(new SKPoint(cx - turntableRadius, cy - turntableRadius), new SKPoint(cx + turntableRadius, cy + turntableRadius), new[] { new SKColor(225, 228, 232), new SKColor(82, 86, 92), new SKColor(196, 200, 206) }, new[] { 0.0f, 0.5f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint bevelPaint = new() { Shader = outerBevel, Style = SKPaintStyle.Stroke, StrokeWidth = 3.0f, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, turntableRadius + 3.5f, bevelPaint);
        }

        using (SKShader matShader = SKShader.CreateRadialGradient(new SKPoint(cx - turntableRadius * 0.2f, cy - turntableRadius * 0.2f), turntableRadius * 1.1f, new[] { new SKColor(58, 60, 64), new SKColor(26, 27, 30), new SKColor(16, 17, 19) }, new[] { 0.0f, 0.6f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint matPaint = new() { Shader = matShader, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, turntableRadius, matPaint);
        }

        using (SKPaint groovePaint = new() { Color = new SKColor(10, 11, 13, 165), Style = SKPaintStyle.Stroke, StrokeWidth = 1.1f, IsAntialias = true })
        {
            for (float r = turntableRadius * 0.44f; r <= turntableRadius * 0.90f; r += 5.5f)
            {
                canvas.DrawCircle(cx, cy, r, groovePaint);
            }
        }

        float innerCollarR = turntableRadius * 0.36f;
        using (SKPaint innerWell = new() { Color = new SKColor(32, 34, 38), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, innerCollarR, innerWell);
        }

        using SKPaint collarRim = new() { Color = new SKColor(152, 156, 162, 150), Style = SKPaintStyle.Stroke, StrokeWidth = 1.8f, IsAntialias = true };
        canvas.DrawCircle(cx, cy, innerCollarR, collarRim);
    }

    /// <summary>
    /// Renders the 3-prong spindle lock visible when no reel is mounted.
    /// </summary>
    protected override void RenderEmptyTurntableOverlay(SKCanvas canvas, float cx, float cy, float turntableRadius, float angleDeg)
    {
        RenderSpindleLock(canvas, cx, cy, turntableRadius * 0.27f, angleDeg);
    }

    /// <summary>
    /// Renders the magnetic tape entering the head block from the left tension roller and exiting to the right take-up reel.
    /// </summary>
    protected override void RenderTapeRibbon(SKCanvas canvas, float cx, float cy, float tapeRadius)
    {
        using SKPaint ribbonShadow = new() { Color = new SKColor(0, 0, 0, 95), Style = SKPaintStyle.Stroke, StrokeWidth = 3.6f, StrokeJoin = SKStrokeJoin.Round, IsAntialias = true };
        using SKPaint ribbonPaint = new() { Color = new SKColor(88, 52, 30), Style = SKPaintStyle.Stroke, StrokeWidth = 2.4f, StrokeJoin = SKStrokeJoin.Round, IsAntialias = true };

        if (!IsTakeUpReel && UseTensionRoller)
        {
            float exitX = cx - tapeRadius * 0.85f;
            float exitY = cy + tapeRadius * 0.52f;

            using SKPath shadowPath = new();
            shadowPath.MoveTo(exitX, exitY + 1.5f);
            shadowPath.LineTo(TensionRollerPoint.X - 6.0f, TensionRollerPoint.Y + 8.0f);
            shadowPath.LineTo(TensionRollerPoint.X + 4.0f, TensionRollerPoint.Y + 9.0f);
            shadowPath.LineTo(TapeGuidePoint.X, TapeGuidePoint.Y + 1.5f);
            canvas.DrawPath(shadowPath, ribbonShadow);

            using SKPath tapePath = new();
            tapePath.MoveTo(exitX, exitY);
            tapePath.LineTo(TensionRollerPoint.X - 6.0f, TensionRollerPoint.Y + 6.5f);
            tapePath.LineTo(TensionRollerPoint.X + 4.0f, TensionRollerPoint.Y + 7.5f);
            tapePath.LineTo(TapeGuidePoint.X, TapeGuidePoint.Y);
            canvas.DrawPath(tapePath, ribbonPaint);
            return;
        }

        float takeUpExitX = cx + tapeRadius * 0.68f;
        float takeUpExitY = cy + tapeRadius * 0.72f;
        canvas.DrawLine(takeUpExitX, takeUpExitY + 1.5f, TapeGuidePoint.X, TapeGuidePoint.Y + 1.5f, ribbonShadow);
        canvas.DrawLine(takeUpExitX, takeUpExitY, TapeGuidePoint.X, TapeGuidePoint.Y, ribbonPaint);
    }

    internal bool IsMountedIn3D { get; set; }

    /// <summary>
    /// Cycles the shared reel flange style on left-click when a 3D reel is mounted.
    /// </summary>
    public override bool OnPointerUp(SKPoint point, bool isRightButton)
    {
        if (IsPressed && CycleStyleOnClick && IsMountedIn3D && ReelState is not null && !isRightButton && HitTest(point))
        {
            IsPressed = false;
            ReelState.CycleNext();
            return true;
        }

        return base.OnPointerUp(point, isRightButton);
    }

}