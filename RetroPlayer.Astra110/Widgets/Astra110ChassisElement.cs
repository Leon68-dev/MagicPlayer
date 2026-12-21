using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Astra110.Widgets;

/// <summary>
/// Front-on orthographic cabinet for the Astra-110-1 stereo reel-to-reel tape deck.
/// </summary>
public class Astra110ChassisElement : ChassisElement
{
    public float SideWallWidth { get; init; } = 20.0f;
    public float UpperPlateTopY { get; init; } = 36.0f;
    public float UpperPlateBottomY { get; init; } = 568.0f;
    public float MiddleBarTopY { get; init; } = 598.0f;
    public float MiddleBarBottomY { get; init; } = 668.0f;
    public float LowerPanelTopY { get; init; } = 716.0f;
    public float LowerPanelBottomY { get; init; } = 1016.0f;

    public SKColor CharcoalColor { get; init; } = new SKColor(52, 54, 56);
    public SKColor AluminumColor { get; init; } = new SKColor(214, 217, 220);

    /// <summary>
    /// Performs hit-testing across the main cabinet, top bezel lip, and bottom rubber feet.
    /// </summary>
    public override bool HitTest(SKPoint point)
    {
        if (Bounds.Contains(point) || GetTopLipRect().Contains(point))
        {
            return true;
        }

        return GetLeftFootRect().Contains(point) || GetRightFootRect().Contains(point);
    }

    /// <summary>
    /// Renders the cabinet shadow, feet, dark molded frame, brushed aluminum tiers, screws, and slider recesses.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        if (HasDropShadow)
        {
            RenderCabinetShadow(canvas);
        }

        RenderRubberFeet(canvas);
        RenderOuterCharcoalFrame(canvas);
        RenderTopBezelLip(canvas);

        float panelLeft = Bounds.Left + SideWallWidth;
        float panelRight = Bounds.Right - SideWallWidth;

