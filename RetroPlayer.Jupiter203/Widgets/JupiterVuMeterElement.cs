using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Core;
using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Jupiter203.Widgets;

/// <summary>
/// Jupiter-203 recessed rectangular analog VU meter with warm amber-red incandescent lamp glow and bright pivoting needle.
/// </summary>
public class JupiterVuMeterElement : VuMeterElement
{
    public SKColor PocketColor { get; init; } = new SKColor(12, 13, 15);

    /// <summary>
    /// Renders the recessed bezel pocket, warm amber-red backlit scale dial, curved markings, white needle, and glass glare.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        float level = state.IsPowered ? Math.Clamp(state.GetIndicatorLevel(Source), 0.0f, 1.0f) : 0.0f;

        RenderPocketBezel(canvas);

        SKRect windowRect = new(Bounds.Left + 5.0f, Bounds.Top + 5.0f, Bounds.Right - 5.0f, Bounds.Bottom - 5.0f);
        if (windowRect.Width <= 12.0f || windowRect.Height <= 12.0f)
        {
            return;
        }

        canvas.Save();
        using (SKRoundRect clip = new(windowRect, 2.0f, 2.0f))
        {
            canvas.ClipRoundRect(clip);
        }

        RenderBacklitFace(canvas, windowRect, state.IsPowered);
        RenderArcScale(canvas, windowRect, state.IsPowered);
        RenderNeedle(canvas, windowRect, level, state.IsPowered);
        RenderGlassOverlay(canvas, windowRect);

        canvas.Restore();

