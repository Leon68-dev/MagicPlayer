using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Nota203.Widgets;

/// <summary>
/// Nota-203-1 Stereo vertical chassis with arched carry handle, angled feet, counter bridge, and modular lower panel seams.
/// </summary>
public class NotaChassisElement : ChassisElement
{
    public float PanelSeamY { get; init; } = 812.0f;
    public SKColor PanelInsetColor { get; init; } = new SKColor(32, 34, 38);
    public SKColor HandleColor { get; init; } = new SKColor(28, 30, 33);

    /// <summary>
    /// Performs accurate hit-testing across the main cabinet, bottom feet, and arched carry handle while keeping empty background areas click-through.
    /// </summary>
    public override bool HitTest(SKPoint point)
    {
        if (Bounds.Contains(point))
        {
            return true;
        }

        if (GetLeftFootRect().Contains(point) || GetRightFootRect().Contains(point))
        {
            return true;
        }

        return IsPointNearHandleArch(point);
    }

    /// <summary>
    /// Renders the drop shadow, arched carry handle, bottom feet, textured body, recessed reel bay, corner screws, counter bridge, and panel section grooves.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        if (HasDropShadow)
        {
            RenderCabinetShadow(canvas);
        }

        RenderArchedHandle(canvas);
        RenderBottomFeet(canvas);
        RenderCabinetBody(canvas);
        RenderRecessedReelBay(canvas);
        RenderCornerScrews(canvas);
        RenderCounterBridge(canvas);
        RenderPanelSeams(canvas);
    }

    private void RenderRecessedReelBay(SKCanvas canvas)
    {
        float leftEdge = Bounds.Left;
        float rightEdge = Bounds.Right;
        float topEdge = Bounds.Top;
        float stepY = 656.0f;
        float archTopY = 608.0f;
        float r = CornerRadius;

        // Upper reel surface spanning seamlessly to the outer left, top, and right cabinet edges
        using SKPath bayPath = new();
        bayPath.MoveTo(leftEdge, topEdge + r);
        bayPath.QuadTo(leftEdge, topEdge, leftEdge + r, topEdge);
        bayPath.LineTo(rightEdge - r, topEdge);
        bayPath.QuadTo(rightEdge, topEdge, rightEdge, topEdge + r);
        bayPath.LineTo(rightEdge, stepY);
        bayPath.LineTo(726.0f, stepY);
        bayPath.LineTo(726.0f, 594.0f);
        bayPath.LineTo(374.0f, 594.0f);
        bayPath.LineTo(374.0f, stepY);
        bayPath.LineTo(286.0f, stepY);
        bayPath.LineTo(258.0f, archTopY);
        bayPath.LineTo(142.0f, archTopY);
        bayPath.LineTo(114.0f, stepY);
        bayPath.LineTo(leftEdge, stepY);
        bayPath.Close();

        using (SKShader bayShader = SKShader.CreateLinearGradient(new SKPoint(Bounds.MidX, topEdge), new SKPoint(Bounds.MidX, stepY), new[] { ShiftColor(BodyColor, -4), ShiftColor(BodyColor, -10) }, SKShaderTileMode.Clamp))
        using (SKPaint bayPaint = new() { Shader = bayShader, IsAntialias = true })
        {
            canvas.DrawPath(bayPath, bayPaint);
        }

        canvas.Save();
        canvas.ClipPath(bayPath, antialias: true);
        RenderPebbleTexture(canvas);
        canvas.Restore();

        // Re-apply outer cabinet bevel over the rounded upper corners
        using (SKPaint outerBevel = new() { Color = BevelColor, Style = SKPaintStyle.Stroke, StrokeWidth = 1.6f, IsAntialias = true })
        {
            canvas.DrawRoundRect(Bounds, CornerRadius, CornerRadius, outerBevel);
        }

        // Wide softly shaded molded bevel ramp running edge-to-edge between the upper reel deck and raised lower shelf
        using SKPath stepPath = new();
        stepPath.MoveTo(leftEdge + 4.0f, stepY);
        stepPath.LineTo(114.0f, stepY);
        stepPath.LineTo(142.0f, archTopY);
        stepPath.LineTo(258.0f, archTopY);
        stepPath.LineTo(286.0f, stepY);
        stepPath.LineTo(374.0f, stepY);
        stepPath.MoveTo(726.0f, stepY);
        stepPath.LineTo(rightEdge - 4.0f, stepY);

        using (SKPaint softCrease = new() { Color = new SKColor(12, 13, 16, 120), Style = SKPaintStyle.Stroke, StrokeWidth = 12.0f, StrokeJoin = SKStrokeJoin.Round, MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 2.8f), IsAntialias = true })
        {
            canvas.Save();
            canvas.Translate(0.0f, -2.0f);
            canvas.DrawPath(stepPath, softCrease);
            canvas.Restore();
        }

        using (SKPaint softBevelRamp = new() { Color = new SKColor(105, 110, 120, 65), Style = SKPaintStyle.Stroke, StrokeWidth = 9.0f, StrokeJoin = SKStrokeJoin.Round, MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 2.2f), IsAntialias = true })
        {
            canvas.Save();
            canvas.Translate(0.0f, 3.5f);
            canvas.DrawPath(stepPath, softBevelRamp);
            canvas.Restore();
        }

        // Soft lower transition under the horizontal Stop button arch
        using SKPaint underCut = new() { Color = new SKColor(14, 15, 18, 85), StrokeWidth = 5.0f, MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 1.8f), IsAntialias = true };
        canvas.DrawLine(112.0f, 663.0f, 288.0f, 663.0f, underCut);
    }

    private void RenderCabinetShadow(SKCanvas canvas)
    {
        SKRect shadowRect = new(Bounds.Left + 4.0f, Bounds.Top + 8.0f, Bounds.Right + 6.0f, Bounds.Bottom + 14.0f);
        using SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 115), MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 9.0f), IsAntialias = true };
        canvas.DrawRoundRect(shadowRect, 16.0f, 16.0f, shadowPaint);
    }

    private void RenderArchedHandle(SKCanvas canvas)
    {
        using SKPath archPath = BuildHandleArchPath();

        using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 95), Style = SKPaintStyle.Stroke, StrokeWidth = 17.0f, StrokeCap = SKStrokeCap.Round, IsAntialias = true })
        {
            canvas.Save();
            canvas.Translate(0.0f, 3.0f);
            canvas.DrawPath(archPath, shadowPaint);
            canvas.Restore();
        }

        using (SKPaint bodyPaint = new() { Color = HandleColor, Style = SKPaintStyle.Stroke, StrokeWidth = 14.0f, StrokeCap = SKStrokeCap.Round, IsAntialias = true })
        {
            canvas.DrawPath(archPath, bodyPaint);
        }

        using (SKPaint rimHighlight = new() { Color = new SKColor(165, 170, 178, 120), Style = SKPaintStyle.Stroke, StrokeWidth = 2.0f, StrokeCap = SKStrokeCap.Round, IsAntialias = true })
        {
            canvas.Save();
            canvas.Translate(0.0f, -4.5f);
            canvas.DrawPath(archPath, rimHighlight);
            canvas.Restore();
        }
    }

    private void RenderBottomFeet(SKCanvas canvas)
    {
        DrawAngledFoot(canvas, Bounds.Left + 44.0f, Bounds.Bottom - 2.0f, isLeft: true);
        DrawAngledFoot(canvas, Bounds.Right - 44.0f, Bounds.Bottom - 2.0f, isLeft: false);
    }

    private static void DrawAngledFoot(SKCanvas canvas, float anchorX, float topY, bool isLeft)
    {
        float dir = isLeft ? -1.0f : 1.0f;
        float topInner = isLeft ? anchorX + 76.0f : anchorX - 76.0f;
        float botOuter = anchorX + dir * 8.0f;
        float botInner = isLeft ? anchorX + 68.0f : anchorX - 68.0f;
        float botY = topY + 36.0f;

        using SKPath footPath = new();
        footPath.MoveTo(anchorX, topY);
        footPath.LineTo(topInner, topY);
        footPath.LineTo(botInner, botY);
        footPath.LineTo(botOuter, botY);
        footPath.Close();

        using (SKShader shader = SKShader.CreateLinearGradient(new SKPoint(anchorX, topY), new SKPoint(anchorX, botY), new[] { new SKColor(46, 48, 52), new SKColor(18, 20, 22) }, SKShaderTileMode.Clamp))
        using (SKPaint fillPaint = new() { Shader = shader, IsAntialias = true })
        {
            canvas.DrawPath(footPath, fillPaint);
        }

        using SKPaint edgePaint = new() { Color = new SKColor(82, 86, 94, 140), Style = SKPaintStyle.Stroke, StrokeWidth = 1.2f, IsAntialias = true };
        canvas.DrawPath(footPath, edgePaint);
    }

    private void RenderCabinetBody(SKCanvas canvas)
    {
        using (SKShader bodyShader = SKShader.CreateLinearGradient(new SKPoint(Bounds.Left, Bounds.Top), new SKPoint(Bounds.Left, Bounds.Bottom), new[] { ShiftColor(BodyColor, 10), BodyColor, ShiftColor(BodyColor, -10) }, new[] { 0.0f, 0.45f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint bodyPaint = new() { Shader = bodyShader, IsAntialias = true })
        {
            canvas.DrawRoundRect(Bounds, CornerRadius, CornerRadius, bodyPaint);
        }

        canvas.Save();
        using SKRoundRect clip = new(Bounds, CornerRadius, CornerRadius);
        canvas.ClipRoundRect(clip);
        RenderPebbleTexture(canvas);
        canvas.Restore();

        using (SKPaint outerBevel = new() { Color = BevelColor, Style = SKPaintStyle.Stroke, StrokeWidth = 1.6f, IsAntialias = true })
        {
            canvas.DrawRoundRect(Bounds, CornerRadius, CornerRadius, outerBevel);
        }

        SKRect innerFrame = new(Bounds.Left + 4.0f, Bounds.Top + 4.0f, Bounds.Right - 4.0f, Bounds.Bottom - 4.0f);
        using SKPaint innerShadow = new() { Color = new SKColor(0, 0, 0, 95), Style = SKPaintStyle.Stroke, StrokeWidth = 1.2f, IsAntialias = true };
        canvas.DrawRoundRect(innerFrame, MathF.Max(4.0f, CornerRadius - 4.0f), MathF.Max(4.0f, CornerRadius - 4.0f), innerShadow);
    }

    private void RenderPebbleTexture(SKCanvas canvas)
    {
        using SKPaint darkLine = new() { Color = new SKColor(0, 0, 0, 14), StrokeWidth = 1.0f };
        using SKPaint lightLine = new() { Color = new SKColor(255, 255, 255, 7), StrokeWidth = 1.0f };

        for (float y = Bounds.Top + 2.0f; y < Bounds.Bottom; y += 3.0f)
        {
            canvas.DrawLine(Bounds.Left, y, Bounds.Right, y, ((int)y % 2 == 0) ? lightLine : darkLine);
        }
    }

    private void RenderCornerScrews(SKCanvas canvas)
    {
        SKPoint[] screws =
        {
            new(Bounds.Left + 34.0f, Bounds.Top + 34.0f),
            new(Bounds.Right - 34.0f, Bounds.Top + 34.0f)
        };

        using SKPaint wellPaint = new() { Color = new SKColor(16, 17, 20), IsAntialias = true };
        using SKPaint headPaint = new() { Color = new SKColor(78, 82, 88), IsAntialias = true };
        using SKPaint slotPaint = new() { Color = new SKColor(18, 20, 22), StrokeWidth = 1.6f, IsAntialias = true };

        foreach (SKPoint p in screws)
        {
            canvas.DrawCircle(p, 8.0f, wellPaint);
            canvas.DrawCircle(p, 5.5f, headPaint);
            canvas.DrawLine(p.X - 3.5f, p.Y - 1.6f, p.X + 3.5f, p.Y + 1.6f, slotPaint);
        }
    }

    private void RenderCounterBridge(SKCanvas canvas)
    {
        float midX = Bounds.MidX;
        float leftHead = 371.0f;
        float rightHead = 729.0f;
        float botHead = 773.0f;

        using SKPath islandPath = new();
        islandPath.MoveTo(midX - 46.0f, 502.0f);
        islandPath.LineTo(midX + 46.0f, 502.0f);
        islandPath.QuadTo(midX + 58.0f, 502.0f, midX + 66.0f, 516.0f);
        islandPath.QuadTo(midX + 98.0f, 566.0f, rightHead, 592.0f);
        islandPath.LineTo(rightHead, botHead);
        islandPath.LineTo(leftHead, botHead);
        islandPath.LineTo(leftHead, 592.0f);
        islandPath.QuadTo(midX - 98.0f, 566.0f, midX - 66.0f, 516.0f);
        islandPath.QuadTo(midX - 58.0f, 502.0f, midX - 46.0f, 502.0f);
        islandPath.Close();

        // Wide soft ambient shadow around the raised central island
        using (SKPaint softOuterShadow = new() { Color = new SKColor(8, 9, 12, 145), Style = SKPaintStyle.Stroke, StrokeWidth = 16.0f, StrokeJoin = SKStrokeJoin.Round, MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 3.2f), IsAntialias = true })
        {
            canvas.DrawPath(islandPath, softOuterShadow);
        }

        // Smooth wide molded bevel rim matching the side chassis step
        using (SKPaint softBevelRim = new() { Color = new SKColor(105, 110, 120, 78), Style = SKPaintStyle.Stroke, StrokeWidth = 10.0f, StrokeJoin = SKStrokeJoin.Round, MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 2.2f), IsAntialias = true })
        {
            canvas.DrawPath(islandPath, softBevelRim);
        }

        using (SKShader shader = SKShader.CreateLinearGradient(new SKPoint(midX, 502.0f), new SKPoint(midX, 600.0f), new[] { ShiftColor(BodyColor, 12), ShiftColor(BodyColor, 2) }, SKShaderTileMode.Clamp))
        using (SKPaint fillPaint = new() { Shader = shader, IsAntialias = true })
        {
            canvas.DrawPath(islandPath, fillPaint);
        }

        SKRect pillWell = new(midX - 74.0f, 530.0f, midX + 74.0f, 574.0f);
        using (SKPaint wellPaint = new() { Color = new SKColor(14, 15, 18), IsAntialias = true })
        {
            canvas.DrawRoundRect(pillWell, 22.0f, 22.0f, wellPaint);
        }

        using SKPaint wellRim = new() { Color = new SKColor(72, 76, 84), Style = SKPaintStyle.Stroke, StrokeWidth = 1.1f, IsAntialias = true };
        canvas.DrawRoundRect(pillWell, 22.0f, 22.0f, wellRim);
    }

    private void RenderPanelSeams(SKCanvas canvas)
    {
        using SKPaint darkGroove = new() { Color = new SKColor(10, 11, 14, 180), Style = SKPaintStyle.Stroke, StrokeWidth = 2.4f, IsAntialias = true };
        using SKPaint lightEdge = new() { Color = new SKColor(108, 112, 120, 80), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true };

        // Main horizontal seam separating upper transport deck and lower modular panel
        canvas.DrawLine(Bounds.Left + 8.0f, PanelSeamY, Bounds.Right - 8.0f, PanelSeamY, darkGroove);
        canvas.DrawLine(Bounds.Left + 8.0f, PanelSeamY + 2.0f, Bounds.Right - 8.0f, PanelSeamY + 2.0f, lightEdge);

        // Outer modular lower bezel
        SKRect panelBox = new(70.0f, 824.0f, 1030.0f, 1170.0f);
        using (SKPaint panelFill = new() { Color = PanelInsetColor, IsAntialias = true })
        {
            canvas.DrawRoundRect(panelBox, 4.0f, 4.0f, panelFill);
        }

        canvas.DrawRoundRect(panelBox, 4.0f, 4.0f, darkGroove);
        canvas.DrawRoundRect(new SKRect(panelBox.Left + 1.5f, panelBox.Top + 1.5f, panelBox.Right - 1.5f, panelBox.Bottom - 1.5f), 3.0f, 3.0f, lightEdge);

        // Four vertical grooves dividing the 5 modular sections
        float[] dividerXs = { 202.0f, 384.0f, 716.0f, 898.0f };
        foreach (float dx in dividerXs)
        {
            canvas.DrawLine(dx, panelBox.Top + 2.0f, dx, panelBox.Bottom - 2.0f, darkGroove);
            canvas.DrawLine(dx + 2.0f, panelBox.Top + 2.0f, dx + 2.0f, panelBox.Bottom - 2.0f, lightEdge);
        }

        // Horizontal groove inside center section between VU meters and DIN-5 + 4 buttons
        canvas.DrawLine(386.0f, 998.0f, 714.0f, 998.0f, darkGroove);
        canvas.DrawLine(386.0f, 1000.0f, 714.0f, 1000.0f, lightEdge);
    }

    private SKPath BuildHandleArchPath()
    {
        SKPath path = new();
        path.MoveTo(Bounds.Left + 24.0f, Bounds.Top + 4.0f);
        path.QuadTo(Bounds.MidX, -92.0f, Bounds.Right - 24.0f, Bounds.Top + 4.0f);
        return path;
    }

    private bool IsPointNearHandleArch(SKPoint point)
    {
        if (point.X < Bounds.Left + 10.0f || point.X > Bounds.Right - 10.0f || point.Y < 4.0f || point.Y > Bounds.Top + 12.0f)
        {
            return false;
        }

        float x0 = Bounds.Left + 24.0f;
        float x2 = Bounds.Right - 24.0f;
        float t = Math.Clamp((point.X - x0) / MathF.Max(1.0f, x2 - x0), 0.0f, 1.0f);
        float inv = 1.0f - t;
        float archY = inv * inv * (Bounds.Top + 4.0f) + 2.0f * inv * t * (-92.0f) + t * t * (Bounds.Top + 4.0f);
        return MathF.Abs(point.Y - archY) <= 15.0f;
    }

    private SKRect GetLeftFootRect() => new(Bounds.Left + 34.0f, Bounds.Bottom - 2.0f, Bounds.Left + 122.0f, Bounds.Bottom + 36.0f);

    private SKRect GetRightFootRect() => new(Bounds.Right - 122.0f, Bounds.Bottom - 2.0f, Bounds.Right - 34.0f, Bounds.Bottom + 36.0f);

    private static SKColor ShiftColor(SKColor color, int delta)
    {
        byte r = (byte)Math.Clamp(color.Red + delta, 0, 255);
        byte g = (byte)Math.Clamp(color.Green + delta, 0, 255);
        byte b = (byte)Math.Clamp(color.Blue + delta, 0, 255);
        return new SKColor(r, g, b, color.Alpha);
    }
}