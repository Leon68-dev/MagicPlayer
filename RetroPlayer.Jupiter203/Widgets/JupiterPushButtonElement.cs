using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using SkiaSharp;

namespace RetroPlayer.Jupiter203.Widgets;

/// <summary>
/// Physical button style for Jupiter-203 controls.
/// </summary>
public enum JupiterButtonStyle
{
    SilverPin,
    RecordKey
}

/// <summary>
/// Jupiter-203 push button supporting silver-ringed cylindrical pins (Pause, Mute, Track radio group, Autostop, Counter reset) and the rectangular Record key.
/// </summary>
public class JupiterPushButtonElement : DeckElementBase, IActionDeckElement
{
    public override bool IsInteractive => true;

    public JupiterButtonStyle ButtonStyle { get; init; } = JupiterButtonStyle.SilverPin;
    public DeckButtonAction Action { get; init; } = DeckButtonAction.None;
    public JupiterTrackSwitchState? TrackState { get; init; }
    public JupiterTrackButtonMode? TrackMode { get; init; }
    public JupiterDecorativeButtonsState? DecorativeState { get; init; }
    public bool IsAutostopButton { get; init; }
    public bool IsRecordButton { get; init; }

    public SKColor AccentColor { get; init; } = new SKColor(225, 145, 50);

    public event Action<DeckButtonAction, bool>? ActionTriggered;

    /// <summary>
    /// Performs circular hit-testing for cylindrical pin buttons and rectangular hit-testing for the Record key.
    /// </summary>
    public override bool HitTest(SKPoint point)
    {
        if (ButtonStyle == JupiterButtonStyle.RecordKey)
        {
            return Bounds.Contains(point);
        }

        float radius = MathF.Min(Bounds.Width, Bounds.Height) * 0.5f + 4.0f;
        float dx = point.X - Bounds.MidX;
        float dy = point.Y - Bounds.MidY;
        return dx * dx + dy * dy <= radius * radius;
    }

    /// <summary>
    /// Captures pointer press inside the button.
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
    /// Releases pointer press and applies radio-group track selection, visual latch state, or bound audio action.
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

        if (TrackState is not null && TrackMode is not null)
        {
            if (TrackState.SelectedMode != TrackMode.Value)
            {
                TrackState.SelectedMode = TrackMode.Value;
                DeckButtonAction trackAction = TrackMode.Value == JupiterTrackButtonMode.Stereo ? DeckButtonAction.SetStereo : DeckButtonAction.SetMono;
                ActionTriggered?.Invoke(trackAction, isRightButton);
            }
            return true;
        }

        if (DecorativeState is not null)
        {
            if (IsAutostopButton)
            {
                DecorativeState.IsAutostopLatched = !DecorativeState.IsAutostopLatched;
                return true;
            }

            if (IsRecordButton)
            {
                DecorativeState.IsRecordLatched = !DecorativeState.IsRecordLatched;
                return true;
            }
        }

        if (Action != DeckButtonAction.None)
        {
            ActionTriggered?.Invoke(Action, isRightButton);
        }

