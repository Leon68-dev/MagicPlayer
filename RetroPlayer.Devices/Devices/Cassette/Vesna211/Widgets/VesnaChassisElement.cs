using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Vesna211.Widgets;

/// <summary>
/// Vesna-211 specific chassis widget inheriting ChassisElement with sharp standing corners and compact rectangular edge feet.
/// </summary>
public class VesnaChassisElement : ChassisElement
{
    public bool ShowStandingFeet { get; init; } = true;
    public float StandingFootWidth { get; init; } = 14.0f;
    public float StandingFootProtrusion { get; init; } = 3.0f;
    public float StandingFootInset { get; init; } = 4.0f;

    /// <summary>
    /// Renders the drop shadow, unrounded standing feet, square-top chassis body, and bevel borders.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        if (HasDropShadow)
        {
            SKRect shadowRect = new(Bounds.Left + 4.0f, Bounds.Top + 6.0f, Bounds.Right + 4.0f, Bounds.Bottom + 8.0f);
            using SKPath shadowPath = BuildChassisPath(shadowRect, CornerRadius);
            using SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 95), MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 6.0f), IsAntialias = true };
            canvas.DrawPath(shadowPath, shadowPaint);
        }

        if (ShowStandingFeet)
        {
            RenderStandingFeet(canvas);
        }

        using SKPath bodyPath = BuildChassisPath(Bounds, CornerRadius);

        SKColor topColor = ShiftColor(BodyColor, 14);
        SKColor bottomColor = ShiftColor(BodyColor, -14);
        using (SKShader bodyShader = SKShader.CreateLinearGradient(new SKPoint(Bounds.Left, Bounds.Top), new SKPoint(Bounds.Left, Bounds.Bottom), new[] { topColor, BodyColor, bottomColor }, new[] { 0.0f, 0.45f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint bodyPaint = new() { Shader = bodyShader, IsAntialias = true })
        {
            canvas.DrawPath(bodyPath, bodyPaint);
        }

        using (SKPaint bevelPaint = new() { Color = BevelColor, Style = SKPaintStyle.Stroke, StrokeWidth = 1.4f, IsAntialias = true })
        {
            canvas.DrawPath(bodyPath, bevelPaint);
        }

        SKRect innerRect = new(Bounds.Left + 2.0f, Bounds.Top + 2.0f, Bounds.Right - 2.0f, Bounds.Bottom - 2.0f);
        using SKPath innerPath = BuildChassisPath(innerRect, MathF.Max(1.0f, CornerRadius - 2.0f));
        using SKPaint innerPaint = new() { Color = new SKColor(0, 0, 0, 75), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true };
        canvas.DrawPath(innerPath, innerPaint);
    }

    private void RenderStandingFeet(SKCanvas canvas)
    {
        float footTop = Bounds.Top - StandingFootProtrusion;
        float footBottom = Bounds.Top + 2.0f;

        SKRect leftFoot = new(Bounds.Left + StandingFootInset, footTop, Bounds.Left + StandingFootInset + StandingFootWidth, footBottom);
        SKRect rightFoot = new(Bounds.Right - StandingFootInset - StandingFootWidth, footTop, Bounds.Right - StandingFootInset, footBottom);

        using SKPaint footPaint = new() { Color = new SKColor(18, 19, 22), IsAntialias = false };
        using SKPaint footRim = new() { Color = new SKColor(58, 62, 68), Style = SKPaintStyle.Stroke, StrokeWidth = 0.8f, IsAntialias = false };

        canvas.DrawRect(leftFoot, footPaint);
        canvas.DrawRect(leftFoot, footRim);

        canvas.DrawRect(rightFoot, footPaint);
        canvas.DrawRect(rightFoot, footRim);
    }

    private static SKPath BuildChassisPath(SKRect rect, float bottomCornerRadius)
    {
        float r = MathF.Max(0.0f, bottomCornerRadius);
        SKPath path = new();
        path.MoveTo(rect.Left, rect.Top);
        path.LineTo(rect.Right, rect.Top);
        path.LineTo(rect.Right, rect.Bottom - r);
        path.QuadTo(rect.Right, rect.Bottom, rect.Right - r, rect.Bottom);
        path.LineTo(rect.Left + r, rect.Bottom);
        path.QuadTo(rect.Left, rect.Bottom, rect.Left, rect.Bottom - r);
        path.Close();
        return path;
    }

    private static SKColor ShiftColor(SKColor color, int delta)
    {
        byte r = (byte)Math.Clamp(color.Red + delta, 0, 255);
        byte g = (byte)Math.Clamp(color.Green + delta, 0, 255);
        byte b = (byte)Math.Clamp(color.Blue + delta, 0, 255);
        return new SKColor(r, g, b, color.Alpha);
    }
}