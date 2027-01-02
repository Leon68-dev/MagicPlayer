using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Core;
using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Devices.Devices.ReelToReel.Mayak205.Widgets;

/// <summary>
/// Mayak-205 rotary potentiometer knob with knurled black skirt, chrome chamfer ring, and 0-3-6-9 scale markings.
/// </summary>
public class MayakKnobElement : KnobElement
{
    public bool ShowNumbers { get; init; } = true;
    public float ScaleFontSize { get; init; } = 10.5f;

    /// <summary>
    /// Renders the 0-3-6-9 radial scale, 3D drop shadow, knurled skirt, chrome bevel, dark cap, and pointer line.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        float value = GetNormalizedValue(state);
        float cx = Bounds.MidX;
        float cy = Bounds.MidY;
        float outerRadius = MathF.Min(Bounds.Width, Bounds.Height) * 0.5f;
        float knobRadius = ShowScale ? outerRadius * 0.66f : outerRadius * 0.86f;

        if (ShowScale)
        {
            RenderMayakScale(canvas, cx, cy, knobRadius + 4.0f, outerRadius);
        }

        using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 135), MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 3.0f), IsAntialias = true })
        {
            canvas.DrawCircle(cx + 2.0f, cy + 4.5f, knobRadius + 1.5f, shadowPaint);
        }

        using (SKPaint baseFlange = new() { Color = new SKColor(18, 20, 23), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, knobRadius, baseFlange);
        }

        RenderKnurls(canvas, cx, cy, knobRadius);

        float chromeR = knobRadius * 0.86f;
        using (SKShader chromeShader = SKShader.CreateLinearGradient(new SKPoint(cx - chromeR, cy - chromeR), new SKPoint(cx + chromeR, cy + chromeR), new[] { new SKColor(236, 240, 246), new SKColor(120, 125, 134), new SKColor(225, 228, 234) }, new[] { 0.0f, 0.52f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint chromePaint = new() { Shader = chromeShader, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, chromeR, chromePaint);
        }

        float capR = knobRadius * 0.72f;
        SKColor capTop = ShiftColor(KnobColor, IsHovered || IsPressed ? 24 : 14);
        SKColor capBot = ShiftColor(KnobColor, -14);
        using (SKShader capShader = SKShader.CreateLinearGradient(new SKPoint(cx, cy - capR), new SKPoint(cx, cy + capR), new[] { capTop, capBot }, SKShaderTileMode.Clamp))
        using (SKPaint capPaint = new() { Shader = capShader, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, capR, capPaint);
        }

        SKColor ringColor = IsPressed ? AccentColor : (IsHovered ? new SKColor(210, 214, 220) : new SKColor(58, 62, 68));
        using (SKPaint ringPaint = new() { Color = ringColor, Style = SKPaintStyle.Stroke, StrokeWidth = IsPressed ? 1.8f : 1.0f, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, knobRadius, ringPaint);
        }

        float angleRad = (135.0f + value * 270.0f) * (MathF.PI / 180.0f);
        float cos = MathF.Cos(angleRad);
        float sin = MathF.Sin(angleRad);
        float innerR = capR * 0.18f;
        float pointerOuterR = chromeR * 0.96f;

        using SKPaint pointerPaint = new() { Color = IsPressed ? AccentColor : PointerColor, StrokeWidth = 2.8f, StrokeCap = SKStrokeCap.Round, IsAntialias = true };
        canvas.DrawLine(cx + cos * innerR, cy + sin * innerR, cx + cos * pointerOuterR, cy + sin * pointerOuterR, pointerPaint);
    }

    private void RenderMayakScale(SKCanvas canvas, float cx, float cy, float innerRadius, float outerRadius)
    {
        const int steps = 9;
        using SKPaint tickPaint = new() { Color = ScaleColor, StrokeWidth = 1.3f, IsAntialias = true };
        SKFont numFont = DeckFonts.GetSans(ScaleFontSize, true);
        SKFontMetrics metrics = numFont.Metrics;
        float tickOuter = innerRadius + (outerRadius - innerRadius) * 0.42f;
        float textRadius = innerRadius + (outerRadius - innerRadius) * 0.80f;

        for (int i = 0; i <= steps; i++)
        {
            float t = (float)i / steps;
            float deg = 135.0f + t * 270.0f;
            float rad = deg * (MathF.PI / 180.0f);
            float cos = MathF.Cos(rad);
            float sin = MathF.Sin(rad);
            bool isMajor = i % 3 == 0;

            float r2 = isMajor ? tickOuter : innerRadius + (tickOuter - innerRadius) * 0.55f;
            canvas.DrawLine(cx + cos * innerRadius, cy + sin * innerRadius, cx + cos * r2, cy + sin * r2, tickPaint);

            if (ShowNumbers && isMajor)
            {
                float tx = cx + cos * textRadius;
                float ty = cy + sin * textRadius - (metrics.Ascent + metrics.Descent) * 0.5f;
                DeckFonts.DrawText(canvas, i.ToString(), tx, ty, numFont, ScaleColor, SKTextAlign.Center);
            }
        }
    }

    private static void RenderKnurls(SKCanvas canvas, float cx, float cy, float radius)
    {
        using SKPaint knurlPaint = new() { Color = new SKColor(68, 72, 78, 160), StrokeWidth = 1.4f, IsAntialias = true };
        float rIn = radius * 0.86f;
        for (int i = 0; i < 24; i++)
        {
            float rad = i * (360.0f / 24.0f) * (MathF.PI / 180.0f);
            canvas.DrawLine(cx + MathF.Cos(rad) * rIn, cy + MathF.Sin(rad) * rIn, cx + MathF.Cos(rad) * radius, cy + MathF.Sin(rad) * radius, knurlPaint);
        }
    }

    private static SKColor ShiftColor(SKColor color, int delta)
    {
        byte r = (byte)Math.Clamp(color.Red + delta, 0, 255);
        byte g = (byte)Math.Clamp(color.Green + delta, 0, 255);
        byte b = (byte)Math.Clamp(color.Blue + delta, 0, 255);
        return new SKColor(r, g, b, color.Alpha);
    }
}