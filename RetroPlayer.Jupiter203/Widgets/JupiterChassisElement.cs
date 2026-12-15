using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Jupiter203.Widgets;

/// <summary>
/// Jupiter-203 Stereo vertical polished-wood cabinet with top carry handle, rubber feet, and nearly-black modular front panel.
/// </summary>
public class JupiterChassisElement : ChassisElement
{
    public float SideWoodWidth { get; init; } = 34.0f;
    public float TopWoodHeight { get; init; } = 30.0f;
    public float BottomWoodHeight { get; init; } = 32.0f;
    public float MiddleStripTopY { get; init; } = 608.0f;
    public float LowerStripTopY { get; init; } = 804.0f;
    public SKColor HandleColor { get; init; } = new SKColor(22, 23, 26);

    /// <summary>
    /// Performs hit-testing across the wooden cabinet, bottom feet, and top carry handle while leaving empty outer corners click-through.
    /// </summary>
    public override bool HitTest(SKPoint point)
    {
        if (Bounds.Contains(point))
        {
            return true;
        }

        if (GetLeftCheekExtensionRect().Contains(point) || GetRightCheekExtensionRect().Contains(point))
        {
            return true;
        }

        if (GetLeftFootRect().Contains(point) || GetRightFootRect().Contains(point))
        {
            return true;
        }

        return GetHandleHitRect().Contains(point);
    }

    /// <summary>
    /// Renders the drop shadow, top carry handle, rubber feet, polished wood frame, nearly-black front panel, screws, counter pocket, and sub-panel borders.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        if (HasDropShadow)
        {
            RenderCabinetShadow(canvas);
        }

        RenderTopCarryHandle(canvas);
        RenderBottomFeet(canvas);
        RenderPolishedWoodCabinet(canvas);

