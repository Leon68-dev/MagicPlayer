using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using RetroPlayer.Elements.Rendering.Core;
using SkiaSharp;

namespace RetroPlayer.Mayak205.Widgets;

/// <summary>
/// Shared tape speed state (4 / 9 / 19 cm/s) controlled by the Mayak-205 left lever switch.
/// </summary>
public sealed class MayakSpeedState
{
    public int TapeSpeed { get; set; } = 9;
}

/// <summary>
/// Operating role for the large Mayak-205 rotary lever switch.
/// </summary>
public enum MayakLeverRole
{
    SpeedSelector,
    TransportControl
}

/// <summary>
/// Active simulated tape transport seek direction for the Mayak-205 lever switch.
/// </summary>
public enum MayakSeekMode
{
    None,
    Rewind,
    FastForward
}

/// <summary>
/// Shared transport seek state allowing the Mayak-205 lever to display 3-second rewind/fast-forward before returning to Play.
/// </summary>
public sealed class MayakTransportState
{
    public MayakSeekMode SeekMode { get; set; } = MayakSeekMode.None;
}


/// <summary>
/// Authentic Mayak-205 large circular lever switch with bright metallic top bar, white silkscreen frame, and pure vector icons.
/// </summary>
public class MayakLeverSwitchElement : DeckElementBase, IActionDeckElement
{
    private DeckButtonAction _pendingAction = DeckButtonAction.None;
    public MayakTransportState? TransportState { get; init; }
    public override bool IsInteractive => true;
    public DeckButtonAction Action { get; init; } = DeckButtonAction.PlayPause;
    public MayakLeverRole Role { get; init; } = MayakLeverRole.TransportControl;
    public MayakSpeedState? SpeedState { get; init; }
    public SKColor InkColor { get; init; } = new SKColor(232, 234, 238);
    public SKColor AccentColor { get; init; } = new SKColor(225, 145, 50);

    public event Action<DeckButtonAction, bool>? ActionTriggered;

    /// <summary>
    /// Captures pointer press and resolves which lever zone (speed step or transport command) was clicked.
    /// </summary>
    public override bool OnPointerDown(SKPoint point, bool isRightButton)
    {
        if (!HitTest(point))
        {
            return false;
        }

        IsPressed = true;
        _pendingAction = ResolveZoneAction(point);
        return true;
    }

    /// <summary>
    /// Applies the selected speed step or fires the resolved transport action on pointer release.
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

        if (Role == MayakLeverRole.SpeedSelector && SpeedState is not null)
        {
            ApplySpeedClick(point);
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
    /// Renders the silkscreen border box, speed digits or vector transport symbols, recessed dial well, and rotating metallic-topped lever.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        float ratio = Role == MayakLeverRole.TransportControl ? 0.35f : 0.30f;
        SKPoint dialCenter = new(Bounds.MidX, Bounds.Top + Bounds.Height * 0.44f);
        float dialRadius = MathF.Min(Bounds.Width, Bounds.Height) * ratio;

        if (Role == MayakLeverRole.SpeedSelector)
        {
            RenderSpeedFrame(canvas, dialCenter, dialRadius);
        }
        else
        {
            RenderTransportFrame(canvas, dialCenter, dialRadius);
        }

        float angleDeg = ResolveLeverAngle(state);
        RenderLeverDial(canvas, dialCenter, dialRadius, angleDeg);
    }

    private void ApplySpeedClick(SKPoint point)
    {
        if (SpeedState is null)
        {
            return;
        }

        SKPoint center = new(Bounds.MidX, Bounds.Top + Bounds.Height * 0.44f);
        float dialRadius = MathF.Min(Bounds.Width, Bounds.Height) * 0.30f;
        float dx = point.X - center.X;
        float dy = point.Y - center.Y;

        if (dy < -dialRadius * 0.40f && MathF.Abs(dx) <= dialRadius * 1.15f)
        {
            SpeedState.TapeSpeed = 9;
            return;
        }

        if (dx < -dialRadius * 0.45f)
        {
            SpeedState.TapeSpeed = 4;
            return;
        }

        if (dx > dialRadius * 0.45f)
        {
            SpeedState.TapeSpeed = 19;
            return;
        }

        SpeedState.TapeSpeed = SpeedState.TapeSpeed switch
        {
            4 => 9,
            9 => 19,
            _ => 4
        };
    }

