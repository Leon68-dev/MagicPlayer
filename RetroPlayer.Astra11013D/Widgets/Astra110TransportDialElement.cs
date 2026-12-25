using RetroPlayer.Base.ViewModels;
using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using SkiaSharp;

namespace RetroPlayer.Astra11013D.Widgets;

/// <summary>
/// Large 5-position brushed chrome rotary transport selector for the Astra-110-1 deck.
/// </summary>
public class Astra110TransportDialElement : DeckElementBase, IActionDeckElement
{
    public SKPoint DialCenter { get; init; } = new SKPoint(1004.0f, 878.0f);
    private const float DialOuterRadius = 88.0f;

    private DeckButtonAction _pendingAction = DeckButtonAction.None;
    private int _pendingStopSide;

    public override bool IsInteractive => true;

    public DeckButtonAction Action { get; init; } = DeckButtonAction.PlayPause;
    public Astra110TransportState? TransportState { get; init; }
    public SKColor AccentColor { get; init; } = new SKColor(225, 145, 50);

    public event Action<DeckButtonAction, bool>? ActionTriggered;

    /// <summary>
    /// Performs hit-testing on the circular dial and the upper 5-symbol arc sector.
    /// </summary>
    public override bool HitTest(SKPoint point)
    {
        float dx = point.X - DialCenter.X;
        float dy = point.Y - DialCenter.Y;
        float distSq = dx * dx + dy * dy;

        if (distSq <= (DialOuterRadius + 4.0f) * (DialOuterRadius + 4.0f))
        {
            return true;
        }

        return point.X >= DialCenter.X - 110.0f && point.X <= DialCenter.X + 108.0f && point.Y >= 738.0f && point.Y <= 888.0f;
    }

    /// <summary>
    /// Captures pointer press and determines which of the 5 transport zones was clicked.
    /// </summary>
    public override bool OnPointerDown(SKPoint point, bool isRightButton)
    {
        if (!HitTest(point))
        {
            return false;
        }

        IsPressed = true;
        ResolveClickZone(point, out _pendingAction, out _pendingStopSide);
        return true;
    }

    /// <summary>
    /// Commits the selected stop detent and triggers the corresponding transport action on release.
    /// </summary>
    public override bool OnPointerUp(SKPoint point, bool isRightButton)
    {
        if (!IsPressed)
        {
            return false;
        }

        IsPressed = false;
        if (!HitTest(point))
        {
            return true;
        }

        if (_pendingStopSide != 0 && TransportState is not null)
        {
            TransportState.LastStopSide = _pendingStopSide;
        }

        DeckButtonAction actionToFire = _pendingAction != DeckButtonAction.None ? _pendingAction : Action;
        if (actionToFire != DeckButtonAction.None)
        {
            ActionTriggered?.Invoke(actionToFire, isRightButton);
        }

        return true;
    }

    /// <summary>
    /// Renders the chrome dial bezel, recessed brushed bowl, raised inner disc, and beveled selector bar.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        float pointerAngleDeg = ResolveDialAngle(state);

        // Outer recessed well and cast shadow
        using (SKPaint wellPaint = new() { Color = new SKColor(28, 30, 32), IsAntialias = true })
        {
            canvas.DrawCircle(DialCenter, DialOuterRadius + 3.0f, wellPaint);
        }

