using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Devices.Devices.Cassette.Vesna207.Widgets;

/// <summary>
/// Vesna-207 specific chassis widget featuring a recessed dark upper control deck and warm light-grey front casing.
/// </summary>
public class Vesna207ChassisElement : ChassisElement
{
    public float TopDeckHeight { get; init; } = 52.0f;
    public float TopDeckInset { get; init; } = 8.0f;
    public SKColor TopDeckColor { get; init; } = new SKColor(26, 28, 32);

    /// <summary>
    /// Renders the drop shadow, standing rubber feet, dark upper deck, warm grey front housing, and molding bevels.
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
            RenderStandingFeet(canvas);
        }

        float splitY = Bounds.Top + TopDeckHeight;
        RenderTopDeck(canvas, splitY);
        RenderFrontHousing(canvas, splitY);
    }

    private void RenderStandingFeet(SKCanvas canvas)
    {
        float inset = 22.0f;
        SKRect leftFoot = new(Bounds.Left + inset, Bounds.Bottom - 1.0f, Bounds.Left + inset + FootWidth, Bounds.Bottom + FootHeight);
        SKRect rightFoot = new(Bounds.Right - inset - FootWidth, Bounds.Bottom - 1.0f, Bounds.Right - inset, Bounds.Bottom + FootHeight);

        using SKPaint footPaint = new() { Color = new SKColor(20, 22, 26), IsAntialias = true };
        canvas.DrawRoundRect(leftFoot, 2.0f, 2.0f, footPaint);
        canvas.DrawRoundRect(rightFoot, 2.0f, 2.0f, footPaint);
    }

    private void RenderTopDeck(SKCanvas canvas, float splitY)
    {
        using SKPath deckPath = new();
        deckPath.MoveTo(Bounds.Left + TopDeckInset, Bounds.Top + 3.0f);
        deckPath.QuadTo(Bounds.Left + TopDeckInset, Bounds.Top, Bounds.Left + TopDeckInset + 4.0f, Bounds.Top);
        deckPath.LineTo(Bounds.Right - TopDeckInset - 4.0f, Bounds.Top);
        deckPath.QuadTo(Bounds.Right - TopDeckInset, Bounds.Top, Bounds.Right - TopDeckInset, Bounds.Top + 3.0f);
        deckPath.LineTo(Bounds.Right, splitY + 4.0f);
        deckPath.LineTo(Bounds.Left, splitY + 4.0f);
        deckPath.Close();

        using (SKShader deckShader = SKShader.CreateLinearGradient(new SKPoint(Bounds.Left, Bounds.Top), new SKPoint(Bounds.Left, splitY), new[] { ShiftColor(TopDeckColor, 12), TopDeckColor, ShiftColor(TopDeckColor, -10) }, new[] { 0.0f, 0.55f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint deckPaint = new() { Shader = deckShader, IsAntialias = true })
        {
            canvas.DrawPath(deckPath, deckPaint);
        }

        using SKPaint rimPaint = new() { Color = new SKColor(68, 72, 78), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true };
        canvas.DrawPath(deckPath, rimPaint);
    }

    private void RenderFrontHousing(SKCanvas canvas, float splitY)
    {
        SKRect frontRect = new(Bounds.Left, splitY, Bounds.Right, Bounds.Bottom);

        SKColor topColor = ShiftColor(BodyColor, 10);
        SKColor bottomColor = ShiftColor(BodyColor, -12);
        using (SKShader bodyShader = SKShader.CreateLinearGradient(new SKPoint(frontRect.Left, frontRect.Top), new SKPoint(frontRect.Left, frontRect.Bottom), new[] { topColor, BodyColor, bottomColor }, new[] { 0.0f, 0.45f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint bodyPaint = new() { Shader = bodyShader, IsAntialias = true })
        {
            canvas.DrawRoundRect(frontRect, CornerRadius, CornerRadius, bodyPaint);
        }

        // Top molding lip highlight along the junction with the dark upper deck
        using (SKPaint topHighlight = new() { Color = new SKColor(255, 255, 255, 95), StrokeWidth = 1.2f, IsAntialias = true })
        {
            canvas.DrawLine(frontRect.Left + CornerRadius, frontRect.Top + 1.2f, frontRect.Right - CornerRadius, frontRect.Top + 1.2f, topHighlight);
        }

        using (SKPaint bevelPaint = new() { Color = BevelColor, Style = SKPaintStyle.Stroke, StrokeWidth = 1.3f, IsAntialias = true })
        {
            canvas.DrawRoundRect(frontRect, CornerRadius, CornerRadius, bevelPaint);
        }

        SKRect innerEdge = new(frontRect.Left + 3.0f, frontRect.Top + 3.0f, frontRect.Right - 3.0f, frontRect.Bottom - 3.0f);
        using SKPaint innerPaint = new() { Color = new SKColor(0, 0, 0, 28), Style = SKPaintStyle.Stroke, StrokeWidth = 0.9f, IsAntialias = true };
        canvas.DrawRoundRect(innerEdge, MathF.Max(1.0f, CornerRadius - 2.0f), MathF.Max(1.0f, CornerRadius - 2.0f), innerPaint);
    }

    private static SKColor ShiftColor(SKColor color, int delta)
    {
        byte r = (byte)Math.Clamp(color.Red + delta, 0, 255);
        byte g = (byte)Math.Clamp(color.Green + delta, 0, 255);
        byte b = (byte)Math.Clamp(color.Blue + delta, 0, 255);
        return new SKColor(r, g, b, color.Alpha);
    }
}