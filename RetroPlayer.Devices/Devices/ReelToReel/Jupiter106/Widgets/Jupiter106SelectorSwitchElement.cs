using RetroPlayer.Base.ViewModels;
using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using RetroPlayer.Elements.Rendering.Core;
using SkiaSharp;

namespace RetroPlayer.Devices.Devices.ReelToReel.Jupiter106.Widgets;

/// <summary>
/// Operating role for Jupiter MK-106S middle-tier rotary selectors.
/// </summary>
public enum Jupiter106SelectorRole
{
    ModeDial,
    TransportControl
}

/// <summary>
/// Jupiter MK-106S blue-framed rotary selector for tape speed/amp mode (9.5/19/УСИЛИТЕЛЬ) and transport lever (◄◄/СТОП/ПУСК/►►).
/// </summary>
public class Jupiter106SelectorSwitchElement : DeckElementBase, IActionDeckElement
{
    private DeckButtonAction _pendingAction = DeckButtonAction.None;

    public override bool IsInteractive => true;

    public Jupiter106SelectorRole Role { get; init; } = Jupiter106SelectorRole.TransportControl;
    public DeckButtonAction Action { get; init; } = DeckButtonAction.PlayPause;
    public Jupiter106ModeDialState? ModeDialState { get; init; }
    public Jupiter106TransportState? TransportState { get; init; }

    public SKColor InkColor { get; init; } = new SKColor(235, 236, 238);
    public SKColor FrameColor { get; init; } = new SKColor(58, 108, 174);
    public SKColor AccentColor { get; init; } = new SKColor(68, 152, 224);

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
    /// Updates the speed/mode dial or triggers the resolved transport action on pointer release.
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

        if (Role == Jupiter106SelectorRole.ModeDial && ModeDialState is not null)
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
    /// Renders the outer blue border frame, labels or vector arrows, dial well, and rotating selector bar or transport lever.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        RenderBlueBorderFrame(canvas);

        SKPoint center = GetDialCenter();
        float radius = GetDialRadius();

        if (Role == Jupiter106SelectorRole.ModeDial)
        {
            RenderModeDialLabels(canvas, center, radius);
            RenderDialWell(canvas, center, radius);
            float angleDeg = ResolveModeDialAngle();
            RenderModeBarKnob(canvas, center, radius, angleDeg);
            return;
        }

