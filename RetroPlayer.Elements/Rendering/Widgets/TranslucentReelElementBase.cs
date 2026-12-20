using RetroPlayer.Elements.Models;
using SkiaSharp;

namespace RetroPlayer.Elements.Rendering.Widgets;

/// <summary>
/// Template Method base class for reel-to-reel spools with model-specific bare turntables and shared translucent 3-window flanges.
/// </summary>
public abstract class TranslucentReelElementBase : ReelToReelElement
{
    public float TurntableRadius { get; init; } = 118.0f;
    public float TurntableScaleRatio { get; init; } = 0.60f;
    public SKPoint TapeGuidePoint { get; init; } = new SKPoint(374.0f, 675.0f);
    public bool ShowTapeRibbon { get; init; } = true;

    private bool _hasMountedReel;

    public ReelSelectionState? ReelState { get; init; }
    public bool CycleStyleOnClick { get; init; }

    /// <summary>
    /// Renders the model-specific turntable when idle, or the tape ribbon, tape pack, translucent flange, and spindle lock when loaded.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        _hasMountedReel = state.HasTrack;

        float cx = Bounds.MidX;
        float cy = Bounds.MidY;
        float reelRadius = MathF.Min(Bounds.Width, Bounds.Height) * 0.5f;
        float turntableR = MathF.Min(TurntableRadius, reelRadius * TurntableScaleRatio);

        RenderTurntable(canvas, cx, cy, turntableR, state.ReelAngle);

        if (!state.HasTrack)
        {
            RenderEmptyTurntableOverlay(canvas, cx, cy, turntableR, state.ReelAngle);
            if (IsHovered)
            {
                using SKPaint hoverPaint = new() { Color = AccentColor.WithAlpha(185), Style = SKPaintStyle.Stroke, StrokeWidth = 2.0f, IsAntialias = true };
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
        RenderLoadedFlange(canvas, cx, cy, reelRadius, hubRadius, angleDeg);
        RenderClearHubRing(canvas, cx, cy, hubRadius);
        RenderSpindleLock(canvas, cx, cy, hubRadius * 0.44f, angleDeg);

        if (IsHovered)
        {
            using SKPaint hoverPaint = new() { Color = AccentColor.WithAlpha(185), Style = SKPaintStyle.Stroke, StrokeWidth = 2.0f, IsAntialias = true };
            canvas.DrawCircle(cx, cy, reelRadius - 1.5f, hoverPaint);
        }
    }
    
    /// <summary>
    /// Renders the bare turntable underneath the reel.
    /// </summary>
    protected abstract void RenderTurntable(SKCanvas canvas, float cx, float cy, float turntableRadius, float angleDeg);

    /// <summary>
    /// Renders optional spindle hardware visible when no reel is mounted.
    /// </summary>
    protected virtual void RenderEmptyTurntableOverlay(SKCanvas canvas, float cx, float cy, float turntableRadius, float angleDeg)
    {
    }

    /// <summary>
    /// Renders the translucent spool flange over the wound tape pack.
    /// </summary>
    protected virtual void RenderLoadedFlange(SKCanvas canvas, float cx, float cy, float reelRadius, float hubRadius, float angleDeg)
    {
        if (ReelState is not null)
        {
            ReelFlangeLibrary.RenderFlange(canvas, ReelState.CurrentStyle, cx, cy, reelRadius, hubRadius, angleDeg);
            return;
        }

        RenderThreeWindowFlange(canvas, cx, cy, reelRadius, hubRadius, angleDeg);
    }

    /// <summary>
    /// Renders the magnetic tape line running from the spool tangent to the head block guide.
    /// </summary>
    protected virtual void RenderTapeRibbon(SKCanvas canvas, float cx, float cy, float tapeRadius)
    {
        float sideSign = IsTakeUpReel ? 1.0f : -1.0f;
        float exitX = cx + sideSign * tapeRadius * 0.72f;
        float exitY = cy + tapeRadius * 0.69f;

        using SKPaint ribbonShadow = new() { Color = new SKColor(0, 0, 0, 95), StrokeWidth = 3.8f, IsAntialias = true };
        canvas.DrawLine(exitX, exitY + 1.5f, TapeGuidePoint.X, TapeGuidePoint.Y + 1.5f, ribbonShadow);

        using SKPaint ribbonPaint = new() { Color = new SKColor(82, 48, 28), StrokeWidth = 2.6f, IsAntialias = true };
        canvas.DrawLine(exitX, exitY, TapeGuidePoint.X, TapeGuidePoint.Y, ribbonPaint);
    }

    /// <summary>
    /// Renders the coiled tape pack and concentric layer rings.
    /// </summary>
    protected virtual void RenderTapePack(SKCanvas canvas, float cx, float cy, float hubRadius, float tapeRadius)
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

    /// <summary>
    /// Renders the classic Soviet 3-sector translucent reel flange.
    /// </summary>
    protected void RenderThreeWindowFlange(SKCanvas canvas, float cx, float cy, float reelRadius, float hubRadius, float angleDeg)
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

    /// <summary>
    /// Renders the translucent plastic disc path with soft glare and rim highlight.
    /// </summary>
    protected void DrawTranslucentFlange(SKCanvas canvas, SKPath discPath, float cx, float cy, float reelRadius)
    {
        using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 70), IsAntialias = true })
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

    /// <summary>
    /// Renders the clear inner hub rings around the center clamp.
    /// </summary>
    protected static void RenderClearHubRing(SKCanvas canvas, float cx, float cy, float hubRadius)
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

    /// <summary>
    /// Renders the 3-prong metallic spindle lock and center pin.
    /// </summary>
    protected static void RenderSpindleLock(SKCanvas canvas, float cx, float cy, float radius, float angleDeg)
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

    /// <summary>
    /// Cycles the shared reel flange style when clicking a mounted spool configured with CycleStyleOnClick, or triggers the default action otherwise.
    /// </summary>
    public override bool OnPointerUp(SKPoint point, bool isRightButton)
    {
        if (IsPressed && CycleStyleOnClick && _hasMountedReel && ReelState is not null && !isRightButton && HitTest(point))
        {
            IsPressed = false;
            ReelState.CycleNext();
            return true;
        }

        return base.OnPointerUp(point, isRightButton);
    }


}