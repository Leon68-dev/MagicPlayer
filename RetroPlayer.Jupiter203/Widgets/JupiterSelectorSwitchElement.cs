using RetroPlayer.Base.ViewModels;
using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using RetroPlayer.Elements.Rendering.Core;
using SkiaSharp;

namespace RetroPlayer.Jupiter203.Widgets;

/// <summary>
/// Operating role for Jupiter-203 middle-strip rotary selectors.
/// </summary>
public enum JupiterSelectorRole
{
    ModeDial,
    TransportControl
}

/// <summary>
/// Jupiter-203 rotary selector widget for the decorative left mode dial (ВЫКЛ/19/9/У) and the active right transport lever (◄◄/СТОП/►►/ПУСК).
/// </summary>
public class JupiterSelectorSwitchElement : DeckElementBase, IActionDeckElement
{
    private DeckButtonAction _pendingAction = DeckButtonAction.None;

    public override bool IsInteractive => true;

    public JupiterSelectorRole Role { get; init; } = JupiterSelectorRole.TransportControl;
    public DeckButtonAction Action { get; init; } = DeckButtonAction.PlayPause;
    public JupiterModeDialState? ModeDialState { get; init; }
    public JupiterTransportState? TransportState { get; init; }

    public SKColor InkColor { get; init; } = new SKColor(232, 234, 238);
    public SKColor AccentColor { get; init; } = new SKColor(225, 145, 50);

    public event Action<DeckButtonAction, bool>? ActionTriggered;

    /// <summary>
    /// Captures pointer press and resolves the clicked selector zone.
    /// </summary>
    public override bool OnPointerDown(SKPoint point, bool isRightButton)
    {
        if (!HitTest(point))
        {
            return false;
        }

        IsPressed = true;
        _pendingAction = ResolveTransportZoneAction(point);
        return true;
    }

    /// <summary>
    /// Updates the visual mode dial or triggers the resolved transport action upon pointer release.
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

        if (Role == JupiterSelectorRole.ModeDial && ModeDialState is not null)
        {
            ApplyModeDialClick(point);
            return true;
        }

        DeckButtonAction actionToFire = _pendingAction != DeckButtonAction.None ? _pendingAction : Action;
        if (actionToFire != DeckButtonAction.None)
        {
            ActionTriggered?.Invoke(actionToFire, isRightButton);
        }

