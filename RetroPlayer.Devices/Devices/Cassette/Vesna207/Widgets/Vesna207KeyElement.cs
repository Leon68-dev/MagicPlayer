using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Devices.Devices.Cassette.Vesna207.Widgets;

/// <summary>
/// Vesna-207 specific mechanical transport key inheriting MechanicalKeyElement with ribbed front face and top finger dimple.
/// </summary>
public class Vesna207KeyElement : MechanicalKeyElement
{
    /// <summary>
    /// Renders the recessed key well, molded ABS key body, top concave finger dimple, vertical ribs, and front lip.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        float depth = GetPressDepth(state);
        bool latched = IsLatched(state);

        SKRect wellRect = new(Bounds.Left - 1.5f, Bounds.Top - 1.5f, Bounds.Right + 1.5f, Bounds.Bottom + 2.0f);
        using (SKPaint wellPaint = new() { Color = KeyWellColor, IsAntialias = true })
        {
            canvas.DrawRoundRect(wellRect, 2.0f, 2.0f, wellPaint);
        }

        float sinkY = depth * 3.5f;
        float lipHeight = MathF.Max(1.0f, (1.0f - depth * 0.75f) * 4.5f);
        SKRect keyRect = new(Bounds.Left + 0.8f, Bounds.Top + sinkY, Bounds.Right - 0.8f, Bounds.Bottom - lipHeight + sinkY);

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
        RenderVerticalRibs(canvas, keyRect);
        RenderTopFingerDimple(canvas, keyRect, baseColor);
        RenderKeyBorders(canvas, keyRect, baseColor, latched);
    }

    private static void RenderFrontLip(SKCanvas canvas, SKRect keyRect, float lipHeight, SKColor baseColor)
    {
        if (lipHeight <= 1.0f)
        {
            return;
        }

        SKRect lipRect = new(keyRect.Left, keyRect.Bottom - 2.0f, keyRect.Right, keyRect.Bottom + lipHeight);
        using SKShader lipShader = SKShader.CreateLinearGradient(new SKPoint(lipRect.Left, lipRect.Top), new SKPoint(lipRect.Left, lipRect.Bottom), new[] { ShiftColor(baseColor, -18), ShiftColor(baseColor, -30) }, SKShaderTileMode.Clamp);
        using SKPaint lipPaint = new() { Shader = lipShader, IsAntialias = true };
        canvas.DrawRoundRect(lipRect, 1.8f, 1.8f, lipPaint);
    }

    private static void RenderKeyBody(SKCanvas canvas, SKRect keyRect, SKColor baseColor)
    {
        using SKShader bodyShader = SKShader.CreateLinearGradient(new SKPoint(keyRect.Left, keyRect.Top), new SKPoint(keyRect.Left, keyRect.Bottom), new[] { ShiftColor(baseColor, 16), baseColor, ShiftColor(baseColor, -14) }, new[] { 0.0f, 0.45f, 1.0f }, SKShaderTileMode.Clamp);
        using SKPaint bodyPaint = new() { Shader = bodyShader, IsAntialias = true };
        canvas.DrawRoundRect(keyRect, 2.0f, 2.0f, bodyPaint);

        using SKPaint topRim = new() { Color = new SKColor(255, 255, 255, 38), StrokeWidth = 0.9f, IsAntialias = true };
        canvas.DrawLine(keyRect.Left + 2.0f, keyRect.Top + 1.0f, keyRect.Right - 2.0f, keyRect.Top + 1.0f, topRim);
    }

    private static void RenderVerticalRibs(SKCanvas canvas, SKRect keyRect)
    {
        float ribTop = keyRect.Top + keyRect.Height * 0.38f;
        float ribBottom = keyRect.Bottom - 2.0f;
        if (ribBottom <= ribTop)
        {
            return;
        }

        using SKPaint darkRib = new() { Color = new SKColor(0, 0, 0, 105), StrokeWidth = 1.0f };
        using SKPaint lightRib = new() { Color = new SKColor(255, 255, 255, 24), StrokeWidth = 0.8f };

        for (float x = keyRect.Left + 3.5f; x < keyRect.Right - 3.0f; x += 4.0f)
        {
            canvas.DrawLine(x, ribTop, x, ribBottom, darkRib);
            canvas.DrawLine(x + 1.0f, ribTop, x + 1.0f, ribBottom, lightRib);
        }
    }

    private static void RenderTopFingerDimple(SKCanvas canvas, SKRect keyRect, SKColor baseColor)
    {
        float dimpleW = keyRect.Width * 0.68f;
        float dimpleH = keyRect.Height * 0.28f;
        SKRect dimpleRect = new(keyRect.MidX - dimpleW * 0.5f, keyRect.Top + 2.2f, keyRect.MidX + dimpleW * 0.5f, keyRect.Top + 2.2f + dimpleH);

        using (SKShader dimpleShader = SKShader.CreateLinearGradient(new SKPoint(dimpleRect.Left, dimpleRect.Top), new SKPoint(dimpleRect.Left, dimpleRect.Bottom), new[] { ShiftColor(baseColor, -12), ShiftColor(baseColor, 26) }, SKShaderTileMode.Clamp))
        using (SKPaint dimplePaint = new() { Shader = dimpleShader, IsAntialias = true })
        {
            canvas.DrawOval(dimpleRect, dimplePaint);
        }

        using SKPaint rimPaint = new() { Color = new SKColor(255, 255, 255, 48), Style = SKPaintStyle.Stroke, StrokeWidth = 0.75f, IsAntialias = true };
        canvas.DrawOval(dimpleRect, rimPaint);
    }

    private void RenderKeyBorders(SKCanvas canvas, SKRect keyRect, SKColor baseColor, bool latched)
    {
        SKColor borderColor = latched ? AccentColor.WithAlpha(185) : (IsHovered ? ChamferHighlightColor : ShiftColor(baseColor, 28));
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