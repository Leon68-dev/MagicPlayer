using MagicPlayer.Elements.Models;
using MagicPlayer.Elements.Rendering.Core;
using MagicPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace MagicPlayer.Vesna211.Widgets;

/// <summary>
/// Vesna-211 specific slider widget supporting paired shared scales, bordered treble ticks, and vintage tapered caps.
/// </summary>
public class VesnaSliderElement : SliderElement
{
    public bool ShowLeftTicks { get; init; } = true;
    public bool ShowRightTicks { get; init; } = true;
    public bool ShowOuterTickBorders { get; init; }
    public float ScaleNumbersOffsetX { get; init; }
    public float ScaleFontSize { get; init; } = 6.2f;
    public float MajorTickOuterOffset { get; init; } = 11.5f;
    public float MinorTickOuterOffset { get; init; } = 8.5f;

    /// <summary>
    /// Renders the Vesna-211 recessed slot, custom scale markings, and tapered plastic cap.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        float value = GetNormalizedValue(state);
        float pad = KnobHeight * 0.5f + 4.0f;
        float topY = Bounds.Top + pad;
        float bottomY = Bounds.Bottom - pad;
        float centerX = Bounds.MidX;

        RenderSlot(canvas, centerX, topY, bottomY);

        if (ShowScale)
        {
            RenderVesnaScale(canvas, centerX, topY, bottomY);
        }

