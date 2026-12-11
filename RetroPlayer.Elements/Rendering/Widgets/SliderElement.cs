using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Core;
using SkiaSharp;

namespace RetroPlayer.Elements.Rendering.Widgets;

/// <summary>
/// Linear slider control widget (vertical or horizontal) with vintage scale ticks and ribbed cap.
/// </summary>
public class SliderElement : DeckAdjustableBase
{
    public bool IsHorizontal { get; init; }
    public bool ShowScale { get; init; } = true;
    public bool ShowScaleNumbers { get; init; } = true;
    public int TickCount { get; init; } = 11;

    public string TopMarkLabel { get; init; } = "10";
    public string MidMarkLabel { get; init; } = "5";
    public string BottomMarkLabel { get; init; } = "0";

    public float KnobWidth { get; init; } = 22.0f;
    public float KnobHeight { get; init; } = 14.0f;
    public SKColor SlotColor { get; init; } = new SKColor(12, 13, 15);
    public SKColor KnobColor { get; init; } = new SKColor(28, 30, 34);
    public SKColor IndicatorLineColor { get; init; } = new SKColor(235, 235, 235);

    /// <summary>
    /// Jumps immediately to the clicked track position when dragging begins.
    /// </summary>
    protected override void BeginDrag(SKPoint point) => EmitValue(ComputeValueFromPoint(point));

    /// <summary>
    /// Updates the slider value continuously as the pointer moves.
    /// </summary>
    protected override void UpdateDrag(SKPoint point, DeckRenderState state) => EmitValue(ComputeValueFromPoint(point));

    /// <summary>
    /// Renders the slider slot, graduation scale, numeric markings, and ribbed cap.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        float value = GetNormalizedValue(state);
        if (IsHorizontal)
        {
            RenderHorizontal(canvas, value);
            return;
        }

