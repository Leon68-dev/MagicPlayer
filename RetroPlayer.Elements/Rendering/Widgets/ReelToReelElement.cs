using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using SkiaSharp;

namespace RetroPlayer.Elements.Rendering.Widgets;

/// <summary>
/// Open reel-to-reel spool widget with rotating cutout flange, dynamic tape pack, and click action.
/// </summary>
public class ReelToReelElement : DeckElementBase, IActionDeckElement
{
    public override bool IsInteractive => true;

    public DeckButtonAction Action { get; init; } = DeckButtonAction.OpenPlaylist;
    public event Action<DeckButtonAction, bool>? ActionTriggered;

    public bool IsTakeUpReel { get; init; }
    public int SpokeCount { get; init; } = 3;
    public bool ShowTapePack { get; init; } = true;
    public bool HasTurntableRim { get; init; } = true;

    public SKColor FlangeColor { get; init; } = new SKColor(225, 230, 236, 130);
    public SKColor FlangeRimColor { get; init; } = new SKColor(240, 244, 248, 190);
    public SKColor TapeColor { get; init; } = new SKColor(58, 36, 24);
    public SKColor TurntableColor { get; init; } = new SKColor(24, 26, 28);
    public SKColor AccentColor { get; init; } = new SKColor(225, 145, 50);

    /// <summary>
    /// Performs circular hit-testing around the reel center.
    /// </summary>
    public override bool HitTest(SKPoint point)
    {
        float radius = MathF.Min(Bounds.Width, Bounds.Height) * 0.5f;
        float dx = point.X - Bounds.MidX;
        float dy = point.Y - Bounds.MidY;
        return dx * dx + dy * dy <= radius * radius;
    }

    /// <summary>
    /// Captures pointer press when clicking on the reel.
    /// </summary>
    public override bool OnPointerDown(SKPoint point, bool isRightButton)
    {
        if (!HitTest(point))
        {
            return false;
        }

        IsPressed = true;
        return true;
    }

    /// <summary>
    /// Triggers the bound action (OpenPlaylist by default) when released over the reel.
    /// </summary>
    public override bool OnPointerUp(SKPoint point, bool isRightButton)
    {
        if (!IsPressed)
        {
            return false;
        }

        IsPressed = false;
        if (HitTest(point) && Action != DeckButtonAction.None)
        {
            ActionTriggered?.Invoke(Action, isRightButton);
        }

        return true;
    }

    /// <summary>
    /// Renders the turntable mat, tape pack, rotating windowed reel flange, and center lock trident.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        float cx = Bounds.MidX;
        float cy = Bounds.MidY;
        float reelRadius = MathF.Min(Bounds.Width, Bounds.Height) * 0.5f;
        float hubRadius = reelRadius * 0.28f;

        if (HasTurntableRim)
        {
            RenderTurntable(canvas, cx, cy, reelRadius * 0.56f);
        }

        if (ShowTapePack && state.HasTrack)
        {
            float progress = Math.Clamp(state.TapeProgress, 0.0f, 1.0f);
            float fillRatio = IsTakeUpReel ? (0.36f + progress * 0.52f) : (0.88f - progress * 0.52f);
            float tapeRadius = reelRadius * fillRatio;

            using (SKPaint tapePaint = new() { Color = TapeColor, IsAntialias = true })
            {
                canvas.DrawCircle(cx, cy, tapeRadius, tapePaint);
            }

            using SKPaint ringPaint = new() { Color = new SKColor(95, 64, 42, 70), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true };
            for (float r = hubRadius + 6.0f; r < tapeRadius - 3.0f; r += 7.0f)
            {
                canvas.DrawCircle(cx, cy, r, ringPaint);
            }
        }

        float angleDeg = IsTakeUpReel ? state.ReelAngle * 1.05f : state.ReelAngle;
        RenderFlangeDisc(canvas, cx, cy, reelRadius, hubRadius, angleDeg);
        RenderCenterLock(canvas, cx, cy, hubRadius * 0.58f, angleDeg);

        if (IsHovered)
        {
            using SKPaint hoverPaint = new() { Color = AccentColor.WithAlpha(180), Style = SKPaintStyle.Stroke, StrokeWidth = 1.6f, IsAntialias = true };
            canvas.DrawCircle(cx, cy, reelRadius - 1.0f, hoverPaint);
        }
    }

    private void RenderTurntable(SKCanvas canvas, float cx, float cy, float radius)
    {
        using (SKPaint basePaint = new() { Color = TurntableColor, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, radius, basePaint);
        }

        using SKPaint rimPaint = new() { Color = new SKColor(150, 155, 162, 130), Style = SKPaintStyle.Stroke, StrokeWidth = 1.5f, IsAntialias = true };
        canvas.DrawCircle(cx, cy, radius - 3.0f, rimPaint);
    }

    private void RenderFlangeDisc(SKCanvas canvas, float cx, float cy, float reelRadius, float hubRadius, float angleDeg)
    {
        int spokes = Math.Clamp(SpokeCount, 2, 6);
        float innerWindowR = hubRadius + 6.0f;
        float outerWindowR = reelRadius - MathF.Max(6.0f, reelRadius * 0.11f);
        float sectorStep = 360.0f / spokes;
        float windowSweep = sectorStep * 0.56f;

        using SKPath discPath = new() { FillType = SKPathFillType.EvenOdd };
        discPath.AddCircle(cx, cy, reelRadius);

        SKRect outerArcRect = new(cx - outerWindowR, cy - outerWindowR, cx + outerWindowR, cy + outerWindowR);
        SKRect innerArcRect = new(cx - innerWindowR, cy - innerWindowR, cx + innerWindowR, cy + innerWindowR);

        for (int i = 0; i < spokes; i++)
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

        using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 55), IsAntialias = true })
        {
            canvas.Save();
            canvas.Translate(1.5f, 2.5f);
            canvas.DrawPath(discPath, shadowPaint);
            canvas.Restore();
        }

        using (SKPaint flangePaint = new() { Color = FlangeColor, IsAntialias = true })
        {
            canvas.DrawPath(discPath, flangePaint);
        }

        using (SKPaint rimPaint = new() { Color = FlangeRimColor, Style = SKPaintStyle.Stroke, StrokeWidth = 1.4f, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, reelRadius - 0.7f, rimPaint);
            canvas.DrawCircle(cx, cy, hubRadius, rimPaint);
        }
    }

    private static void RenderCenterLock(SKCanvas canvas, float cx, float cy, float radius, float angleDeg)
    {
        using (SKPaint ringPaint = new() { Color = new SKColor(42, 44, 48), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, radius, ringPaint);
        }

        using (SKPaint prongPaint = new() { Color = new SKColor(215, 220, 226), StrokeWidth = 2.4f, StrokeCap = SKStrokeCap.Round, IsAntialias = true })
        {
            for (int i = 0; i < 3; i++)
            {
                float rad = (angleDeg + i * 120.0f) * (MathF.PI / 180.0f);
                canvas.DrawLine(cx, cy, cx + MathF.Cos(rad) * (radius * 0.92f), cy + MathF.Sin(rad) * (radius * 0.92f), prongPaint);
            }
        }

        using SKPaint spindlePaint = new() { Color = new SKColor(175, 180, 188), IsAntialias = true };
        canvas.DrawCircle(cx, cy, MathF.Max(3.0f, radius * 0.34f), spindlePaint);
    }
}