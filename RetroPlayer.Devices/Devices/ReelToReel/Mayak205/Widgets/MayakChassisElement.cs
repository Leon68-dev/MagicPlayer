using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Devices.Devices.ReelToReel.Mayak205.Widgets;

/// <summary>
/// Mayak-205 2.5D pseudo-isometric chassis with tapered wooden side cheeks, upper reel deck, tilted control panel, and recessed front speaker grille.
/// </summary>
public class MayakChassisElement : ChassisElement
{
    public float TopInset { get; init; } = 56.0f;
    public float FoldY { get; init; } = 428.0f;
    public float ControlBottomY { get; init; } = 905.0f;
    public float TopWoodWidth { get; init; } = 26.0f;
    public float BottomWoodWidth { get; init; } = 34.0f;
    public SKColor UpperDeckColor { get; init; } = new SKColor(46, 49, 54);
    public SKColor ControlPanelColor { get; init; } = new SKColor(28, 30, 34);
    public SKColor GrilleColor { get; init; } = new SKColor(18, 20, 23);

    /// <summary>
    /// Performs trapezoid hit-testing across the 2.5D chassis silhouette for accurate window dragging.
    /// </summary>
    public override bool HitTest(SKPoint point)
    {
        if (point.Y < Bounds.Top || point.Y > Bounds.Bottom)
        {
            return false;
        }

        if (point.Y <= ControlBottomY)
        {
            float t = Math.Clamp((point.Y - Bounds.Top) / MathF.Max(1.0f, ControlBottomY - Bounds.Top), 0.0f, 1.0f);
            float leftEdge = Bounds.Left + TopInset * (1.0f - t);
            float rightEdge = Bounds.Right - TopInset * (1.0f - t);
            return point.X >= leftEdge && point.X <= rightEdge;
        }

        float lowerT = Math.Clamp((point.Y - ControlBottomY) / MathF.Max(1.0f, Bounds.Bottom - ControlBottomY), 0.0f, 1.0f);
        float lowerLeft = Bounds.Left + 14.0f * lowerT;
        float lowerRight = Bounds.Right - 14.0f * lowerT;
        return point.X >= lowerLeft && point.X <= lowerRight;
    }

    /// <summary>
    /// Renders the 2.5D drop shadow, wooden side panels, upper reel deck, tilted control faceplate, and front speaker bezel.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        float leftTop = Bounds.Left + TopInset;
        float rightTop = Bounds.Right - TopInset;
        float foldT = Math.Clamp((FoldY - Bounds.Top) / MathF.Max(1.0f, ControlBottomY - Bounds.Top), 0.0f, 1.0f);
        float leftFold = leftTop - TopInset * foldT;
        float rightFold = rightTop + TopInset * foldT;
        float leftBottom = Bounds.Left;
        float rightBottom = Bounds.Right;
        float frontBottomY = Bounds.Bottom - 6.0f;

        if (HasDropShadow)
        {
            RenderTrapezoidShadow(canvas, leftTop, rightTop, leftBottom, rightBottom, frontBottomY);
        }

        float innerLeftTop = leftTop + TopWoodWidth;
        float innerRightTop = rightTop - TopWoodWidth;
        float midWoodW = TopWoodWidth + (BottomWoodWidth - TopWoodWidth) * foldT;
        float innerLeftFold = leftFold + midWoodW;
        float innerRightFold = rightFold - midWoodW;
        float innerLeftBottom = leftBottom + BottomWoodWidth;
        float innerRightBottom = rightBottom - BottomWoodWidth;

        float botOuterLeft = leftBottom + 14.0f;
        float botOuterRight = rightBottom - 14.0f;
        float botInnerLeft = innerLeftBottom + 8.0f;
        float botInnerRight = innerRightBottom - 8.0f;

