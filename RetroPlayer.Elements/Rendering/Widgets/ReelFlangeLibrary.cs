using RetroPlayer.Elements.Models;
using SkiaSharp;

namespace RetroPlayer.Elements.Rendering.Widgets;

/// <summary>
/// Shared procedural renderer for the authentic translucent reel-to-reel flange designs.
/// </summary>
public static class ReelFlangeLibrary
{
    /// <summary>
    /// Renders the translucent reel flange for the requested style with rotating cutouts, molded bevels, and fixed specular glare.
    /// </summary>
    public static void RenderFlange(SKCanvas canvas, ReelStyle style, float cx, float cy, float reelRadius, float hubRadius, float angleDeg)
    {
        RenderFlangeInternal(canvas, style, cx, cy, reelRadius, hubRadius, angleDeg, fixedLighting: true);
    }

    /// <summary>
    /// Renders a rotationally invariant translucent reel flange without directional shadow offset or diagonal glare for rotating 3D meshes.
    /// </summary>
    public static void RenderFlange3D(SKCanvas canvas, ReelStyle style, float cx, float cy, float reelRadius, float hubRadius, float angleDeg)
    {
        RenderFlangeInternal(canvas, style, cx, cy, reelRadius, hubRadius, angleDeg, fixedLighting: false);
    }

