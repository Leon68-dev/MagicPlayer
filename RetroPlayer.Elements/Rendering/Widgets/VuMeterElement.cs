using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using RetroPlayer.Elements.Rendering.Core;
using SkiaSharp;

namespace RetroPlayer.Elements.Rendering.Widgets;

/// <summary>
/// Audio level meter supporting wide needle dials, narrow edgewise slots, and segmented LED bars.
/// </summary>
public class VuMeterElement : DeckElementBase
{
    public DeckIndicatorSource Source { get; init; } = DeckIndicatorSource.LeftChannel;
    public VuMeterStyle Style { get; init; } = VuMeterStyle.WideDial;
    public bool IsVertical { get; init; }
    public int LedSegments { get; init; } = 12;

    public SKColor BezelColor { get; init; } = new SKColor(20, 22, 26);
    public SKColor BacklightColor { get; init; } = new SKColor(246, 226, 175);
    public SKColor NeedleColor { get; init; } = new SKColor(210, 42, 34);
    public SKColor ScaleColor { get; init; } = new SKColor(38, 40, 44);
    public SKColor OverloadColor { get; init; } = new SKColor(205, 40, 34);

    /// <summary>
    /// Renders the meter according to the configured VuMeterStyle.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        float level = state.IsPowered ? Math.Clamp(state.GetIndicatorLevel(Source), 0.0f, 1.0f) : 0.0f;