        // Brushed chrome outer dish ring
        using (SKShader bezelShader = SKShader.CreateLinearGradient(new SKPoint(DialCenter.X - DialOuterRadius, DialCenter.Y - DialOuterRadius), new SKPoint(DialCenter.X + DialOuterRadius, DialCenter.Y + DialOuterRadius), new[] { new SKColor(238, 240, 244), new SKColor(112, 116, 122), new SKColor(222, 226, 230), new SKColor(82, 86, 92) }, new[] { 0.0f, 0.35f, 0.7f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint bezelPaint = new() { Shader = bezelShader, IsAntialias = true })
        {
            canvas.DrawCircle(DialCenter, DialOuterRadius, bezelPaint);
        }

        // Deep concave brushed dish interior
        float dishR = DialOuterRadius * 0.87f;
        using (SKShader dishShader = SKShader.CreateRadialGradient(new SKPoint(DialCenter.X + 8.0f, DialCenter.Y + 10.0f), dishR * 1.2f, new[] { new SKColor(96, 100, 106), new SKColor(156, 160, 166), new SKColor(62, 65, 70) }, new[] { 0.0f, 0.55f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint dishPaint = new() { Shader = dishShader, IsAntialias = true })
        {
            canvas.DrawCircle(DialCenter, dishR, dishPaint);
        }

        // Inner raised brushed silver cap
        float capR = DialOuterRadius * 0.72f;
        using (SKPaint capShadow = new() { Color = new SKColor(0, 0, 0, 125), IsAntialias = true })
        {
            canvas.DrawCircle(DialCenter.X + 2.0f, DialCenter.Y + 3.5f, capR, capShadow);
        }

        using (SKShader capShader = SKShader.CreateLinearGradient(new SKPoint(DialCenter.X - capR, DialCenter.Y - capR), new SKPoint(DialCenter.X + capR, DialCenter.Y + capR), new[] { new SKColor(226, 229, 234), new SKColor(166, 170, 176), new SKColor(126, 130, 136) }, new[] { 0.0f, 0.52f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint capPaint = new() { Shader = capShader, IsAntialias = true })
        {
            canvas.DrawCircle(DialCenter, capR, capPaint);
        }

        using (SKPaint capRim = new() { Color = new SKColor(246, 248, 250, 160), Style = SKPaintStyle.Stroke, StrokeWidth = 1.2f, IsAntialias = true })
        {
            canvas.DrawCircle(DialCenter, capR - 0.8f, capRim);
        }

        if (IsHovered)
        {
            using SKPaint hoverRim = new() { Color = AccentColor, Style = SKPaintStyle.Stroke, StrokeWidth = 2.0f, IsAntialias = true };
            canvas.DrawCircle(DialCenter, DialOuterRadius + 1.0f, hoverRim);
        }

        RenderPointerBar(canvas, pointerAngleDeg);
    }

    private void RenderPointerBar(SKCanvas canvas, float angleDeg)
    {
        canvas.Save();
        canvas.Translate(DialCenter.X, DialCenter.Y);
        canvas.RotateDegrees(angleDeg);

        float halfW = 14.5f;
        float topY = -77.0f;
        float botY = 73.0f;

        // Cast shadow under the diagonal selector bar
        SKRect shadowRect = new(-halfW + 4.0f, topY + 5.0f, halfW + 4.0f, botY + 5.0f);
        using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 145), MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 3.0f), IsAntialias = true })
        {
            canvas.DrawRoundRect(shadowRect, 3.5f, 3.5f, shadowPaint);
        }

        // Main chrome bar body with tapered top pointer nose
        using SKPath barPath = new();
        barPath.MoveTo(-halfW + 2.5f, topY);
        barPath.LineTo(halfW - 2.5f, topY);
        barPath.LineTo(halfW, topY + 14.0f);
        barPath.LineTo(halfW, botY - 4.0f);
        barPath.QuadTo(halfW, botY, halfW - 4.0f, botY);
        barPath.LineTo(-halfW + 4.0f, botY);
        barPath.QuadTo(-halfW, botY, -halfW, botY - 4.0f);
        barPath.LineTo(-halfW, topY + 14.0f);
        barPath.Close();

        using (SKShader barShader = SKShader.CreateLinearGradient(new SKPoint(-halfW, 0.0f), new SKPoint(halfW, 0.0f), new[] { new SKColor(238, 240, 244), new SKColor(178, 182, 188), new SKColor(92, 96, 102) }, new[] { 0.0f, 0.55f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint barPaint = new() { Shader = barShader, IsAntialias = true })
        {
            canvas.DrawPath(barPath, barPaint);
        }

        // Center ridge highlight and beveled pointer notch near top tip
        using (SKPaint ridgeHighlight = new() { Color = new SKColor(250, 252, 255, 190), StrokeWidth = 2.0f, IsAntialias = true })
        {
            canvas.DrawLine(-3.5f, topY + 15.0f, -3.5f, botY - 4.0f, ridgeHighlight);
        }

        using (SKPaint tipBevel = new() { Color = new SKColor(58, 62, 68), StrokeWidth = 1.6f, IsAntialias = true })
        {
            canvas.DrawLine(-halfW + 1.5f, topY + 14.0f, halfW - 1.5f, topY + 14.0f, tipBevel);
        }

        using SKPaint borderPaint = new() { Color = new SKColor(48, 50, 54), Style = SKPaintStyle.Stroke, StrokeWidth = 1.1f, IsAntialias = true };
        canvas.DrawPath(barPath, borderPaint);

        canvas.Restore();
    }

    private void ResolveClickZone(SKPoint point, out DeckButtonAction action, out int stopSide)
    {
        stopSide = 0;
        float dx = point.X - DialCenter.X;
        float dy = point.Y - DialCenter.Y;
        float distSq = dx * dx + dy * dy;

        if (distSq <= 28.0f * 28.0f || dy > 26.0f)
        {
            action = DeckButtonAction.PlayPause;
            return;
        }

        if (point.Y <= 784.0f)
        {
            if (point.X < DialCenter.X - 75.0f)
            {
                action = DeckButtonAction.Rewind;
            }
            else if (point.X < DialCenter.X - 25.0f)
            {
                action = DeckButtonAction.Stop;
                stopSide = -1;
            }
            else if (point.X <= DialCenter.X + 25.0f)
            {
                action = DeckButtonAction.Play;
            }
            else if (point.X <= DialCenter.X + 75.0f)
            {
                action = DeckButtonAction.Stop;
                stopSide = 1;
            }
            else
            {
                action = DeckButtonAction.FastForward;
            }
            return;
        }

        float angleDeg = MathF.Atan2(dx, -dy) * (180.0f / MathF.PI);
        if (angleDeg < -60.0f)
        {
            action = DeckButtonAction.Rewind;
        }
        else if (angleDeg < -16.0f)
        {
            action = DeckButtonAction.Stop;
            stopSide = -1;
        }
        else if (angleDeg <= 16.0f)
        {
            action = DeckButtonAction.Play;
        }
        else if (angleDeg <= 60.0f)
        {
            action = DeckButtonAction.Stop;
            stopSide = 1;
        }
        else
        {
            action = DeckButtonAction.FastForward;
        }
    }

    private float ResolveDialAngle(DeckRenderState state)
    {
        if (TransportState is not null)
        {
            if (TransportState.SeekMode == DeckSeekMode.Rewind)
            {
                return -90.0f;
            }

            if (TransportState.SeekMode == DeckSeekMode.FastForward)
            {
                return 90.0f;
            }
        }

        if (state.Status == PlaybackStatus.Playing || state.Status == PlaybackStatus.Paused)
        {
            return 0.0f;
        }

        return (TransportState?.LastStopSide ?? -1) < 0 ? -32.0f : 32.0f;
    }

}