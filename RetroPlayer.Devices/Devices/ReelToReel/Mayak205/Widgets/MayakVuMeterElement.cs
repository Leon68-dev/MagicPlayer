using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Devices.Devices.ReelToReel.Mayak205.Widgets;

/// <summary>
/// Mayak-205 edgewise horizontal VU meter with domed acrylic housing, cylindrical drum scale, blue/red zone bars, and vertical needle.
/// </summary>
public class MayakVuMeterElement : VuMeterElement
{
    public SKColor NormalZoneColor { get; init; } = new SKColor(56, 94, 150);

    /// <summary>
    /// Renders the recessed bezel, acrylic lens housing, cylindrical drum, blue/red scale blocks, vertical needle, and lens highlights.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        float level = state.IsPowered ? Math.Clamp(state.GetIndicatorLevel(Source), 0.0f, 1.0f) : 0.0f;

        RenderOuterRecess(canvas);

        SKRect lensRect = new(Bounds.Left + 2.0f, Bounds.Top + 2.0f, Bounds.Right - 2.0f, Bounds.Bottom - 2.0f);
        RenderAcrylicHousing(canvas, lensRect);

        SKRect scaleRect = new(lensRect.Left + 5.0f, lensRect.Top + 4.0f, lensRect.Right - 5.0f, lensRect.Bottom - 4.0f);
        if (scaleRect.Width <= 8.0f || scaleRect.Height <= 8.0f)
        {
            return;
        }

        canvas.Save();
        using (SKRoundRect clip = new(scaleRect, 1.5f, 1.5f))
        {
            canvas.ClipRoundRect(clip);
        }

        RenderCylindricalBackdrop(canvas, scaleRect, state.IsPowered);
        RenderScaleZones(canvas, scaleRect, state.IsPowered);
        RenderVerticalNeedle(canvas, scaleRect, level);
        RenderCylinderEdgeShadows(canvas, scaleRect);

        canvas.Restore();

