using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using SkiaSharp;

namespace RetroPlayer.Nota203.Widgets;

/// <summary>
/// Nota-203 circular recessed push button supporting radio-style track groups, power/NR toggles, and visual-only auxiliary keys.
/// </summary>
public class NotaPushButtonElement : DeckElementBase, IActionDeckElement
{
    public override bool IsInteractive => true;

    public DeckButtonAction Action { get; init; } = DeckButtonAction.None;
    public NotaTrackSwitchState? TrackState { get; init; }
    public NotaTrackButtonMode? TrackMode { get; init; }
    public NotaAuxButtonsState? AuxState { get; init; }
    public int AuxIndex { get; init; } = -1;

    public SKColor BodyColor { get; init; } = new SKColor(28, 30, 34);
    public SKColor AccentColor { get; init; } = new SKColor(225, 145, 50);

    public event Action<DeckButtonAction, bool>? ActionTriggered;

    /// <summary>
    /// Performs circular hit-testing around the button center.
    /// </summary>
    public override bool HitTest(SKPoint point)
    {
        float radius = MathF.Min(Bounds.Width, Bounds.Height) * 0.5f + 3.0f;
        float dx = point.X - Bounds.MidX;
        float dy = point.Y - Bounds.MidY;
        return dx * dx + dy * dy <= radius * radius;
    }

    /// <summary>
    /// Captures pointer press inside the circular button.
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
    /// Releases pointer press and applies radio-group selection, auxiliary latch, or bound deck action.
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
                DeckButtonAction trackAction = TrackMode.Value == NotaTrackButtonMode.Stereo ? DeckButtonAction.SetStereo : DeckButtonAction.SetMono;
                ActionTriggered?.Invoke(trackAction, isRightButton);
            }
            return true;
        }

        if (AuxState is not null && AuxIndex >= 0)
        {
            AuxState.ActiveIndex = AuxIndex;
            return true;
        }

        if (Action != DeckButtonAction.None)
        {
            ActionTriggered?.Invoke(Action, isRightButton);
        }

        return true;
    }

    /// <summary>
    /// Renders the circular recessed bezel, protruding cylindrical plunger, specular bevel, and active highlight.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        bool latched = IsButtonLatched(state);
        float depth = IsPressed ? 1.0f : (latched ? 0.65f : 0.0f);

        float cx = Bounds.MidX;
        float cy = Bounds.MidY;
        float r = MathF.Min(Bounds.Width, Bounds.Height) * 0.5f;

        // Deep circular chassis collar
        using (SKPaint collarPaint = new() { Color = new SKColor(12, 13, 16), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, r + 4.0f, collarPaint);
        }

        using (SKPaint collarRim = new() { Color = new SKColor(72, 76, 84, 150), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, r + 4.0f, collarRim);
        }

        // Protruding skirt shadow when unpressed
        float sinkOffset = depth * 2.2f;
        float capCy = cy + sinkOffset;
        if (depth < 0.8f)
        {
            using SKPaint dropShadow = new() { Color = new SKColor(0, 0, 0, 120), IsAntialias = true };
            canvas.DrawCircle(cx + 1.0f, capCy + 3.0f, r, dropShadow);
        }

        SKColor baseCol = BodyColor;
        if (IsHovered && !IsPressed)
        {
            baseCol = ShiftColor(baseCol, 18);
        }
        else if (depth > 0.0f)
        {
            baseCol = ShiftColor(baseCol, -10);
        }

        using (SKShader capShader = SKShader.CreateRadialGradient(new SKPoint(cx - r * 0.25f, capCy - r * 0.25f), r * 1.4f, new[] { ShiftColor(baseCol, 28), ShiftColor(baseCol, -14) }, SKShaderTileMode.Clamp))
        using (SKPaint capPaint = new() { Shader = capShader, IsAntialias = true })
        {
            canvas.DrawCircle(cx, capCy, r, capPaint);
        }

        // Concentric inner face indentation
        SKColor rimCol = latched ? AccentColor : (IsHovered ? new SKColor(175, 180, 188) : new SKColor(68, 72, 78));
        using (SKPaint edgePaint = new() { Color = rimCol, Style = SKPaintStyle.Stroke, StrokeWidth = latched ? 1.5f : 1.0f, IsAntialias = true })
        {
            canvas.DrawCircle(cx, capCy, r - 0.5f, edgePaint);
        }

        using SKPaint innerFace = new() { Color = new SKColor(255, 255, 255, 22), Style = SKPaintStyle.Stroke, StrokeWidth = 0.9f, IsAntialias = true };
        canvas.DrawCircle(cx, capCy, r * 0.68f, innerFace);
    }

    private bool IsButtonLatched(DeckRenderState state)
    {
        if (TrackState is not null && TrackMode is not null)
        {
            return TrackState.SelectedMode == TrackMode.Value;
        }

        if (AuxState is not null && AuxIndex >= 0)
        {
            return AuxState.ActiveIndex == AuxIndex;
        }

        return state.IsActionActive(Action);
    }

    private static SKColor ShiftColor(SKColor color, int delta)
    {
        byte r = (byte)Math.Clamp(color.Red + delta, 0, 255);
        byte g = (byte)Math.Clamp(color.Green + delta, 0, 255);
        byte b = (byte)Math.Clamp(color.Blue + delta, 0, 255);
        return new SKColor(r, g, b, color.Alpha);
    }
}