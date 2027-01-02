using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using SkiaSharp;

namespace RetroPlayer.Devices.Devices.ReelToReel.Jupiter106.Widgets;

/// <summary>
/// Jupiter MK-106S vertical graphic equalizer fader with recessed track channel and stepped blue slider cap.
/// </summary>
public class Jupiter106EqualizerSliderElement : DeckElementBase
{
    public override bool IsInteractive => true;

    public Jupiter106EqualizerState? EqualizerState { get; init; }
    public Jupiter106EqBand Band { get; init; } = Jupiter106EqBand.Hz40;

    public float CapWidth { get; init; } = 24.0f;
    public float CapHeight { get; init; } = 26.0f;
    public SKColor ChannelColor { get; init; } = new SKColor(52, 54, 56);
    public SKColor CapColor { get; init; } = new SKColor(48, 136, 198);
    public SKColor AccentColor { get; init; } = new SKColor(135, 206, 250);

    /// <summary>
    /// Starts dragging on left-click or resets the frequency band to 0 dB (0.5) on right-click.
    /// </summary>
    public override bool OnPointerDown(SKPoint point, bool isRightButton)
    {
        if (!HitTest(point))
        {
            return false;
        }

        if (isRightButton)
        {
            EqualizerState?.SetBandValue(Band, 0.50f);
            return true;
        }

        IsPressed = true;
        EqualizerState?.SetBandValue(Band, ComputeValueFromPoint(point));
        return true;
    }

    /// <summary>
    /// Updates the equalizer band value continuously while dragging.
    /// </summary>
    public override bool OnPointerMove(SKPoint point, DeckRenderState state)
    {
        if (!IsPressed)
        {
            return false;
        }

        EqualizerState?.SetBandValue(Band, ComputeValueFromPoint(point));
        return true;
    }

    /// <summary>
    /// Ends dragging when the mouse button is released.
    /// </summary>
    public override bool OnPointerUp(SKPoint point, bool isRightButton)
    {
        if (!IsPressed)
        {
            return false;
        }

        IsPressed = false;
        return true;
    }

    /// <summary>
    /// Renders the recessed fader channel, central slot, and stepped blue slider cap.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        float value = EqualizerState?.GetBandValue(Band) ?? 0.50f;
        float cx = Bounds.MidX;
        float pad = CapHeight * 0.5f + 8.0f;
        float topY = Bounds.Top + pad;
        float bottomY = Bounds.Bottom - pad;

        // Recessed channel strip
        SKRect channelRect = new(cx - 10.0f, Bounds.Top, cx + 10.0f, Bounds.Bottom);
        using (SKPaint channelPaint = new() { Color = ChannelColor, IsAntialias = true })
        {
            canvas.DrawRoundRect(channelRect, 2.0f, 2.0f, channelPaint);
        }

        using (SKPaint channelShadow = new() { Color = new SKColor(18, 19, 20, 180), Style = SKPaintStyle.Stroke, StrokeWidth = 1.3f })
        {
            canvas.DrawRoundRect(channelRect, 2.0f, 2.0f, channelShadow);
        }

        // Inner vertical slot groove
        SKRect slotRect = new(cx - 2.2f, topY - 4.0f, cx + 2.2f, bottomY + 4.0f);
        using (SKPaint slotFill = new() { Color = new SKColor(14, 15, 17), IsAntialias = true })
        {
            canvas.DrawRoundRect(slotRect, 1.5f, 1.5f, slotFill);
        }

        using (SKPaint slotHighlight = new() { Color = new SKColor(215, 220, 224, 120), StrokeWidth = 1.0f })
        {
            canvas.DrawLine(cx + 2.2f, slotRect.Top + 1.0f, cx + 2.2f, slotRect.Bottom - 1.0f, slotHighlight);
        }

        float knobY = bottomY - value * (bottomY - topY);
        SKRect capRect = new(cx - CapWidth * 0.5f, knobY - CapHeight * 0.5f, cx + CapWidth * 0.5f, knobY + CapHeight * 0.5f);
        RenderBlueFaderCap(canvas, capRect);
    }

    private void RenderBlueFaderCap(SKCanvas canvas, SKRect capRect)
    {
        SKRect shadowRect = new(capRect.Left + 1.5f, capRect.Top + 3.0f, capRect.Right + 1.5f, capRect.Bottom + 3.5f);
        using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 130), IsAntialias = true })
        {
            canvas.DrawRoundRect(shadowRect, 2.0f, 2.0f, shadowPaint);
        }

        SKColor baseCol = IsHovered || IsPressed ? ShiftColor(CapColor, 20) : CapColor;
        using (SKShader bodyShader = SKShader.CreateLinearGradient(new SKPoint(capRect.Left, capRect.Top), new SKPoint(capRect.Left, capRect.Bottom), new[] { ShiftColor(baseCol, 28), baseCol, ShiftColor(baseCol, -36) }, new[] { 0.0f, 0.45f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint bodyPaint = new() { Shader = bodyShader, IsAntialias = true })
        {
            canvas.DrawRoundRect(capRect, 2.0f, 2.0f, bodyPaint);
        }

        // Stepped center saddle block typical of Soviet MK-106S blue fader caps
        SKRect centerStep = new(capRect.Left + 1.0f, capRect.MidY - 5.0f, capRect.Right - 1.0f, capRect.MidY + 5.0f);
        using (SKPaint stepPaint = new() { Color = ShiftColor(baseCol, 16), IsAntialias = true })
        {
            canvas.DrawRect(centerStep, stepPaint);
        }

        using (SKPaint darkGroove = new() { Color = new SKColor(18, 48, 78, 175), StrokeWidth = 1.4f })
        {
            canvas.DrawLine(capRect.Left + 1.5f, centerStep.Top, capRect.Right - 1.5f, centerStep.Top, darkGroove);
            canvas.DrawLine(capRect.Left + 1.5f, centerStep.Bottom, capRect.Right - 1.5f, centerStep.Bottom, darkGroove);
        }

        // Crisp center index notch
        using (SKPaint indexLine = new() { Color = new SKColor(235, 244, 252, 210), StrokeWidth = 1.5f })
        {
            canvas.DrawLine(capRect.Left + 2.5f, capRect.MidY, capRect.Right - 2.5f, capRect.MidY, indexLine);
        }

        SKColor borderCol = IsPressed ? AccentColor : (IsHovered ? new SKColor(185, 224, 252) : new SKColor(24, 62, 98));
        using SKPaint borderPaint = new() { Color = borderCol, Style = SKPaintStyle.Stroke, StrokeWidth = IsPressed ? 1.4f : 1.0f, IsAntialias = true };
        canvas.DrawRoundRect(capRect, 2.0f, 2.0f, borderPaint);
    }

    private float ComputeValueFromPoint(SKPoint point)
    {
        float pad = CapHeight * 0.5f + 8.0f;
        float topY = Bounds.Top + pad;
        float bottomY = Bounds.Bottom - pad;
        return Math.Clamp(1.0f - (point.Y - topY) / MathF.Max(1.0f, bottomY - topY), 0.0f, 1.0f);
    }

    private static SKColor ShiftColor(SKColor color, int delta)
    {
        byte r = (byte)Math.Clamp(color.Red + delta, 0, 255);
        byte g = (byte)Math.Clamp(color.Green + delta, 0, 255);
        byte b = (byte)Math.Clamp(color.Blue + delta, 0, 255);
        return new SKColor(r, g, b, color.Alpha);
    }
}