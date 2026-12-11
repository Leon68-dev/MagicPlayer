using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using SkiaSharp;

namespace RetroPlayer.Elements.Rendering.Widgets;

/// <summary>
/// Indicator LED widget for channel peak alerts, power state, or active deck modes.
/// </summary>
public class PeakLedElement : DeckElementBase
{
    public DeckIndicatorSource Source { get; init; } = DeckIndicatorSource.PeakLeft;
    public SKColor LedColor { get; init; } = new SKColor(235, 48, 38);
    public SKColor OffColor { get; init; } = new SKColor(68, 24, 22);
    public SKColor BezelColor { get; init; } = new SKColor(24, 26, 30);
    public bool IsRectangular { get; init; }
    public bool HasBezel { get; init; } = true;

    /// <summary>
    /// Renders the LED bezel, lens body, specular highlight, and optical glow when active.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        bool isLit = Source == DeckIndicatorSource.Power ? state.IsPowered : (state.IsPowered && state.IsIndicatorActive(Source));
        float cx = Bounds.MidX;
        float cy = Bounds.MidY;
        float radius = MathF.Min(Bounds.Width, Bounds.Height) * 0.5f;

        if (HasBezel)
        {
            using SKPaint bezelPaint = new() { Color = BezelColor, IsAntialias = true };
            if (IsRectangular)
            {
                SKRect bezelRect = new(Bounds.Left - 1.5f, Bounds.Top - 1.5f, Bounds.Right + 1.5f, Bounds.Bottom + 1.5f);
                canvas.DrawRoundRect(bezelRect, 2.0f, 2.0f, bezelPaint);
            }
            else
            {
                canvas.DrawCircle(cx, cy, radius + 1.5f, bezelPaint);
            }
        }

        if (isLit)
        {
            float glowRadius = MathF.Max(Bounds.Width, Bounds.Height) * 1.1f;
            using SKShader glowShader = SKShader.CreateRadialGradient(new SKPoint(cx, cy), glowRadius, new[] { LedColor.WithAlpha(135), LedColor.WithAlpha(0) }, SKShaderTileMode.Clamp);
            using SKPaint glowPaint = new() { Shader = glowShader, IsAntialias = true };
            canvas.DrawCircle(cx, cy, glowRadius, glowPaint);
        }

        SKColor bodyColor = isLit ? LedColor : OffColor;
        using (SKPaint bodyPaint = new() { Color = bodyColor, IsAntialias = true })
        {
            if (IsRectangular)
            {
                canvas.DrawRoundRect(Bounds, 1.5f, 1.5f, bodyPaint);
            }
            else
            {
                canvas.DrawCircle(cx, cy, radius, bodyPaint);
            }
        }

        SKColor glareColor = isLit ? new SKColor(255, 255, 255, 190) : new SKColor(255, 255, 255, 45);
        using SKPaint glarePaint = new() { Color = glareColor, IsAntialias = true };
        if (IsRectangular)
        {
            SKRect spot = new(Bounds.Left + 2.0f, Bounds.Top + 1.5f, Bounds.Right - 2.0f, Bounds.Top + MathF.Max(2.5f, Bounds.Height * 0.3f));
            canvas.DrawRoundRect(spot, 1.0f, 1.0f, glarePaint);
        }
        else
        {
            canvas.DrawCircle(cx - radius * 0.28f, cy - radius * 0.28f, MathF.Max(1.2f, radius * 0.28f), glarePaint);
        }
    }
}