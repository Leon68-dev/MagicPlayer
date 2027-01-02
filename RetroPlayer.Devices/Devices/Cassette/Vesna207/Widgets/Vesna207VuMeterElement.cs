using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Core;
using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Devices.Devices.Cassette.Vesna207.Widgets;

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
        float pivotY = faceRect.Bottom + faceRect.Height * 0.28f;
        float arcRadius = MathF.Min(faceRect.Width * 0.41f, faceRect.Height * 0.80f);

        RenderDbScale(canvas, pivotX, pivotY, arcRadius, faceRect, state.IsPowered, isLit);
        RenderNeedle(canvas, pivotX, pivotY, arcRadius, level, isLit);

        // Subtle inner recess shadow around the glass window
        using (SKPaint innerShadow = new() { Color = new SKColor(0, 0, 0, 95), Style = SKPaintStyle.Stroke, StrokeWidth = 2.0f })
        {
            canvas.DrawRect(faceRect, innerShadow);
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
        SKColor normalColor = isPowered ? (isLit ? new SKColor(255, 242, 205) : new SKColor(225, 228, 232)) : new SKColor(145, 148, 152);
        SKColor hotColor = isPowered ? OverloadColor : new SKColor(150, 68, 62);

        const float startDeg = -128.0f;
        const float totalSweep = 76.0f;
        const float normalSweep = 53.0f;
        const float hotStartDeg = -73.2f;
        const float hotSweep = 21.2f;

        SKRect mainArcRect = new(pivotX - radius, pivotY - radius, pivotX + radius, pivotY + radius);
        using (SKPaint whiteArc = new() { Color = normalColor, Style = SKPaintStyle.Stroke, StrokeWidth = 2.0f, StrokeCap = SKStrokeCap.Butt, IsAntialias = true })
        {
            canvas.DrawArc(mainArcRect, startDeg, normalSweep, false, whiteArc);
        }

        using (SKPaint redArc = new() { Color = hotColor, Style = SKPaintStyle.Stroke, StrokeWidth = 2.4f, StrokeCap = SKStrokeCap.Butt, IsAntialias = true })
        {
            canvas.DrawArc(mainArcRect, hotStartDeg, hotSweep, false, redArc);
        }

        // White comb baseline above the red 0..3 overload zone
        float combBaseR = radius + 2.8f;
        SKRect combBaseRect = new(pivotX - combBaseR, pivotY - combBaseR, pivotX + combBaseR, pivotY + combBaseR);
        using (SKPaint combLine = new() { Color = normalColor, Style = SKPaintStyle.Stroke, StrokeWidth = 0.85f, IsAntialias = true })
        {
            canvas.DrawArc(combBaseRect, hotStartDeg, hotSweep, false, combLine);
        }

        (float Ratio, string Label)[] majorMarks =
        {
            (0.00f, "20"),
            (0.21f, "10"),
            (0.36f, "7"),
            (0.47f, "5"),
            (0.58f, "3"),
            (0.72f, "0"),
            (1.00f, "3")
        };

        float labelFontSize = Math.Clamp(faceRect.Height * 0.135f, 4.8f, 6.6f);
        SKFont labelFont = DeckFonts.GetSans(labelFontSize, true);
        SKFontMetrics metrics = labelFont.Metrics;

        using SKPaint tickPaint = new() { Color = normalColor, StrokeWidth = 0.9f, IsAntialias = true };

        foreach ((float ratio, string text) in majorMarks)
        {
            float deg = startDeg + ratio * totalSweep;
            float rad = deg * (MathF.PI / 180.0f);
            float cos = MathF.Cos(rad);
            float sin = MathF.Sin(rad);

            canvas.DrawLine(pivotX + cos * (radius + 2.6f), pivotY + sin * (radius + 2.6f), pivotX + cos * (radius + 6.8f), pivotY + sin * (radius + 6.8f), tickPaint);

            float textR = radius + 11.6f;
            float textX = pivotX + cos * textR;
            float textY = pivotY + sin * textR - (metrics.Ascent + metrics.Descent) * 0.5f;
            DeckFonts.DrawText(canvas, text, textX, textY, labelFont, normalColor, SKTextAlign.Center);
        }

        // Intermediate comb ticks inside the 0..3 overload zone
        float[] overloadSubTicks = { 0.81f, 0.90f };
        foreach (float ratio in overloadSubTicks)
        {
            float rad = (startDeg + ratio * totalSweep) * (MathF.PI / 180.0f);
            canvas.DrawLine(pivotX + MathF.Cos(rad) * (radius + 2.8f), pivotY + MathF.Sin(rad) * (radius + 2.8f), pivotX + MathF.Cos(rad) * (radius + 6.4f), pivotY + MathF.Sin(rad) * (radius + 6.4f), tickPaint);
        }

        // Outer "-" and "+" polarity marks at the ends of the arc
        SKFont signFont = DeckFonts.GetSans(Math.Clamp(faceRect.Height * 0.145f, 5.0f, 7.0f), true);
        SKFontMetrics signMetrics = signFont.Metrics;
        float minusRad = -135.5f * (MathF.PI / 180.0f);
        float plusRad = -44.5f * (MathF.PI / 180.0f);
        float signOffset = (signMetrics.Ascent + signMetrics.Descent) * 0.5f;

        DeckFonts.DrawText(canvas, "-", pivotX + MathF.Cos(minusRad) * radius, pivotY + MathF.Sin(minusRad) * radius - signOffset, signFont, normalColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "+", pivotX + MathF.Cos(plusRad) * radius, pivotY + MathF.Sin(plusRad) * radius - signOffset, signFont, normalColor, SKTextAlign.Center);

        SKFont unitFont = DeckFonts.GetSans(Math.Clamp(faceRect.Height * 0.14f, 4.8f, 6.5f), false);
        DeckFonts.DrawText(canvas, "dB", faceRect.MidX, faceRect.Bottom - faceRect.Height * 0.16f, unitFont, normalColor, SKTextAlign.Center);
    }

    private void RenderNeedle(SKCanvas canvas, float pivotX, float pivotY, float radius, float level, bool isLit)
    {
        float angleDeg = -128.0f + level * 76.0f;
        float angleRad = angleDeg * (MathF.PI / 180.0f);
        float needleLen = radius * 1.15f;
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