        return true;
    }

    /// <summary>
    /// Renders either the silver-collared cylindrical pin plunger or the rectangular Record key with its red dot.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        bool latched = IsButtonLatched(state);
        float depth = IsPressed ? 1.0f : (latched ? 0.68f : 0.0f);

        if (ButtonStyle == JupiterButtonStyle.RecordKey)
        {
            RenderRecordKey(canvas, depth, latched);
            return;
        }

        RenderSilverPinButton(canvas, depth, latched);
    }

    private void RenderSilverPinButton(SKCanvas canvas, float depth, bool latched)
    {
        float cx = Bounds.MidX;
        float cy = Bounds.MidY;
        float r = MathF.Min(Bounds.Width, Bounds.Height) * 0.5f;

        // Outer dark chassis pocket
        using (SKPaint wellPaint = new() { Color = new SKColor(10, 11, 13), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, r + 4.5f, wellPaint);
        }

        // Metallic silver/chrome outer collar
        using (SKShader collarShader = SKShader.CreateLinearGradient(new SKPoint(cx - r, cy - r), new SKPoint(cx + r, cy + r), new[] { new SKColor(225, 229, 235), new SKColor(115, 120, 128), new SKColor(210, 214, 220) }, new[] { 0.0f, 0.5f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint collarPaint = new() { Shader = collarShader, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, r + 1.8f, collarPaint);
        }

        float sinkOffset = depth * 2.2f;
        float plungerCy = cy + sinkOffset;
        float tipR = r * 0.72f;

        if (depth < 0.75f)
        {
            using SKPaint dropShadow = new() { Color = new SKColor(0, 0, 0, 115), IsAntialias = true };
            canvas.DrawCircle(cx + 0.8f, plungerCy + 2.4f, tipR + 0.5f, dropShadow);
        }

        SKColor tipLight = IsHovered ? new SKColor(250, 250, 248) : new SKColor(238, 240, 242);
        SKColor tipDark = depth > 0.4f ? new SKColor(178, 182, 188) : new SKColor(198, 202, 208);

        using (SKShader tipShader = SKShader.CreateRadialGradient(new SKPoint(cx - tipR * 0.25f, plungerCy - tipR * 0.25f), tipR * 1.35f, new[] { tipLight, tipDark }, SKShaderTileMode.Clamp))
        using (SKPaint tipPaint = new() { Shader = tipShader, IsAntialias = true })
        {
            canvas.DrawCircle(cx, plungerCy, tipR, tipPaint);
        }

        // Authentic center dimple pinhole on the white pin face
        using (SKPaint dimplePaint = new() { Color = new SKColor(92, 96, 102), IsAntialias = true })
        {
            canvas.DrawCircle(cx, plungerCy, MathF.Max(1.6f, tipR * 0.22f), dimplePaint);
        }

        SKColor rimCol = latched ? AccentColor : (IsHovered ? new SKColor(245, 245, 245) : new SKColor(72, 76, 84));
        using SKPaint rimPaint = new() { Color = rimCol, Style = SKPaintStyle.Stroke, StrokeWidth = latched ? 1.8f : 1.0f, IsAntialias = true };
        canvas.DrawCircle(cx, cy, r + 1.8f, rimPaint);
    }

    private void RenderRecordKey(SKCanvas canvas, float depth, bool latched)
    {
        SKRect wellRect = new(Bounds.Left - 3.0f, Bounds.Top - 3.0f, Bounds.Right + 3.0f, Bounds.Bottom + 4.0f);
        using (SKPaint wellPaint = new() { Color = new SKColor(10, 11, 13), IsAntialias = true })
        {
            canvas.DrawRoundRect(wellRect, 4.0f, 4.0f, wellPaint);
        }

        using (SKPaint wellEdge = new() { Color = new SKColor(78, 82, 90, 135), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true })
        {
            canvas.DrawRoundRect(wellRect, 4.0f, 4.0f, wellEdge);
        }

        float sinkY = depth * 2.4f;
        SKRect keyRect = new(Bounds.Left, Bounds.Top + sinkY, Bounds.Right, Bounds.Bottom + sinkY);

        SKColor topCol = IsHovered ? new SKColor(46, 48, 54) : new SKColor(34, 36, 40);
        SKColor botCol = depth > 0.4f ? new SKColor(24, 26, 30) : new SKColor(18, 19, 22);

        using (SKShader keyShader = SKShader.CreateLinearGradient(new SKPoint(keyRect.Left, keyRect.Top), new SKPoint(keyRect.Left, keyRect.Bottom), new[] { topCol, botCol }, SKShaderTileMode.Clamp))
        using (SKPaint keyPaint = new() { Shader = keyShader, IsAntialias = true })
        {
            canvas.DrawRoundRect(keyRect, 3.0f, 3.0f, keyPaint);
        }

        SKColor borderCol = latched ? new SKColor(225, 62, 54) : (IsHovered ? new SKColor(165, 170, 178) : new SKColor(68, 72, 78));
        using (SKPaint borderPaint = new() { Color = borderCol, Style = SKPaintStyle.Stroke, StrokeWidth = latched ? 1.5f : 1.0f, IsAntialias = true })
        {
            canvas.DrawRoundRect(keyRect, 3.0f, 3.0f, borderPaint);
        }

        float dotR = MathF.Min(keyRect.Width, keyRect.Height) * 0.22f;
        using SKPaint redDotPaint = new() { Color = latched ? new SKColor(255, 58, 48) : new SKColor(218, 38, 32), IsAntialias = true };
        canvas.DrawCircle(keyRect.MidX, keyRect.MidY, dotR, redDotPaint);
    }

    private bool IsButtonLatched(DeckRenderState state)
    {
        if (TrackState is not null && TrackMode is not null)
        {
            return TrackState.SelectedMode == TrackMode.Value;
        }

        if (DecorativeState is not null)
        {
            if (IsAutostopButton)
            {
                return DecorativeState.IsAutostopLatched;
            }

            if (IsRecordButton)
            {
                return DecorativeState.IsRecordLatched;
            }
        }

        return state.IsActionActive(Action);
    }
}