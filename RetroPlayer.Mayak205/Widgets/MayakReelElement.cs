using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Mayak205.Widgets;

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
public class MayakReelElement : ReelToReelElement
{
    public MayakReelStyle ReelStyle { get; init; } = MayakReelStyle.ThreeSectorWindows;
    public float TurntableRadius { get; init; } = 122.0f;
    public SKPoint TapeGuidePoint { get; init; } = new SKPoint(510.0f, 470.0f);
    public bool ShowTapeRibbon { get; init; } = true;

    /// <summary>
    /// Renders the bare turntable when idle, or the tape ribbon, tape pack, translucent windowed flange, and center lock when a track is loaded.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        float cx = Bounds.MidX;
        float cy = Bounds.MidY;
        float reelRadius = MathF.Min(Bounds.Width, Bounds.Height) * 0.5f;
        float turntableR = MathF.Min(TurntableRadius, reelRadius * 0.62f);

        RenderMayakTurntable(canvas, cx, cy, turntableR);

        if (!state.HasTrack)
        {
            RenderSpindleLock(canvas, cx, cy, turntableR * 0.24f, state.ReelAngle);
            if (IsHovered)
            {
                using SKPaint hoverPaint = new() { Color = AccentColor.WithAlpha(180), Style = SKPaintStyle.Stroke, StrokeWidth = 2.0f, IsAntialias = true };
                canvas.DrawCircle(cx, cy, turntableR + 2.0f, hoverPaint);
            }
            return;
        }

        float hubRadius = reelRadius * 0.26f;
        float progress = Math.Clamp(state.TapeProgress, 0.0f, 1.0f);
        float fillRatio = IsTakeUpReel ? (0.36f + progress * 0.52f) : (0.88f - progress * 0.52f);
        float tapeRadius = reelRadius * fillRatio;

        if (ShowTapeRibbon)
        {
            RenderTapeRibbon(canvas, cx, cy, tapeRadius);
        }

        if (ShowTapePack)
        {
            RenderTapePack(canvas, cx, cy, hubRadius, tapeRadius);
        }

        float angleDeg = IsTakeUpReel ? state.ReelAngle * 1.04f : state.ReelAngle;

        if (ReelStyle == MayakReelStyle.SixRoundHoles)
        {
            RenderSixHoleFlange(canvas, cx, cy, reelRadius, hubRadius, angleDeg);
        }
        else
        {
            RenderThreeWindowFlange(canvas, cx, cy, reelRadius, hubRadius, angleDeg);
        }

        RenderClearHubRing(canvas, cx, cy, hubRadius);
        RenderSpindleLock(canvas, cx, cy, hubRadius * 0.44f, angleDeg);