        using SKPaint innerRim = new() { Color = new SKColor(68, 72, 78, 125), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true };
        canvas.DrawRoundRect(windowRect, 2.0f, 2.0f, innerRim);
    }

    private void RenderPocketBezel(SKCanvas canvas)
    {
        using (SKPaint pocketPaint = new() { Color = PocketColor, IsAntialias = true })
        {
            canvas.DrawRoundRect(Bounds, 4.0f, 4.0f, pocketPaint);
        }

        using SKPaint rimPaint = new() { Color = new SKColor(78, 82, 90, 145), Style = SKPaintStyle.Stroke, StrokeWidth = 1.2f, IsAntialias = true };
        canvas.DrawRoundRect(Bounds, 4.0f, 4.0f, rimPaint);
    }

    private static void RenderBacklitFace(SKCanvas canvas, SKRect rect, bool isPowered)
    {
        using (SKPaint darkBase = new() { Color = isPowered ? new SKColor(42, 18, 12) : new SKColor(26, 27, 30) })
        {
            canvas.DrawRect(rect, darkBase);
        }

        if (!isPowered)
        {
            return;
        }

        SKPoint lampCenter = new(rect.MidX, rect.Top + rect.Height * 0.44f);
        float glowRadius = rect.Width * 0.62f;
        using SKShader lampShader = SKShader.CreateRadialGradient(lampCenter, glowRadius, new[] { new SKColor(255, 190, 82, 235), new SKColor(225, 86, 26, 175), new SKColor(95, 22, 14, 90), new SKColor(34, 12, 10, 0) }, new[] { 0.0f, 0.36f, 0.72f, 1.0f }, SKShaderTileMode.Clamp);
        using SKPaint lampPaint = new() { Shader = lampShader };
        canvas.DrawRect(rect, lampPaint);
    }

    private static void RenderArcScale(SKCanvas canvas, SKRect rect, bool isPowered)
    {
        float pivotX = rect.MidX;
        float pivotY = rect.Bottom + rect.Height * 0.36f;
        float arcR = rect.Height * 0.94f;
        SKRect arcBounds = new(pivotX - arcR, pivotY - arcR, pivotX + arcR, pivotY + arcR);

        SKColor normalColor = isPowered ? new SKColor(252, 226, 182) : new SKColor(125, 128, 132);
        SKColor hotColor = isPowered ? new SKColor(242, 62, 42) : new SKColor(135, 72, 68);

        using (SKPaint normalArc = new() { Color = normalColor, Style = SKPaintStyle.Stroke, StrokeWidth = 1.5f, IsAntialias = true })
        {
            canvas.DrawArc(arcBounds, -128.0f, 54.0f, false, normalArc);
        }

        using (SKPaint hotArc = new() { Color = hotColor, Style = SKPaintStyle.Stroke, StrokeWidth = 2.8f, IsAntialias = true })
        {
            canvas.DrawArc(arcBounds, -74.0f, 22.0f, false, hotArc);
        }

        string[] marks = { "20", "10", "5", "0", "3" };
        float[] markTs = { 0.08f, 0.28f, 0.48f, 0.71f, 0.94f };
        SKFont numFont = DeckFonts.GetSans(7.5f, true);

        for (int i = 0; i <= 8; i++)
        {
            float t = i / 8.0f;
            float deg = -128.0f + t * 76.0f;
            float rad = deg * (MathF.PI / 180.0f);
            float cos = MathF.Cos(rad);
            float sin = MathF.Sin(rad);
            bool isHot = t >= 0.71f;
            float rIn = arcR - (i % 2 == 0 ? 5.5f : 3.5f);
            float rOut = arcR + 1.5f;

            using SKPaint tickPaint = new() { Color = isHot ? hotColor : normalColor, StrokeWidth = i % 2 == 0 ? 1.2f : 0.9f, IsAntialias = true };
            canvas.DrawLine(pivotX + cos * rIn, pivotY + sin * rIn, pivotX + cos * rOut, pivotY + sin * rOut, tickPaint);
        }

        for (int i = 0; i < marks.Length; i++)
        {
            float deg = -128.0f + markTs[i] * 76.0f;
            float rad = deg * (MathF.PI / 180.0f);
            float textR = arcR + 9.0f;
            SKColor col = markTs[i] >= 0.71f ? hotColor : normalColor;
            DeckFonts.DrawText(canvas, marks[i], pivotX + MathF.Cos(rad) * textR, pivotY + MathF.Sin(rad) * textR + 2.0f, numFont, col, SKTextAlign.Center);
        }

        SKFont dbFont = DeckFonts.GetSans(7.5f, true);
        DeckFonts.DrawText(canvas, "дБ", rect.MidX, rect.Bottom - rect.Height * 0.16f, dbFont, normalColor, SKTextAlign.Center);
    }

    private static void RenderNeedle(SKCanvas canvas, SKRect rect, float level, bool isPowered)
    {
        float pivotX = rect.MidX;
        float pivotY = rect.Bottom + rect.Height * 0.36f;
        float needleLen = rect.Height * 1.18f;
        float angleDeg = -90.0f + (-38.0f + level * 76.0f);
        float rad = angleDeg * (MathF.PI / 180.0f);
        float tipX = pivotX + MathF.Cos(rad) * needleLen;
        float tipY = pivotY + MathF.Sin(rad) * needleLen;

        using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 85), StrokeWidth = 2.0f, IsAntialias = true })
        {
            canvas.DrawLine(pivotX + 1.5f, pivotY, tipX + 1.5f, tipY + 1.0f, shadowPaint);
        }

        SKColor needleColor = isPowered ? new SKColor(246, 240, 232) : new SKColor(156, 160, 166);
        using SKPaint needlePaint = new() { Color = needleColor, StrokeWidth = 1.6f, StrokeCap = SKStrokeCap.Round, IsAntialias = true };
        canvas.DrawLine(pivotX, pivotY, tipX, tipY, needlePaint);
    }

    private static void RenderGlassOverlay(SKCanvas canvas, SKRect rect)
    {
        using (SKPaint innerShadow = new() { Color = new SKColor(0, 0, 0, 95), Style = SKPaintStyle.Stroke, StrokeWidth = 3.5f })
        {
            canvas.DrawRect(rect, innerShadow);
        }

        using SKShader glareShader = SKShader.CreateLinearGradient(new SKPoint(rect.Left, rect.Top), new SKPoint(rect.Right, rect.Top + rect.Height * 0.45f), new[] { new SKColor(255, 255, 255, 42), new SKColor(255, 255, 255, 0) }, SKShaderTileMode.Clamp);
        using SKPaint glarePaint = new() { Shader = glareShader };
        canvas.DrawRect(new SKRect(rect.Left, rect.Top, rect.Right, rect.Top + rect.Height * 0.45f), glarePaint);
    }
}