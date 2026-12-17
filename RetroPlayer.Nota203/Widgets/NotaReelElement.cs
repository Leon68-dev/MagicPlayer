using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Nota203.Widgets;

/// <summary>
/// Nota-203 reel-to-reel widget rendering recessed conical turntables when empty and translucent Mayak-205 sized spools with tape ribbon when loaded.
/// </summary>
public class NotaReelElement : TranslucentReelElementBase
{
    /// <summary>
    /// Renders the conical Nota-203 turntable with concentric stepped grooves, raised boss, silver ring, and slotted center screw.
    /// </summary>
    protected override void RenderTurntable(SKCanvas canvas, float cx, float cy, float turntableRadius, float angleDeg)
    {
        // Outer recessed cabinet pocket
        using (SKPaint pocketPaint = new() { Color = new SKColor(14, 15, 18), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, turntableRadius + 4.0f, pocketPaint);
        }

        using (SKPaint pocketRim = new() { Color = new SKColor(68, 72, 78), Style = SKPaintStyle.Stroke, StrokeWidth = 1.4f, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, turntableRadius + 4.0f, pocketRim);
        }

        // Conical dark turntable skirt with radial shading
        using (SKShader coneShader = SKShader.CreateRadialGradient(new SKPoint(cx - turntableRadius * 0.22f, cy - turntableRadius * 0.22f), turntableRadius * 1.15f, new[] { new SKColor(76, 80, 86), new SKColor(34, 36, 40), new SKColor(18, 20, 22) }, new[] { 0.0f, 0.55f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint conePaint = new() { Shader = coneShader, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, turntableRadius, conePaint);
        }

        // Fine concentric stepped grooves on the cone
        using (SKPaint groovePaint = new() { Color = new SKColor(16, 18, 20, 140), Style = SKPaintStyle.Stroke, StrokeWidth = 1.1f, IsAntialias = true })
        {
            for (float r = turntableRadius * 0.46f; r <= turntableRadius * 0.92f; r += 5.0f)
            {
                canvas.DrawCircle(cx, cy, r, groovePaint);
            }
        }

        // Elevated inner boss
        float bossR = turntableRadius * 0.42f;
        using (SKShader bossShader = SKShader.CreateLinearGradient(new SKPoint(cx - bossR, cy - bossR), new SKPoint(cx + bossR, cy + bossR), new[] { new SKColor(82, 86, 92), new SKColor(26, 28, 32) }, SKShaderTileMode.Clamp))
        using (SKPaint bossPaint = new() { Shader = bossShader, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, bossR, bossPaint);
        }

        // Gleaming silver ring around the center spindle
        float silverR = turntableRadius * 0.25f;
        using (SKPaint silverRing = new() { Color = new SKColor(224, 228, 234), Style = SKPaintStyle.Stroke, StrokeWidth = 4.2f, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, silverR, silverRing);
        }

        // Dark center cavity and slotted metallic screw
        using (SKPaint centerWell = new() { Color = new SKColor(20, 22, 26), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, silverR - 3.0f, centerWell);
        }

        float screwR = MathF.Max(6.0f, turntableRadius * 0.12f);
        using (SKPaint screwPaint = new() { Color = new SKColor(182, 186, 194), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, screwR, screwPaint);
        }

        float rad = (angleDeg + 25.0f) * (MathF.PI / 180.0f);
        using SKPaint slotPaint = new() { Color = new SKColor(28, 30, 34), StrokeWidth = 2.0f, IsAntialias = true };
        canvas.DrawLine(cx - MathF.Cos(rad) * (screwR * 0.78f), cy - MathF.Sin(rad) * (screwR * 0.78f), cx + MathF.Cos(rad) * (screwR * 0.78f), cy + MathF.Sin(rad) * (screwR * 0.78f), slotPaint);
    }
}