        RenderUpperAluminumDeck(canvas, new SKRect(panelLeft, UpperPlateTopY, panelRight, UpperPlateBottomY));
        RenderMiddleStepAndBar(canvas, panelLeft, panelRight);
        RenderLowerThreeModulePanel(canvas, panelLeft, panelRight);
    }

    private SKRect GetTopLipRect() => new(Bounds.Left + 6.0f, Bounds.Top - 8.0f, Bounds.Right - 6.0f, Bounds.Top + 2.0f);

    private SKRect GetLeftFootRect() => new(Bounds.Left + 44.0f, Bounds.Bottom - 2.0f, Bounds.Left + 128.0f, Bounds.Bottom + 18.0f);

    private SKRect GetRightFootRect() => new(Bounds.Right - 128.0f, Bounds.Bottom - 2.0f, Bounds.Right - 44.0f, Bounds.Bottom + 18.0f);

    private void RenderCabinetShadow(SKCanvas canvas)
    {
        SKRect shadowRect = new(Bounds.Left + 4.0f, Bounds.Top + 6.0f, Bounds.Right + 8.0f, Bounds.Bottom + 16.0f);
        using SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 120), MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 8.5f), IsAntialias = true };
        canvas.DrawRoundRect(shadowRect, 6.0f, 6.0f, shadowPaint);
    }

    private void RenderRubberFeet(SKCanvas canvas)
    {
        DrawFoot(canvas, GetLeftFootRect());
        DrawFoot(canvas, GetRightFootRect());
    }

    private static void DrawFoot(SKCanvas canvas, SKRect rect)
    {
        using (SKShader shader = SKShader.CreateLinearGradient(new SKPoint(rect.Left, rect.Top), new SKPoint(rect.Left, rect.Bottom), new[] { new SKColor(34, 36, 38), new SKColor(12, 13, 15) }, SKShaderTileMode.Clamp))
        using (SKPaint paint = new() { Shader = shader, IsAntialias = true })
        {
            canvas.DrawRoundRect(rect, 3.0f, 3.0f, paint);
        }

        using SKPaint edge = new() { Color = new SKColor(82, 85, 90, 110), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true };
        canvas.DrawRoundRect(rect, 3.0f, 3.0f, edge);
    }

    private void RenderOuterCharcoalFrame(SKCanvas canvas)
    {
        using (SKShader bodyShader = SKShader.CreateLinearGradient(new SKPoint(Bounds.MidX, Bounds.Top), new SKPoint(Bounds.MidX, Bounds.Bottom), new[] { ShiftColor(CharcoalColor, 8), CharcoalColor, ShiftColor(CharcoalColor, -12) }, new[] { 0.0f, 0.5f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint bodyPaint = new() { Shader = bodyShader, IsAntialias = true })
        {
            canvas.DrawRoundRect(Bounds, CornerRadius, CornerRadius, bodyPaint);
        }

        using (SKPaint outerBorder = new() { Color = new SKColor(22, 23, 25), Style = SKPaintStyle.Stroke, StrokeWidth = 1.6f, IsAntialias = true })
        {
            canvas.DrawRoundRect(Bounds, CornerRadius, CornerRadius, outerBorder);
        }

        using SKPaint innerEdge = new() { Color = new SKColor(96, 99, 104, 120), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true };
        canvas.DrawRoundRect(new SKRect(Bounds.Left + 1.5f, Bounds.Top + 1.5f, Bounds.Right - 1.5f, Bounds.Bottom - 1.5f), CornerRadius, CornerRadius, innerEdge);
    }

    private void RenderTopBezelLip(SKCanvas canvas)
    {
        SKRect lip = GetTopLipRect();
        using (SKShader shader = SKShader.CreateLinearGradient(new SKPoint(lip.Left, lip.Top), new SKPoint(lip.Left, lip.Bottom), new[] { ShiftColor(CharcoalColor, 18), ShiftColor(CharcoalColor, -8) }, SKShaderTileMode.Clamp))
        using (SKPaint paint = new() { Shader = shader, IsAntialias = true })
        {
            canvas.DrawRoundRect(lip, 2.0f, 2.0f, paint);
        }

        // Front-on top handle-latch tab aligned centrally on the upper rim
        SKRect centerLatch = new(lip.MidX - 24.0f, lip.Top - 2.0f, lip.MidX + 24.0f, lip.Bottom);
        using (SKPaint latchPaint = new() { Color = new SKColor(34, 36, 38), IsAntialias = true })
        {
            canvas.DrawRoundRect(centerLatch, 1.5f, 1.5f, latchPaint);
        }

        using SKPaint topHighlight = new() { Color = new SKColor(120, 124, 130, 110), StrokeWidth = 1.0f };
        canvas.DrawLine(lip.Left + 4.0f, lip.Top + 1.0f, lip.Right - 4.0f, lip.Top + 1.0f, topHighlight);
    }

    private void RenderUpperAluminumDeck(SKCanvas canvas, SKRect deckRect)
    {
        DrawBrushedAluminumPlate(canvas, deckRect, cornerRadius: 2.0f);

        // Horizontal slot on the lower-left where the tape tension guide roller travels
        SKRect rollerSlot = new(218.0f, 514.0f, 290.0f, 534.0f);
        using (SKPaint slotFill = new() { Color = new SKColor(14, 15, 17), IsAntialias = true })
        {
            canvas.DrawRoundRect(rollerSlot, 9.0f, 9.0f, slotFill);
        }

        using (SKPaint slotRim = new() { Color = new SKColor(128, 132, 136), Style = SKPaintStyle.Stroke, StrokeWidth = 1.2f, IsAntialias = true })
        {
            canvas.DrawRoundRect(rollerSlot, 9.0f, 9.0f, slotRim);
        }

        // Slotted mounting screws at the upper left and upper right corners
        DrawSlottedScrew(canvas, new SKPoint(deckRect.Left + 48.0f, deckRect.Top + 92.0f), radius: 7.5f, slotAngleDeg: -22.0f);
        DrawSlottedScrew(canvas, new SKPoint(deckRect.Right - 48.0f, deckRect.Top + 92.0f), radius: 7.5f, slotAngleDeg: 28.0f);
    }

    private void RenderMiddleStepAndBar(SKCanvas canvas, float panelLeft, float panelRight)
    {
        // Upper molded dark charcoal shelf strip between reel plate and speed/counter bar
        SKRect upperStep = new(Bounds.Left + 10.0f, UpperPlateBottomY, Bounds.Right - 10.0f, MiddleBarTopY);
        using (SKShader stepShader = SKShader.CreateLinearGradient(new SKPoint(upperStep.Left, upperStep.Top), new SKPoint(upperStep.Left, upperStep.Bottom), new[] { new SKColor(72, 74, 78), new SKColor(42, 44, 46) }, SKShaderTileMode.Clamp))
        using (SKPaint stepPaint = new() { Shader = stepShader })
        {
            canvas.DrawRect(upperStep, stepPaint);
        }

        using (SKPaint edgeHi = new() { Color = new SKColor(115, 118, 122, 120), StrokeWidth = 1.0f })
        {
            canvas.DrawLine(upperStep.Left, upperStep.Top + 1.0f, upperStep.Right, upperStep.Top + 1.0f, edgeHi);
        }

        // Left and right brushed aluminum middle strips flanking the head block
        SKRect leftBar = new(panelLeft, MiddleBarTopY, 404.0f, MiddleBarBottomY);
        SKRect rightBar = new(736.0f, MiddleBarTopY, panelRight, MiddleBarBottomY);
        DrawBrushedAluminumPlate(canvas, leftBar, cornerRadius: 1.5f);
        DrawBrushedAluminumPlate(canvas, rightBar, cornerRadius: 1.5f);

        DrawSlottedScrew(canvas, new SKPoint(leftBar.Left + 28.0f, leftBar.MidY), radius: 7.0f, slotAngleDeg: 18.0f);
        DrawSlottedScrew(canvas, new SKPoint(rightBar.Right - 28.0f, rightBar.MidY), radius: 7.0f, slotAngleDeg: -35.0f);

        // Recessed counter pocket on the right middle strip
        SKRect counterPocket = new(868.0f, MiddleBarTopY + 18.0f, 988.0f, MiddleBarBottomY - 18.0f);
        using (SKPaint pocketPaint = new() { Color = new SKColor(18, 19, 22), IsAntialias = true })
        {
            canvas.DrawRoundRect(counterPocket, 2.0f, 2.0f, pocketPaint);
        }

        using (SKPaint pocketRim = new() { Color = new SKColor(135, 138, 142), Style = SKPaintStyle.Stroke, StrokeWidth = 1.1f, IsAntialias = true })
        {
            canvas.DrawRoundRect(counterPocket, 2.0f, 2.0f, pocketRim);
        }

        // Lower molded dark charcoal step above the 3-module control panel
        SKRect lowerStep = new(Bounds.Left + 10.0f, MiddleBarBottomY, Bounds.Right - 10.0f, LowerPanelTopY);
        using (SKShader lowerShader = SKShader.CreateLinearGradient(new SKPoint(lowerStep.Left, lowerStep.Top), new SKPoint(lowerStep.Left, lowerStep.Bottom), new[] { new SKColor(38, 40, 42), new SKColor(68, 70, 74), new SKColor(32, 34, 36) }, new[] { 0.0f, 0.52f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint lowerPaint = new() { Shader = lowerShader })
        {
            canvas.DrawRect(lowerStep, lowerPaint);
        }

        using (SKPaint stepCrease = new() { Color = new SKColor(108, 110, 114, 115), StrokeWidth = 1.1f })
        {
            canvas.DrawLine(lowerStep.Left, lowerStep.MidY, lowerStep.Right, lowerStep.MidY, stepCrease);
        }
    }

    private void RenderLowerThreeModulePanel(SKCanvas canvas, float panelLeft, float panelRight)
    {
        // Recessed dark bay behind the three aluminum sub-modules
        SKRect bayRect = new(panelLeft - 2.0f, LowerPanelTopY - 2.0f, panelRight + 2.0f, LowerPanelBottomY + 2.0f);
        using (SKPaint bayPaint = new() { Color = new SKColor(22, 23, 25), IsAntialias = true })
        {
            canvas.DrawRoundRect(bayRect, 2.0f, 2.0f, bayPaint);
        }

        SKRect leftModule = new(panelLeft, LowerPanelTopY, 408.0f, LowerPanelBottomY);
        SKRect centerModule = new(414.0f, LowerPanelTopY, 734.0f, LowerPanelBottomY);
        SKRect rightModule = new(740.0f, LowerPanelTopY, panelRight, LowerPanelBottomY);

        DrawBrushedAluminumPlate(canvas, leftModule, cornerRadius: 1.5f);
        DrawBrushedAluminumPlate(canvas, centerModule, cornerRadius: 1.5f);
        DrawBrushedAluminumPlate(canvas, rightModule, cornerRadius: 1.5f);

        // Corner mounting screws on the left and right control modules
        DrawSlottedScrew(canvas, new SKPoint(leftModule.Left + 18.0f, leftModule.Top + 18.0f), radius: 6.5f, slotAngleDeg: -38.0f);
        DrawSlottedScrew(canvas, new SKPoint(leftModule.Right - 18.0f, leftModule.Top + 18.0f), radius: 6.5f, slotAngleDeg: 12.0f);
        DrawSlottedScrew(canvas, new SKPoint(leftModule.Left + 18.0f, leftModule.Bottom - 18.0f), radius: 6.5f, slotAngleDeg: 42.0f);
        DrawSlottedScrew(canvas, new SKPoint(leftModule.Right - 18.0f, leftModule.Bottom - 18.0f), radius: 6.5f, slotAngleDeg: -15.0f);

        DrawSlottedScrew(canvas, new SKPoint(rightModule.Left + 18.0f, rightModule.Top + 18.0f), radius: 6.5f, slotAngleDeg: 25.0f);
        DrawSlottedScrew(canvas, new SKPoint(rightModule.Right - 18.0f, rightModule.Top + 18.0f), radius: 6.5f, slotAngleDeg: -48.0f);
        DrawSlottedScrew(canvas, new SKPoint(rightModule.Left + 18.0f, rightModule.Bottom - 18.0f), radius: 6.5f, slotAngleDeg: -10.0f);
        DrawSlottedScrew(canvas, new SKPoint(rightModule.Right - 18.0f, rightModule.Bottom - 18.0f), radius: 6.5f, slotAngleDeg: 34.0f);

        // Framed recessed slider wells for ТЕМБР (left) and ГРОМКОСТЬ (right)
        DrawVerticalSliderBay(canvas, new SKRect(146.0f, 766.0f, 224.0f, 984.0f));
        DrawVerticalSliderBay(canvas, new SKRect(238.0f, 766.0f, 316.0f, 984.0f));

        // Recessed horizontal frames for record level faders below VU meters
        DrawHorizontalSliderBay(canvas, new SKRect(428.0f, 924.0f, 566.0f, 976.0f));
        DrawHorizontalSliderBay(canvas, new SKRect(582.0f, 924.0f, 720.0f, 976.0f));
    }

    private void DrawBrushedAluminumPlate(SKCanvas canvas, SKRect rect, float cornerRadius)
    {
        SKColor topCol = ShiftColor(AluminumColor, 14);
        SKColor midCol = AluminumColor;
        SKColor botCol = ShiftColor(AluminumColor, -14);

        using (SKShader shader = SKShader.CreateLinearGradient(new SKPoint(rect.Left, rect.Top), new SKPoint(rect.Right, rect.Bottom), new[] { topCol, midCol, botCol }, new[] { 0.0f, 0.45f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint fillPaint = new() { Shader = shader, IsAntialias = true })
        {
            canvas.DrawRoundRect(rect, cornerRadius, cornerRadius, fillPaint);
        }

        // Fine horizontal brushed aluminum grain lines
        canvas.Save();
        using (SKRoundRect clip = new(rect, cornerRadius, cornerRadius))
        {
            canvas.ClipRoundRect(clip);
        }

        using (SKPaint lightStreak = new() { Color = new SKColor(255, 255, 255, 16), StrokeWidth = 1.0f })
        using (SKPaint darkStreak = new() { Color = new SKColor(0, 0, 0, 10), StrokeWidth = 1.0f })
        {
            for (float y = rect.Top + 2.0f; y < rect.Bottom; y += 2.5f)
            {
                canvas.DrawLine(rect.Left, y, rect.Right, y, ((int)y % 2 == 0) ? lightStreak : darkStreak);
            }
        }
        canvas.Restore();

        using (SKPaint borderPaint = new() { Color = new SKColor(92, 95, 100), Style = SKPaintStyle.Stroke, StrokeWidth = 1.2f, IsAntialias = true })
        {
            canvas.DrawRoundRect(rect, cornerRadius, cornerRadius, borderPaint);
        }

        using SKPaint topHighlight = new() { Color = new SKColor(255, 255, 255, 130), StrokeWidth = 1.0f };
        canvas.DrawLine(rect.Left + 2.0f, rect.Top + 1.0f, rect.Right - 2.0f, rect.Top + 1.0f, topHighlight);
    }

    private void DrawVerticalSliderBay(SKCanvas canvas, SKRect rect)
    {
        using (SKPaint outerFrame = new() { Color = new SKColor(30, 32, 34), IsAntialias = true })
        {
            canvas.DrawRoundRect(rect, 3.0f, 3.0f, outerFrame);
        }

        SKRect innerPlate = new(rect.Left + 3.5f, rect.Top + 3.5f, rect.Right - 3.5f, rect.Bottom - 3.5f);
        using (SKShader shader = SKShader.CreateLinearGradient(new SKPoint(innerPlate.Left, innerPlate.Top), new SKPoint(innerPlate.Right, innerPlate.Top), new[] { new SKColor(200, 203, 206), new SKColor(228, 230, 234), new SKColor(196, 199, 202) }, new[] { 0.0f, 0.5f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint innerPaint = new() { Shader = shader, IsAntialias = true })
        {
            canvas.DrawRoundRect(innerPlate, 2.0f, 2.0f, innerPaint);
        }
    }

    private static void DrawHorizontalSliderBay(SKCanvas canvas, SKRect rect)
    {
        using (SKPaint outerFrame = new() { Color = new SKColor(32, 34, 36), IsAntialias = true })
        {
            canvas.DrawRoundRect(rect, 2.5f, 2.5f, outerFrame);
        }

        SKRect innerPlate = new(rect.Left + 3.0f, rect.Top + 3.0f, rect.Right - 3.0f, rect.Bottom - 3.0f);
        using (SKPaint innerPaint = new() { Color = new SKColor(210, 213, 216), IsAntialias = true })
        {
            canvas.DrawRoundRect(innerPlate, 1.5f, 1.5f, innerPaint);
        }
    }

    private static void DrawSlottedScrew(SKCanvas canvas, SKPoint center, float radius, float slotAngleDeg)
    {
        using (SKPaint shadow = new() { Color = new SKColor(0, 0, 0, 95), IsAntialias = true })
        {
            canvas.DrawCircle(center.X + 1.0f, center.Y + 1.2f, radius, shadow);
        }

        using (SKShader headShader = SKShader.CreateRadialGradient(new SKPoint(center.X - radius * 0.3f, center.Y - radius * 0.3f), radius * 1.4f, new[] { new SKColor(238, 240, 244), new SKColor(156, 160, 166), new SKColor(102, 106, 112) }, new[] { 0.0f, 0.65f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint headPaint = new() { Shader = headShader, IsAntialias = true })
        {
            canvas.DrawCircle(center, radius, headPaint);
        }

        using (SKPaint rimPaint = new() { Color = new SKColor(72, 75, 80), Style = SKPaintStyle.Stroke, StrokeWidth = 0.9f, IsAntialias = true })
        {
            canvas.DrawCircle(center, radius, rimPaint);
        }

        float rad = slotAngleDeg * (MathF.PI / 180.0f);
        float dx = MathF.Cos(rad) * (radius * 0.72f);
        float dy = MathF.Sin(rad) * (radius * 0.72f);

        using SKPaint slotPaint = new() { Color = new SKColor(46, 48, 52), StrokeWidth = 1.6f, StrokeCap = SKStrokeCap.Round, IsAntialias = true };
        canvas.DrawLine(center.X - dx, center.Y - dy, center.X + dx, center.Y + dy, slotPaint);
    }

    private static SKColor ShiftColor(SKColor color, int delta)
    {
        byte r = (byte)Math.Clamp(color.Red + delta, 0, 255);
        byte g = (byte)Math.Clamp(color.Green + delta, 0, 255);
        byte b = (byte)Math.Clamp(color.Blue + delta, 0, 255);
        return new SKColor(r, g, b, color.Alpha);
    }
}