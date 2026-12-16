using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Jupiter203.Widgets;

/// <summary>
/// Jupiter-203 reel-to-reel widget using TranslucentReelElementBase with Nota-sized 496px spools and ribbed turntable hubs.
/// </summary>
public class JupiterReelElement : TranslucentReelElementBase
{
    /// <summary>
    /// Renders the recessed Jupiter-203 turntable mat with concentric traction ribs and inner metallic collar.
    /// </summary>
    protected override void RenderTurntable(SKCanvas canvas, float cx, float cy, float turntableRadius, float angleDeg)
    {
        using (SKPaint pocketPaint = new() { Color = new SKColor(10, 11, 13), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, turntableRadius + 4.0f, pocketPaint);
        }

        using (SKPaint pocketRim = new() { Color = new SKColor(58, 62, 68), Style = SKPaintStyle.Stroke, StrokeWidth = 1.3f, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, turntableRadius + 4.0f, pocketRim);
        }

        using (SKShader matShader = SKShader.CreateRadialGradient(new SKPoint(cx - turntableRadius * 0.22f, cy - turntableRadius * 0.22f), turntableRadius * 1.15f, new[] { new SKColor(66, 70, 76), new SKColor(28, 30, 34), new SKColor(16, 17, 20) }, new[] { 0.0f, 0.55f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint matPaint = new() { Shader = matShader, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, turntableRadius, matPaint);
        }

        using (SKPaint groovePaint = new() { Color = new SKColor(12, 13, 16, 150), Style = SKPaintStyle.Stroke, StrokeWidth = 1.1f, IsAntialias = true })
        {
            for (float r = turntableRadius * 0.48f; r <= turntableRadius * 0.92f; r += 5.2f)
            {
                canvas.DrawCircle(cx, cy, r, groovePaint);
            }
        }

        float silverRingR = turntableRadius * 0.36f;
        using (SKPaint bossPaint = new() { Color = new SKColor(32, 34, 38), IsAntialias = true })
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
}