        RenderFrontSpeakerSection(canvas, innerLeftBottom, innerRightBottom, botInnerLeft, botInnerRight, frontBottomY);
        RenderUpperDeck(canvas, innerLeftTop, innerRightTop, innerLeftFold, innerRightFold);
        RenderControlFace(canvas, innerLeftFold, innerRightFold, innerLeftBottom, innerRightBottom);
        RenderWoodenCheeks(canvas, leftTop, rightTop, leftBottom, rightBottom, innerLeftTop, innerRightTop, innerLeftBottom, innerRightBottom, botOuterLeft, botOuterRight, botInnerLeft, botInnerRight, frontBottomY);
        RenderPanelScrews(canvas, innerLeftTop, innerRightTop, innerLeftBottom, innerRightBottom);
    }

    private void RenderTrapezoidShadow(SKCanvas canvas, float leftTop, float rightTop, float leftBottom, float rightBottom, float frontBottomY)
    {
        using SKPath shadowPath = new();
        shadowPath.MoveTo(leftTop + 6.0f, Bounds.Top + 10.0f);
        shadowPath.LineTo(rightTop + 6.0f, Bounds.Top + 10.0f);
        shadowPath.LineTo(rightBottom + 8.0f, ControlBottomY + 6.0f);
        shadowPath.LineTo(rightBottom - 6.0f, frontBottomY + 10.0f);
        shadowPath.LineTo(leftBottom + 20.0f, frontBottomY + 10.0f);
        shadowPath.LineTo(leftBottom + 8.0f, ControlBottomY + 6.0f);
        shadowPath.Close();

        using SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 110), MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 10.0f), IsAntialias = true };
        canvas.DrawPath(shadowPath, shadowPaint);
    }

    private void RenderUpperDeck(SKCanvas canvas, float leftTop, float rightTop, float leftFold, float rightFold)
    {
        using SKPath deckPath = BuildQuad(leftTop, Bounds.Top, rightTop, Bounds.Top, rightFold, FoldY, leftFold, FoldY);

        using (SKShader shader = SKShader.CreateLinearGradient(new SKPoint(Bounds.MidX, Bounds.Top), new SKPoint(Bounds.MidX, FoldY), new[] { ShiftColor(UpperDeckColor, 14), UpperDeckColor, ShiftColor(UpperDeckColor, -10) }, new[] { 0.0f, 0.55f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint paint = new() { Shader = shader, IsAntialias = true })
        {
            canvas.DrawPath(deckPath, paint);
        }

        canvas.Save();
        canvas.ClipPath(deckPath, antialias: true);
        RenderHammerTexture(canvas, new SKRect(leftFold, Bounds.Top, rightFold, FoldY), alpha: 14);
        canvas.Restore();

        using SKPaint topHighlight = new() { Color = new SKColor(255, 255, 255, 42), StrokeWidth = 1.4f, IsAntialias = true };
        canvas.DrawLine(leftTop, Bounds.Top + 1.0f, rightTop, Bounds.Top + 1.0f, topHighlight);

        using SKPaint foldShadow = new() { Color = new SKColor(0, 0, 0, 145), StrokeWidth = 2.5f, IsAntialias = true };
        canvas.DrawLine(leftFold, FoldY - 1.0f, rightFold, FoldY - 1.0f, foldShadow);
    }

    private void RenderControlFace(SKCanvas canvas, float leftFold, float rightFold, float leftBottom, float rightBottom)
    {
        using SKPath facePath = BuildQuad(leftFold, FoldY, rightFold, FoldY, rightBottom, ControlBottomY, leftBottom, ControlBottomY);

        using (SKShader shader = SKShader.CreateLinearGradient(new SKPoint(Bounds.MidX, FoldY), new SKPoint(Bounds.MidX, ControlBottomY), new[] { ShiftColor(ControlPanelColor, 10), ControlPanelColor, ShiftColor(ControlPanelColor, -8) }, new[] { 0.0f, 0.45f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint paint = new() { Shader = shader, IsAntialias = true })
        {
            canvas.DrawPath(facePath, paint);
        }

        canvas.Save();
        canvas.ClipPath(facePath, antialias: true);
        RenderHammerTexture(canvas, new SKRect(leftBottom, FoldY, rightBottom, ControlBottomY), alpha: 9);
        canvas.Restore();

        using SKPaint foldRim = new() { Color = new SKColor(125, 130, 140, 110), StrokeWidth = 1.2f, IsAntialias = true };
        canvas.DrawLine(leftFold, FoldY + 1.0f, rightFold, FoldY + 1.0f, foldRim);

        using SKPaint bottomEdge = new() { Color = new SKColor(102, 106, 114, 150), StrokeWidth = 1.4f, IsAntialias = true };
        canvas.DrawLine(leftBottom, ControlBottomY, rightBottom, ControlBottomY, bottomEdge);
    }

    private void RenderFrontSpeakerSection(SKCanvas canvas, float innerLeftBottom, float innerRightBottom, float botInnerLeft, float botInnerRight, float frontBottomY)
    {
        float lipBottom = ControlBottomY + 16.0f;
        float lipT = (lipBottom - ControlBottomY) / MathF.Max(1.0f, frontBottomY - ControlBottomY);
        float lipLeft = innerLeftBottom + (botInnerLeft - innerLeftBottom) * lipT;
        float lipRight = innerRightBottom + (botInnerRight - innerRightBottom) * lipT;

        // Upper angled dark trim directly under the control face
        using (SKPath lipPath = BuildQuad(innerLeftBottom, ControlBottomY, innerRightBottom, ControlBottomY, lipRight, lipBottom, lipLeft, lipBottom))
        using (SKShader lipShader = SKShader.CreateLinearGradient(new SKPoint(Bounds.MidX, ControlBottomY), new SKPoint(Bounds.MidX, lipBottom), new[] { new SKColor(46, 49, 54), new SKColor(26, 28, 32) }, SKShaderTileMode.Clamp))
        using (SKPaint lipPaint = new() { Shader = lipShader, IsAntialias = true })
        {
            canvas.DrawPath(lipPath, lipPaint);
        }

        // Silver-grey outer metallic bezel framing the lower front speaker cavity flush to the wood cheeks
        using (SKPath outerBezel = BuildQuad(lipLeft, lipBottom, lipRight, lipBottom, botInnerRight, frontBottomY, botInnerLeft, frontBottomY))
        using (SKShader bezelShader = SKShader.CreateLinearGradient(new SKPoint(Bounds.MidX, lipBottom), new SKPoint(Bounds.MidX, frontBottomY), new[] { new SKColor(112, 116, 124), new SKColor(138, 142, 150), new SKColor(96, 100, 108) }, new[] { 0.0f, 0.85f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint bezelPaint = new() { Shader = bezelShader, IsAntialias = true })
        {
            canvas.DrawPath(outerBezel, bezelPaint);
        }

        // Recessed speaker grille interior with beveled side jambs
        float jambInset = 18.0f;
        float topGap = 5.0f;
        float botGap = 10.0f;
        SKRect grilleBox = new(botInnerLeft + jambInset, lipBottom + topGap, botInnerRight - jambInset, frontBottomY - botGap);

        using (SKPath leftJamb = BuildQuad(lipLeft, lipBottom, grilleBox.Left, grilleBox.Top, grilleBox.Left, grilleBox.Bottom, botInnerLeft, frontBottomY))
        using (SKPaint leftJambPaint = new() { Color = new SKColor(126, 130, 138), IsAntialias = true })
        {
            canvas.DrawPath(leftJamb, leftJambPaint);
        }

        using (SKPath rightJamb = BuildQuad(grilleBox.Right, grilleBox.Top, lipRight, lipBottom, botInnerRight, frontBottomY, grilleBox.Right, grilleBox.Bottom))
        using (SKPaint rightJambPaint = new() { Color = new SKColor(84, 88, 95), IsAntialias = true })
        {
            canvas.DrawPath(rightJamb, rightJambPaint);
        }

        using (SKPaint boxPaint = new() { Color = GrilleColor, IsAntialias = true })
        {
            canvas.DrawRect(grilleBox, boxPaint);
        }

        canvas.Save();
        canvas.ClipRect(grilleBox);
        using (SKPaint ribPaint = new() { Color = new SKColor(42, 45, 50, 140), StrokeWidth = 1.1f })
        {
            for (float x = grilleBox.Left + 4.0f; x < grilleBox.Right; x += 5.5f)
            {
                canvas.DrawLine(x, grilleBox.Top, x, grilleBox.Bottom, ribPaint);
            }
        }

        using (SKPaint horizPaint = new() { Color = new SKColor(10, 11, 13, 120), StrokeWidth = 1.2f })
        {
            for (float y = grilleBox.Top + 4.0f; y < grilleBox.Bottom; y += 5.0f)
            {
                canvas.DrawLine(grilleBox.Left, y, grilleBox.Right, y, horizPaint);
            }
        }
        canvas.Restore();

        using (SKPaint grilleBorder = new() { Color = new SKColor(52, 56, 62), Style = SKPaintStyle.Stroke, StrokeWidth = 1.2f, IsAntialias = true })
        {
            canvas.DrawRect(grilleBox, grilleBorder);
        }

        SKRect miniBadge = new(grilleBox.Right - 96.0f, grilleBox.MidY - 9.0f, grilleBox.Right - 36.0f, grilleBox.MidY + 9.0f);
        using (SKPaint badgeBg = new() { Color = new SKColor(130, 134, 140, 150), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true })
        {
            canvas.DrawRect(miniBadge, badgeBg);
        }

        using (SKPaint badgeBar = new() { Color = new SKColor(155, 160, 168, 135), StrokeWidth = 2.0f })
        {
            canvas.DrawLine(miniBadge.Left + 8.0f, miniBadge.MidY, miniBadge.Right - 8.0f, miniBadge.MidY, badgeBar);
        }

        // Bottom chassis base edge flush with wooden cheeks
        using SKPath baseFoot = BuildQuad(botInnerLeft, frontBottomY, botInnerRight, frontBottomY, botInnerRight - 4.0f, Bounds.Bottom, botInnerLeft + 4.0f, Bounds.Bottom);
        using SKPaint basePaint = new() { Color = new SKColor(28, 30, 34), IsAntialias = true };
        canvas.DrawPath(baseFoot, basePaint);
    }

    private void RenderWoodenCheeks(SKCanvas canvas, float leftTop, float rightTop, float leftBottom, float rightBottom, float innerLeftTop, float innerRightTop, float innerLeftBottom, float innerRightBottom, float botOuterLeft, float botOuterRight, float botInnerLeft, float botInnerRight, float frontBottomY)
    {
        using (SKPath leftUpper = BuildQuad(leftTop, Bounds.Top, innerLeftTop, Bounds.Top, innerLeftBottom, ControlBottomY, leftBottom, ControlBottomY))
        using (SKPath rightUpper = BuildQuad(innerRightTop, Bounds.Top, rightTop, Bounds.Top, rightBottom, ControlBottomY, innerRightBottom, ControlBottomY))
        {
            DrawWoodPolygon(canvas, leftUpper, leftTop, innerLeftBottom, isLeft: true);
            DrawWoodPolygon(canvas, rightUpper, innerRightTop, rightBottom, isLeft: false);
        }

        using (SKPath leftLower = BuildQuad(leftBottom, ControlBottomY, innerLeftBottom, ControlBottomY, botInnerLeft, frontBottomY, botOuterLeft, frontBottomY))
        using (SKPath rightLower = BuildQuad(innerRightBottom, ControlBottomY, rightBottom, ControlBottomY, botOuterRight, frontBottomY, botInnerRight, frontBottomY))
        {
            DrawWoodPolygon(canvas, leftLower, leftBottom, innerLeftBottom, isLeft: true, darkenDelta: -14);
            DrawWoodPolygon(canvas, rightLower, innerRightBottom, rightBottom, isLeft: false, darkenDelta: -14);
        }

        using (SKPaint foldSeam = new() { Color = new SKColor(0, 0, 0, 115), StrokeWidth = 1.2f, IsAntialias = true })
        {
            canvas.DrawLine(leftBottom, ControlBottomY, innerLeftBottom, ControlBottomY, foldSeam);
            canvas.DrawLine(innerRightBottom, ControlBottomY, rightBottom, ControlBottomY, foldSeam);
        }
    }

    private void DrawWoodPolygon(SKCanvas canvas, SKPath woodPath, float x1, float x2, bool isLeft, int darkenDelta = 0)
    {
        SKColor baseWood = ShiftColor(WoodColor, darkenDelta);
        SKColor c1 = ShiftColor(baseWood, 20);
        SKColor c2 = ShiftColor(baseWood, -22);
        using (SKShader shader = SKShader.CreateLinearGradient(new SKPoint(x1, Bounds.Top), new SKPoint(x2, Bounds.Top), isLeft ? new[] { c1, baseWood, c2 } : new[] { c2, baseWood, c1 }, new[] { 0.0f, 0.5f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint fillPaint = new() { Shader = shader, IsAntialias = true })
        {
            canvas.DrawPath(woodPath, fillPaint);
        }

        canvas.Save();
        canvas.ClipPath(woodPath, antialias: true);
        using (SKPaint grainPaint = new() { Color = new SKColor(38, 18, 8, 45), StrokeWidth = 1.2f })
        {
            for (float x = x1 - 40.0f; x <= x2 + 40.0f; x += 4.5f)
            {
                canvas.DrawLine(x, Bounds.Top, x + (isLeft ? -25.0f : 25.0f), Bounds.Bottom, grainPaint);
            }
        }
        canvas.Restore();

        using SKPaint rimPaint = new() { Color = new SKColor(0, 0, 0, 120), Style = SKPaintStyle.Stroke, StrokeWidth = 1.2f, IsAntialias = true };
        canvas.DrawPath(woodPath, rimPaint);
    }

    private void RenderPanelScrews(SKCanvas canvas, float innerLeftTop, float innerRightTop, float innerLeftBottom, float innerRightBottom)
    {
        SKPoint[] screws =
        {
            new(innerLeftTop + 32.0f, Bounds.Top + 26.0f),
            new(innerRightTop - 32.0f, Bounds.Top + 26.0f),
            new(innerLeftBottom + 24.0f, ControlBottomY - 86.0f),
            new(innerRightBottom - 24.0f, ControlBottomY - 86.0f)
        };

        using SKPaint ringPaint = new() { Color = new SKColor(18, 20, 22), IsAntialias = true };
        using SKPaint headPaint = new() { Color = new SKColor(68, 72, 78), IsAntialias = true };
        using SKPaint slotPaint = new() { Color = new SKColor(16, 18, 20), StrokeWidth = 1.6f, IsAntialias = true };

        foreach (SKPoint p in screws)
        {
            canvas.DrawCircle(p, 7.5f, ringPaint);
            canvas.DrawCircle(p, 5.8f, headPaint);
            canvas.DrawLine(p.X - 3.6f, p.Y - 1.8f, p.X + 3.6f, p.Y + 1.8f, slotPaint);
        }
    }

    private static void RenderHammerTexture(SKCanvas canvas, SKRect area, byte alpha)
    {
        using SKPaint lightLine = new() { Color = new SKColor(255, 255, 255, alpha), StrokeWidth = 1.0f };
        using SKPaint darkLine = new() { Color = new SKColor(0, 0, 0, (byte)(alpha + 4)), StrokeWidth = 1.0f };

        for (float y = area.Top; y < area.Bottom; y += 3.5f)
        {
            canvas.DrawLine(area.Left, y, area.Right, y, ((int)y % 2 == 0) ? lightLine : darkLine);
        }
    }

    private static SKPath BuildQuad(float x1, float y1, float x2, float y2, float x3, float y3, float x4, float y4)
    {
        SKPath path = new();
        path.MoveTo(x1, y1);
        path.LineTo(x2, y2);
        path.LineTo(x3, y3);
        path.LineTo(x4, y4);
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