    private DeckButtonAction ResolveZoneAction(SKPoint point)
    {
        if (Role == MayakLeverRole.SpeedSelector)
        {
            return DeckButtonAction.None;
        }

        SKPoint center = new(Bounds.MidX, Bounds.Top + Bounds.Height * 0.44f);
        float dialRadius = MathF.Min(Bounds.Width, Bounds.Height) * 0.35f;
        float boxBottom = center.Y + dialRadius + 15.0f;
        float dx = point.X - center.X;
        float dy = point.Y - center.Y;

        // Bottom play arrow and diamond (—► ◇) below the bracket line
        if (point.Y > boxBottom + 5.0f)
        {
            return DeckButtonAction.Play;
        }

        // Bottom-center ◎ icon triggers Stop
        if (point.Y >= boxBottom - 10.0f && MathF.Abs(dx) <= 16.0f)
        {
            return DeckButtonAction.Stop;
        }

        // Left icon ◄◄ on the left vertical line or left side of dial
        if (dx < -dialRadius * 0.45f)
        {
            return DeckButtonAction.Rewind;
        }

        // Right icon ►► on the right vertical line or right side of dial
        if (dx > dialRadius * 0.45f)
        {
            return DeckButtonAction.FastForward;
        }

        // Upper zone of dial/frame triggers Stop
        if (dy < -dialRadius * 0.35f)
        {
            return DeckButtonAction.Stop;
        }

        return DeckButtonAction.PlayPause;
    }

    private float ResolveLeverAngle(DeckRenderState state)
    {
        if (Role == MayakLeverRole.SpeedSelector)
        {
            int speed = SpeedState?.TapeSpeed ?? 9;
            return speed switch
            {
                4 => -90.0f,
                19 => 90.0f,
                _ => 0.0f
            };
        }

        if (TransportState is not null)
        {
            if (TransportState.SeekMode == MayakSeekMode.Rewind)
            {
                return -124.0f;
            }

            if (TransportState.SeekMode == MayakSeekMode.FastForward)
            {
                return 124.0f;
            }
        }

        return state.Status switch
        {
            PlaybackStatus.Playing => 142.0f,
            PlaybackStatus.Paused => 160.0f,
            _ => 180.0f
        };
    }

    private void RenderSpeedFrame(SKCanvas canvas, SKPoint center, float dialRadius)
    {
        SKRect box = new(Bounds.Left + 8.0f, Bounds.Top + 10.0f, Bounds.Right - 8.0f, Bounds.Bottom - 22.0f);
        using SKPaint linePaint = new() { Color = InkColor, Style = SKPaintStyle.Stroke, StrokeWidth = 1.4f, IsAntialias = true };

        SKFont captionFont = DeckFonts.GetSans(11.5f, true);
        const string caption = "УСИЛИТЕЛЬ";
        float capW = captionFont.MeasureText(caption);
        float gapHalf = capW * 0.5f + 8.0f;

        canvas.DrawLine(box.Left, box.Top, box.MidX - 18.0f, box.Top, linePaint);
        canvas.DrawLine(box.MidX + 18.0f, box.Top, box.Right, box.Top, linePaint);
        canvas.DrawLine(box.Left, box.Top, box.Left, center.Y - 14.0f, linePaint);
        canvas.DrawLine(box.Left, center.Y + 14.0f, box.Left, box.Bottom, linePaint);
        canvas.DrawLine(box.Right, box.Top, box.Right, center.Y - 14.0f, linePaint);
        canvas.DrawLine(box.Right, center.Y + 14.0f, box.Right, box.Bottom, linePaint);
        canvas.DrawLine(box.Left, box.Bottom, box.MidX - gapHalf, box.Bottom, linePaint);
        canvas.DrawLine(box.MidX + gapHalf, box.Bottom, box.Right, box.Bottom, linePaint);

        SKFont numFont = DeckFonts.GetSans(12.5f, true);
        SKFontMetrics nm = numFont.Metrics;
        float numCenterOffset = -(nm.Ascent + nm.Descent) * 0.5f;

        DeckFonts.DrawText(canvas, "9", box.MidX, box.Top + numCenterOffset, numFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "4", box.Left, center.Y + numCenterOffset, numFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "19", box.Right, center.Y + numCenterOffset, numFont, InkColor, SKTextAlign.Center);

        SKFontMetrics cm = captionFont.Metrics;
        float capBaseline = box.Bottom - (cm.Ascent + cm.Descent) * 0.5f;
        DeckFonts.DrawText(canvas, caption, box.MidX, capBaseline, captionFont, InkColor, SKTextAlign.Center);
    }