        switch (Style)
        {
            case VuMeterStyle.EdgewiseSlot:
                RenderEdgewiseSlot(canvas, level, state.IsPowered);
                break;

            case VuMeterStyle.LedBar:
                RenderLedBar(canvas, level, state.IsPowered);
                break;

            default:
                RenderWideDial(canvas, level, state.IsPowered);
                break;
        }
    }

    private void RenderWideDial(SKCanvas canvas, float level, bool isPowered)
    {
        using (SKPaint bezelPaint = new() { Color = BezelColor, IsAntialias = true })
        {
            canvas.DrawRoundRect(Bounds, 4.0f, 4.0f, bezelPaint);
        }

        SKRect faceRect = new(Bounds.Left + 3.0f, Bounds.Top + 3.0f, Bounds.Right - 3.0f, Bounds.Bottom - 3.0f);
        if (faceRect.Width <= 4.0f || faceRect.Height <= 4.0f)
        {
            return;
        }

        canvas.Save();
        canvas.ClipRect(faceRect);

        SKColor faceTop = isPowered ? BacklightColor : new SKColor(58, 60, 62);
        SKColor faceBottom = isPowered ? ShiftColor(BacklightColor, -34) : new SKColor(42, 44, 46);
        using (SKShader bgShader = SKShader.CreateLinearGradient(new SKPoint(faceRect.Left, faceRect.Top), new SKPoint(faceRect.Left, faceRect.Bottom), new[] { faceTop, faceBottom }, SKShaderTileMode.Clamp))
        using (SKPaint bgPaint = new() { Shader = bgShader })
        {
            canvas.DrawRect(faceRect, bgPaint);
        }

        float pivotX = faceRect.MidX;
        float pivotY = faceRect.Bottom + faceRect.Height * 0.25f;
        float arcRadius = MathF.Min(faceRect.Width * 0.46f, faceRect.Height * 0.96f);

        RenderDialScale(canvas, pivotX, pivotY, arcRadius, faceRect, isPowered);

        float angleDeg = -90.0f + (-44.0f + level * 88.0f);
        float angleRad = angleDeg * (MathF.PI / 180.0f);
        float needleLen = arcRadius * 1.06f;
        float tipX = pivotX + MathF.Cos(angleRad) * needleLen;
        float tipY = pivotY + MathF.Sin(angleRad) * needleLen;

        using (SKPaint needleShadow = new() { Color = new SKColor(0, 0, 0, 60), StrokeWidth = 2.0f, IsAntialias = true })
        {
            canvas.DrawLine(pivotX + 1.5f, pivotY, tipX + 1.5f, tipY + 1.0f, needleShadow);
        }

        using (SKPaint needlePaint = new() { Color = NeedleColor, StrokeWidth = 1.6f, StrokeCap = SKStrokeCap.Round, IsAntialias = true })
        {
            canvas.DrawLine(pivotX, pivotY, tipX, tipY, needlePaint);
        }

        SKRect capRect = new(faceRect.MidX - 10.0f, faceRect.Bottom - 7.0f, faceRect.MidX + 10.0f, faceRect.Bottom + 5.0f);
        using (SKPaint capPaint = new() { Color = BezelColor, IsAntialias = true })
        {
            canvas.DrawOval(capRect, capPaint);
        }

        RenderGlassGlare(canvas, faceRect);
        canvas.Restore();
    }

    private void RenderDialScale(SKCanvas canvas, float pivotX, float pivotY, float radius, SKRect faceRect, bool isPowered)
    {
        SKColor normalColor = isPowered ? ScaleColor : new SKColor(125, 125, 125);
        SKColor hotColor = isPowered ? OverloadColor : new SKColor(145, 70, 70);

        SKRect arcBounds = new(pivotX - radius, pivotY - radius, pivotX + radius, pivotY + radius);
        using (SKPaint normalArc = new() { Color = normalColor, Style = SKPaintStyle.Stroke, StrokeWidth = 1.4f, IsAntialias = true })
        {
            canvas.DrawArc(arcBounds, -134.0f, 62.0f, false, normalArc);
        }

        using (SKPaint hotArc = new() { Color = hotColor, Style = SKPaintStyle.Stroke, StrokeWidth = 2.2f, IsAntialias = true })
        {
            canvas.DrawArc(arcBounds, -72.0f, 26.0f, false, hotArc);
        }

        for (int i = 0; i <= 8; i++)
        {
            float t = i / 8.0f;
            float deg = -134.0f + t * 88.0f;
            float rad = deg * (MathF.PI / 180.0f);
            float inner = radius - (i % 2 == 0 ? 5.5f : 3.5f);
            float outer = radius + 1.0f;
            using SKPaint tickPaint = new() { Color = t > 0.7f ? hotColor : normalColor, StrokeWidth = i % 2 == 0 ? 1.3f : 0.9f, IsAntialias = true };
            canvas.DrawLine(pivotX + MathF.Cos(rad) * inner, pivotY + MathF.Sin(rad) * inner, pivotX + MathF.Cos(rad) * outer, pivotY + MathF.Sin(rad) * outer, tickPaint);
        }

        SKFont vuFont = DeckFonts.GetSans(Math.Clamp(faceRect.Height * 0.18f, 7.0f, 11.0f), true);
        DeckFonts.DrawText(canvas, "VU", faceRect.MidX, faceRect.Bottom - faceRect.Height * 0.22f, vuFont, normalColor, SKTextAlign.Center);
    }

    private void RenderEdgewiseSlot(SKCanvas canvas, float level, bool isPowered)
    {
        using (SKPaint bezelPaint = new() { Color = BezelColor, IsAntialias = true })
        {
            canvas.DrawRoundRect(Bounds, 3.0f, 3.0f, bezelPaint);
        }

        SKRect slotRect = new(Bounds.Left + 2.5f, Bounds.Top + 2.5f, Bounds.Right - 2.5f, Bounds.Bottom - 2.5f);
        if (slotRect.Width <= 2.0f || slotRect.Height <= 2.0f)
        {
            return;
        }

        canvas.Save();
        canvas.ClipRect(slotRect);

        SKColor bgColor = isPowered ? BacklightColor : new SKColor(52, 54, 58);
        using (SKPaint bgPaint = new() { Color = bgColor })
        {
            canvas.DrawRect(slotRect, bgPaint);
        }

        SKColor lineColor = isPowered ? ScaleColor : new SKColor(125, 125, 125);
        SKColor hotColor = isPowered ? OverloadColor : new SKColor(140, 70, 70);

        if (IsVertical)
        {
            float pad = 4.0f;
            float topY = slotRect.Top + pad;
            float bottomY = slotRect.Bottom - pad;
            float redStart = bottomY - 0.72f * (bottomY - topY);

            using (SKPaint redZone = new() { Color = hotColor, StrokeWidth = 2.5f })
            {
                canvas.DrawLine(slotRect.Right - 2.5f, topY, slotRect.Right - 2.5f, redStart, redZone);
            }

            using (SKPaint tickPaint = new() { Color = lineColor, StrokeWidth = 1.0f })
            {
                for (int i = 0; i <= 6; i++)
                {
                    float y = bottomY - (i / 6.0f) * (bottomY - topY);
                    canvas.DrawLine(slotRect.Left + 2.0f, y, slotRect.Left + 6.0f, y, tickPaint);
                }
            }

            float needleY = bottomY - level * (bottomY - topY);
            using SKPaint needlePaint = new() { Color = NeedleColor, StrokeWidth = 2.2f };
            canvas.DrawLine(slotRect.Left + 1.0f, needleY, slotRect.Right - 1.0f, needleY, needlePaint);
        }
        else
        {
            float pad = 4.0f;
            float leftX = slotRect.Left + pad;
            float rightX = slotRect.Right - pad;
            float redStart = leftX + 0.72f * (rightX - leftX);

            using (SKPaint redZone = new() { Color = hotColor, StrokeWidth = 2.5f })
            {
                canvas.DrawLine(redStart, slotRect.Top + 2.5f, rightX, slotRect.Top + 2.5f, redZone);
            }

            using (SKPaint tickPaint = new() { Color = lineColor, StrokeWidth = 1.0f })
            {
                for (int i = 0; i <= 6; i++)
                {
                    float x = leftX + (i / 6.0f) * (rightX - leftX);
                    canvas.DrawLine(x, slotRect.Bottom - 6.0f, x, slotRect.Bottom - 2.0f, tickPaint);
                }
            }

            float needleX = leftX + level * (rightX - leftX);
            using SKPaint needlePaint = new() { Color = NeedleColor, StrokeWidth = 2.2f };
            canvas.DrawLine(needleX, slotRect.Top + 1.0f, needleX, slotRect.Bottom - 1.0f, needlePaint);
        }

        RenderGlassGlare(canvas, slotRect);
        canvas.Restore();
    }

    private void RenderLedBar(SKCanvas canvas, float level, bool isPowered)
    {
        using (SKPaint bezelPaint = new() { Color = BezelColor, IsAntialias = true })
        {
            canvas.DrawRoundRect(Bounds, 3.0f, 3.0f, bezelPaint);
        }

        int count = Math.Max(4, LedSegments);
        float gap = 2.5f;
        SKRect inner = new(Bounds.Left + 4.0f, Bounds.Top + 4.0f, Bounds.Right - 4.0f, Bounds.Bottom - 4.0f);

        for (int i = 0; i < count; i++)
        {
            float threshold = (i + 0.5f) / count;
            bool lit = isPowered && level >= threshold;

            SKColor onColor = threshold > 0.80f ? new SKColor(235, 50, 40) : (threshold > 0.62f ? new SKColor(240, 185, 40) : new SKColor(55, 205, 85));
            SKColor segColor = lit ? onColor : new SKColor(onColor.Red, onColor.Green, onColor.Blue, 40);

            SKRect segRect;
            if (IsVertical)
            {
                float segH = (inner.Height - gap * (count - 1)) / count;
                float top = inner.Bottom - (i + 1) * segH - i * gap;
                segRect = new SKRect(inner.Left, top, inner.Right, top + segH);
            }
            else
            {
                float segW = (inner.Width - gap * (count - 1)) / count;
                float left = inner.Left + i * (segW + gap);
                segRect = new SKRect(left, inner.Top, left + segW, inner.Bottom);
            }

            using SKPaint segPaint = new() { Color = segColor, IsAntialias = true };
            canvas.DrawRoundRect(segRect, 1.2f, 1.2f, segPaint);
        }
    }

    private static void RenderGlassGlare(SKCanvas canvas, SKRect rect)
    {
        using SKShader glareShader = SKShader.CreateLinearGradient(new SKPoint(rect.Left, rect.Top), new SKPoint(rect.Left, rect.Top + rect.Height * 0.45f), new[] { new SKColor(255, 255, 255, 55), new SKColor(255, 255, 255, 0) }, SKShaderTileMode.Clamp);
        using SKPaint glarePaint = new() { Shader = glareShader };
        canvas.DrawRect(new SKRect(rect.Left, rect.Top, rect.Right, rect.Top + rect.Height * 0.45f), glarePaint);
    }

    private static SKColor ShiftColor(SKColor color, int delta)
    {
        byte r = (byte)Math.Clamp(color.Red + delta, 0, 255);
        byte g = (byte)Math.Clamp(color.Green + delta, 0, 255);
        byte b = (byte)Math.Clamp(color.Blue + delta, 0, 255);
        return new SKColor(r, g, b, color.Alpha);
    }
}