        float knobY = bottomY - value * (bottomY - topY);
        RenderTaperedCap(canvas, centerX, knobY);
    }

    private void RenderSlot(SKCanvas canvas, float centerX, float topY, float bottomY)
    {
        SKRect rimRect = new(centerX - 3.0f, topY - 3.0f, centerX + 3.0f, bottomY + 3.0f);
        using (SKPaint rimPaint = new() { Color = new SKColor(108, 112, 118), IsAntialias = true })
        {
            canvas.DrawRoundRect(rimRect, 1.5f, 1.5f, rimPaint);
        }

        SKRect slotRect = new(centerX - 1.8f, topY - 2.0f, centerX + 1.8f, bottomY + 2.0f);
        using (SKPaint slotPaint = new() { Color = SlotColor, IsAntialias = true })
        {
            canvas.DrawRoundRect(slotRect, 1.0f, 1.0f, slotPaint);
        }
    }

    private void RenderVesnaScale(SKCanvas canvas, float centerX, float topY, float bottomY)
    {
        const int steps = 10;
        using SKPaint tickPaint = new() { Color = ScaleColor, StrokeWidth = 1.0f, IsAntialias = true };
        SKFont font = DeckFonts.GetSans(ScaleFontSize, false);
        SKFontMetrics metrics = font.Metrics;

        float inner = 5.0f;
        float minorOuter = MinorTickOuterOffset;
        float majorOuter = MajorTickOuterOffset;

        for (int i = 0; i <= steps; i++)
        {
            float t = (float)i / steps;
            float y = bottomY - t * (bottomY - topY);
            bool isEven = i % 2 == 0;

            float tickInner = ShowOuterTickBorders && !isEven ? MathF.Max(inner, majorOuter - 4.0f) : inner;
            float tickOuter = ShowOuterTickBorders ? majorOuter : (isEven ? majorOuter : minorOuter);

            if (ShowLeftTicks)
            {
                canvas.DrawLine(centerX - tickOuter, y, centerX - tickInner, y, tickPaint);
            }

            if (ShowRightTicks)
            {
                canvas.DrawLine(centerX + tickInner, y, centerX + tickOuter, y, tickPaint);
            }

            if (ShowScaleNumbers && isEven)
            {
                float textX = MathF.Abs(ScaleNumbersOffsetX) > 0.1f ? centerX + ScaleNumbersOffsetX : centerX - majorOuter - 3.0f;
                SKTextAlign align = MathF.Abs(ScaleNumbersOffsetX) > 0.1f ? SKTextAlign.Center : SKTextAlign.Right;
                float baselineY = y - (metrics.Ascent + metrics.Descent) * 0.5f;
                DeckFonts.DrawText(canvas, i.ToString(), textX, baselineY, font, ScaleColor, align);
            }
        }

        if (ShowOuterTickBorders)
        {
            if (ShowLeftTicks)
            {
                canvas.DrawLine(centerX - majorOuter, topY - 0.5f, centerX - majorOuter, bottomY + 0.5f, tickPaint);
            }

            if (ShowRightTicks)
            {
                canvas.DrawLine(centerX + majorOuter, topY - 0.5f, centerX + majorOuter, bottomY + 0.5f, tickPaint);
            }
        }
    }

    private void RenderTaperedCap(SKCanvas canvas, float centerX, float knobY)
    {
        float topHalf = KnobWidth * 0.5f;
        float midHalf = KnobWidth * 0.44f;
        float botHalf = KnobWidth * 0.24f;
        float yTop = knobY - KnobHeight * 0.45f;
        float yShoulder = knobY - KnobHeight * 0.12f;
        float yBottom = knobY + KnobHeight * 0.58f;

        using SKPath capPath = BuildTaperedCapPath(centerX, yTop, yShoulder, yBottom, topHalf, midHalf, botHalf);

        canvas.Save();
        canvas.Translate(1.0f, 2.0f);
        using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 125), IsAntialias = true })
        {
            canvas.DrawPath(capPath, shadowPaint);
        }
        canvas.Restore();

        SKColor topColor = ShiftColor(KnobColor, IsHovered || IsPressed ? 22 : 12);
        SKColor bottomColor = ShiftColor(KnobColor, -14);
        using (SKShader fillShader = SKShader.CreateLinearGradient(new SKPoint(centerX, yTop), new SKPoint(centerX, yBottom), new[] { topColor, bottomColor }, SKShaderTileMode.Clamp))
        using (SKPaint fillPaint = new() { Shader = fillShader, IsAntialias = true })
        {
            canvas.DrawPath(capPath, fillPaint);
        }

        SKRect topLedge = new(centerX - topHalf + 1.5f, yTop + 1.0f, centerX + topHalf - 1.5f, yShoulder);
        using (SKPaint ledgePaint = new() { Color = ShiftColor(KnobColor, 26), IsAntialias = true })
        {
            canvas.DrawRoundRect(topLedge, 1.0f, 1.0f, ledgePaint);
        }

        using (SKPaint ledgeLine = new() { Color = new SKColor(255, 255, 255, 38), StrokeWidth = 0.8f, IsAntialias = true })
        {
            canvas.DrawLine(centerX - topHalf + 2.0f, yTop + 1.2f, centerX + topHalf - 2.0f, yTop + 1.2f, ledgeLine);
        }

        SKColor edgeColor = IsPressed ? AccentColor : (IsHovered ? new SKColor(150, 155, 165) : new SKColor(62, 66, 72));
        using SKPaint borderPaint = new() { Color = edgeColor, Style = SKPaintStyle.Stroke, StrokeWidth = IsPressed ? 1.2f : 0.8f, IsAntialias = true };
        canvas.DrawPath(capPath, borderPaint);
    }

    private static SKPath BuildTaperedCapPath(float cx, float yTop, float yShoulder, float yBottom, float topHalf, float midHalf, float botHalf)
    {
        SKPath path = new();
        path.MoveTo(cx - topHalf, yTop + 1.5f);
        path.QuadTo(cx - topHalf, yTop, cx - topHalf + 1.5f, yTop);
        path.LineTo(cx + topHalf - 1.5f, yTop);
        path.QuadTo(cx + topHalf, yTop, cx + topHalf, yTop + 1.5f);
        path.LineTo(cx + midHalf, yShoulder);
        path.CubicTo(cx + midHalf * 0.92f, yBottom - 2.0f, cx + botHalf + 1.5f, yBottom, cx, yBottom);
        path.CubicTo(cx - botHalf - 1.5f, yBottom, cx - midHalf * 0.92f, yBottom - 2.0f, cx - midHalf, yShoulder);
        path.Close();
        return path;
    }

    private static SKColor ShiftColor(SKColor color, int delta)
    {
        byte r = (byte)Math.Clamp(color.Red + delta, 0, 255);
        byte g = (byte)Math.Clamp(color.Green + delta, 0, 255);
        byte b = (byte)Math.Clamp(color.Blue + delta, 0, 255);
        return new SKColor(r, g, b, color.Alpha);
    }
}