    private void RenderTransportFrame(SKCanvas canvas, SKPoint center, float dialRadius)
    {
        SKRect box = new(Bounds.Left + 8.0f, Bounds.Top + 10.0f, Bounds.Right - 8.0f, center.Y + dialRadius + 15.0f);
        using SKPaint linePaint = new() { Color = InkColor, Style = SKPaintStyle.Stroke, StrokeWidth = 1.4f, IsAntialias = true };

        float sideIconY = box.Bottom - 20.0f;

        // Top horizontal line
        canvas.DrawLine(box.Left, box.Top, box.Right, box.Top, linePaint);

        // Left vertical line broken around ◄◄
        canvas.DrawLine(box.Left, box.Top, box.Left, sideIconY - 12.0f, linePaint);
        canvas.DrawLine(box.Left, sideIconY + 12.0f, box.Left, box.Bottom, linePaint);

        // Right vertical line broken around ►►
        canvas.DrawLine(box.Right, box.Top, box.Right, sideIconY - 12.0f, linePaint);
        canvas.DrawLine(box.Right, sideIconY + 12.0f, box.Right, box.Bottom, linePaint);

        // Bottom horizontal line broken only in center for ◎
        canvas.DrawLine(box.Left, box.Bottom, box.MidX - 12.0f, box.Bottom, linePaint);
        canvas.DrawLine(box.MidX + 12.0f, box.Bottom, box.Right, box.Bottom, linePaint);

        DrawDoubleArrowsVector(canvas, box.Left, sideIconY, 13.0f, pointingRight: false, InkColor);
        DrawDoubleArrowsVector(canvas, box.Right, sideIconY, 13.0f, pointingRight: true, InkColor);
        DrawTransportPlaySymbolVector(canvas, box.MidX, box.Bottom, InkColor);
    }

