using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Devices.Devices.Cassette.Mayak232.Widgets;

/// <summary>
/// Authentic Mayak-232 spun aluminum rotary knob featuring conical radial sheen, chamfered rim, and crisp silkscreen dot scale.
/// </summary>
public class Mayak232KnobElement : KnobElement
{
    public SKColor AluminumBaseColor { get; init; } = new SKColor(192, 196, 204);

    /// <summary>
    /// Renders the surrounding silkscreen scale dots, recessed well shadow, turned aluminum body, and engraved indicator notch.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        float value = GetNormalizedValue(state);
        float cx = Bounds.MidX;
        float cy = Bounds.MidY;
        float outerRadius = MathF.Min(Bounds.Width, Bounds.Height) * 0.5f;
        float knobRadius = ShowScale ? outerRadius * 0.72f : outerRadius * 0.90f;

        if (ShowScale)
        {
            RenderScaleDots(canvas, cx, cy, outerRadius - 2.0f);
        }

        // Recessed shadow ring beneath the aluminum cylinder
        using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 145), IsAntialias = true })
        {
            canvas.DrawCircle(cx + 1.0f, cy + 2.2f, knobRadius + 1.5f, shadowPaint);
        }

        RenderAluminumBody(canvas, cx, cy, knobRadius);

        // Engraved pointer line near the front outer chamfer
        float angleRad = (135.0f + value * 270.0f) * (MathF.PI / 180.0f);
        float cos = MathF.Cos(angleRad);
        float sin = MathF.Sin(angleRad);

        SKColor markerColor = IsPressed ? AccentColor : new SKColor(28, 30, 34);
        using SKPaint pointerPaint = new() { Color = markerColor, StrokeWidth = 2.0f, StrokeCap = SKStrokeCap.Round, IsAntialias = true };
        canvas.DrawLine(cx + cos * (knobRadius * 0.42f), cy + sin * (knobRadius * 0.42f), cx + cos * (knobRadius * 0.90f), cy + sin * (knobRadius * 0.90f), pointerPaint);
    }

    private void RenderScaleDots(SKCanvas canvas, float cx, float cy, float radius)
    {
        int steps = Math.Max(2, TickCount - 1);
        using SKPaint dotPaint = new() { Color = ScaleColor, IsAntialias = true };

        for (int i = 0; i <= steps; i++)
        {
            float t = (float)i / steps;
            float angleRad = (135.0f + t * 270.0f) * (MathF.PI / 180.0f);
            float dotSize = (i == 0 || i == steps || i * 2 == steps) ? 1.5f : 1.05f;

            float x = cx + MathF.Cos(angleRad) * radius;
            float y = cy + MathF.Sin(angleRad) * radius;
            canvas.DrawCircle(x, y, dotSize, dotPaint);
        }
    }

    private void RenderAluminumBody(SKCanvas canvas, float cx, float cy, float radius)
    {
        // Outer metallic skirt
        SKColor rimLight = ShiftColor(AluminumBaseColor, IsHovered || IsPressed ? 30 : 20);
        SKColor rimDark = ShiftColor(AluminumBaseColor, -42);

        using (SKShader skirtShader = SKShader.CreateLinearGradient(new SKPoint(cx, cy - radius), new SKPoint(cx, cy + radius), new[] { rimLight, AluminumBaseColor, rimDark }, new[] { 0.0f, 0.45f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint skirtPaint = new() { Shader = skirtShader, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, radius, skirtPaint);
        }

        // Front machined aluminum face with characteristic lathe-turned X-sheen sweep reflection
        float faceRadius = radius * 0.84f;
        SKColor darkSheen = ShiftColor(AluminumBaseColor, -26);
        SKColor midSheen = ShiftColor(AluminumBaseColor, 14);
        SKColor brightSheen = ShiftColor(AluminumBaseColor, 48);

        SKColor[] sweepColors = { darkSheen, midSheen, brightSheen, midSheen, darkSheen, midSheen, brightSheen, midSheen, darkSheen };
        using (SKShader sweepShader = SKShader.CreateSweepGradient(new SKPoint(cx, cy), sweepColors))
        using (SKPaint facePaint = new() { Shader = sweepShader, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, faceRadius, facePaint);
        }

        // Crisp bevel ring between outer skirt and front face
        SKColor borderColor = IsPressed ? AccentColor : (IsHovered ? new SKColor(245, 248, 255) : new SKColor(135, 140, 148));
        using SKPaint rimStroke = new() { Color = borderColor, Style = SKPaintStyle.Stroke, StrokeWidth = IsPressed ? 1.3f : 0.9f, IsAntialias = true };
        canvas.DrawCircle(cx, cy, faceRadius, rimStroke);
    }

    private static SKColor ShiftColor(SKColor color, int delta)
    {
        byte r = (byte)Math.Clamp(color.Red + delta, 0, 255);
        byte g = (byte)Math.Clamp(color.Green + delta, 0, 255);
        byte b = (byte)Math.Clamp(color.Blue + delta, 0, 255);
        return new SKColor(r, g, b, color.Alpha);
    }
}