        RenderVertical(canvas, value);
    }

    private void RenderVertical(SKCanvas canvas, float value)
    {
        float pad = KnobHeight * 0.5f + 4.0f;
        float topY = Bounds.Top + pad;
        float bottomY = Bounds.Bottom - pad;
        float centerX = Bounds.MidX;

        SKRect slotRect = new(centerX - 2.2f, topY - 2.0f, centerX + 2.2f, bottomY + 2.0f);
        using (SKPaint slotPaint = new() { Color = SlotColor, IsAntialias = true })
        {
            canvas.DrawRoundRect(slotRect, 1.5f, 1.5f, slotPaint);
        }

        using (SKPaint slotEdge = new() { Color = new SKColor(255, 255, 255, 26), Style = SKPaintStyle.Stroke, StrokeWidth = 0.8f })
        {
            canvas.DrawRoundRect(slotRect, 1.5f, 1.5f, slotEdge);
        }

        if (ShowScale)
        {
            RenderVerticalScale(canvas, centerX, topY, bottomY);
        }

        float knobY = bottomY - value * (bottomY - topY);
        SKRect knobRect = new(centerX - KnobWidth * 0.5f, knobY - KnobHeight * 0.5f, centerX + KnobWidth * 0.5f, knobY + KnobHeight * 0.5f);
        RenderSliderCap(canvas, knobRect, horizontal: false);
    }

    private void RenderHorizontal(SKCanvas canvas, float value)
    {
        float pad = KnobWidth * 0.5f + 4.0f;
        float leftX = Bounds.Left + pad;
        float rightX = Bounds.Right - pad;
        float centerY = Bounds.MidY;

        SKRect slotRect = new(leftX - 2.0f, centerY - 2.2f, rightX + 2.0f, centerY + 2.2f);
        using (SKPaint slotPaint = new() { Color = SlotColor, IsAntialias = true })
        {
            canvas.DrawRoundRect(slotRect, 1.5f, 1.5f, slotPaint);
        }

        if (ShowScale)
        {
            RenderHorizontalScale(canvas, centerY, leftX, rightX);
        }

        float knobX = leftX + value * (rightX - leftX);
        SKRect knobRect = new(knobX - KnobHeight * 0.5f, centerY - KnobWidth * 0.5f, knobX + KnobHeight * 0.5f, centerY + KnobWidth * 0.5f);
        RenderSliderCap(canvas, knobRect, horizontal: true);
    }

    private void RenderVerticalScale(SKCanvas canvas, float centerX, float topY, float bottomY)
    {
        int steps = Math.Max(2, TickCount - 1);
        using SKPaint tickPaint = new() { Color = ScaleColor, StrokeWidth = 1.0f, IsAntialias = false };
        SKFont font = DeckFonts.GetSans(7.5f, false);

        for (int i = 0; i <= steps; i++)
        {
            float t = (float)i / steps;
            float y = bottomY - t * (bottomY - topY);
            bool isMajor = i == 0 || i == steps || i * 2 == steps;
            float inner = 6.0f;
            float outer = isMajor ? 13.0f : 10.0f;

            canvas.DrawLine(centerX - outer, y, centerX - inner, y, tickPaint);
            canvas.DrawLine(centerX + inner, y, centerX + outer, y, tickPaint);

            if (ShowScaleNumbers && isMajor)
            {
                string mark = i == steps ? TopMarkLabel : (i == 0 ? BottomMarkLabel : MidMarkLabel);
                if (!string.IsNullOrEmpty(mark))
                {
                    DeckFonts.DrawText(canvas, mark, centerX - outer - 2.5f, y + 2.5f, font, ScaleColor, SKTextAlign.Right);
                }
            }
        }
    }

    private void RenderHorizontalScale(SKCanvas canvas, float centerY, float leftX, float rightX)
    {
        int steps = Math.Max(2, TickCount - 1);
        using SKPaint tickPaint = new() { Color = ScaleColor, StrokeWidth = 1.0f, IsAntialias = false };
        SKFont font = DeckFonts.GetSans(7.5f, false);

        for (int i = 0; i <= steps; i++)
        {
            float t = (float)i / steps;
            float x = leftX + t * (rightX - leftX);
            bool isMajor = i == 0 || i == steps || i * 2 == steps;
            float inner = 6.0f;
            float outer = isMajor ? 12.0f : 9.0f;

            canvas.DrawLine(x, centerY - outer, x, centerY - inner, tickPaint);
            canvas.DrawLine(x, centerY + inner, x, centerY + outer, tickPaint);

            if (ShowScaleNumbers && isMajor)
            {
                string mark = i == 0 ? BottomMarkLabel : (i == steps ? TopMarkLabel : MidMarkLabel);
                if (!string.IsNullOrEmpty(mark))
                {
                    DeckFonts.DrawText(canvas, mark, x, centerY - outer - 3.0f, font, ScaleColor, SKTextAlign.Center);
                }
            }
        }
    }

    private void RenderSliderCap(SKCanvas canvas, SKRect knobRect, bool horizontal)
    {
        SKRect shadowRect = new(knobRect.Left + 1.0f, knobRect.Top + 2.0f, knobRect.Right + 1.0f, knobRect.Bottom + 2.5f);
        using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 110), IsAntialias = true })
        {
            canvas.DrawRoundRect(shadowRect, 2.0f, 2.0f, shadowPaint);
        }

        SKColor topColor = ShiftColor(KnobColor, IsHovered || IsPressed ? 24 : 16);
        SKColor bottomColor = ShiftColor(KnobColor, -14);
        using (SKShader shader = SKShader.CreateLinearGradient(new SKPoint(knobRect.Left, knobRect.Top), new SKPoint(knobRect.Left, knobRect.Bottom), new[] { topColor, bottomColor }, SKShaderTileMode.Clamp))
        using (SKPaint fillPaint = new() { Shader = shader, IsAntialias = true })
        {
            canvas.DrawRoundRect(knobRect, 2.0f, 2.0f, fillPaint);
        }

        using (SKPaint ridgePaint = new() { Color = new SKColor(0, 0, 0, 95), StrokeWidth = 1.0f })
        {
            if (horizontal)
            {
                float midX = knobRect.MidX;
                canvas.DrawLine(midX - 3.0f, knobRect.Top + 2.0f, midX - 3.0f, knobRect.Bottom - 2.0f, ridgePaint);
                canvas.DrawLine(midX + 3.0f, knobRect.Top + 2.0f, midX + 3.0f, knobRect.Bottom - 2.0f, ridgePaint);
            }
            else
            {
                float midY = knobRect.MidY;
                canvas.DrawLine(knobRect.Left + 2.0f, midY - 3.0f, knobRect.Right - 2.0f, midY - 3.0f, ridgePaint);
                canvas.DrawLine(knobRect.Left + 2.0f, midY + 3.0f, knobRect.Right - 2.0f, midY + 3.0f, ridgePaint);
            }
        }

        using (SKPaint linePaint = new() { Color = IndicatorLineColor, StrokeWidth = 1.6f, IsAntialias = true })
        {
            if (horizontal)
            {
                canvas.DrawLine(knobRect.MidX, knobRect.Top + 2.0f, knobRect.MidX, knobRect.Bottom - 2.0f, linePaint);
            }
            else
            {
                canvas.DrawLine(knobRect.Left + 2.5f, knobRect.MidY, knobRect.Right - 2.5f, knobRect.MidY, linePaint);
            }
        }

        SKColor edgeColor = IsPressed ? AccentColor : (IsHovered ? new SKColor(150, 155, 165) : new SKColor(72, 76, 82));
        using SKPaint borderPaint = new() { Color = edgeColor, Style = SKPaintStyle.Stroke, StrokeWidth = IsPressed ? 1.3f : 0.9f, IsAntialias = true };
        canvas.DrawRoundRect(knobRect, 2.0f, 2.0f, borderPaint);
    }

    private float ComputeValueFromPoint(SKPoint point)
    {
        if (IsHorizontal)
        {
            float padX = KnobWidth * 0.5f + 4.0f;
            float leftX = Bounds.Left + padX;
            float rightX = Bounds.Right - padX;
            return Math.Clamp((point.X - leftX) / MathF.Max(1.0f, rightX - leftX), 0.0f, 1.0f);
        }

        float padY = KnobHeight * 0.5f + 4.0f;
        float topY = Bounds.Top + padY;
        float bottomY = Bounds.Bottom - padY;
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