        SKRect faceRect = GetFrontPanelRect();
        RenderBlackFrontPanel(canvas, faceRect);
        RenderCornerScrews(canvas, faceRect);
        RenderCounterPocket(canvas, faceRect);
        RenderPanelSectionFrames(canvas, faceRect);
    }

    private SKRect GetFrontPanelRect() => new(Bounds.Left + SideWoodWidth, Bounds.Top + TopWoodHeight, Bounds.Right - SideWoodWidth, Bounds.Bottom - BottomWoodHeight);

    private SKRect GetLeftCheekExtensionRect() => new(Bounds.Left, Bounds.Top - 8.0f, Bounds.Left + SideWoodWidth, Bounds.Top + 4.0f);

    private SKRect GetRightCheekExtensionRect() => new(Bounds.Right - SideWoodWidth, Bounds.Top - 8.0f, Bounds.Right, Bounds.Top + 4.0f);

    private SKRect GetLeftFootRect() => new(Bounds.Left + 28.0f, Bounds.Bottom - 2.0f, Bounds.Left + 108.0f, Bounds.Bottom + 18.0f);

    private SKRect GetRightFootRect() => new(Bounds.Right - 108.0f, Bounds.Bottom - 2.0f, Bounds.Right - 28.0f, Bounds.Bottom + 18.0f);

    private SKRect GetHandleHitRect() => new(Bounds.MidX - 224.0f, 12.0f, Bounds.MidX + 224.0f, Bounds.Top + 4.0f);

    private void RenderCabinetShadow(SKCanvas canvas)
    {
        SKRect shadowRect = new(Bounds.Left + 4.0f, Bounds.Top + 6.0f, Bounds.Right + 7.0f, Bounds.Bottom + 14.0f);
        using SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 120), MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 9.0f), IsAntialias = true };
        canvas.DrawRoundRect(shadowRect, 8.0f, 8.0f, shadowPaint);
    }

    private void RenderTopCarryHandle(SKCanvas canvas)
    {
        float midX = Bounds.MidX;
        SKRect leftPost = new(midX - 188.0f, 28.0f, midX - 168.0f, Bounds.Top + 2.0f);
        SKRect rightPost = new(midX + 168.0f, 28.0f, midX + 188.0f, Bounds.Top + 2.0f);

        using (SKShader chromeShader = SKShader.CreateLinearGradient(new SKPoint(leftPost.Left, leftPost.Top), new SKPoint(leftPost.Right, leftPost.Top), new[] { new SKColor(150, 155, 162), new SKColor(236, 240, 246), new SKColor(115, 120, 128) }, new[] { 0.0f, 0.45f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint postPaint = new() { Shader = chromeShader, IsAntialias = true })
        {
            canvas.DrawRect(leftPost, postPaint);
            canvas.DrawRect(rightPost, postPaint);
        }

        SKRect barRect = new(midX - 220.0f, 14.0f, midX + 220.0f, 32.0f);
        using (SKPaint barShadow = new() { Color = new SKColor(0, 0, 0, 95), IsAntialias = true })
        {
            canvas.DrawRoundRect(new SKRect(barRect.Left + 2.0f, barRect.Top + 3.0f, barRect.Right + 2.0f, barRect.Bottom + 4.0f), 4.0f, 4.0f, barShadow);
        }

        using (SKShader barShader = SKShader.CreateLinearGradient(new SKPoint(barRect.Left, barRect.Top), new SKPoint(barRect.Left, barRect.Bottom), new[] { ShiftColor(HandleColor, 26), HandleColor, ShiftColor(HandleColor, -10) }, new[] { 0.0f, 0.35f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint barPaint = new() { Shader = barShader, IsAntialias = true })
        {
            canvas.DrawRoundRect(barRect, 4.0f, 4.0f, barPaint);
        }

        using SKPaint rimPaint = new() { Color = new SKColor(135, 140, 148, 120), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true };
        canvas.DrawRoundRect(barRect, 4.0f, 4.0f, rimPaint);
    }

    private void RenderBottomFeet(SKCanvas canvas)
    {
        DrawRubberFoot(canvas, GetLeftFootRect());
        DrawRubberFoot(canvas, GetRightFootRect());
    }

    private static void DrawRubberFoot(SKCanvas canvas, SKRect rect)
    {
        using (SKShader shader = SKShader.CreateLinearGradient(new SKPoint(rect.Left, rect.Top), new SKPoint(rect.Left, rect.Bottom), new[] { new SKColor(34, 36, 40), new SKColor(14, 15, 18) }, SKShaderTileMode.Clamp))
        using (SKPaint paint = new() { Shader = shader, IsAntialias = true })
        {
            canvas.DrawRoundRect(rect, 3.0f, 3.0f, paint);
        }

        using SKPaint edge = new() { Color = new SKColor(72, 76, 84, 110), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true };
        canvas.DrawRoundRect(rect, 3.0f, 3.0f, edge);
    }

    private void RenderPolishedWoodCabinet(SKCanvas canvas)
    {
        SKRect leftCheek = new(Bounds.Left, Bounds.Top - 8.0f, Bounds.Left + SideWoodWidth, Bounds.Bottom);
        SKRect rightCheek = new(Bounds.Right - SideWoodWidth, Bounds.Top - 8.0f, Bounds.Right, Bounds.Bottom);
        SKRect topBridge = new(Bounds.Left + SideWoodWidth - 1.0f, Bounds.Top, Bounds.Right - SideWoodWidth + 1.0f, Bounds.Top + TopWoodHeight);
        SKRect bottomBridge = new(Bounds.Left + SideWoodWidth - 1.0f, Bounds.Bottom - BottomWoodHeight, Bounds.Right - SideWoodWidth + 1.0f, Bounds.Bottom);

        DrawPolishedWoodBlock(canvas, topBridge, isVerticalGrain: false);
        DrawPolishedWoodBlock(canvas, bottomBridge, isVerticalGrain: false);
        DrawPolishedWoodBlock(canvas, leftCheek, isVerticalGrain: true);
        DrawPolishedWoodBlock(canvas, rightCheek, isVerticalGrain: true);

        // Glossy lacquer specular highlight along top ledge and outer side bevels
        using SKPaint glossLine = new() { Color = new SKColor(255, 224, 196, 65), StrokeWidth = 1.4f, IsAntialias = true };
        canvas.DrawLine(topBridge.Left, topBridge.Top + 1.5f, topBridge.Right, topBridge.Top + 1.5f, glossLine);
        canvas.DrawLine(leftCheek.Left + 2.0f, leftCheek.Top + 4.0f, leftCheek.Left + 2.0f, leftCheek.Bottom - 4.0f, glossLine);
        canvas.DrawLine(rightCheek.Right - 2.0f, rightCheek.Top + 4.0f, rightCheek.Right - 2.0f, rightCheek.Bottom - 4.0f, glossLine);
    }

    private void DrawPolishedWoodBlock(SKCanvas canvas, SKRect rect, bool isVerticalGrain)
    {
        SKColor highlight = ShiftColor(WoodColor, 26);
        SKColor mid = WoodColor;
        SKColor deep = ShiftColor(WoodColor, -26);

        SKPoint p1 = new(rect.Left, rect.Top);
        SKPoint p2 = isVerticalGrain ? new SKPoint(rect.Right, rect.Top) : new SKPoint(rect.Left, rect.Bottom);

        using (SKShader shader = SKShader.CreateLinearGradient(p1, p2, new[] { highlight, mid, deep, mid }, new[] { 0.0f, 0.30f, 0.72f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint fillPaint = new() { Shader = shader, IsAntialias = true })
        {
            canvas.DrawRoundRect(rect, 3.0f, 3.0f, fillPaint);
        }

        canvas.Save();
        using (SKRoundRect clip = new(rect, 3.0f, 3.0f))
        {
            canvas.ClipRoundRect(clip);
        }

        using (SKPaint grainPaint = new() { Color = new SKColor(24, 8, 4, 52), StrokeWidth = 1.3f })
        {
            if (isVerticalGrain)
            {
                for (float x = rect.Left + 3.0f; x < rect.Right; x += 4.2f)
                {
                    canvas.DrawLine(x, rect.Top, x + 2.0f, rect.Bottom, grainPaint);
                }
            }
            else
            {
                for (float y = rect.Top + 3.0f; y < rect.Bottom; y += 4.2f)
                {
                    canvas.DrawLine(rect.Left, y, rect.Right, y, grainPaint);
                }
            }
        }

        // Subtle high-gloss varnish sheen
        using (SKShader sheenShader = SKShader.CreateLinearGradient(new SKPoint(rect.Left, rect.Top), new SKPoint(rect.Right, rect.Bottom), new[] { new SKColor(255, 240, 225, 28), new SKColor(255, 240, 225, 0) }, SKShaderTileMode.Clamp))
        using (SKPaint sheenPaint = new() { Shader = sheenShader })
        {
            canvas.DrawRect(rect, sheenPaint);
        }

        canvas.Restore();

        using SKPaint borderPaint = new() { Color = new SKColor(18, 8, 4, 150), Style = SKPaintStyle.Stroke, StrokeWidth = 1.2f, IsAntialias = true };
        canvas.DrawRoundRect(rect, 3.0f, 3.0f, borderPaint);
    }

    private void RenderBlackFrontPanel(SKCanvas canvas, SKRect faceRect)
    {
        using (SKShader bodyShader = SKShader.CreateLinearGradient(new SKPoint(faceRect.MidX, faceRect.Top), new SKPoint(faceRect.MidX, faceRect.Bottom), new[] { ShiftColor(BodyColor, 8), BodyColor, ShiftColor(BodyColor, -6) }, new[] { 0.0f, 0.50f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint bodyPaint = new() { Shader = bodyShader, IsAntialias = true })
        {
            canvas.DrawRoundRect(faceRect, CornerRadius, CornerRadius, bodyPaint);
        }

        canvas.Save();
        using (SKRoundRect clip = new(faceRect, CornerRadius, CornerRadius))
        {
            canvas.ClipRoundRect(clip);
        }

        using (SKPaint darkLine = new() { Color = new SKColor(0, 0, 0, 16), StrokeWidth = 1.0f })
        using (SKPaint lightLine = new() { Color = new SKColor(255, 255, 255, 6), StrokeWidth = 1.0f })
        {
            for (float y = faceRect.Top + 2.0f; y < faceRect.Bottom; y += 3.0f)
            {
                canvas.DrawLine(faceRect.Left, y, faceRect.Right, y, ((int)y % 2 == 0) ? lightLine : darkLine);
            }
        }
        canvas.Restore();

        // Deep frame shadow where black front panel sits inside polished wood cabinet
        using (SKPaint innerShadow = new() { Color = new SKColor(0, 0, 0, 180), Style = SKPaintStyle.Stroke, StrokeWidth = 3.0f, IsAntialias = true })
        {
            canvas.DrawRoundRect(faceRect, CornerRadius, CornerRadius, innerShadow);
        }

        using SKPaint bevelLine = new() { Color = BevelColor, Style = SKPaintStyle.Stroke, StrokeWidth = 1.1f, IsAntialias = true };
        canvas.DrawRoundRect(new SKRect(faceRect.Left + 2.0f, faceRect.Top + 2.0f, faceRect.Right - 2.0f, faceRect.Bottom - 2.0f), MathF.Max(2.0f, CornerRadius - 2.0f), MathF.Max(2.0f, CornerRadius - 2.0f), bevelLine);
    }

    private static void RenderCornerScrews(SKCanvas canvas, SKRect faceRect)
    {
        SKPoint[] screws =
        {
            new(faceRect.Left + 28.0f, faceRect.Top + 30.0f),
            new(faceRect.Right - 28.0f, faceRect.Top + 30.0f)
        };

        using SKPaint wellPaint = new() { Color = new SKColor(10, 11, 13), IsAntialias = true };
        using SKPaint headPaint = new() { Color = new SKColor(68, 72, 78), IsAntialias = true };
        using SKPaint slotPaint = new() { Color = new SKColor(14, 15, 18), StrokeWidth = 1.5f, IsAntialias = true };

        foreach (SKPoint p in screws)
        {
            canvas.DrawCircle(p, 7.0f, wellPaint);
            canvas.DrawCircle(p, 5.2f, headPaint);
            canvas.DrawLine(p.X - 3.2f, p.Y - 1.4f, p.X + 3.2f, p.Y + 1.4f, slotPaint);
        }
    }

    private static void RenderCounterPocket(SKCanvas canvas, SKRect faceRect)
    {
        SKRect pocket = new(faceRect.MidX - 78.0f, faceRect.Top + 20.0f, faceRect.MidX + 78.0f, faceRect.Top + 62.0f);
        using (SKPaint pocketFill = new() { Color = new SKColor(12, 13, 16), IsAntialias = true })
        {
            canvas.DrawRoundRect(pocket, 4.0f, 4.0f, pocketFill);
        }

        using SKPaint pocketRim = new() { Color = new SKColor(68, 72, 78, 135), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true };
        canvas.DrawRoundRect(pocket, 4.0f, 4.0f, pocketRim);
    }

    private void RenderPanelSectionFrames(SKCanvas canvas, SKRect faceRect)
    {
        using SKPaint groovePaint = new() { Color = new SKColor(8, 9, 11, 210), Style = SKPaintStyle.Stroke, StrokeWidth = 2.4f, IsAntialias = true };
        using SKPaint highlightPaint = new() { Color = new SKColor(82, 86, 94, 100), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true };

        // Horizontal seams dividing upper deck, middle transport strip, and lower control strip
        canvas.DrawLine(faceRect.Left + 4.0f, MiddleStripTopY, faceRect.Right - 4.0f, MiddleStripTopY, groovePaint);
        canvas.DrawLine(faceRect.Left + 4.0f, MiddleStripTopY + 2.0f, faceRect.Right - 4.0f, MiddleStripTopY + 2.0f, highlightPaint);

        canvas.DrawLine(faceRect.Left + 4.0f, LowerStripTopY, faceRect.Right - 4.0f, LowerStripTopY, groovePaint);
        canvas.DrawLine(faceRect.Left + 4.0f, LowerStripTopY + 2.0f, faceRect.Right - 4.0f, LowerStripTopY + 2.0f, highlightPaint);

        // Middle strip molded left & right panels
        SKRect midLeft = new(62.0f, 616.0f, 392.0f, 796.0f);
        SKRect midRight = new(728.0f, 616.0f, 1058.0f, 796.0f);
        DrawSubPanelPlate(canvas, midLeft, groovePaint, highlightPaint, isGlossy: false);
        DrawSubPanelPlate(canvas, midRight, groovePaint, highlightPaint, isGlossy: false);

        // Lower strip 3 modular sub-panels: Tone/Volume, Track/Rec, VU/RecLevel
        SKRect lowLeft = new(62.0f, 814.0f, 596.0f, 1094.0f);
        SKRect lowMid = new(604.0f, 814.0f, 718.0f, 1094.0f);
        SKRect lowRight = new(726.0f, 814.0f, 1058.0f, 1094.0f);

        DrawSubPanelPlate(canvas, lowLeft, groovePaint, highlightPaint, isGlossy: false);
        DrawSubPanelPlate(canvas, lowMid, groovePaint, highlightPaint, isGlossy: false);
        DrawSubPanelPlate(canvas, lowRight, groovePaint, highlightPaint, isGlossy: true);
    }

    private void DrawSubPanelPlate(SKCanvas canvas, SKRect rect, SKPaint groovePaint, SKPaint highlightPaint, bool isGlossy)
    {
        SKColor topCol = isGlossy ? ShiftColor(BodyColor, 14) : ShiftColor(BodyColor, 5);
        SKColor botCol = isGlossy ? ShiftColor(BodyColor, -4) : ShiftColor(BodyColor, -4);

        using (SKShader fillShader = SKShader.CreateLinearGradient(new SKPoint(rect.Left, rect.Top), new SKPoint(rect.Left, rect.Bottom), new[] { topCol, botCol }, SKShaderTileMode.Clamp))
        using (SKPaint fillPaint = new() { Shader = fillShader, IsAntialias = true })
        {
            canvas.DrawRoundRect(rect, 3.0f, 3.0f, fillPaint);
        }

        if (isGlossy)
        {
            using SKShader glareShader = SKShader.CreateLinearGradient(new SKPoint(rect.Left, rect.Top), new SKPoint(rect.Right, rect.Bottom), new[] { new SKColor(255, 255, 255, 16), new SKColor(255, 255, 255, 0), new SKColor(255, 255, 255, 8) }, new[] { 0.0f, 0.5f, 1.0f }, SKShaderTileMode.Clamp);
            using SKPaint glarePaint = new() { Shader = glareShader, IsAntialias = true };
            canvas.DrawRoundRect(rect, 3.0f, 3.0f, glarePaint);
        }

        canvas.DrawRoundRect(rect, 3.0f, 3.0f, groovePaint);
        canvas.DrawRoundRect(new SKRect(rect.Left + 1.5f, rect.Top + 1.5f, rect.Right - 1.5f, rect.Bottom - 1.5f), 2.5f, 2.5f, highlightPaint);
    }

    private static SKColor ShiftColor(SKColor color, int delta)
    {
        byte r = (byte)Math.Clamp(color.Red + delta, 0, 255);
        byte g = (byte)Math.Clamp(color.Green + delta, 0, 255);
        byte b = (byte)Math.Clamp(color.Blue + delta, 0, 255);
        return new SKColor(r, g, b, color.Alpha);
    }
}