using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Core;
using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Astra11013D.Widgets;

/// <summary>
/// Horizontal decorative slot role for Astra-110-1 record level faders.
/// </summary>
public enum Astra110DecorativeSliderRole
{
    None,
    RecordLevelLeft,
    RecordLevelRight
}

/// <summary>
/// Astra-110-1 brushed silver contoured fader supporting active vertical tone/volume and decorative horizontal record sliders.
/// </summary>
public class Astra110SliderElement : SliderElement
{
    public Astra110DecorativeButtonsState? DecorativeState { get; init; }
    public Astra110DecorativeSliderRole DecorativeRole { get; init; } = Astra110DecorativeSliderRole.None;
    public bool DrawTrackSlot { get; init; } = true;

    /// <summary>
    /// Handles pointer press, supporting right-click reset for both DSP-bound and decorative record sliders.
    /// </summary>
    public override bool OnPointerDown(SKPoint point, bool isRightButton)
    {
        if (Target == DeckControlTarget.None && DecorativeRole != Astra110DecorativeSliderRole.None && HitTest(point))
        {
            if (isRightButton)
            {
                if (ResetOnRightClick)
                {
                    SetDecorativeValue(DefaultValue);
                }
                return true;
            }

            IsPressed = true;
            SetDecorativeValue(ComputeLocalValue(point));
            return true;
        }

        return base.OnPointerDown(point, isRightButton);
    }

    /// <summary>
    /// Starts dragging from the clicked position along the slider track.
    /// </summary>
    protected override void BeginDrag(SKPoint point)
    {
        if (Target == DeckControlTarget.None && DecorativeRole != Astra110DecorativeSliderRole.None)
        {
            SetDecorativeValue(ComputeLocalValue(point));
            return;
        }

        base.BeginDrag(point);
    }

    /// <summary>
    /// Continuously updates the slider value during pointer drag.
    /// </summary>
    protected override void UpdateDrag(SKPoint point, DeckRenderState state)
    {
        if (Target == DeckControlTarget.None && DecorativeRole != Astra110DecorativeSliderRole.None)
        {
            SetDecorativeValue(ComputeLocalValue(point));
            return;
        }

        base.UpdateDrag(point, state);
    }

    /// <summary>
    /// Renders the Astra-110-1 recessed track slot, optional horizontal 0..10 scale, and silver contoured cap.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        float value = DecorativeRole != Astra110DecorativeSliderRole.None ? GetDecorativeValue() : GetNormalizedValue(state);

        if (IsHorizontal)
        {
            RenderAstraHorizontal(canvas, value);
            return;
        }

