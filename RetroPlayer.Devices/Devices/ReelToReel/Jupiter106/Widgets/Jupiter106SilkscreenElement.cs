using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using RetroPlayer.Elements.Rendering.Core;
using SkiaSharp;

namespace RetroPlayer.Devices.Devices.ReelToReel.Jupiter106.Widgets;

/// <summary>
/// Silkscreen typography, equalizer scale grid, headphone socket, decorative blue insert, and pure vector icons for Jupiter MK-106S.
/// </summary>
public class Jupiter106SilkscreenElement : DeckElementBase
{
    public SKColor InkColor { get; init; } = new SKColor(232, 234, 236);

    /// <summary>
    /// Returns false so decorative silkscreen never intercepts chassis dragging or control clicks.
    /// </summary>
    public override bool HitTest(SKPoint point) => false;

    /// <summary>
    /// Renders all MK-106S panel labels, equalizer frequency scales, vector icons, and headphone jack hardware.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        using SKPaint linePaint = new() { Color = InkColor, Style = SKPaintStyle.Stroke, StrokeWidth = 1.4f, StrokeCap = SKStrokeCap.Round, StrokeJoin = SKStrokeJoin.Round, IsAntialias = true };

        RenderMiddleTierLabelsAndIcons(canvas, linePaint);
        RenderLeftHeadphoneSection(canvas, linePaint);
        RenderEqualizerScaleAndCaptions(canvas, linePaint);
        RenderCenterKnobCaptions(canvas);
        RenderButtonColumnLabelsAndIcons(canvas, linePaint);
        RenderRightMeterAndRecordCaptions(canvas, linePaint);
    }

    private void RenderMiddleTierLabelsAndIcons(SKCanvas canvas, SKPaint paint)
    {
        SKFont labelFont = DeckFonts.GetSans(10.0f, true);
        DeckFonts.DrawText(canvas, "СЕТЬ", 96.0f, 646.0f, labelFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "ПАУЗА", 1018.0f, 646.0f, labelFont, InkColor, SKTextAlign.Center);

        // Pure vector twin-spool tape icon above the red record safety button
        DrawTwinSpoolIcon(canvas, 770.0f, 652.0f, 5.5f, stemDown: true, paint);
    }

    private void RenderLeftHeadphoneSection(SKCanvas canvas, SKPaint paint)
    {
        // Decorative blue square faceplate insert at upper-left of lower tier
        SKRect blueSquare = new(62.0f, 832.0f, 100.0f, 870.0f);
        using (SKPaint blueFill = new() { Color = new SKColor(50, 136, 198), IsAntialias = true })
        {
            canvas.DrawRoundRect(blueSquare, 1.5f, 1.5f, blueFill);
        }

        // Vector headphone icon
        float hx = 81.0f;
        float hy = 964.0f;
        using (SKPath arc = new())
        {
            arc.AddArc(new SKRect(hx - 7.5f, hy - 7.5f, hx + 7.5f, hy + 7.5f), 180.0f, 180.0f);
            canvas.DrawPath(arc, paint);
        }
        canvas.DrawRect(hx - 8.5f, hy, 3.0f, 6.5f, paint);
        canvas.DrawRect(hx + 5.5f, hy, 3.0f, 6.5f, paint);

        // 6.3 mm headphone jack socket
        float jx = 81.0f;
        float jy = 1004.0f;
        using (SKPaint outerWell = new() { Color = new SKColor(32, 34, 36), IsAntialias = true })
        {
            canvas.DrawCircle(jx, jy, 17.0f, outerWell);
        }

        using (SKShader chromeRing = SKShader.CreateLinearGradient(new SKPoint(jx - 13.0f, jy - 13.0f), new SKPoint(jx + 13.0f, jy + 13.0f), new[] { new SKColor(225, 229, 234), new SKColor(92, 96, 102) }, SKShaderTileMode.Clamp))
        using (SKPaint ringPaint = new() { Shader = chromeRing, IsAntialias = true })
        {
            canvas.DrawCircle(jx, jy, 13.0f, ringPaint);
        }

        using SKPaint borePaint = new() { Color = new SKColor(10, 11, 13), IsAntialias = true };
        canvas.DrawCircle(jx, jy, 7.2f, borePaint);
    }

    private void RenderEqualizerScaleAndCaptions(SKCanvas canvas, SKPaint paint)
    {
        float[] sliderXs = { 138.0f, 208.0f, 278.0f, 348.0f, 418.0f };
        string[] freqLabels = { "40 Гц", "125 Гц", "630 Гц", "4 кГц", "14 кГц" };

        SKFont headerFont = DeckFonts.GetSans(10.5f, true);
        SKFont subFont = DeckFonts.GetSans(9.0f, true);

        DeckFonts.DrawText(canvas, "ТЕМБР", 278.0f, 816.0f, headerFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "НЧ", 206.0f, 830.0f, subFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "ВЧ", 350.0f, 830.0f, subFont, InkColor, SKTextAlign.Center);

        // White grouping brackets meeting at the 630 Hz center under ТЕМБР
        float brY = 836.0f;
        canvas.DrawLine(138.0f, brY + 5.0f, 138.0f, brY, paint);
        canvas.DrawLine(138.0f, brY, 274.0f, brY, paint);
        canvas.DrawLine(274.0f, brY, 274.0f, brY + 5.0f, paint);

        canvas.DrawLine(282.0f, brY + 5.0f, 282.0f, brY, paint);
        canvas.DrawLine(282.0f, brY, 418.0f, brY, paint);
        canvas.DrawLine(418.0f, brY, 418.0f, brY + 5.0f, paint);

        for (int i = 0; i < sliderXs.Length; i++)
        {
            DeckFonts.DrawText(canvas, freqLabels[i], sliderXs[i], 858.0f, subFont, InkColor, SKTextAlign.Center);
        }

        // Horizontal equalizer grid lines drawn behind slider channels
        float topGridY = 900.0f;
        float botGridY = 1060.0f;
        float gridLeft = 114.0f;
        float gridRight = 446.0f;

        using SKPaint majorGrid = new() { Color = InkColor, StrokeWidth = 1.6f };
        using SKPaint minorGrid = new() { Color = new SKColor(152, 154, 156, 165), StrokeWidth = 1.0f };

        const int totalSteps = 16;
        for (int s = 0; s <= totalSteps; s++)
        {
            float y = topGridY + (botGridY - topGridY) * s / totalSteps;
            bool isMajor = s % 4 == 0;
            canvas.DrawLine(gridLeft, y, gridRight, y, isMajor ? majorGrid : minorGrid);
        }

        // Right-side dB markings (+ 12 6 0 6 12 -)
        SKFont dbFont = DeckFonts.GetSans(8.5f, true);
        float labelX = 456.0f;
        DeckFonts.DrawText(canvas, "+", labelX + 2.0f, 888.0f, dbFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "12", labelX + 2.0f, 904.0f, dbFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "6", labelX + 2.0f, 944.0f, dbFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "0", labelX + 2.0f, 984.0f, dbFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "6", labelX + 2.0f, 1024.0f, dbFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "12", labelX + 2.0f, 1064.0f, dbFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "-", labelX + 2.0f, 1078.0f, dbFont, InkColor, SKTextAlign.Center);
    }

    private void RenderCenterKnobCaptions(SKCanvas canvas)
    {
        SKFont labelFont = DeckFonts.GetSans(10.0f, true);
        DeckFonts.DrawText(canvas, "ГРОМКОСТЬ", 534.0f, 818.0f, labelFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "БАЛАНС", 534.0f, 974.0f, labelFont, InkColor, SKTextAlign.Center);
    }

    private void RenderButtonColumnLabelsAndIcons(SKCanvas canvas, SKPaint paint)
    {
        SKFont labelFont = DeckFonts.GetSans(9.5f, true);
        DeckFonts.DrawText(canvas, "МОНО I", 666.0f, 855.0f, labelFont, InkColor, SKTextAlign.Left);
        DeckFonts.DrawText(canvas, "МОНО II", 666.0f, 907.0f, labelFont, InkColor, SKTextAlign.Left);
        DeckFonts.DrawText(canvas, "СТЕРЕО", 666.0f, 984.0f, labelFont, InkColor, SKTextAlign.Left);
        DeckFonts.DrawText(canvas, "КОНТРОЛЬ", 666.0f, 1037.0f, labelFont, InkColor, SKTextAlign.Left);

        // Upper control state icon: low cap profile + twin spools with upward arrow feeding rightward
        DrawTrapezoidMark(canvas, 675.0f, 1054.0f, isHighProfile: false, paint);
        DrawTwinSpoolIcon(canvas, 701.0f, 1051.0f, 4.2f, stemDown: false, paint);
        canvas.DrawLine(696.2f, 1055.2f, 705.8f, 1055.2f, paint);
        canvas.DrawLine(696.5f, 1064.5f, 696.5f, 1057.2f, paint);
        canvas.DrawLine(694.3f, 1059.7f, 696.5f, 1057.2f, paint);
        canvas.DrawLine(698.7f, 1059.7f, 696.5f, 1057.2f, paint);
        canvas.DrawLine(696.5f, 1063.0f, 707.5f, 1063.0f, paint);
        canvas.DrawLine(704.8f, 1060.8f, 707.5f, 1063.0f, paint);
        canvas.DrawLine(704.8f, 1065.2f, 707.5f, 1063.0f, paint);

        // Lower control state icon: high cap profile + twin spools with separate upward input and downward-right tape output
        DrawTrapezoidMark(canvas, 675.0f, 1077.0f, isHighProfile: true, paint);
        DrawTwinSpoolIcon(canvas, 701.0f, 1074.0f, 4.2f, stemDown: false, paint);
        canvas.DrawLine(696.2f, 1078.2f, 705.8f, 1078.2f, paint);
        canvas.DrawLine(696.0f, 1090.0f, 696.0f, 1080.5f, paint);
        canvas.DrawLine(693.8f, 1083.0f, 696.0f, 1080.5f, paint);
        canvas.DrawLine(698.2f, 1083.0f, 696.0f, 1080.5f, paint);
        canvas.DrawLine(705.2f, 1078.5f, 705.2f, 1088.5f, paint);
        canvas.DrawLine(705.2f, 1088.5f, 714.0f, 1088.5f, paint);
        canvas.DrawLine(711.3f, 1086.3f, 714.0f, 1088.5f, paint);
        canvas.DrawLine(711.3f, 1090.7f, 714.0f, 1088.5f, paint);
    }

    private void RenderRightMeterAndRecordCaptions(SKCanvas canvas, SKPaint paint)
    {
        SKFont labelFont = DeckFonts.GetSans(10.0f, true);
        DeckFonts.DrawText(canvas, "УРОВЕНЬ СИГНАЛА", 906.0f, 824.0f, labelFont, InkColor, SKTextAlign.Center);

        float recY = 958.0f;
        DeckFonts.DrawText(canvas, "УРОВЕНЬ ЗАПИСИ", 906.0f, recY, labelFont, InkColor, SKTextAlign.Center);

        // Bracket arms extending left toward ЛК and right toward ПК
        canvas.DrawLine(820.0f, recY + 4.0f, 820.0f, recY - 3.0f, paint);
        canvas.DrawLine(820.0f, recY - 3.0f, 840.0f, recY - 3.0f, paint);

        canvas.DrawLine(972.0f, recY - 3.0f, 992.0f, recY - 3.0f, paint);
        canvas.DrawLine(992.0f, recY - 3.0f, 992.0f, recY + 4.0f, paint);

        SKFont chFont = DeckFonts.GetSans(9.0f, true);
        DeckFonts.DrawText(canvas, "ЛК", 820.0f, 976.0f, chFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "ПК", 992.0f, 976.0f, chFont, InkColor, SKTextAlign.Center);

        // Small "<- ПК" ganged-clutch hint arrow beside the right record knob
        canvas.DrawLine(1010.0f, 973.0f, 1026.0f, 973.0f, paint);
        canvas.DrawLine(1010.0f, 973.0f, 1015.0f, 970.0f, paint);
        canvas.DrawLine(1010.0f, 973.0f, 1015.0f, 976.0f, paint);
        DeckFonts.DrawText(canvas, "ПК", 1040.0f, 976.0f, chFont, InkColor, SKTextAlign.Center);
    }

    private static void DrawTwinSpoolIcon(SKCanvas canvas, float cx, float cy, float r, bool stemDown, SKPaint paint)
    {
        canvas.DrawCircle(cx - r * 1.15f, cy, r, paint);
        canvas.DrawCircle(cx + r * 1.15f, cy, r, paint);
        if (stemDown)
        {
            canvas.DrawLine(cx, cy + r * 0.4f, cx, cy + r * 2.1f, paint);
        }
    }

    private static void DrawTrapezoidMark(SKCanvas canvas, float cx, float cy, bool isHighProfile, SKPaint paint)
    {
        float height = isHighProfile ? 5.5f : 2.5f;
        float topY = cy + 3.0f - height;
        float baseY = cy + 3.0f;

        using SKPath path = new();
        path.MoveTo(cx - 7.5f, baseY);
        path.LineTo(cx - 4.2f, baseY);
        path.LineTo(cx - 4.2f, topY);
        path.LineTo(cx + 4.2f, topY);
        path.LineTo(cx + 4.2f, baseY);
        path.LineTo(cx + 7.5f, baseY);
        canvas.DrawPath(path, paint);
    }

    private static void DrawAuxSwitchIcon(SKCanvas canvas, float cx, float cy, SKPaint paint)
    {
        using SKPath wedge = new();
        wedge.MoveTo(cx - 10.0f, cy - 2.5f);
        wedge.LineTo(cx - 10.0f, cy + 2.5f);
        wedge.LineTo(cx + 5.5f, cy + 2.5f);
        wedge.LineTo(cx + 8.5f, cy - 1.5f);
        wedge.MoveTo(cx - 10.0f, cy - 2.5f);
        wedge.LineTo(cx + 4.0f, cy + 0.5f);
        canvas.DrawPath(wedge, paint);

        // Downward press arrow above the right tip of the key
        float arrowX = cx + 6.5f;
        canvas.DrawLine(arrowX, cy - 9.0f, arrowX, cy - 2.5f, paint);
        canvas.DrawLine(arrowX - 2.0f, cy - 5.0f, arrowX, cy - 2.5f, paint);
        canvas.DrawLine(arrowX + 2.0f, cy - 5.0f, arrowX, cy - 2.5f, paint);
    }

}