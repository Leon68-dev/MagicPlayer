using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using RetroPlayer.Elements.Rendering.Core;
using SkiaSharp;

namespace RetroPlayer.Astra11013D.Widgets;

/// <summary>
/// Silkscreen typography, slider scales, and pure vector GOST symbols for the Astra-110-1 stereo deck.
/// </summary>
public class Astra110SilkscreenElement : DeckElementBase
{
    public SKColor InkColor { get; init; } = new SKColor(28, 30, 34);

    /// <summary>
    /// Returns false so silkscreen graphics never block chassis dragging or interactive controls.
    /// </summary>
    public override bool HitTest(SKPoint point) => false;

    /// <summary>
    /// Renders all panel typography, fader graduation marks, and vector transport/function symbols.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        using SKPaint linePaint = new() { Color = InkColor, Style = SKPaintStyle.Stroke, StrokeWidth = 1.35f, StrokeCap = SKStrokeCap.Round, StrokeJoin = SKStrokeJoin.Round, IsAntialias = true };

        RenderMiddleBarMarkings(canvas, linePaint);
        RenderLeftModuleMarkings(canvas, linePaint);
        RenderCenterModuleMarkings(canvas, linePaint);
        RenderRightModuleMarkings(canvas, linePaint);
    }

    private void RenderMiddleBarMarkings(SKCanvas canvas, SKPaint paint)
    {
        SKFont speedFont = DeckFonts.GetSans(13.0f, true);
        DeckFonts.DrawText(canvas, "9", 189.0f, 638.0f, speedFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "19", 309.0f, 638.0f, speedFont, InkColor, SKTextAlign.Center);

        // Counter zero-reset ">0<" vector chevrons and zero digit to the right of the reset button
        float zx = 1084.0f;
        float zy = 633.0f;
        DrawChevronVector(canvas, zx - 11.0f, zy, 3.8f, pointingRight: true, paint);
        SKFont zeroFont = DeckFonts.GetSans(10.0f, true);
        DeckFonts.DrawText(canvas, "0", zx, zy + 3.5f, zeroFont, InkColor, SKTextAlign.Center);
        DrawChevronVector(canvas, zx + 11.0f, zy, 3.8f, pointingRight: false, paint);
    }

    private void RenderLeftModuleMarkings(SKCanvas canvas, SKPaint paint)
    {
        SKFont headerFont = DeckFonts.GetSans(9.5f, true);
        SKFont subFont = DeckFonts.GetSans(7.5f, true);

        // Left button column icons and labels (cx = 138, centered between buttons at cx = 98 and TEMBР at X = 162)
        DrawInputBoxVector(canvas, 138.0f, 812.0f, 13.0f, paint);

        DeckFonts.DrawText(canvas, "ПЕРЕКЛ", 138.0f, 858.0f, subFont, InkColor, SKTextAlign.Center);
        DrawSpeakerVector(canvas, 138.0f, 876.0f, 12.0f, paint);

        DeckFonts.DrawText(canvas, "ОТКЛ", 138.0f, 922.0f, subFont, InkColor, SKTextAlign.Center);
        DrawSpeakerVector(canvas, 138.0f, 940.0f, 12.0f, paint);

        // TEMBР vertical bay header and 5..0..5 graduation scale
        DeckFonts.DrawText(canvas, "ТЕМБР", 201.0f, 742.0f, headerFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "НЧ", 178.0f, 758.0f, subFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "ВЧ", 224.0f, 758.0f, subFont, InkColor, SKTextAlign.Center);

        string[] toneMarks = { "5", "4", "3", "2", "1", "0", "1", "2", "3", "4", "5" };
        RenderVerticalBayScale(canvas, centerX: 201.0f, topY: 786.0f, bottomY: 964.0f, toneMarks, paint);

        // ГРОМКОСТЬ vertical bay header and 10..0 graduation scale
        DeckFonts.DrawText(canvas, "ГРОМКОСТЬ", 291.0f, 742.0f, headerFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "ЛЕВЫЙ", 266.0f, 758.0f, subFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "ПРАВЫЙ", 316.0f, 758.0f, subFont, InkColor, SKTextAlign.Center);

        string[] volMarks = { "10", "9", "8", "7", "6", "5", "4", "3", "2", "1", "0" };
        RenderVerticalBayScale(canvas, centerX: 291.0f, topY: 786.0f, bottomY: 964.0f, volMarks, paint);

        // Right button column labels and vector icons (cx = 354, centered between ГРОМКОСТЬ at X = 330 and buttons at cx = 394)
        SKFont trackFont = DeckFonts.GetSans(8.5f, true);
        DeckFonts.DrawText(canvas, "1-4", 354.0f, 815.0f, trackFont, InkColor, SKTextAlign.Center);
        DrawStepSwitchVector(canvas, 354.0f, 844.0f, 10.0f, paint);
        DeckFonts.DrawText(canvas, "3-2", 354.0f, 879.0f, trackFont, InkColor, SKTextAlign.Center);
        DrawOffTapeMonitorVector(canvas, 354.0f, 940.0f, 4.4f, paint);
    }

    private void RenderCenterModuleMarkings(SKCanvas canvas, SKPaint paint)
    {
        SKFont headerFont = DeckFonts.GetSans(9.5f, true);
        SKFont subFont = DeckFonts.GetSans(8.0f, true);

        DeckFonts.DrawText(canvas, "УРОВЕНЬ", 620.0f, 740.0f, headerFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "ЛЕВЫЙ", 543.0f, 766.0f, subFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "ПРАВЫЙ", 697.0f, 766.0f, subFont, InkColor, SKTextAlign.Center);

        // Stereo twin-circle emblem at left edge beside the left VU meter
        DrawStereoCirclesVector(canvas, 461.0f, 842.0f, 4.2f, paint);
    }

    private void RenderRightModuleMarkings(SKCanvas canvas, SKPaint paint)
    {
        // Left column transport/record vector icons to the right of buttons (cx = 884)
        DrawCircleDiamondVector(canvas, 884.0f, 812.0f, 7.2f, paint);
        DrawPauseSymbolVector(canvas, 884.0f, 876.0f, 7.2f, paint);
        DrawTwinReelDownArrowVector(canvas, 884.0f, 938.0f, 4.4f, stemLength: 7.5f, pointDown: false, paint);

        // Five pure-vector transport symbols aligned closer above the enlarged dial
        SKPoint dialCenter = new(1004.0f, 878.0f);
        float iconRowY = 766.0f;
        float bezelOuterR = 90.0f;

        float xRewind = 903.0f;
        float xStopLeft = 954.0f;
        float xPlay = dialCenter.X;
        float xStopRight = 1054.0f;
        float xFastFwd = 1103.0f;

        DrawDoubleArrowsVector(canvas, xRewind + 5.0f, iconRowY, 13.0f, pointingRight: false, paint);
        DrawCircleDownTriangleVector(canvas, xStopLeft, iconRowY, 7.2f, paint);
        DrawTwinReelDownArrowVector(canvas, xPlay, iconRowY - 2.0f, 4.4f, stemLength: 7.5f, pointDown: true, paint);
        DrawCircleDownTriangleVector(canvas, xStopRight, iconRowY, 7.2f, paint);
        DrawDoubleArrowsVector(canvas, xFastFwd - 5.0f, iconRowY, 13.0f, pointingRight: true, paint);

        // Orthogonal and stepped guide lines connecting the 5 icons to the dial bezel
        using SKPaint thinLine = new() { Color = InkColor, Style = SKPaintStyle.Stroke, StrokeWidth = 1.15f, StrokeCap = SKStrokeCap.Round, StrokeJoin = SKStrokeJoin.Round, IsAntialias = true };

        // Far-left rewind line drops down to 9 o'clock (dialCenter.Y) and points horizontally into the bezel
        canvas.DrawLine(xRewind, iconRowY + 11.0f, xRewind, dialCenter.Y, thinLine);
        canvas.DrawLine(xRewind, dialCenter.Y, dialCenter.X - bezelOuterR - 1.0f, dialCenter.Y, thinLine);

        // Inner-left stop line bends down-left then drops vertically onto the upper-left bezel rim
        float stopLeftVertX = xStopLeft - 12.0f;
        float stopRimOffsetY = MathF.Sqrt(bezelOuterR * bezelOuterR - (stopLeftVertX - dialCenter.X) * (stopLeftVertX - dialCenter.X));
        float stopRimY = dialCenter.Y - stopRimOffsetY;
        canvas.DrawLine(xStopLeft, iconRowY + 11.0f, stopLeftVertX, iconRowY + 20.0f, thinLine);
        canvas.DrawLine(stopLeftVertX, iconRowY + 20.0f, stopLeftVertX, stopRimY, thinLine);

        // Inner-right stop line bends down-right then drops vertically onto the upper-right bezel rim
        float stopRightVertX = xStopRight + 12.0f;
        canvas.DrawLine(xStopRight, iconRowY + 11.0f, stopRightVertX, iconRowY + 20.0f, thinLine);
        canvas.DrawLine(stopRightVertX, iconRowY + 20.0f, stopRightVertX, stopRimY, thinLine);

        // Far-right fast-forward line drops down to 3 o'clock (dialCenter.Y) and points horizontally into the bezel
        canvas.DrawLine(xFastFwd, iconRowY + 11.0f, xFastFwd, dialCenter.Y, thinLine);
        canvas.DrawLine(xFastFwd, dialCenter.Y, dialCenter.X + bezelOuterR + 1.0f, dialCenter.Y, thinLine);

        // Power switch caption and vector IEC power-on circle icon
        SKFont powerFont = DeckFonts.GetSans(9.0f, true);
        DeckFonts.DrawText(canvas, "СЕТЬ", 1142.0f, 902.0f, powerFont, InkColor, SKTextAlign.Center);
        DrawPowerCircleVector(canvas, 1108.0f, 940.0f, 6.8f, paint);
    }

    private static void DrawPauseSymbolVector(SKCanvas canvas, float cx, float cy, float r, SKPaint paint)
    {
        canvas.DrawCircle(cx, cy, r, paint);

        using SKPath pausePath = new();
        pausePath.MoveTo(cx - r, cy);
        pausePath.LineTo(cx - r * 0.70f, cy);
        pausePath.QuadTo(cx - r * 0.18f, cy + r * 0.06f, cx, cy + r);
        pausePath.QuadTo(cx + r * 0.18f, cy + r * 0.06f, cx + r * 0.70f, cy);
        pausePath.LineTo(cx + r, cy);
        canvas.DrawPath(pausePath, paint);
    }

    private void RenderVerticalBayScale(SKCanvas canvas, float centerX, float topY, float bottomY, string[] labels, SKPaint paint)
    {
        SKFont numFont = DeckFonts.GetSans(9.5f, true);
        SKFontMetrics fm = numFont.Metrics;
        float baselineOffset = -(fm.Ascent + fm.Descent) * 0.5f;

        int steps = labels.Length - 1;
        for (int i = 0; i <= steps; i++)
        {
            float y = topY + (bottomY - topY) * i / steps;
            canvas.DrawLine(centerX - 15.0f, y, centerX - 9.0f, y, paint);
            canvas.DrawLine(centerX + 9.0f, y, centerX + 15.0f, y, paint);
            DeckFonts.DrawText(canvas, labels[i], centerX, y + baselineOffset, numFont, InkColor, SKTextAlign.Center);
        }
    }

    private static void DrawChevronVector(SKCanvas canvas, float cx, float cy, float size, bool pointingRight, SKPaint paint)
    {
        using SKPath path = new();
        float dir = pointingRight ? 1.0f : -1.0f;
        path.MoveTo(cx - dir * size * 0.6f, cy - size);
        path.LineTo(cx + dir * size * 0.6f, cy);
        path.LineTo(cx - dir * size * 0.6f, cy + size);
        canvas.DrawPath(path, paint);
    }

    private static void DrawInputBoxVector(SKCanvas canvas, float cx, float cy, float size, SKPaint paint)
    {
        float half = size * 0.44f;
        canvas.DrawRect(cx - half, cy - half, half * 2.0f, half * 2.0f, paint);
        canvas.DrawLine(cx - half, cy + half, cx + half, cy - half, paint);
        canvas.DrawLine(cx + half - 4.2f, cy - half, cx + half, cy - half, paint);
        canvas.DrawLine(cx + half, cy - half + 4.2f, cx + half, cy - half, paint);
    }

    private static void DrawSpeakerVector(SKCanvas canvas, float cx, float cy, float size, SKPaint paint)
    {
        using SKPath path = new();
        path.MoveTo(cx - size * 0.42f, cy - size * 0.22f);
        path.LineTo(cx - size * 0.12f, cy - size * 0.22f);
        path.LineTo(cx + size * 0.34f, cy - size * 0.46f);
        path.LineTo(cx + size * 0.34f, cy + size * 0.46f);
        path.LineTo(cx - size * 0.12f, cy + size * 0.22f);
        path.LineTo(cx - size * 0.42f, cy + size * 0.22f);
        path.Close();
        canvas.DrawPath(path, paint);
    }

    private static void DrawStepSwitchVector(SKCanvas canvas, float cx, float cy, float size, SKPaint paint)
    {
        using SKPath path = new();
        path.MoveTo(cx - size * 0.45f, cy + size * 0.45f);
        path.LineTo(cx - size * 0.05f, cy + size * 0.45f);
        path.LineTo(cx - size * 0.05f, cy - size * 0.45f);
        path.LineTo(cx + size * 0.40f, cy - size * 0.45f);
        canvas.DrawPath(path, paint);
    }

    private static void DrawOffTapeMonitorVector(SKCanvas canvas, float cx, float cy, float r, SKPaint paint)
    {
        float offset = r * 1.25f;
        float barY = cy - 2.0f + r;
        canvas.DrawCircle(cx - offset, cy - 2.0f, r, paint);
        canvas.DrawCircle(cx + offset, cy - 2.0f, r, paint);
        canvas.DrawLine(cx - offset, barY, cx + offset, barY, paint);

        // Upward arrow under left reel feeding into tape path + bent downward-right output arrow
        float leftArrowX = cx - 2.0f;
        canvas.DrawLine(leftArrowX, barY + 9.0f, leftArrowX, barY + 1.5f, paint);
        canvas.DrawLine(leftArrowX - 2.2f, barY + 4.0f, leftArrowX, barY + 1.5f, paint);
        canvas.DrawLine(leftArrowX + 2.2f, barY + 4.0f, leftArrowX, barY + 1.5f, paint);

        float rightStemX = cx + 3.5f;
        canvas.DrawLine(rightStemX, barY, rightStemX, barY + 6.5f, paint);
        canvas.DrawLine(rightStemX, barY + 6.5f, rightStemX + 7.5f, barY + 6.5f, paint);
        canvas.DrawLine(rightStemX + 5.0f, barY + 4.3f, rightStemX + 7.5f, barY + 6.5f, paint);
        canvas.DrawLine(rightStemX + 5.0f, barY + 8.7f, rightStemX + 7.5f, barY + 6.5f, paint);
    }

    private static void DrawTwinReelDownArrowVector(SKCanvas canvas, float cx, float cy, float r, float stemLength, bool pointDown, SKPaint paint)
    {
        float offset = r * 1.25f;
        float barY = cy + r;
        canvas.DrawCircle(cx - offset, cy, r, paint);
        canvas.DrawCircle(cx + offset, cy, r, paint);
        canvas.DrawLine(cx - offset, barY, cx + offset, barY, paint);

        using SKPath arrowHead = new();
        if (pointDown)
        {
            // Downward playback arrow matching the 7.5f stem length and 2.2f x 2.5f head proportions.
            float tipY = barY + stemLength;
            canvas.DrawLine(cx, barY, cx, tipY, paint);
            arrowHead.MoveTo(cx - 2.2f, tipY - 2.5f);
            arrowHead.LineTo(cx, tipY);
            arrowHead.LineTo(cx + 2.2f, tipY - 2.5f);
        }
        else
        {
            // Upward record arrow matching the off-tape monitor arrow gap, length, and head size.
            float tipY = barY + 1.5f;
            float tailY = tipY + stemLength;
            canvas.DrawLine(cx, tailY, cx, tipY, paint);
            arrowHead.MoveTo(cx - 2.2f, tipY + 2.5f);
            arrowHead.LineTo(cx, tipY);
            arrowHead.LineTo(cx + 2.2f, tipY + 2.5f);
        }

        canvas.DrawPath(arrowHead, paint);
    }

    private static void DrawStereoCirclesVector(SKCanvas canvas, float cx, float cy, float r, SKPaint paint)
    {
        float offset = r * 0.72f;
        canvas.DrawCircle(cx - offset, cy, r, paint);
        canvas.DrawCircle(cx + offset, cy, r, paint);
    }

    private static void DrawCircleDiamondVector(SKCanvas canvas, float cx, float cy, float r, SKPaint paint)
    {
        using SKPath diamond = new();
        diamond.MoveTo(cx, cy - r);
        diamond.LineTo(cx + r, cy);
        diamond.LineTo(cx, cy + r);
        diamond.LineTo(cx - r, cy);
        diamond.Close();
        canvas.DrawPath(diamond, paint);

        canvas.DrawLine(cx, cy - r * 0.48f, cx, cy + r * 0.48f, paint);
    }

    private static void DrawCircleDownTriangleVector(SKCanvas canvas, float cx, float cy, float r, SKPaint paint)
    {
        canvas.DrawCircle(cx, cy, r, paint);
        float chordY = cy - r * 0.25f;
        float halfChord = MathF.Sqrt(MathF.Max(0.0f, r * r - (chordY - cy) * (chordY - cy)));

        using SKPath chordTri = new();
        chordTri.MoveTo(cx - halfChord, chordY);
        chordTri.LineTo(cx + halfChord, chordY);
        chordTri.LineTo(cx, cy + r);
        chordTri.Close();
        canvas.DrawPath(chordTri, paint);
    }

    private static void DrawDoubleArrowsVector(SKCanvas canvas, float cx, float cy, float size, bool pointingRight, SKPaint paint)
    {
        float halfH = size * 0.28f;
        float w = size * 0.42f;
        float tailLen = w * 0.60f;

        using SKPath path = new();
        if (pointingRight)
        {
            canvas.DrawLine(cx - w - tailLen, cy, cx - w, cy, paint);

            path.MoveTo(cx - w, cy - halfH);
            path.LineTo(cx, cy);
            path.LineTo(cx - w, cy + halfH);
            path.Close();

            path.MoveTo(cx, cy - halfH);
            path.LineTo(cx + w, cy);
            path.LineTo(cx, cy + halfH);
            path.Close();
        }
        else
        {
            canvas.DrawLine(cx + w, cy, cx + w + tailLen, cy, paint);

            path.MoveTo(cx - w, cy);
            path.LineTo(cx, cy - halfH);
            path.LineTo(cx, cy + halfH);
            path.Close();

            path.MoveTo(cx, cy);
            path.LineTo(cx + w, cy - halfH);
            path.LineTo(cx + w, cy + halfH);
            path.Close();
        }

        canvas.DrawPath(path, paint);
    }

    private static void DrawPowerCircleVector(SKCanvas canvas, float cx, float cy, float r, SKPaint paint)
    {
        canvas.DrawCircle(cx, cy, r, paint);
        canvas.DrawLine(cx, cy - r * 0.56f, cx, cy + r * 0.56f, paint);
    }
}