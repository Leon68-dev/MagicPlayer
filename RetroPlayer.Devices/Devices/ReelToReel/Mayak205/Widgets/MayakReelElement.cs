using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Devices.Devices.ReelToReel.Mayak205.Widgets;

/// <summary>
/// Flange cutout style for Mayak-205 reels matching the two translucent spools in the reference photo.
/// </summary>
public enum MayakReelStyle
{
    ThreeSectorWindows,
    SixRoundHoles
}

/// <summary>
/// Mayak-205 reel-to-reel widget rendering bare ribbed turntables when empty and large translucent spools with tape ribbon when loaded.
/// </summary>
public class MayakReelElement : TranslucentReelElementBase
{
    public MayakReelStyle ReelStyle { get; init; } = MayakReelStyle.ThreeSectorWindows;

    /// <summary>
    /// Renders the ribbed Mayak-205 turntable with metallic ring and grooved rubber mat.
    /// </summary>
    protected override void RenderTurntable(SKCanvas canvas, float cx, float cy, float turntableRadius, float angleDeg)
    {
        using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 120), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy + 3.0f, turntableRadius + 3.0f, shadowPaint);
        }

        using (SKPaint outerRubber = new() { Color = new SKColor(32, 34, 38), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, turntableRadius, outerRubber);
        }

        using (SKPaint notchPaint = new() { Color = new SKColor(78, 82, 88, 165), StrokeWidth = 1.6f, IsAntialias = true })
        {
            float rIn = turntableRadius * 0.78f;
            float rOut = turntableRadius * 0.98f;
            for (int i = 0; i < 16; i++)
            {
                float rad = i * (360.0f / 16.0f) * (MathF.PI / 180.0f);
                canvas.DrawLine(cx + MathF.Cos(rad) * rIn, cy + MathF.Sin(rad) * rIn, cx + MathF.Cos(rad) * rOut, cy + MathF.Sin(rad) * rOut, notchPaint);
            }
        }

        float metalRingR = turntableRadius * 0.76f;
        using (SKPaint metalRing = new() { Color = new SKColor(210, 214, 220), Style = SKPaintStyle.Stroke, StrokeWidth = 3.2f, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, metalRingR, metalRing);
        }

        float matR = metalRingR - 3.0f;
        using (SKPaint matPaint = new() { Color = new SKColor(26, 28, 32), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, matR, matPaint);
        }

        using SKPaint groovePaint = new() { Color = new SKColor(52, 55, 62, 120), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true };
        for (float r = matR * 0.42f; r < matR - 4.0f; r += 5.5f)
        {
            canvas.DrawCircle(cx, cy, r, groovePaint);
        }
    }

    /// <summary>
    /// Renders the 3-prong metallic spindle lock visible when no reel is mounted.
    /// </summary>
    protected override void RenderEmptyTurntableOverlay(SKCanvas canvas, float cx, float cy, float turntableRadius, float angleDeg)
    {
        RenderSpindleLock(canvas, cx, cy, turntableRadius * 0.24f, angleDeg);
    }

    /// <summary>
    /// Renders either the 3-sector or 6-hole translucent flange over the wound tape pack.
    /// </summary>
    protected override void RenderLoadedFlange(SKCanvas canvas, float cx, float cy, float reelRadius, float hubRadius, float angleDeg)
    {
        if (ReelStyle == MayakReelStyle.SixRoundHoles)
        {
            RenderSixHoleFlange(canvas, cx, cy, reelRadius, hubRadius, angleDeg);
            return;
        }

        base.RenderLoadedFlange(canvas, cx, cy, reelRadius, hubRadius, angleDeg);
    }

    private void RenderSixHoleFlange(SKCanvas canvas, float cx, float cy, float reelRadius, float hubRadius, float angleDeg)
    {
        float holeOrbitR = (hubRadius + reelRadius) * 0.53f;
        float holeRadius = (reelRadius - hubRadius) * 0.25f;

        using SKPath discPath = new() { FillType = SKPathFillType.EvenOdd };
        discPath.AddCircle(cx, cy, reelRadius);

        for (int i = 0; i < 6; i++)
        {
            float rad = (angleDeg + i * 60.0f) * (MathF.PI / 180.0f);
            discPath.AddCircle(cx + MathF.Cos(rad) * holeOrbitR, cy + MathF.Sin(rad) * holeOrbitR, holeRadius);
        }

        DrawTranslucentFlange(canvas, discPath, cx, cy, reelRadius);
    }
}