        RenderAcrylicGlare(canvas, lensRect, scaleRect);
    }

    private void RenderOuterRecess(SKCanvas canvas)
    {
        using SKPaint recessPaint = new() { Color = BezelColor, IsAntialias = true };
        canvas.DrawRoundRect(Bounds, 3.0f, 3.0f, recessPaint);

        using SKPaint rimPaint = new() { Color = new SKColor(68, 72, 78), Style = SKPaintStyle.Stroke, StrokeWidth = 0.9f, IsAntialias = true };
        canvas.DrawRoundRect(Bounds, 3.0f, 3.0f, rimPaint);
    }

    private static void RenderAcrylicHousing(SKCanvas canvas, SKRect lensRect)
    {
        using (SKShader frameShader = SKShader.CreateLinearGradient(new SKPoint(lensRect.Left, lensRect.Top), new SKPoint(lensRect.Left, lensRect.Bottom), new[] { new SKColor(115, 120, 128), new SKColor(52, 56, 62), new SKColor(96, 100, 108) }, new[] { 0.0f, 0.5f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint framePaint = new() { Shader = frameShader, IsAntialias = true })
        {
            canvas.DrawRoundRect(lensRect, 2.5f, 2.5f, framePaint);
        }

        using SKPaint outerEdge = new() { Color = new SKColor(175, 180, 188, 140), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true };
        canvas.DrawRoundRect(lensRect, 2.5f, 2.5f, outerEdge);
    }

    private static void RenderCylindricalBackdrop(SKCanvas canvas, SKRect scaleRect, bool isPowered)
    {
        SKColor edgeColor = isPowered ? new SKColor(174, 170, 162) : new SKColor(72, 74, 78);
        SKColor midColor = isPowered ? new SKColor(244, 240, 232) : new SKColor(102, 104, 108);

        using SKShader drumShader = SKShader.CreateLinearGradient(new SKPoint(scaleRect.Left, scaleRect.Top), new SKPoint(scaleRect.Left, scaleRect.Bottom), new[] { edgeColor, midColor, midColor, edgeColor }, new[] { 0.0f, 0.25f, 0.75f, 1.0f }, SKShaderTileMode.Clamp);
        using SKPaint drumPaint = new() { Shader = drumShader };
        canvas.DrawRect(scaleRect, drumPaint);
    }

    private void RenderScaleZones(SKCanvas canvas, SKRect scaleRect, bool isPowered)
    {
        float w = scaleRect.Width;
        float h = scaleRect.Height;
        float x0 = scaleRect.Left;
        float bandTop = scaleRect.Top + h * 0.30f;
        float bandBot = scaleRect.Top + h * 0.70f;
        float splitX = x0 + w * 0.65f;

        SKColor blueColor = isPowered ? NormalZoneColor : new SKColor(68, 82, 104);
        SKColor redColor = isPowered ? OverloadColor : new SKColor(138, 62, 58);

        using (SKPaint blueFill = new() { Color = blueColor, IsAntialias = true })
        {
            canvas.DrawRect(new SKRect(x0 + 3.0f, bandTop, splitX - 1.5f, bandBot), blueFill);
        }

        using (SKPaint redFill = new() { Color = redColor, IsAntialias = true })
        {
            canvas.DrawRect(new SKRect(splitX + 1.5f, bandTop, scaleRect.Right - 3.0f, bandBot), redFill);
        }

        using SKPaint tickPaint = new() { Color = isPowered ? new SKColor(48, 52, 58) : new SKColor(120, 122, 126), StrokeWidth = 0.9f, IsAntialias = true };
        for (int i = 1; i <= 7; i++)
        {
            float tx = x0 + (w * i) / 8.0f;
            canvas.DrawLine(tx, scaleRect.Top + 2.0f, tx, bandTop - 1.0f, tickPaint);
            canvas.DrawLine(tx, bandBot + 1.0f, tx, scaleRect.Bottom - 2.0f, tickPaint);
        }
    }

    private void RenderVerticalNeedle(SKCanvas canvas, SKRect scaleRect, float level)
    {
        float padX = 5.0f;
        float minX = scaleRect.Left + padX;
        float maxX = scaleRect.Right - padX;
        float needleX = minX + level * (maxX - minX);

        using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 75), StrokeWidth = 2.0f, IsAntialias = true })
        {
            canvas.DrawLine(needleX + 1.4f, scaleRect.Top + 1.0f, needleX + 1.4f, scaleRect.Bottom - 1.0f, shadowPaint);
        }

        using SKPaint needlePaint = new() { Color = NeedleColor, StrokeWidth = 1.8f, IsAntialias = true };
        canvas.DrawLine(needleX, scaleRect.Top + 0.5f, needleX, scaleRect.Bottom - 0.5f, needlePaint);
    }

    private static void RenderCylinderEdgeShadows(SKCanvas canvas, SKRect scaleRect)
    {
        using SKPaint sideShadow = new() { Color = new SKColor(0, 0, 0, 90), StrokeWidth = 2.4f };
        canvas.DrawLine(scaleRect.Left + 0.6f, scaleRect.Top, scaleRect.Left + 0.6f, scaleRect.Bottom, sideShadow);
        canvas.DrawLine(scaleRect.Right - 0.6f, scaleRect.Top, scaleRect.Right - 0.6f, scaleRect.Bottom, sideShadow);
    }

    private static void RenderAcrylicGlare(SKCanvas canvas, SKRect lensRect, SKRect scaleRect)
    {
        using (SKPaint topGlare = new() { Color = new SKColor(255, 255, 255, 76), StrokeWidth = 1.3f, IsAntialias = true })
        {
            canvas.DrawLine(scaleRect.Left + 1.5f, lensRect.Top + 2.5f, scaleRect.Right - 1.5f, lensRect.Top + 2.5f, topGlare);
        }

        using (SKPaint botGlare = new() { Color = new SKColor(255, 255, 255, 58), StrokeWidth = 1.2f, IsAntialias = true })
        {
            canvas.DrawLine(scaleRect.Left + 1.5f, lensRect.Bottom - 2.5f, scaleRect.Right - 1.5f, lensRect.Bottom - 2.5f, botGlare);
        }
    }
}