        return true;
    }

    /// <summary>
    /// Renders the surrounding labels or vector arrows, chrome-ringed rotary housing, and rotating bar or lever arm.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        SKPoint center = GetDialCenter();
        float radius = GetDialRadius();

        if (Role == JupiterSelectorRole.ModeDial)
        {
            RenderModeDialLabels(canvas, center, radius);
            RenderDialWellAndRing(canvas, center, radius);
            float angleDeg = ResolveModeDialAngle();
            RenderModeBarKnob(canvas, center, radius, angleDeg);
            return;
        }

        RenderTransportLabels(canvas, center, radius);
        RenderDialWellAndRing(canvas, center, radius);
        float leverAngleDeg = ResolveTransportAngle(state);
        bool isPushedIn = (TransportState?.SeekMode ?? DeckSeekMode.None) == DeckSeekMode.None && (state.Status == PlaybackStatus.Playing || state.Status == PlaybackStatus.Paused);
        RenderTransportLeverArm(canvas, center, radius, leverAngleDeg, isPushedIn);
    }

    private float ResolveTransportAngle(DeckRenderState state)
    {
        if (TransportState is not null)
        {
            if (TransportState.SeekMode == DeckSeekMode.Rewind)
            {
                return -52.0f;
            }

            if (TransportState.SeekMode == DeckSeekMode.FastForward)
            {
                return 52.0f;
            }
        }

        return state.Status switch
        {
            PlaybackStatus.Playing => 52.0f,
            PlaybackStatus.Paused => 52.0f,
            _ => 0.0f
        };
    }

    private SKPoint GetDialCenter() => Role == JupiterSelectorRole.ModeDial ? new SKPoint(Bounds.MidX, Bounds.MidY + 8.0f) : new SKPoint(Bounds.MidX - 8.0f, Bounds.MidY + 12.0f);

    private float GetDialRadius() => MathF.Min(Bounds.Width, Bounds.Height) * 0.28f;

    private void ApplyModeDialClick(SKPoint point)
    {
        if (ModeDialState is null)
        {
            return;
        }

        SKPoint center = GetDialCenter();
        float dx = point.X - center.X;
        float dy = point.Y - center.Y;
        float distSq = dx * dx + dy * dy;

        JupiterModeDialPosition nextPosition;
        if (distSq <= 24.0f * 24.0f)
        {
            nextPosition = ModeDialState.Position switch
            {
                JupiterModeDialPosition.Off => JupiterModeDialPosition.Speed19,
                JupiterModeDialPosition.Speed19 => JupiterModeDialPosition.Speed9,
                JupiterModeDialPosition.Speed9 => JupiterModeDialPosition.Amplifier,
                _ => JupiterModeDialPosition.Off
            };
        }
        else if (MathF.Abs(dy) >= MathF.Abs(dx))
        {
            nextPosition = dy < 0.0f ? JupiterModeDialPosition.Off : JupiterModeDialPosition.Speed9;
        }
        else
        {
            nextPosition = dx < 0.0f ? JupiterModeDialPosition.Speed19 : JupiterModeDialPosition.Amplifier;
        }

        ModeDialState.SelectPosition(nextPosition);
    }

    private DeckButtonAction ResolveTransportZoneAction(SKPoint point)
    {
        if (Role == JupiterSelectorRole.ModeDial)
        {
            return DeckButtonAction.None;
        }

        SKPoint center = GetDialCenter();
        float dx = point.X - center.X;
        float dy = point.Y - center.Y;
        float distSq = dx * dx + dy * dy;

        // Clicking directly near the center spindle toggles Play/Pause
        if (distSq <= 22.0f * 22.0f)
        {
            return DeckButtonAction.PlayPause;
        }

        // Left upper zone: ◄◄ Rewind
        if (dx < -22.0f && dy < 24.0f)
        {
            return DeckButtonAction.Rewind;
        }

        // Top center zone: СТОП
        if (MathF.Abs(dx) <= 28.0f && dy < 0.0f)
        {
            return DeckButtonAction.Stop;
        }

        // Right upper zone: ►► FastForward; right middle/lower zone: ПУСК
        if (dx > 22.0f)
        {
            return dy < -34.0f ? DeckButtonAction.FastForward : DeckButtonAction.Play;
        }

        return DeckButtonAction.PlayPause;
    }

    private float ResolveModeDialAngle()
    {
        JupiterModeDialPosition pos = ModeDialState?.Position ?? JupiterModeDialPosition.Speed19;
        return pos switch
        {
            JupiterModeDialPosition.Off => 0.0f,
            JupiterModeDialPosition.Speed19 => -90.0f,
            JupiterModeDialPosition.Amplifier => 90.0f,
            _ => 180.0f
        };
    }
    
    private void RenderModeDialLabels(SKCanvas canvas, SKPoint center, float radius)
    {
        SKFont labelFont = DeckFonts.GetSans(11.5f, true);
        SKFontMetrics nm = labelFont.Metrics;
        float vOffset = -(nm.Ascent + nm.Descent) * 0.5f;

        DeckFonts.DrawText(canvas, "ВЫКЛ", center.X, center.Y - radius - 18.0f, labelFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "19", center.X - radius - 22.0f, center.Y + vOffset, labelFont, InkColor, SKTextAlign.Right);
        DeckFonts.DrawText(canvas, "9", center.X, center.Y + radius + 24.0f, labelFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "У", center.X + radius + 22.0f, center.Y + vOffset, labelFont, InkColor, SKTextAlign.Left);
    }

    private void RenderTransportLabels(SKCanvas canvas, SKPoint center, float radius)
    {
        SKFont labelFont = DeckFonts.GetSans(11.0f, true);

        DeckFonts.DrawText(canvas, "СТОП", center.X, center.Y - radius - 22.0f, labelFont, InkColor, SKTextAlign.Center);
        DrawDoubleArrowsVector(canvas, center.X - radius - 28.0f, center.Y - radius - 4.0f, 15.0f, pointingRight: false, InkColor);
        DrawDoubleArrowsVector(canvas, center.X + radius + 30.0f, center.Y - radius - 4.0f, 15.0f, pointingRight: true, InkColor);
        DeckFonts.DrawText(canvas, "ПУСК", center.X + radius + 34.0f, center.Y - radius + 34.0f, labelFont, InkColor, SKTextAlign.Center);
    }

    private void RenderDialWellAndRing(SKCanvas canvas, SKPoint center, float radius)
    {
        using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 145), IsAntialias = true })
        {
            canvas.DrawCircle(center.X + 2.0f, center.Y + 4.0f, radius + 5.0f, shadowPaint);
        }

        using (SKPaint wellPaint = new() { Color = new SKColor(12, 13, 15), IsAntialias = true })
        {
            canvas.DrawCircle(center, radius + 4.0f, wellPaint);
        }

        using (SKShader chromeShader = SKShader.CreateLinearGradient(new SKPoint(center.X - radius, center.Y - radius), new SKPoint(center.X + radius, center.Y + radius), new[] { new SKColor(238, 242, 248), new SKColor(102, 108, 118), new SKColor(228, 232, 238) }, new[] { 0.0f, 0.50f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint chromePaint = new() { Shader = chromeShader, IsAntialias = true })
        {
            canvas.DrawCircle(center, radius, chromePaint);
        }

        SKColor innerTop = IsHovered ? new SKColor(48, 52, 58) : new SKColor(34, 36, 40);
        SKColor innerBot = new(16, 17, 20);
        float innerR = radius * 0.86f;
        using (SKShader innerShader = SKShader.CreateLinearGradient(new SKPoint(center.X, center.Y - innerR), new SKPoint(center.X, center.Y + innerR), new[] { innerTop, innerBot }, SKShaderTileMode.Clamp))
        using (SKPaint innerPaint = new() { Shader = innerShader, IsAntialias = true })
        {
            canvas.DrawCircle(center, innerR, innerPaint);
        }

        if (IsHovered)
        {
            using SKPaint hoverRim = new() { Color = AccentColor, Style = SKPaintStyle.Stroke, StrokeWidth = 1.6f, IsAntialias = true };
            canvas.DrawCircle(center, radius + 1.0f, hoverRim);
        }
    }

    private static void RenderModeBarKnob(SKCanvas canvas, SKPoint center, float radius, float angleDeg)
    {
        canvas.Save();
        canvas.Translate(center.X, center.Y);
        canvas.RotateDegrees(angleDeg);

        float barW = radius * 0.38f;
        float topLen = radius * 0.94f;
        float botLen = radius * 0.88f;

        SKRect shadowRect = new(-barW * 0.5f + 2.5f, -topLen + 3.0f, barW * 0.5f + 2.5f, botLen + 3.0f);
        using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 130), IsAntialias = true })
        {
            canvas.DrawRoundRect(shadowRect, 4.0f, 4.0f, shadowPaint);
        }

        SKRect barRect = new(-barW * 0.5f, -topLen, barW * 0.5f, botLen);
        using (SKShader barShader = SKShader.CreateLinearGradient(new SKPoint(barRect.Left, barRect.Top), new SKPoint(barRect.Right, barRect.Top), new[] { new SKColor(58, 62, 68), new SKColor(28, 30, 34), new SKColor(18, 19, 22) }, new[] { 0.0f, 0.5f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint barPaint = new() { Shader = barShader, IsAntialias = true })
        {
            canvas.DrawRoundRect(barRect, 4.0f, 4.0f, barPaint);
        }

        using (SKPaint rimPaint = new() { Color = new SKColor(115, 120, 128, 140), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true })
        {
            canvas.DrawRoundRect(barRect, 4.0f, 4.0f, rimPaint);
        }

        using (SKPaint tickPaint = new() { Color = new SKColor(235, 238, 242), StrokeWidth = 2.6f, StrokeCap = SKStrokeCap.Round, IsAntialias = true })
        {
            canvas.DrawLine(0.0f, -topLen + 3.0f, 0.0f, -topLen + 17.0f, tickPaint);
        }

        canvas.Restore();
    }

    private static void RenderTransportLeverArm(SKCanvas canvas, SKPoint center, float radius, float pointerAngleDeg, bool isPushedIn)
    {
        float sinkOffset = isPushedIn ? 2.0f : 0.0f;
        float shadowOffsetX = isPushedIn ? 1.0f : 3.0f;
        float shadowOffsetY = isPushedIn ? 1.5f : 4.0f;

        canvas.Save();
        canvas.Translate(center.X, center.Y + sinkOffset);
        canvas.RotateDegrees(pointerAngleDeg);

        float barW = radius * 0.34f;
        float pointerLen = radius * 0.84f;
        float handleTailLen = radius * 1.38f;

        SKRect shadowRect = new(-barW * 0.5f + shadowOffsetX, -pointerLen + shadowOffsetY, barW * 0.5f + shadowOffsetX, handleTailLen + shadowOffsetY);
        using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, isPushedIn ? (byte)95 : (byte)140), IsAntialias = true })
        {
            canvas.DrawRoundRect(shadowRect, 5.0f, 5.0f, shadowPaint);
        }

        SKRect leverRect = new(-barW * 0.5f, -pointerLen, barW * 0.5f, handleTailLen);
        SKColor c1 = isPushedIn ? new SKColor(46, 50, 56) : new SKColor(62, 66, 72);
        SKColor c2 = isPushedIn ? new SKColor(22, 24, 28) : new SKColor(28, 30, 34);
        SKColor c3 = isPushedIn ? new SKColor(12, 13, 16) : new SKColor(16, 17, 20);
        using (SKShader leverShader = SKShader.CreateLinearGradient(new SKPoint(leverRect.Left, leverRect.Top), new SKPoint(leverRect.Right, leverRect.Top), new[] { c1, c2, c3 }, new[] { 0.0f, 0.48f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint leverPaint = new() { Shader = leverShader, IsAntialias = true })
        {
            canvas.DrawRoundRect(leverRect, 5.0f, 5.0f, leverPaint);
        }

        SKColor rimColor = isPushedIn ? new SKColor(225, 145, 50, 170) : new SKColor(125, 130, 138, 135);
        using (SKPaint rimPaint = new() { Color = rimColor, Style = SKPaintStyle.Stroke, StrokeWidth = isPushedIn ? 1.3f : 1.0f, IsAntialias = true })
        {
            canvas.DrawRoundRect(leverRect, 5.0f, 5.0f, rimPaint);
        }

        using (SKPaint pointerTick = new() { Color = new SKColor(236, 238, 242), StrokeWidth = 2.6f, StrokeCap = SKStrokeCap.Round, IsAntialias = true })
        {
            canvas.DrawLine(0.0f, -pointerLen + 3.0f, 0.0f, -pointerLen + 15.0f, pointerTick);
        }

        canvas.Restore();
    }

    private static void DrawDoubleArrowsVector(SKCanvas canvas, float cx, float cy, float size, bool pointingRight, SKColor color)
    {
        float halfH = size * 0.32f;
        float w = size * 0.44f;
        using SKPaint fillPaint = new() { Color = color, Style = SKPaintStyle.Fill, IsAntialias = true };
        using SKPath path = new();

        if (pointingRight)
        {
            path.MoveTo(cx - w, cy - halfH);
            path.LineTo(cx, cy);
            path.LineTo(cx - w, cy + halfH);
            path.Close();

            path.MoveTo(cx, cy - halfH);
            path.LineTo(cx + w, cy);
            path.LineTo(cx, cy + halfH);
            path.Close();
        }
        else
        {
            path.MoveTo(cx - w, cy);
            path.LineTo(cx, cy - halfH);
            path.LineTo(cx, cy + halfH);
            path.Close();

            path.MoveTo(cx, cy);
            path.LineTo(cx + w, cy - halfH);
            path.LineTo(cx + w, cy + halfH);
            path.Close();
        }

        canvas.DrawPath(path, fillPaint);
    }
}