    private void RenderLeverDial(SKCanvas canvas, SKPoint center, float radius, float angleDeg)
    {
        using (SKPaint wellPaint = new() { Color = new SKColor(14, 15, 18), IsAntialias = true })
        {
            canvas.DrawCircle(center, radius + 4.0f, wellPaint);
        }

        using (SKShader baseShader = SKShader.CreateRadialGradient(new SKPoint(center.X - radius * 0.25f, center.Y - radius * 0.25f), radius * 1.25f, new[] { new SKColor(58, 62, 68), new SKColor(24, 26, 30) }, SKShaderTileMode.Clamp))
        using (SKPaint basePaint = new() { Shader = baseShader, IsAntialias = true })
        {
            canvas.DrawCircle(center, radius, basePaint);
        }

        SKColor ringColor = IsHovered ? AccentColor : new SKColor(88, 92, 100);
        using (SKPaint ringPaint = new() { Color = ringColor, Style = SKPaintStyle.Stroke, StrokeWidth = IsHovered ? 1.8f : 1.2f, IsAntialias = true })
        {
            canvas.DrawCircle(center, radius, ringPaint);
        }

        canvas.Save();
        canvas.Translate(center.X, center.Y);
        canvas.RotateDegrees(angleDeg);

        float barW = radius * 0.34f;
        float topLen = radius * 1.12f;
        float botLen = radius * 0.72f;

        SKRect shadowBar = new(-barW * 0.5f + 3.0f, -topLen + 4.0f, barW * 0.5f + 3.0f, botLen + 4.0f);
        using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 120), IsAntialias = true })
        {
            canvas.DrawRoundRect(shadowBar, 3.0f, 3.0f, shadowPaint);
        }

        SKRect bodyBar = new(-barW * 0.52f, -topLen, barW * 0.52f, botLen);
        using (SKPaint bodyPaint = new() { Color = new SKColor(22, 24, 28), IsAntialias = true })
        {
            canvas.DrawRoundRect(bodyBar, 3.0f, 3.0f, bodyPaint);
        }

        SKRect silverCap = new(-barW * 0.40f, -topLen + 2.0f, barW * 0.40f, botLen - 3.0f);
        using (SKShader silverShader = SKShader.CreateLinearGradient(new SKPoint(silverCap.Left, silverCap.Top), new SKPoint(silverCap.Right, silverCap.Top), new[] { new SKColor(238, 240, 244), new SKColor(192, 196, 204), new SKColor(228, 232, 238) }, new[] { 0.0f, 0.5f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint silverPaint = new() { Shader = silverShader, IsAntialias = true })
        {
            canvas.DrawRoundRect(silverCap, 2.0f, 2.0f, silverPaint);
        }

        using (SKPaint pointerTick = new() { Color = new SKColor(22, 24, 28), StrokeWidth = 2.6f, IsAntialias = true })
        {
            canvas.DrawLine(0.0f, -topLen + 2.0f, 0.0f, -topLen + 16.0f, pointerTick);
        }

        canvas.Restore();
    }

    private static void DrawDoubleArrowsVector(SKCanvas canvas, float cx, float cy, float size, bool pointingRight, SKColor color)
    {
        float halfH = size * 0.34f;
        float w = size * 0.46f;
        using SKPaint strokePaint = new() { Color = color, Style = SKPaintStyle.Stroke, StrokeWidth = 1.3f, StrokeJoin = SKStrokeJoin.Round, IsAntialias = true };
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

    private static void DrawTransportPlaySymbolVector(SKCanvas canvas, float midX, float bottomY, SKColor color)
    {
        using SKPaint paint = new() { Color = color, Style = SKPaintStyle.Stroke, StrokeWidth = 1.3f, StrokeCap = SKStrokeCap.Round, StrokeJoin = SKStrokeJoin.Round, IsAntialias = true };

        canvas.DrawCircle(midX, bottomY, 6.2f, paint);
        canvas.DrawCircle(midX, bottomY, 1.9f, paint);

        float legY = bottomY + 14.0f;
        float arrowEndX = midX + 32.0f;
        canvas.DrawLine(midX, bottomY + 6.2f, midX, legY, paint);
        canvas.DrawLine(midX, legY, arrowEndX, legY, paint);

        canvas.DrawLine(arrowEndX - 4.5f, legY - 3.2f, arrowEndX, legY, paint);
        canvas.DrawLine(arrowEndX - 4.5f, legY + 3.2f, arrowEndX, legY, paint);

        float dCx = arrowEndX + 12.0f;
        float dR = 6.0f;
        using SKPath diamond = new();
        diamond.MoveTo(dCx, legY - dR);
        diamond.LineTo(dCx + dR, legY);
        diamond.LineTo(dCx, legY + dR);
        diamond.LineTo(dCx - dR, legY);
        diamond.Close();
        canvas.DrawPath(diamond, paint);
    }
}