    private static void RenderFlangeInternal(SKCanvas canvas, ReelStyle style, float cx, float cy, float reelRadius, float hubRadius, float angleDeg, bool fixedLighting)
    {
        GetStylePalette(style, out SKColor flangeColor, out SKColor rimColor, out SKColor cutoutBevelColor);

        using SKPath discPath = new() { FillType = SKPathFillType.EvenOdd };
        using SKPath cutoutPath = new();

        discPath.AddCircle(cx, cy, reelRadius);
        BuildCutoutsForStyle(cutoutPath, style, cx, cy, reelRadius, hubRadius, angleDeg);
        discPath.AddPath(cutoutPath);

        if (fixedLighting)
        {
            // Soft cast shadow on the tape pack beneath the flange
            using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 72), IsAntialias = true })
            {
                canvas.Save();
                canvas.Translate(2.0f, 4.0f);
                canvas.DrawPath(discPath, shadowPaint);
                canvas.Restore();
            }

            // Translucent acrylic body with stationary top-left studio lighting gradient
            using (SKShader glareShader = SKShader.CreateLinearGradient(new SKPoint(cx - reelRadius, cy - reelRadius), new SKPoint(cx + reelRadius, cy + reelRadius), new[] { flangeColor.WithAlpha((byte)Math.Min(255, flangeColor.Alpha + 40)), flangeColor, flangeColor.WithAlpha((byte)Math.Max(20, flangeColor.Alpha - 28)) }, new[] { 0.0f, 0.5f, 1.0f }, SKShaderTileMode.Clamp))
            using (SKPaint flangePaint = new() { Shader = glareShader, IsAntialias = true })
            {
                canvas.DrawPath(discPath, flangePaint);
            }
        }
        else
        {
            // Uniform radially symmetric fill so rotating 3D textures do not wobble.
            using SKPaint flangePaint = new() { Color = flangeColor, IsAntialias = true };
            canvas.DrawPath(discPath, flangePaint);
        }

        // Molded raised plastic ridge around trapezoid windows
        if (style == ReelStyle.ThreeTrapezoidWindows)
        {
            canvas.Save();
            canvas.ClipPath(discPath, antialias: true);
            using (SKPaint outerLip = new() { Color = new SKColor(225, 229, 235, 95), Style = SKPaintStyle.Stroke, StrokeWidth = 8.0f, IsAntialias = true })
            using (SKPaint ridgeDark = new() { Color = new SKColor(38, 42, 46, 90), Style = SKPaintStyle.Stroke, StrokeWidth = 4.5f, IsAntialias = true })
            {
                canvas.DrawPath(cutoutPath, outerLip);
                canvas.DrawPath(cutoutPath, ridgeDark);
            }
            canvas.Restore();
        }

        // Molded chamfer highlight around every cutout window/slot/circle
        using (SKPaint cutoutEdge = new() { Color = cutoutBevelColor, Style = SKPaintStyle.Stroke, StrokeWidth = 1.5f, IsAntialias = true })
        {
            canvas.DrawPath(cutoutPath, cutoutEdge);
        }

        // Outer flange rim and inner hub collar border
        using (SKPaint rimPaint = new() { Color = rimColor, Style = SKPaintStyle.Stroke, StrokeWidth = 2.0f, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, reelRadius - 1.0f, rimPaint);
            canvas.DrawCircle(cx, cy, hubRadius, rimPaint);
        }

        RenderMoldedHubDetails(canvas, style, cx, cy, hubRadius, angleDeg, rimColor);
    }

    private static void GetStylePalette(ReelStyle style, out SKColor flangeColor, out SKColor rimColor, out SKColor cutoutBevelColor)
    {
        switch (style)
        {
            case ReelStyle.ThreeNarrowSpokes:
                flangeColor = new SKColor(214, 220, 226, 94);
                rimColor = new SKColor(244, 248, 252, 198);
                cutoutBevelColor = new SKColor(248, 250, 255, 175);
                break;

            case ReelStyle.ThreeTrapezoidWindows:
                flangeColor = new SKColor(156, 162, 168, 124);
                rimColor = new SKColor(226, 230, 236, 188);
                cutoutBevelColor = new SKColor(238, 242, 246, 185);
                break;

            case ReelStyle.TwoRectangularSlots:
            case ReelStyle.ThreeRectangularSlots:
            case ReelStyle.FourRectangularSlots:
                flangeColor = new SKColor(170, 176, 182, 118);
                rimColor = new SKColor(232, 236, 240, 188);
                cutoutBevelColor = new SKColor(236, 240, 244, 165);
                break;

            case ReelStyle.SixAlternatingCircles:
                flangeColor = new SKColor(214, 220, 228, 92);
                rimColor = new SKColor(244, 248, 252, 198);
                cutoutBevelColor = new SKColor(248, 250, 255, 175);
                break;

            default:
                flangeColor = new SKColor(154, 160, 166, 122);
                rimColor = new SKColor(226, 230, 236, 185);
                cutoutBevelColor = new SKColor(222, 226, 232, 150);
                break;
        }
    }

    private static void BuildCutoutsForStyle(SKPath cutoutPath, ReelStyle style, float cx, float cy, float reelRadius, float hubRadius, float angleDeg)
    {
        switch (style)
        {
            case ReelStyle.TwoRectangularSlots:
                AddRectangularSlotCutouts(cutoutPath, cx, cy, reelRadius, hubRadius, angleDeg, count: 2);
                break;

            case ReelStyle.ThreeRectangularSlots:
                AddRectangularSlotCutouts(cutoutPath, cx, cy, reelRadius, hubRadius, angleDeg, count: 3);
                break;

            case ReelStyle.FourRectangularSlots:
                AddRectangularSlotCutouts(cutoutPath, cx, cy, reelRadius, hubRadius, angleDeg, count: 4);
                break;

            case ReelStyle.ThreeTrapezoidWindows:
                AddTrapezoidWindowCutouts(cutoutPath, cx, cy, reelRadius, hubRadius, angleDeg);
                break;

            case ReelStyle.ThreeNarrowSpokes:
                AddRoundedSectorCutouts(cutoutPath, cx, cy, reelRadius, hubRadius, angleDeg, count: 3, innerSweepDeg: 56.0f, outerSweepDeg: 108.5f, cornerRadius: 18.0f);
                break;

            case ReelStyle.SixAlternatingCircles:
                AddSixAlternatingCircleCutouts(cutoutPath, cx, cy, reelRadius, angleDeg);
                break;

            default:
                AddClassicThreeSectorCutouts(cutoutPath, cx, cy, reelRadius, hubRadius, angleDeg);
                break;
        }
    }

    private static void AddClassicThreeSectorCutouts(SKPath cutoutPath, float cx, float cy, float reelRadius, float hubRadius, float angleDeg)
    {
        float innerWindowR = hubRadius + 10.0f;
        float outerWindowR = reelRadius - MathF.Max(16.0f, reelRadius * 0.11f);
        const float sectorStep = 120.0f;
        const float windowSweep = 66.0f;

        SKRect outerArcRect = new(cx - outerWindowR, cy - outerWindowR, cx + outerWindowR, cy + outerWindowR);
        SKRect innerArcRect = new(cx - innerWindowR, cy - innerWindowR, cx + innerWindowR, cy + innerWindowR);

        for (int i = 0; i < 3; i++)
        {
            float startDeg = angleDeg + i * sectorStep;
            float endDeg = startDeg + windowSweep;
            float startRad = startDeg * (MathF.PI / 180.0f);
            float endRad = endDeg * (MathF.PI / 180.0f);

            using SKPath cutout = new();
            cutout.MoveTo(cx + MathF.Cos(startRad) * innerWindowR, cy + MathF.Sin(startRad) * innerWindowR);
            cutout.LineTo(cx + MathF.Cos(startRad) * outerWindowR, cy + MathF.Sin(startRad) * outerWindowR);
            cutout.ArcTo(outerArcRect, startDeg, windowSweep, false);
            cutout.LineTo(cx + MathF.Cos(endRad) * innerWindowR, cy + MathF.Sin(endRad) * innerWindowR);
            cutout.ArcTo(innerArcRect, endDeg, -windowSweep, false);
            cutout.Close();

            cutoutPath.AddPath(cutout);
        }
    }

    private static void AddTrapezoidWindowCutouts(SKPath cutoutPath, float cx, float cy, float reelRadius, float hubRadius, float angleDeg)
    {
        float rIn = hubRadius + 22.0f;
        float rOut = reelRadius - MathF.Max(22.0f, reelRadius * 0.115f);
        const float innerSweepDeg = 76.0f;
        const float outerSweepDeg = 18.0f;
        const float cornerRadius = 10.0f;

        AddRoundedSectorCutoutsWithBounds(cutoutPath, cx, cy, rIn, rOut, angleDeg, count: 3, innerSweepDeg, outerSweepDeg, rCornerIn: cornerRadius, rCornerOut: cornerRadius);
    }

    private static void AddRoundedSectorCutouts(SKPath cutoutPath, float cx, float cy, float reelRadius, float hubRadius, float angleDeg, int count, float innerSweepDeg, float outerSweepDeg, float cornerRadius)
    {
        float rIn = hubRadius + 12.0f;
        float rOut = reelRadius - MathF.Max(20.0f, reelRadius * 0.12f);
        float rCornerIn = MathF.Min(cornerRadius, (rOut - rIn) * 0.25f);
        float rCornerOut = MathF.Min(12.0f, (rOut - rIn) * 0.20f);

        AddRoundedSectorCutoutsWithBounds(cutoutPath, cx, cy, rIn, rOut, angleDeg, count, innerSweepDeg, outerSweepDeg, rCornerIn, rCornerOut);
    }

    private static void AddRoundedSectorCutoutsWithBounds(SKPath cutoutPath, float cx, float cy, float rIn, float rOut, float angleDeg, int count, float innerSweepDeg, float outerSweepDeg, float rCornerIn, float rCornerOut)
    {
        float stepDeg = 360.0f / count;
        float halfInDeg = innerSweepDeg * 0.5f;
        float halfOutDeg = outerSweepDeg * 0.5f;

        float inArcRoundDeg = MathF.Min(halfInDeg * 0.45f, (rCornerIn / MathF.Max(10.0f, rIn)) * (180.0f / MathF.PI));
        float outArcRoundDeg = MathF.Min(halfOutDeg * 0.35f, (rCornerOut / MathF.Max(10.0f, rOut)) * (180.0f / MathF.PI));

        SKRect outerArcRect = new(cx - rOut, cy - rOut, cx + rOut, cy + rOut);
        SKRect innerArcRect = new(cx - rIn, cy - rIn, cx + rIn, cy + rIn);

        for (int i = 0; i < count; i++)
        {
            float midDeg = angleDeg + i * stepDeg;
            float inStartDeg = midDeg - halfInDeg;
            float inEndDeg = midDeg + halfInDeg;
            float outStartDeg = midDeg - halfOutDeg;
            float outEndDeg = midDeg + halfOutDeg;

            SKPoint v0 = Polar(cx, cy, rIn, inStartDeg);
            SKPoint v1 = Polar(cx, cy, rIn, inEndDeg);
            SKPoint v2 = Polar(cx, cy, rOut, outEndDeg);
            SKPoint v3 = Polar(cx, cy, rOut, outStartDeg);

            float dxRight = v2.X - v1.X;
            float dyRight = v2.Y - v1.Y;
            float lenRight = MathF.Max(1.0f, MathF.Sqrt(dxRight * dxRight + dyRight * dyRight));
            float uRightX = dxRight / lenRight;
            float uRightY = dyRight / lenRight;

            float dxLeft = v3.X - v0.X;
            float dyLeft = v3.Y - v0.Y;
            float lenLeft = MathF.Max(1.0f, MathF.Sqrt(dxLeft * dxLeft + dyLeft * dyLeft));
            float uLeftX = dxLeft / lenLeft;
            float uLeftY = dyLeft / lenLeft;

            SKPoint pInStartArc = Polar(cx, cy, rIn, inStartDeg + inArcRoundDeg);
            SKPoint pInEndArc = Polar(cx, cy, rIn, inEndDeg - inArcRoundDeg);
            SKPoint pSideRightLow = new(v1.X + uRightX * rCornerIn, v1.Y + uRightY * rCornerIn);
            SKPoint pSideRightHigh = new(v2.X - uRightX * rCornerOut, v2.Y - uRightY * rCornerOut);

            SKPoint pOutEndArc = Polar(cx, cy, rOut, outEndDeg - outArcRoundDeg);
            SKPoint pOutStartArc = Polar(cx, cy, rOut, outStartDeg + outArcRoundDeg);
            SKPoint pSideLeftHigh = new(v3.X - uLeftX * rCornerOut, v3.Y - uLeftY * rCornerOut);
            SKPoint pSideLeftLow = new(v0.X + uLeftX * rCornerIn, v0.Y + uLeftY * rCornerIn);

            using SKPath cutout = new();
            cutout.MoveTo(pInStartArc);
            cutout.ArcTo(innerArcRect, inStartDeg + inArcRoundDeg, innerSweepDeg - 2.0f * inArcRoundDeg, false);
            cutout.QuadTo(v1.X, v1.Y, pSideRightLow.X, pSideRightLow.Y);
            cutout.LineTo(pSideRightHigh.X, pSideRightHigh.Y);
            cutout.QuadTo(v2.X, v2.Y, pOutEndArc.X, pOutEndArc.Y);
            cutout.ArcTo(outerArcRect, outEndDeg - outArcRoundDeg, -(outerSweepDeg - 2.0f * outArcRoundDeg), false);
            cutout.QuadTo(v3.X, v3.Y, pSideLeftHigh.X, pSideLeftHigh.Y);
            cutout.LineTo(pSideLeftLow.X, pSideLeftLow.Y);
            cutout.QuadTo(v0.X, v0.Y, pInStartArc.X, pInStartArc.Y);
            cutout.Close();

            cutoutPath.AddPath(cutout);
        }
    }

    private static void AddRectangularSlotCutouts(SKPath cutoutPath, float cx, float cy, float reelRadius, float hubRadius, float angleDeg, int count)
    {
        float innerR = hubRadius + 14.0f;
        float outerR = reelRadius - MathF.Max(18.0f, reelRadius * 0.09f);
        float halfW = reelRadius * 0.174f;
        float cornerR = MathF.Max(5.0f, halfW * 0.22f);
        float stepDeg = 360.0f / count;

        for (int i = 0; i < count; i++)
        {
            using SKPath slot = new();
            slot.AddRoundRect(new SKRect(innerR, -halfW, outerR, halfW), cornerR, cornerR);

            SKMatrix mat = SKMatrix.CreateRotationDegrees(angleDeg + i * stepDeg);
            mat = SKMatrix.Concat(SKMatrix.CreateTranslation(cx, cy), mat);
            slot.Transform(mat);

            cutoutPath.AddPath(slot);
        }
    }

    private static void AddSixAlternatingCircleCutouts(SKPath cutoutPath, float cx, float cy, float reelRadius, float angleDeg)
    {
        float largeOrbitR = reelRadius * 0.62f;
        float smallOrbitR = reelRadius * 0.65f;
        float largeR = reelRadius * 0.265f;
        float smallR = reelRadius * 0.165f;

        for (int i = 0; i < 6; i++)
        {
            float rad = (angleDeg + i * 60.0f) * (MathF.PI / 180.0f);
            bool isLarge = i % 2 == 0;
            float orbit = isLarge ? largeOrbitR : smallOrbitR;
            float r = isLarge ? largeR : smallR;
            cutoutPath.AddCircle(cx + MathF.Cos(rad) * orbit, cy + MathF.Sin(rad) * orbit, r);
        }
    }

    private static void RenderMoldedHubDetails(SKCanvas canvas, ReelStyle style, float cx, float cy, float hubRadius, float angleDeg, SKColor rimColor)
    {
        if (style == ReelStyle.ThreeTrapezoidWindows)
        {
            float collarOuterR = hubRadius + 16.0f;
            float collarInnerR = hubRadius * 0.62f;
            float midR = (collarOuterR + collarInnerR) * 0.5f;

            using (SKPaint ringShade = new() { Color = new SKColor(34, 38, 42, 105), Style = SKPaintStyle.Stroke, StrokeWidth = collarOuterR - collarInnerR, IsAntialias = true })
            {
                canvas.DrawCircle(cx, cy, midR, ringShade);
            }

            using (SKPaint ringBorder = new() { Color = rimColor.WithAlpha(135), Style = SKPaintStyle.Stroke, StrokeWidth = 1.4f, IsAntialias = true })
            {
                canvas.DrawCircle(cx, cy, collarOuterR, ringBorder);
            }

            using SKPaint ribPaint = new() { Color = rimColor.WithAlpha(140), Style = SKPaintStyle.Stroke, StrokeWidth = 1.6f, IsAntialias = true };
            for (int i = 0; i < 6; i++)
            {
                float rad = (angleDeg + i * 60.0f) * (MathF.PI / 180.0f);
                canvas.DrawLine(cx + MathF.Cos(rad) * collarInnerR, cy + MathF.Sin(rad) * collarInnerR, cx + MathF.Cos(rad) * collarOuterR, cy + MathF.Sin(rad) * collarOuterR, ribPaint);
            }
            return;
        }

        if (style == ReelStyle.ThreeNarrowSpokes || style == ReelStyle.SixAlternatingCircles)
        {
            using SKPaint ribPaint = new() { Color = rimColor.WithAlpha(120), Style = SKPaintStyle.Stroke, StrokeWidth = 1.2f, IsAntialias = true };
            const int spokes = 3;
            float step = 360.0f / spokes;
            for (int i = 0; i < spokes; i++)
            {
                float rad = (angleDeg + i * step) * (MathF.PI / 180.0f);
                canvas.DrawLine(cx + MathF.Cos(rad) * (hubRadius * 0.58f), cy + MathF.Sin(rad) * (hubRadius * 0.58f), cx + MathF.Cos(rad) * hubRadius, cy + MathF.Sin(rad) * hubRadius, ribPaint);
            }
        }
    }

    private static SKPoint Polar(float cx, float cy, float radius, float angleDeg)
    {
        float rad = angleDeg * (MathF.PI / 180.0f);
        return new SKPoint(cx + MathF.Cos(rad) * radius, cy + MathF.Sin(rad) * radius);
    }
}