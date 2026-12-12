using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Core;
using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Vesna207.Widgets;

/// <summary>
/// Vesna-207 specific wide dial VU meter with black dB scale, red +3dB overload zone, light needle, and toggleable warm lamp backlight.
/// </summary>
public class Vesna207VuMeterElement : VuMeterElement
{
    public Vesna207AuxState? AuxState { get; init; }

    /// <summary>
    /// Renders the recessed bezel, dark dial face, optional incandescent backlight glow, dB arc scale, needle, and glass glare.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        float level = state.IsPowered ? Math.Clamp(state.GetIndicatorLevel(Source), 0.0f, 1.0f) : 0.0f;
        bool isLit = state.IsPowered && (AuxState?.IsBacklightEnabled ?? false);

        using (SKPaint bezelPaint = new() { Color = BezelColor, IsAntialias = true })
        {
            canvas.DrawRoundRect(Bounds, 3.0f, 3.0f, bezelPaint);
        }

        using (SKPaint rimPaint = new() { Color = new SKColor(82, 86, 94), Style = SKPaintStyle.Stroke, StrokeWidth = 0.9f, IsAntialias = true })
        {
            canvas.DrawRoundRect(Bounds, 3.0f, 3.0f, rimPaint);
        }

        SKRect faceRect = new(Bounds.Left + 3.0f, Bounds.Top + 3.0f, Bounds.Right - 3.0f, Bounds.Bottom - 3.0f);
        if (faceRect.Width <= 8.0f || faceRect.Height <= 8.0f)
        {
            return;
        }

        canvas.Save();
        canvas.ClipRect(faceRect);

        RenderDialBackdrop(canvas, faceRect, isLit);

        float pivotX = faceRect.MidX;
        float pivotY = faceRect.Bottom + faceRect.Height * 0.24f;
        float arcRadius = MathF.Min(faceRect.Width * 0.39f, faceRect.Height * 0.76f);

        RenderDbScale(canvas, pivotX, pivotY, arcRadius, faceRect, state.IsPowered, isLit);
        RenderNeedle(canvas, pivotX, pivotY, arcRadius, level, isLit);

        SKRect capRect = new(faceRect.MidX - 11.0f, faceRect.Bottom - 6.5f, faceRect.MidX + 11.0f, faceRect.Bottom + 5.5f);
        using (SKPaint capPaint = new() { Color = new SKColor(18, 20, 24), IsAntialias = true })
        {
            canvas.DrawOval(capRect, capPaint);
        }