        RenderAstraVertical(canvas, value);
    }

    private void RenderAstraVertical(SKCanvas canvas, float value)
    {
        float pad = KnobHeight * 0.5f + 4.0f;
        float topY = Bounds.Top + pad;
        float bottomY = Bounds.Bottom - pad;
        float cx = Bounds.MidX;

        SKRect slotRect = new(cx - 2.6f, topY - 2.0f, cx + 2.6f, bottomY + 2.0f);
        DrawDarkSlot(canvas, slotRect);

        float knobY = bottomY - value * (bottomY - topY);
        SKRect capRect = new(cx - KnobWidth * 0.5f, knobY - KnobHeight * 0.5f, cx + KnobWidth * 0.5f, knobY + KnobHeight * 0.5f);
        DrawContouredSilverCap(canvas, capRect, horizontal: false);
    }

    private void RenderAstraHorizontal(SKCanvas canvas, float value)
    {
        float pad = KnobWidth * 0.5f + 9.0f;
        float leftX = Bounds.Left + pad;
        float rightX = Bounds.Right - pad;
        float slotY = Bounds.MidY + 5.0f;

        if (ShowScale)
        {
            RenderHorizontalTopScale(canvas, leftX, rightX, Bounds.Top + 1.5f);
        }

        if (DrawTrackSlot)
        {
            SKRect slotRect = new(leftX - 2.0f, slotY - 2.4f, rightX + 2.0f, slotY + 2.4f);
            DrawDarkSlot(canvas, slotRect);
        }

        float knobX = leftX + value * (rightX - leftX);
        SKRect capRect = new(knobX - KnobWidth * 0.5f, slotY - KnobHeight * 0.5f, knobX + KnobWidth * 0.5f, slotY + KnobHeight * 0.5f);
        DrawContouredSilverCap(canvas, capRect, horizontal: true);
    }

    private void RenderHorizontalTopScale(SKCanvas canvas, float leftX, float rightX, float topY)
    {
        using SKPaint tickPaint = new() { Color = ScaleColor, StrokeWidth = 1.15f, IsAntialias = true };
        SKFont numFont = DeckFonts.GetSans(8.0f, true);

        const int steps = 10;
        const float tickHeight = 20.0f;
        for (int i = 0; i <= steps; i++)
        {
            float x = leftX + (rightX - leftX) * i / steps;
            canvas.DrawLine(x, topY, x, topY + tickHeight, tickPaint);
        }

        DeckFonts.DrawText(canvas, "0", leftX - 4.5f, topY + 10.5f, numFont, ScaleColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "10", rightX + 6.5f, topY + 10.5f, numFont, ScaleColor, SKTextAlign.Center);
    }

    private static void DrawDarkSlot(SKCanvas canvas, SKRect slotRect)
    {
        using (SKPaint slotFill = new() { Color = new SKColor(12, 13, 15), IsAntialias = true })
        {
            canvas.DrawRoundRect(slotRect, 1.5f, 1.5f, slotFill);
        }

        using SKPaint slotRim = new() { Color = new SKColor(242, 244, 246, 135), Style = SKPaintStyle.Stroke, StrokeWidth = 0.8f, IsAntialias = true };
        canvas.DrawRoundRect(slotRect, 1.5f, 1.5f, slotRim);
    }

    private void DrawContouredSilverCap(SKCanvas canvas, SKRect capRect, bool horizontal)
    {
        SKRect shadowRect = new(capRect.Left + 1.5f, capRect.Top + 2.5f, capRect.Right + 1.5f, capRect.Bottom + 3.0f);
        using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 125), IsAntialias = true })
        {
            canvas.DrawRoundRect(shadowRect, 2.0f, 2.0f, shadowPaint);
        }

        SKColor cTop = IsHovered || IsPressed ? new SKColor(244, 246, 250) : new SKColor(228, 232, 236);
        SKColor cMid = new(174, 178, 184);
        SKColor cBot = new(118, 122, 128);

        SKPoint gradStart = new(capRect.Left, capRect.Top);
        SKPoint gradEnd = horizontal ? new SKPoint(capRect.Right, capRect.Top) : new SKPoint(capRect.Left, capRect.Bottom);

        using (SKShader shader = SKShader.CreateLinearGradient(gradStart, gradEnd, new[] { cTop, cMid, cBot }, new[] { 0.0f, 0.5f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint fillPaint = new() { Shader = shader, IsAntialias = true })
        {
            canvas.DrawRoundRect(capRect, 2.0f, 2.0f, fillPaint);
        }

        // Characteristic central saddle groove and index line
        using (SKPaint grooveDark = new() { Color = new SKColor(42, 46, 52), StrokeWidth = 2.0f, IsAntialias = true })
        using (SKPaint grooveLight = new() { Color = new SKColor(245, 248, 252, 190), StrokeWidth = 1.0f, IsAntialias = true })
        {
            if (horizontal)
            {
                canvas.DrawLine(capRect.MidX, capRect.Top + 2.0f, capRect.MidX, capRect.Bottom - 2.0f, grooveDark);
                canvas.DrawLine(capRect.MidX - 1.5f, capRect.Top + 2.0f, capRect.MidX - 1.5f, capRect.Bottom - 2.0f, grooveLight);
            }
            else
            {
                canvas.DrawLine(capRect.Left + 2.0f, capRect.MidY, capRect.Right - 2.0f, capRect.MidY, grooveDark);
                canvas.DrawLine(capRect.Left + 2.0f, capRect.MidY - 1.5f, capRect.Right - 2.0f, capRect.MidY - 1.5f, grooveLight);
            }
        }

        SKColor edgeCol = IsPressed ? AccentColor : (IsHovered ? new SKColor(248, 250, 252) : new SKColor(72, 76, 82));
        using SKPaint borderPaint = new() { Color = edgeCol, Style = SKPaintStyle.Stroke, StrokeWidth = IsPressed ? 1.4f : 1.0f, IsAntialias = true };
        canvas.DrawRoundRect(capRect, 2.0f, 2.0f, borderPaint);
    }

    private float ComputeLocalValue(SKPoint point)
    {
        if (IsHorizontal)
        {
            float padX = KnobWidth * 0.5f + 9.0f;
            float leftX = Bounds.Left + padX;
            float rightX = Bounds.Right - padX;
            return Math.Clamp((point.X - leftX) / MathF.Max(1.0f, rightX - leftX), 0.0f, 1.0f);
        }

        float padY = KnobHeight * 0.5f + 4.0f;
        float topY = Bounds.Top + padY;
        float bottomY = Bounds.Bottom - padY;
        return Math.Clamp(1.0f - (point.Y - topY) / MathF.Max(1.0f, bottomY - topY), 0.0f, 1.0f);
    }

    private float GetDecorativeValue()
    {
        if (DecorativeState is null)
        {
            return DefaultValue;
        }

        return DecorativeRole == Astra110DecorativeSliderRole.RecordLevelLeft ? DecorativeState.RecordLevelLeft : DecorativeState.RecordLevelRight;
    }

    private void SetDecorativeValue(float value)
    {
        if (DecorativeState is null)
        {
            return;
        }

        float clamped = Math.Clamp(value, 0.0f, 1.0f);
        if (DecorativeRole == Astra110DecorativeSliderRole.RecordLevelLeft)
        {
            DecorativeState.RecordLevelLeft = clamped;
        }
        else if (DecorativeRole == Astra110DecorativeSliderRole.RecordLevelRight)
        {
            DecorativeState.RecordLevelRight = clamped;
        }
    }
}