        if (IsHovered)
        {
            using SKPaint hoverPaint = new() { Color = AccentColor.WithAlpha(180), Style = SKPaintStyle.Stroke, StrokeWidth = 2.0f, IsAntialias = true };
            canvas.DrawCircle(cx, cy, reelRadius - 1.5f, hoverPaint);
        }
    }

    private static void RenderMayakTurntable(SKCanvas canvas, float cx, float cy, float radius)
    {
        using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 120), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy + 3.0f, radius + 3.0f, shadowPaint);
        }

        using (SKPaint outerRubber = new() { Color = new SKColor(32, 34, 38), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, radius, outerRubber);
        }

        using (SKPaint notchPaint = new() { Color = new SKColor(78, 82, 88, 165), StrokeWidth = 1.6f, IsAntialias = true })
        {
            float rIn = radius * 0.78f;
            float rOut = radius * 0.98f;
            for (int i = 0; i < 16; i++)
            {
                float rad = i * (360.0f / 16.0f) * (MathF.PI / 180.0f);
                canvas.DrawLine(cx + MathF.Cos(rad) * rIn, cy + MathF.Sin(rad) * rIn, cx + MathF.Cos(rad) * rOut, cy + MathF.Sin(rad) * rOut, notchPaint);
            }
        }

        float metalRingR = radius * 0.76f;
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

    private void RenderTapeRibbon(SKCanvas canvas, float cx, float cy, float tapeRadius)
    {
        float sideSign = IsTakeUpReel ? 1.0f : -1.0f;
        float exitX = cx + sideSign * tapeRadius * 0.74f;
        float exitY = cy + tapeRadius * 0.67f;

        using SKPaint ribbonShadow = new() { Color = new SKColor(0, 0, 0, 95), StrokeWidth = 3.8f, IsAntialias = true };
        canvas.DrawLine(exitX, exitY + 1.5f, TapeGuidePoint.X, TapeGuidePoint.Y + 1.5f, ribbonShadow);

        using SKPaint ribbonPaint = new() { Color = new SKColor(82, 48, 28), StrokeWidth = 2.6f, IsAntialias = true };
        canvas.DrawLine(exitX, exitY, TapeGuidePoint.X, TapeGuidePoint.Y, ribbonPaint);
    }

    private void RenderTapePack(SKCanvas canvas, float cx, float cy, float hubRadius, float tapeRadius)
    {
        using (SKPaint tapePaint = new() { Color = TapeColor, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, tapeRadius, tapePaint);
        }

        using SKPaint ringPaint = new() { Color = new SKColor(96, 66, 42, 75), Style = SKPaintStyle.Stroke, StrokeWidth = 1.1f, IsAntialias = true };
        for (float r = hubRadius + 10.0f; r < tapeRadius - 4.0f; r += 8.0f)
        {
            canvas.DrawCircle(cx, cy, r, ringPaint);
        }
    }

    private void RenderThreeWindowFlange(SKCanvas canvas, float cx, float cy, float reelRadius, float hubRadius, float angleDeg)
    {
        float innerWindowR = hubRadius + 10.0f;
        float outerWindowR = reelRadius - MathF.Max(16.0f, reelRadius * 0.11f);
        const float sectorStep = 120.0f;
        const float windowSweep = 66.0f;

        using SKPath discPath = new() { FillType = SKPathFillType.EvenOdd };
        discPath.AddCircle(cx, cy, reelRadius);

        SKRect outerArcRect = new(cx - outerWindowR, cy - outerWindowR, cx + outerWindowR, cy + outerWindowR);
        SKRect innerArcRect = new(cx - innerWindowR, cy - innerWindowR, cx + innerWindowR, cy + innerWindowR);

        for (int i = 0; i < 3; i++)
        {
            float startDeg = angleDeg + i * sectorStep;
            float endDeg = startDeg + windowSweep;
            float startRad = startDeg * (MathF.PI / 180.0f);
            float endRad = endDeg * (MathF.PI / 180.0f);

            using SKPath cutout = new();
            cutout.MoveTo(cx + MathF.Cos(startRad) * innerWindowR, cy + MathF.Sin(startRad) * innerWindowR);
            cutout.LineTo(cx + MathF.Cos(startRad) * outerWindowR, cy + MathF.Sin(startRad) * outerWindowR);
            cutout.ArcTo(outerArcRect, startDeg, windowSweep, false);
            cutout.LineTo(cx + MathF.Cos(endRad) * innerWindowR, cy + MathF.Sin(endRad) * innerWindowR);
            cutout.ArcTo(innerArcRect, endDeg, -windowSweep, false);
            cutout.Close();

            discPath.AddPath(cutout);
        }

        DrawTranslucentFlange(canvas, discPath, cx, cy, reelRadius);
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

    private void DrawTranslucentFlange(SKCanvas canvas, SKPath discPath, float cx, float cy, float reelRadius)
    {
        using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 68), IsAntialias = true })
        {
            canvas.Save();
            canvas.Translate(2.0f, 4.0f);
            canvas.DrawPath(discPath, shadowPaint);
            canvas.Restore();
        }

        using (SKShader glareShader = SKShader.CreateLinearGradient(new SKPoint(cx - reelRadius, cy - reelRadius), new SKPoint(cx + reelRadius, cy + reelRadius), new[] { FlangeColor.WithAlpha((byte)Math.Min(255, FlangeColor.Alpha + 35)), FlangeColor, FlangeColor.WithAlpha((byte)Math.Max(20, FlangeColor.Alpha - 25)) }, new[] { 0.0f, 0.5f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint flangePaint = new() { Shader = glareShader, IsAntialias = true })
        {
            canvas.DrawPath(discPath, flangePaint);
        }

        using SKPaint rimPaint = new() { Color = FlangeRimColor, Style = SKPaintStyle.Stroke, StrokeWidth = 2.0f, IsAntialias = true };
        canvas.DrawCircle(cx, cy, reelRadius - 1.0f, rimPaint);
    }

    private static void RenderClearHubRing(SKCanvas canvas, float cx, float cy, float hubRadius)
    {
        using (SKPaint hubFill = new() { Color = new SKColor(220, 224, 232, 70), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, hubRadius, hubFill);
        }

        using (SKPaint outerRing = new() { Color = new SKColor(235, 240, 246, 175), Style = SKPaintStyle.Stroke, StrokeWidth = 1.6f, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, hubRadius, outerRing);
            canvas.DrawCircle(cx, cy, hubRadius * 0.58f, outerRing);
        }
    }

    private static void RenderSpindleLock(SKCanvas canvas, float cx, float cy, float radius, float angleDeg)
    {
        using (SKPaint collarPaint = new() { Color = new SKColor(34, 36, 40), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, radius, collarPaint);
        }

        using (SKPaint prongPaint = new() { Color = new SKColor(200, 205, 212), StrokeWidth = 3.2f, StrokeCap = SKStrokeCap.Round, IsAntialias = true })
        {
            for (int i = 0; i < 3; i++)
            {
                float rad = (angleDeg + i * 120.0f) * (MathF.PI / 180.0f);
                canvas.DrawLine(cx, cy, cx + MathF.Cos(rad) * (radius * 0.92f), cy + MathF.Sin(rad) * (radius * 0.92f), prongPaint);
            }
        }

        using SKPaint pinPaint = new() { Color = new SKColor(16, 18, 20), IsAntialias = true };
        canvas.DrawCircle(cx, cy, MathF.Max(4.0f, radius * 0.34f), pinPaint);
    }
}