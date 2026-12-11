using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using SkiaSharp;

namespace RetroPlayer.Elements.Rendering.Widgets;

/// <summary>
/// Main tape deck chassis widget supporting plastic bevels, brushed metal, wooden side panels, and rubber feet.
/// </summary>
public class ChassisElement : DeckElementBase
{
    public float CornerRadius { get; init; } = 8.0f;
    public SKColor BodyColor { get; init; } = new SKColor(34, 36, 40);
    public SKColor BevelColor { get; init; } = new SKColor(82, 86, 94);

    public bool HasWoodenSides { get; init; }
    public float WoodSideWidth { get; init; } = 16.0f;
    public SKColor WoodColor { get; init; } = new SKColor(118, 66, 36);

    public bool HasRubberFeet { get; init; } = true;
    public float FootWidth { get; init; } = 28.0f;
    public float FootHeight { get; init; } = 7.0f;

    public bool HasBrushedTexture { get; init; }
    public bool HasCornerScrews { get; init; }
    public bool HasDropShadow { get; init; } = true;

    /// <summary>
    /// Renders the deck shadow, rubber feet, main body, optional wooden cheeks, and chamfered border.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        if (HasDropShadow)
        {
            SKRect shadowRect = new(Bounds.Left + 4.0f, Bounds.Top + 6.0f, Bounds.Right + 4.0f, Bounds.Bottom + 8.0f);
            using SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 95), MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 6.0f), IsAntialias = true };
            canvas.DrawRoundRect(shadowRect, CornerRadius, CornerRadius, shadowPaint);
        }

        if (HasRubberFeet)
        {
            RenderFeet(canvas);
        }

        SKColor topColor = ShiftColor(BodyColor, 14);
        SKColor bottomColor = ShiftColor(BodyColor, -14);
        using (SKShader bodyShader = SKShader.CreateLinearGradient(new SKPoint(Bounds.Left, Bounds.Top), new SKPoint(Bounds.Left, Bounds.Bottom), new[] { topColor, BodyColor, bottomColor }, new[] { 0.0f, 0.45f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint bodyPaint = new() { Shader = bodyShader, IsAntialias = true })
        {
            canvas.DrawRoundRect(Bounds, CornerRadius, CornerRadius, bodyPaint);
        }

        if (HasBrushedTexture)
        {
            RenderBrushedMetalLines(canvas);
        }

        if (HasWoodenSides && WoodSideWidth > 2.0f)
        {
            RenderWoodenSides(canvas);
        }

        using (SKPaint bevelPaint = new() { Color = BevelColor, Style = SKPaintStyle.Stroke, StrokeWidth = 1.4f, IsAntialias = true })
        {
            canvas.DrawRoundRect(Bounds, CornerRadius, CornerRadius, bevelPaint);
        }

        SKRect innerEdge = new(Bounds.Left + 2.0f, Bounds.Top + 2.0f, Bounds.Right - 2.0f, Bounds.Bottom - 2.0f);
        using (SKPaint innerPaint = new() { Color = new SKColor(0, 0, 0, 75), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true })
        {
            canvas.DrawRoundRect(innerEdge, MathF.Max(1.0f, CornerRadius - 2.0f), MathF.Max(1.0f, CornerRadius - 2.0f), innerPaint);
        }

        if (HasCornerScrews)
        {
            RenderCornerScrews(canvas);
        }
    }

    private void RenderFeet(SKCanvas canvas)
    {
        float inset = HasWoodenSides ? WoodSideWidth + 18.0f : 28.0f;
        SKRect leftFoot = new(Bounds.Left + inset, Bounds.Bottom - 1.0f, Bounds.Left + inset + FootWidth, Bounds.Bottom + FootHeight);
        SKRect rightFoot = new(Bounds.Right - inset - FootWidth, Bounds.Bottom - 1.0f, Bounds.Right - inset, Bounds.Bottom + FootHeight);

        using SKPaint footPaint = new() { Color = new SKColor(18, 19, 22), IsAntialias = true };
        canvas.DrawRoundRect(leftFoot, 2.0f, 2.0f, footPaint);
        canvas.DrawRoundRect(rightFoot, 2.0f, 2.0f, footPaint);
    }

    private void RenderBrushedMetalLines(SKCanvas canvas)
    {
        canvas.Save();
        using SKRoundRect clip = new(Bounds, CornerRadius, CornerRadius);
        canvas.ClipRoundRect(clip);

        using SKPaint lightLine = new() { Color = new SKColor(255, 255, 255, 10), StrokeWidth = 1.0f };
        using SKPaint darkLine = new() { Color = new SKColor(0, 0, 0, 12), StrokeWidth = 1.0f };

        for (float y = Bounds.Top + 2.0f; y < Bounds.Bottom; y += 3.0f)
        {
            canvas.DrawLine(Bounds.Left, y, Bounds.Right, y, ((int)y % 2 == 0) ? lightLine : darkLine);
        }

        canvas.Restore();
    }

    private void RenderWoodenSides(SKCanvas canvas)
    {
        canvas.Save();
        using SKRoundRect clip = new(Bounds, CornerRadius, CornerRadius);
        canvas.ClipRoundRect(clip);

        SKRect leftWood = new(Bounds.Left, Bounds.Top, Bounds.Left + WoodSideWidth, Bounds.Bottom);
        SKRect rightWood = new(Bounds.Right - WoodSideWidth, Bounds.Top, Bounds.Right, Bounds.Bottom);

        DrawWoodPanel(canvas, leftWood, isLeft: true);
        DrawWoodPanel(canvas, rightWood, isLeft: false);

        canvas.Restore();
    }

    private void DrawWoodPanel(SKCanvas canvas, SKRect rect, bool isLeft)
    {
        SKColor c1 = ShiftColor(WoodColor, 18);
        SKColor c2 = ShiftColor(WoodColor, -22);
        using (SKShader shader = SKShader.CreateLinearGradient(new SKPoint(rect.Left, rect.Top), new SKPoint(rect.Right, rect.Top), isLeft ? new[] { c1, WoodColor, c2 } : new[] { c2, WoodColor, c1 }, new[] { 0.0f, 0.5f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint paint = new() { Shader = shader })
        {
            canvas.DrawRect(rect, paint);
        }

        using SKPaint grainPaint = new() { Color = new SKColor(35, 16, 8, 42), StrokeWidth = 1.0f };
        for (float x = rect.Left + 3.0f; x < rect.Right - 2.0f; x += 3.5f)
        {
            canvas.DrawLine(x, rect.Top, x, rect.Bottom, grainPaint);
        }

        float seamX = isLeft ? rect.Right : rect.Left;
        using SKPaint seamPaint = new() { Color = new SKColor(0, 0, 0, 110), StrokeWidth = 1.5f };
        canvas.DrawLine(seamX, rect.Top, seamX, rect.Bottom, seamPaint);
    }

    private void RenderCornerScrews(SKCanvas canvas)
    {
        float marginX = (HasWoodenSides ? WoodSideWidth : 0.0f) + 12.0f;
        float marginY = 12.0f;

        SKPoint[] positions =
        {
            new(Bounds.Left + marginX, Bounds.Top + marginY),
            new(Bounds.Right - marginX, Bounds.Top + marginY),
            new(Bounds.Left + marginX, Bounds.Bottom - marginY),
            new(Bounds.Right - marginX, Bounds.Bottom - marginY)
        };

        using SKPaint headPaint = new() { Color = new SKColor(150, 155, 162), IsAntialias = true };
        using SKPaint slotPaint = new() { Color = new SKColor(35, 38, 42), StrokeWidth = 1.2f, IsAntialias = true };

        foreach (SKPoint pos in positions)
        {
            canvas.DrawCircle(pos, 4.0f, headPaint);
            canvas.DrawLine(pos.X - 2.5f, pos.Y - 1.2f, pos.X + 2.5f, pos.Y + 1.2f, slotPaint);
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