        RenderTransportLabels(canvas, center, radius);
        RenderDialWell(canvas, center, radius);
        float leverAngleDeg = ResolveTransportAngle(state);
        bool isPushedIn = (TransportState?.SeekMode ?? DeckSeekMode.None) == DeckSeekMode.None && (state.Status == PlaybackStatus.Playing || state.Status == PlaybackStatus.Paused);
        RenderTransportLeverArm(canvas, center, radius, leverAngleDeg, isPushedIn);
    }

    private SKPoint GetDialCenter() => Role == Jupiter106SelectorRole.ModeDial ? new SKPoint(Bounds.MidX - 6.0f, Bounds.MidY - 2.0f) : new SKPoint(Bounds.MidX - 4.0f, Bounds.MidY + 8.0f);

    private float GetDialRadius() => MathF.Min(Bounds.Width, Bounds.Height) * 0.31f;

    private void RenderBlueBorderFrame(SKCanvas canvas)
    {
        using SKPaint framePaint = new() { Color = FrameColor, Style = SKPaintStyle.Stroke, StrokeWidth = 1.6f, IsAntialias = true };
        canvas.DrawRoundRect(Bounds, 4.0f, 4.0f, framePaint);
    }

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

        Jupiter106ModeDialPosition nextPosition;
        if (distSq <= 24.0f * 24.0f)
        {
            nextPosition = ModeDialState.Position switch
            {
                Jupiter106ModeDialPosition.Speed95 => Jupiter106ModeDialPosition.Speed19,
                Jupiter106ModeDialPosition.Speed19 => Jupiter106ModeDialPosition.Amplifier,
                _ => Jupiter106ModeDialPosition.Speed95
            };
        }
        else if (dx > MathF.Abs(dy) && dx > 16.0f)
        {
            nextPosition = Jupiter106ModeDialPosition.Speed19;
        }
        else
        {
            nextPosition = dy < 0.0f ? Jupiter106ModeDialPosition.Speed95 : Jupiter106ModeDialPosition.Amplifier;
        }

        ModeDialState.SelectPosition(nextPosition);
    }

    private DeckButtonAction ResolveTransportZoneAction(SKPoint point)
    {
        if (Role == Jupiter106SelectorRole.ModeDial)
        {
            return DeckButtonAction.None;
        }

        SKPoint center = GetDialCenter();
        float dx = point.X - center.X;
        float dy = point.Y - center.Y;
        float distSq = dx * dx + dy * dy;

        if (distSq <= 22.0f * 22.0f)
        {
            return DeckButtonAction.PlayPause;
        }

        if (dx < -22.0f && dy < 24.0f)
        {
            return DeckButtonAction.Rewind;
        }

        if (MathF.Abs(dx) <= 28.0f && dy < 0.0f)
        {
            return DeckButtonAction.Stop;
        }

        if (dx > 22.0f)
        {
            if (dy < -54.0f)
            {
                return DeckButtonAction.Play;
            }

            if (dy < 30.0f)
            {
                return DeckButtonAction.FastForward;
            }
        }

        return DeckButtonAction.PlayPause;
    }

    private float ResolveModeDialAngle()
    {
        Jupiter106ModeDialPosition pos = ModeDialState?.Position ?? Jupiter106ModeDialPosition.Speed19;
        return pos switch
        {
            Jupiter106ModeDialPosition.Speed95 => 0.0f,
            Jupiter106ModeDialPosition.Speed19 => 90.0f,
            _ => 180.0f
        };
    }

    private float ResolveTransportAngle(DeckRenderState state)
    {
        if (TransportState is not null)
        {
            if (TransportState.SeekMode == DeckSeekMode.Rewind)
            {
                return -48.0f;
            }

            if (TransportState.SeekMode == DeckSeekMode.FastForward)
            {
                return 48.0f;
            }
        }

        return state.Status switch
        {
            PlaybackStatus.Playing => 48.0f,
            PlaybackStatus.Paused => 48.0f,
            _ => 0.0f
        };
    }

    private void RenderModeDialLabels(SKCanvas canvas, SKPoint center, float radius)
    {
        SKFont labelFont = DeckFonts.GetSans(10.0f, true);
        SKFontMetrics nm = labelFont.Metrics;
        float vOffset = -(nm.Ascent + nm.Descent) * 0.5f;

        DeckFonts.DrawText(canvas, "9,5", center.X, center.Y - radius - 10.0f, labelFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "19", center.X + radius + 12.0f, center.Y + vOffset, labelFont, InkColor, SKTextAlign.Left);
        DeckFonts.DrawText(canvas, "УСИЛИТЕЛЬ", center.X, center.Y + radius + 18.0f, labelFont, InkColor, SKTextAlign.Center);
    }

    private void RenderTransportLabels(SKCanvas canvas, SKPoint center, float radius)
    {
        SKFont labelFont = DeckFonts.GetSans(10.0f, true);

        DeckFonts.DrawText(canvas, "СТОП", center.X, center.Y - radius - 16.0f, labelFont, InkColor, SKTextAlign.Center);
        DrawDoubleArrowsVector(canvas, center.X - radius - 14.0f, center.Y - radius + 10.0f, 13.0f, pointingRight: false, InkColor);
        DeckFonts.DrawText(canvas, "ПУСК", center.X + radius + 8.0f, center.Y - radius - 16.0f, labelFont, InkColor, SKTextAlign.Center);
        DrawDoubleArrowsVector(canvas, center.X + radius + 16.0f, center.Y - radius + 10.0f, 13.0f, pointingRight: true, InkColor);
    }

    private void RenderDialWell(SKCanvas canvas, SKPoint center, float radius)
    {
        using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 145), IsAntialias = true })
        {
            canvas.DrawCircle(center.X + 2.0f, center.Y + 4.0f, radius + 3.5f, shadowPaint);
        }

        using (SKPaint wellPaint = new() { Color = new SKColor(12, 13, 15), IsAntialias = true })
        {
            canvas.DrawCircle(center, radius + 2.5f, wellPaint);
        }

        using (SKShader rimShader = SKShader.CreateLinearGradient(new SKPoint(center.X - radius, center.Y - radius), new SKPoint(center.X + radius, center.Y + radius), new[] { new SKColor(218, 222, 228), new SKColor(52, 54, 58), new SKColor(186, 190, 196) }, new[] { 0.0f, 0.50f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint rimPaint = new() { Shader = rimShader, IsAntialias = true })
        {
            canvas.DrawCircle(center, radius, rimPaint);
        }

        SKColor innerTop = IsHovered ? new SKColor(48, 50, 56) : new SKColor(32, 34, 38);
        SKColor innerBot = new(14, 15, 18);
        float innerR = radius * 0.90f;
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

        float barW = radius * 0.44f;
        float topLen = radius * 0.92f;
        float botLen = radius * 0.92f;

        SKRect shadowRect = new(-barW * 0.5f + 2.5f, -topLen + 3.0f, barW * 0.5f + 2.5f, botLen + 3.0f);
        using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 140), IsAntialias = true })
        {
            canvas.DrawRoundRect(shadowRect, 4.0f, 4.0f, shadowPaint);
        }

        SKRect barRect = new(-barW * 0.5f, -topLen, barW * 0.5f, botLen);
        using (SKShader barShader = SKShader.CreateLinearGradient(new SKPoint(barRect.Left, barRect.Top), new SKPoint(barRect.Right, barRect.Top), new[] { new SKColor(64, 66, 70), new SKColor(28, 30, 32), new SKColor(16, 17, 19) }, new[] { 0.0f, 0.48f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint barPaint = new() { Shader = barShader, IsAntialias = true })
        {
            canvas.DrawRoundRect(barRect, 4.0f, 4.0f, barPaint);
        }

        using (SKPaint rimPaint = new() { Color = new SKColor(122, 126, 132, 140), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true })
        {
            canvas.DrawRoundRect(barRect, 4.0f, 4.0f, rimPaint);
        }

        using (SKPaint tickPaint = new() { Color = new SKColor(238, 240, 242), StrokeWidth = 2.6f, StrokeCap = SKStrokeCap.Round, IsAntialias = true })
        {
            canvas.DrawLine(0.0f, -topLen + 3.0f, 0.0f, -topLen + 16.0f, tickPaint);
        }

        canvas.Restore();
    }

    private static void RenderTransportLeverArm(SKCanvas canvas, SKPoint center, float radius, float pointerAngleDeg, bool isPushedIn)
    {
        float sinkOffset = isPushedIn ? 2.0f : 0.0f;
        float shadowOffsetX = isPushedIn ? 1.0f : 3.5f;
        float shadowOffsetY = isPushedIn ? 1.5f : 4.5f;

        canvas.Save();
        canvas.Translate(center.X, center.Y + sinkOffset);
        canvas.RotateDegrees(pointerAngleDeg);

        float barW = radius * 0.34f;
        float pointerLen = radius * 0.86f;
        float handleTailLen = radius * 1.46f;

        SKRect shadowRect = new(-barW * 0.5f + shadowOffsetX, -pointerLen + shadowOffsetY, barW * 0.5f + shadowOffsetX, handleTailLen + shadowOffsetY);
        using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, isPushedIn ? (byte)100 : (byte)145), IsAntialias = true })
        {
            canvas.DrawRoundRect(shadowRect, 4.0f, 4.0f, shadowPaint);
        }

        SKRect leverRect = new(-barW * 0.5f, -pointerLen, barW * 0.5f, handleTailLen);
        SKColor c1 = isPushedIn ? new SKColor(50, 52, 56) : new SKColor(68, 70, 74);
        SKColor c2 = isPushedIn ? new SKColor(24, 26, 28) : new SKColor(30, 32, 35);
        SKColor c3 = isPushedIn ? new SKColor(12, 13, 15) : new SKColor(16, 17, 19);
        using (SKShader leverShader = SKShader.CreateLinearGradient(new SKPoint(leverRect.Left, leverRect.Top), new SKPoint(leverRect.Right, leverRect.Top), new[] { c1, c2, c3 }, new[] { 0.0f, 0.48f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint leverPaint = new() { Shader = leverShader, IsAntialias = true })
        {
            canvas.DrawRoundRect(leverRect, 4.0f, 4.0f, leverPaint);
        }

        SKColor rimColor = isPushedIn ? new SKColor(68, 152, 224, 175) : new SKColor(125, 130, 138, 135);
        using (SKPaint rimPaint = new() { Color = rimColor, Style = SKPaintStyle.Stroke, StrokeWidth = isPushedIn ? 1.3f : 1.0f, IsAntialias = true })
        {
            canvas.DrawRoundRect(leverRect, 4.0f, 4.0f, rimPaint);
        }

        using (SKPaint pointerTick = new() { Color = new SKColor(238, 240, 242), StrokeWidth = 2.6f, StrokeCap = SKStrokeCap.Round, IsAntialias = true })
        {
            canvas.DrawLine(0.0f, -pointerLen + 3.0f, 0.0f, -pointerLen + 15.0f, pointerTick);
        }

        canvas.Restore();
    }

    private static void DrawDoubleArrowsVector(SKCanvas canvas, float cx, float cy, float size, bool pointingRight, SKColor color)
    {
        float halfH = size * 0.30f;
        float w = size * 0.42f;
        using SKPaint strokePaint = new() { Color = color, Style = SKPaintStyle.Stroke, StrokeWidth = 1.4f, IsAntialias = true };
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

        canvas.DrawPath(path, strokePaint);
    }
}