using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Devices.Devices.ReelToReel.Jupiter106.Widgets;

/// <summary>
/// Jupiter MK-106S reel-to-reel widget with 3-window translucent spools, ribbed turntables, and tension-roller tape routing.
/// </summary>
public class Jupiter106ReelElement : TranslucentReelElementBase
{
    public bool UseTensionRoller { get; init; }
    public SKPoint TensionRollerPoint { get; init; } = new SKPoint(330.0f, 634.0f);

    /// <summary>
    /// Renders the recessed MK-106S turntable mat with concentric traction ribs and inner metallic collar.
    /// </summary>
    protected override void RenderTurntable(SKCanvas canvas, float cx, float cy, float turntableRadius, float angleDeg)
    {
        using (SKPaint pocketPaint = new() { Color = new SKColor(20, 21, 23), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, turntableRadius + 4.0f, pocketPaint);
        }

        using (SKPaint pocketRim = new() { Color = new SKColor(112, 115, 118), Style = SKPaintStyle.Stroke, StrokeWidth = 1.2f, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, turntableRadius + 4.0f, pocketRim);
        }

        using (SKShader matShader = SKShader.CreateRadialGradient(new SKPoint(cx - turntableRadius * 0.22f, cy - turntableRadius * 0.22f), turntableRadius * 1.15f, new[] { new SKColor(76, 78, 82), new SKColor(34, 35, 38), new SKColor(20, 21, 24) }, new[] { 0.0f, 0.55f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint matPaint = new() { Shader = matShader, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, turntableRadius, matPaint);
        }

        using (SKPaint groovePaint = new() { Color = new SKColor(14, 15, 18, 155), Style = SKPaintStyle.Stroke, StrokeWidth = 1.1f, IsAntialias = true })
        {
            for (float r = turntableRadius * 0.48f; r <= turntableRadius * 0.92f; r += 5.2f)
            {
                canvas.DrawCircle(cx, cy, r, groovePaint);
            }
        }

        float silverRingR = turntableRadius * 0.36f;
        using (SKPaint bossPaint = new() { Color = new SKColor(36, 38, 42), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, silverRingR, bossPaint);
        }

        using SKPaint chromeRing = new() { Color = new SKColor(216, 220, 226), Style = SKPaintStyle.Stroke, StrokeWidth = 2.6f, IsAntialias = true };
        canvas.DrawCircle(cx, cy, silverRingR, chromeRing);
    }

    /// <summary>
    /// Renders the 3-prong chrome spindle lock visible when no reel is mounted.
    /// </summary>
    protected override void RenderEmptyTurntableOverlay(SKCanvas canvas, float cx, float cy, float turntableRadius, float angleDeg)
    {
        RenderSpindleLock(canvas, cx, cy, turntableRadius * 0.26f, angleDeg);
    }

    /// <summary>
    /// Renders the external magnetic tape path routed around the left tension roller or to the right-side tangent of the take-up reel.
    /// </summary>
    protected override void RenderTapeRibbon(SKCanvas canvas, float cx, float cy, float tapeRadius)
    {
        using SKPaint ribbonShadow = new() { Color = new SKColor(0, 0, 0, 95), Style = SKPaintStyle.Stroke, StrokeWidth = 3.6f, StrokeJoin = SKStrokeJoin.Round, IsAntialias = true };
        using SKPaint ribbonPaint = new() { Color = new SKColor(92, 54, 32), Style = SKPaintStyle.Stroke, StrokeWidth = 2.4f, StrokeJoin = SKStrokeJoin.Round, IsAntialias = true };

        if (!IsTakeUpReel && UseTensionRoller)
        {
            float exitX = cx - tapeRadius * 0.56f;
            float exitY = cy + tapeRadius * 0.82f;

            using SKPath shadowPath = new();
            shadowPath.MoveTo(exitX, exitY + 1.5f);
            shadowPath.LineTo(TensionRollerPoint.X, TensionRollerPoint.Y + 1.5f);
            shadowPath.LineTo(TapeGuidePoint.X, TapeGuidePoint.Y + 1.5f);
            canvas.DrawPath(shadowPath, ribbonShadow);

            using SKPath tapePath = new();
            tapePath.MoveTo(exitX, exitY);
            tapePath.LineTo(TensionRollerPoint.X, TensionRollerPoint.Y);
            tapePath.LineTo(TapeGuidePoint.X, TapeGuidePoint.Y);
            canvas.DrawPath(tapePath, ribbonPaint);
            return;
        }

        float takeUpExitX = cx + tapeRadius * 0.62f;
        float takeUpExitY = cy + tapeRadius * 0.78f;
        canvas.DrawLine(takeUpExitX, takeUpExitY + 1.5f, TapeGuidePoint.X, TapeGuidePoint.Y + 1.5f, ribbonShadow);
        canvas.DrawLine(takeUpExitX, takeUpExitY, TapeGuidePoint.X, TapeGuidePoint.Y, ribbonPaint);
    }

}