        RenderGlassGlare(canvas, faceRect);
        canvas.Restore();
    }
    
    private static void RenderDialBackdrop(SKCanvas canvas, SKRect faceRect, bool isLit)
    {
        using (SKShader bgShader = SKShader.CreateLinearGradient(new SKPoint(faceRect.Left, faceRect.Top), new SKPoint(faceRect.Left, faceRect.Bottom), new[] { new SKColor(14, 16, 19), new SKColor(26, 28, 33) }, SKShaderTileMode.Clamp))
        using (SKPaint bgPaint = new() { Shader = bgShader })
        {
            canvas.DrawRect(faceRect, bgPaint);
        }

        if (!isLit)
        {
            return;
        }

        // Warm incandescent lamp glow from bottom center when ПОДСВЕТКА is active
        float glowRadius = MathF.Max(faceRect.Width, faceRect.Height) * 0.85f;
        using SKShader lampShader = SKShader.CreateRadialGradient(new SKPoint(faceRect.MidX, faceRect.Bottom - 2.0f), glowRadius, new[] { new SKColor(255, 196, 98, 130), new SKColor(235, 152, 58, 52), new SKColor(235, 152, 58, 0) }, new[] { 0.0f, 0.55f, 1.0f }, SKShaderTileMode.Clamp);
        using SKPaint lampPaint = new() { Shader = lampShader };
        canvas.DrawRect(faceRect, lampPaint);
    }

    private void RenderDbScale(SKCanvas canvas, float pivotX, float pivotY, float radius, SKRect faceRect, bool isPowered, bool isLit)
    {
        SKColor normalColor = isPowered ? (isLit ? new SKColor(255, 242, 205) : new SKColor(225, 228, 232)) : new SKColor(135, 138, 142);
        SKColor hotColor = isPowered ? OverloadColor : new SKColor(150, 68, 62);

        const float startDeg = -132.0f;
        const float normalSweep = 64.0f;
        const float hotSweep = 20.0f;

        SKRect outerArcRect = new(pivotX - radius, pivotY - radius, pivotX + radius, pivotY + radius);
        SKRect innerArcRect = new(pivotX - (radius - 4.0f), pivotY - (radius - 4.0f), pivotX + (radius - 4.0f), pivotY + (radius - 4.0f));

        using (SKPaint normalArc = new() { Color = normalColor, Style = SKPaintStyle.Stroke, StrokeWidth = 1.15f, IsAntialias = true })
        {
            canvas.DrawArc(outerArcRect, startDeg, normalSweep, false, normalArc);
            canvas.DrawArc(innerArcRect, startDeg, normalSweep, false, normalArc);
        }

        using (SKPaint hotArc = new() { Color = hotColor, Style = SKPaintStyle.Stroke, StrokeWidth = 1.8f, IsAntialias = true })
        {
            canvas.DrawArc(outerArcRect, startDeg + normalSweep, hotSweep, false, hotArc);
            canvas.DrawArc(innerArcRect, startDeg + normalSweep, hotSweep, false, hotArc);
        }

        (float Ratio, string Label, bool IsHot)[] majorMarks =
        {
            (0.00f, "20", false),
            (0.22f, "10", false),
            (0.38f, "7", false),
            (0.50f, "5", false),
            (0.62f, "3", false),
            (0.76f, "0", false),
            (1.00f, "3", true)
        };

        float labelFontSize = Math.Clamp(faceRect.Height * 0.145f, 4.8f, 6.8f);
        SKFont labelFont = DeckFonts.GetSans(labelFontSize, true);
        SKFontMetrics metrics = labelFont.Metrics;

        foreach ((float ratio, string text, bool isHot) in majorMarks)
        {
            float deg = startDeg + ratio * (normalSweep + hotSweep);
            float rad = deg * (MathF.PI / 180.0f);
            float cos = MathF.Cos(rad);
            float sin = MathF.Sin(rad);
            SKColor markColor = isHot ? hotColor : normalColor;

            using SKPaint tickPaint = new() { Color = markColor, StrokeWidth = 1.0f, IsAntialias = true };
            canvas.DrawLine(pivotX + cos * (radius - 4.5f), pivotY + sin * (radius - 4.5f), pivotX + cos * (radius + 2.2f), pivotY + sin * (radius + 2.2f), tickPaint);

            float textR = radius + 6.5f;
            float textX = pivotX + cos * textR;
            float textY = pivotY + sin * textR - (metrics.Ascent + metrics.Descent) * 0.5f;
            DeckFonts.DrawText(canvas, text, textX, textY, labelFont, markColor, SKTextAlign.Center);
        }

        // Minor intermediate graduation ticks
        using (SKPaint minorPaint = new() { Color = normalColor.WithAlpha(180), StrokeWidth = 0.7f, IsAntialias = true })
        {
            for (int i = 1; i < 16; i++)
            {
                float ratio = i / 16.0f;
                float deg = startDeg + ratio * (normalSweep + hotSweep);
                float rad = deg * (MathF.PI / 180.0f);
                canvas.DrawLine(pivotX + MathF.Cos(rad) * (radius - 4.0f), pivotY + MathF.Sin(rad) * (radius - 4.0f), pivotX + MathF.Cos(rad) * radius, pivotY + MathF.Sin(rad) * radius, minorPaint);
            }
        }

        SKFont unitFont = DeckFonts.GetSans(Math.Clamp(faceRect.Height * 0.14f, 4.6f, 6.5f), false);
        DeckFonts.DrawText(canvas, "дБ", faceRect.MidX, faceRect.Bottom - faceRect.Height * 0.22f, unitFont, normalColor, SKTextAlign.Center);
    }

    private void RenderNeedle(SKCanvas canvas, float pivotX, float pivotY, float radius, float level, bool isLit)
    {
        float angleDeg = -132.0f + level * 84.0f;
        float angleRad = angleDeg * (MathF.PI / 180.0f);
        float needleLen = radius * 1.06f;
        float tipX = pivotX + MathF.Cos(angleRad) * needleLen;
        float tipY = pivotY + MathF.Sin(angleRad) * needleLen;

        using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 110), StrokeWidth = 1.9f, IsAntialias = true })
        {
            canvas.DrawLine(pivotX + 1.2f, pivotY, tipX + 1.2f, tipY + 1.2f, shadowPaint);
        }

        SKColor needleColor = isLit ? new SKColor(255, 248, 224) : NeedleColor;
        using SKPaint needlePaint = new() { Color = needleColor, StrokeWidth = 1.4f, StrokeCap = SKStrokeCap.Round, IsAntialias = true };
        canvas.DrawLine(pivotX, pivotY, tipX, tipY, needlePaint);
    }

    private static void RenderGlassGlare(SKCanvas canvas, SKRect rect)
    {
        using SKShader glareShader = SKShader.CreateLinearGradient(new SKPoint(rect.Left, rect.Top), new SKPoint(rect.Left, rect.Top + rect.Height * 0.40f), new[] { new SKColor(255, 255, 255, 42), new SKColor(255, 255, 255, 0) }, SKShaderTileMode.Clamp);
        using SKPaint glarePaint = new() { Shader = glareShader };
        canvas.DrawRect(new SKRect(rect.Left, rect.Top, rect.Right, rect.Top + rect.Height * 0.40f), glarePaint);
    }
}