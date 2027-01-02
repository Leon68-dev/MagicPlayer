using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using SkiaSharp;

namespace RetroPlayer.Devices.Devices.ReelToReel.Mayak205.Widgets;

/// <summary>
/// Shared latching state for Mayak-205 track selector switches (1-4 and 3-2): both pressed = Stereo, one pressed = Mono.
/// </summary>
public sealed class MayakTrackSwitchState
{
    public bool IsTrack14Pressed { get; set; } = true;
    public bool IsTrack32Pressed { get; set; } = true;

    public bool IsStereo => IsTrack14Pressed && IsTrack32Pressed;

    /// <summary>
    /// Initializes button latches to match saved Mono/Stereo setting on startup.
    /// </summary>
    public void ApplyMonoState(bool isMono)
    {
        IsTrack14Pressed = true;
        IsTrack32Pressed = !isMono;
    }

    /// <summary>
    /// Engages both 1-4 and 3-2 buttons when the left Stereo switch is activated.
    /// </summary>
    public void EngageStereo()
    {
        IsTrack14Pressed = true;
        IsTrack32Pressed = true;
    }

    /// <summary>
    /// Handles clicking 1-4 or 3-2: drops out of Stereo on click, ignores clicking the active Mono button, or switches Mono tracks.
    /// </summary>
    public bool PressTrackButton(bool isTrack14)
    {
        if (IsStereo)
        {
            if (isTrack14)
            {
                IsTrack14Pressed = false;
            }
            else
            {
                IsTrack32Pressed = false;
            }

            return true;
        }

        bool isClickedAlreadyPressed = isTrack14 ? IsTrack14Pressed : IsTrack32Pressed;
        if (isClickedAlreadyPressed)
        {
            return false;
        }

        IsTrack14Pressed = isTrack14;
        IsTrack32Pressed = !isTrack14;
        return true;
    }
}

/// <summary>
/// Latching track selector push button (1-4 or 3-2) for Mayak-205.
/// </summary>
public class MayakTrackButtonElement : DeckElementBase, IActionDeckElement
{
    public override bool IsInteractive => true;

    public DeckButtonAction Action => TrackState?.IsStereo == true ? DeckButtonAction.SetStereo : DeckButtonAction.SetMono;
    public MayakTrackSwitchState? TrackState { get; init; }
    public bool IsTrack14 { get; init; } = true;

    public SKColor BodyColor { get; init; } = new SKColor(30, 32, 36);
    public SKColor AccentColor { get; init; } = new SKColor(225, 145, 50);

    public event Action<DeckButtonAction, bool>? ActionTriggered;

    /// <summary>
    /// Captures pointer press inside the button bounds.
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
    /// Updates the shared track latch state and emits SetStereo or SetMono when released over the button.
    /// </summary>
    public override bool OnPointerUp(SKPoint point, bool isRightButton)
    {
        if (!IsPressed)
        {
            return false;
        }

        IsPressed = false;
        if (HitTest(point) && TrackState is not null && TrackState.PressTrackButton(IsTrack14))
        {
            ActionTriggered?.Invoke(Action, isRightButton);
        }

        return true;
    }

    /// <summary>
    /// Renders the recessed switch bezel, latched depth, and active indicator rim.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        bool latched = TrackState is not null && (IsTrack14 ? TrackState.IsTrack14Pressed : TrackState.IsTrack32Pressed);
        float depth = IsPressed ? 1.0f : (latched ? 0.65f : 0.0f);

        SKRect bezelRect = new(Bounds.Left - 1.5f, Bounds.Top - 1.5f, Bounds.Right + 1.5f, Bounds.Bottom + 1.5f);
        using (SKPaint bezelPaint = new() { Color = new SKColor(18, 20, 24), IsAntialias = true })
        {
            canvas.DrawRoundRect(bezelRect, 3.0f, 3.0f, bezelPaint);
        }

        float sinkOffset = depth * 1.8f;
        SKRect capRect = new(Bounds.Left, Bounds.Top + sinkOffset, Bounds.Right, Bounds.Bottom + sinkOffset);

        SKColor baseColor = BodyColor;
        if (IsHovered && !IsPressed)
        {
            baseColor = ShiftColor(baseColor, 18);
        }
        else if (depth > 0.0f)
        {
            baseColor = ShiftColor(baseColor, (int)(-14 * depth));
        }

        SKColor topColor = ShiftColor(baseColor, depth > 0.5f ? -8 : 20);
        SKColor bottomColor = ShiftColor(baseColor, depth > 0.5f ? 8 : -18);

        using (SKShader shader = SKShader.CreateLinearGradient(new SKPoint(capRect.Left, capRect.Top), new SKPoint(capRect.Left, capRect.Bottom), new[] { topColor, bottomColor }, SKShaderTileMode.Clamp))
        using (SKPaint fillPaint = new() { Shader = shader, IsAntialias = true })
        {
            canvas.DrawRoundRect(capRect, 2.0f, 2.0f, fillPaint);
        }

        SKColor borderColor = latched ? AccentColor : (IsHovered ? new SKColor(175, 178, 185) : new SKColor(85, 89, 96));
        using SKPaint borderPaint = new() { Color = borderColor, Style = SKPaintStyle.Stroke, StrokeWidth = latched ? 1.5f : 1.0f, IsAntialias = true };
        canvas.DrawRoundRect(capRect, 2.0f, 2.0f, borderPaint);
    }

    private static SKColor ShiftColor(SKColor color, int delta)
    {
        byte r = (byte)Math.Clamp(color.Red + delta, 0, 255);
        byte g = (byte)Math.Clamp(color.Green + delta, 0, 255);
        byte b = (byte)Math.Clamp(color.Blue + delta, 0, 255);
        return new SKColor(r, g, b, color.Alpha);
    }
}