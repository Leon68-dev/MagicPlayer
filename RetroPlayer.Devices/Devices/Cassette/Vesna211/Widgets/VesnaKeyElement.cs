using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Vesna211.Widgets;

/// <summary>
/// Vesna-211 specific mechanical transport key inheriting MechanicalKeyElement with molded ABS bevels and glossy finger pad.
/// </summary>
public class VesnaKeyElement : MechanicalKeyElement
{
    /// <summary>
    /// Renders the deep vertical key well, molded black ABS body, glossy finger pad, and front bevel lip.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        float depth = GetPressDepth(state);
        bool latched = IsLatched(state);

        SKRect wellRect = new(Bounds.Left - 2.0f, Bounds.Top - 2.0f, Bounds.Right + 2.0f, Bounds.Bottom + 3.0f);
        using (SKPaint wellPaint = new() { Color = KeyWellColor, IsAntialias = true })
        {
            canvas.DrawRoundRect(wellRect, 2.5f, 2.5f, wellPaint);
        }

        float sinkY = depth * 4.0f;
        float lipHeight = MathF.Max(1.5f, (1.0f - depth * 0.72f) * 7.0f);
        SKRect keyRect = new(Bounds.Left + 1.2f, Bounds.Top + sinkY, Bounds.Right - 1.2f, Bounds.Bottom - lipHeight + sinkY);

        SKColor baseColor = BodyColor;
        if (IsHovered && !IsPressed)
        {
            baseColor = ShiftColor(baseColor, 14);
        }
        else if (depth > 0.0f)
        {
            baseColor = ShiftColor(baseColor, (int)(-12 * depth));
        }

        RenderFrontLip(canvas, keyRect, lipHeight, baseColor);
        RenderKeyBody(canvas, keyRect, baseColor);
        RenderGlossyFingerPad(canvas, keyRect, baseColor, depth);
        RenderKeyBorders(canvas, keyRect, baseColor, latched);
    }

    private static void RenderFrontLip(SKCanvas canvas, SKRect keyRect, float lipHeight, SKColor baseColor)
    {
        if (lipHeight <= 1.2f)
        {
            return;
        }

        SKRect lipRect = new(keyRect.Left, keyRect.Bottom - 2.5f, keyRect.Right, keyRect.Bottom + lipHeight);
        using SKShader lipShader = SKShader.CreateLinearGradient(new SKPoint(lipRect.Left, lipRect.Top), new SKPoint(lipRect.Left, lipRect.Bottom), new[] { ShiftColor(baseColor, -22), ShiftColor(baseColor, -34) }, SKShaderTileMode.Clamp);
        using SKPaint lipPaint = new() { Shader = lipShader, IsAntialias = true };
        canvas.DrawRoundRect(lipRect, 2.0f, 2.0f, lipPaint);
    }

    private static void RenderKeyBody(SKCanvas canvas, SKRect keyRect, SKColor baseColor)
    {
        using SKShader bodyShader = SKShader.CreateLinearGradient(new SKPoint(keyRect.Left, keyRect.Top), new SKPoint(keyRect.Left, keyRect.Bottom), new[] { ShiftColor(baseColor, -6), ShiftColor(baseColor, 10), ShiftColor(baseColor, -18) }, new[] { 0.0f, 0.55f, 1.0f }, SKShaderTileMode.Clamp);
        using SKPaint bodyPaint = new() { Shader = bodyShader, IsAntialias = true };
        canvas.DrawRoundRect(keyRect, 2.0f, 2.0f, bodyPaint);

        using SKPaint sideGroove = new() { Color = new SKColor(255, 255, 255, 18), StrokeWidth = 0.8f, IsAntialias = true };
        canvas.DrawLine(keyRect.Left + 1.8f, keyRect.Top + 2.0f, keyRect.Left + 1.8f, keyRect.Bottom - 3.0f, sideGroove);
        canvas.DrawLine(keyRect.Right - 1.8f, keyRect.Top + 2.0f, keyRect.Right - 1.8f, keyRect.Bottom - 3.0f, sideGroove);
    }

    private static void RenderGlossyFingerPad(SKCanvas canvas, SKRect keyRect, SKColor baseColor, float depth)
    {
        float padTop = keyRect.Top + keyRect.Height * 0.27f;
        float padBottom = keyRect.Top + keyRect.Height * 0.62f;
        SKRect padRect = new(keyRect.Left + 2.4f, padTop, keyRect.Right - 2.4f, padBottom);

        SKColor padTopColor = ShiftColor(baseColor, depth > 0.5f ? 14 : 24);
        SKColor padBotColor = ShiftColor(baseColor, depth > 0.5f ? 26 : 42);
        using (SKShader padShader = SKShader.CreateLinearGradient(new SKPoint(padRect.Left, padRect.Top), new SKPoint(padRect.Left, padRect.Bottom), new[] { padTopColor, padBotColor }, SKShaderTileMode.Clamp))
        using (SKPaint padPaint = new() { Shader = padShader, IsAntialias = true })
        {
            canvas.DrawRoundRect(padRect, 1.5f, 1.5f, padPaint);
        }

        using (SKPaint ridgePaint = new() { Color = new SKColor(255, 255, 255, 64), StrokeWidth = 1.1f, IsAntialias = true })
        {
            canvas.DrawLine(padRect.Left + 0.5f, padBottom + 0.6f, padRect.Right - 0.5f, padBottom + 0.6f, ridgePaint);
        }

        using (SKPaint topEdge = new() { Color = new SKColor(0, 0, 0, 95), StrokeWidth = 0.9f, IsAntialias = true })
        {
            canvas.DrawLine(padRect.Left + 0.5f, padTop, padRect.Right - 0.5f, padTop, topEdge);
        }
    }

    private void RenderKeyBorders(SKCanvas canvas, SKRect keyRect, SKColor baseColor, bool latched)
    {
        SKColor borderColor = latched ? AccentColor.WithAlpha(185) : (IsHovered ? ChamferHighlightColor : ShiftColor(baseColor, 26));
        using SKPaint borderPaint = new() { Color = borderColor, Style = SKPaintStyle.Stroke, StrokeWidth = latched ? 1.2f : 0.85f, IsAntialias = true };
        canvas.DrawRoundRect(keyRect, 2.0f, 2.0f, borderPaint);
    }

    private static SKColor ShiftColor(SKColor color, int delta)
    {
        byte r = (byte)Math.Clamp(color.Red + delta, 0, 255);
        byte g = (byte)Math.Clamp(color.Green + delta, 0, 255);
        byte b = (byte)Math.Clamp(color.Blue + delta, 0, 255);
        return new SKColor(r, g, b, color.Alpha);
    }
}