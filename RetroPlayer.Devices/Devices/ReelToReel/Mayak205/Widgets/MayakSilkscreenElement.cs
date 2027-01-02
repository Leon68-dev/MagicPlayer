using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using RetroPlayer.Elements.Rendering.Core;
using SkiaSharp;

namespace RetroPlayer.Devices.Devices.ReelToReel.Mayak205.Widgets;

/// <summary>
/// Silkscreen brackets, text labels, DIN-5 recording socket, and pure vector icons for the Mayak-205 front control panel.
/// </summary>
public class MayakSilkscreenElement : DeckElementBase
{
    public SKColor InkColor { get; init; } = new SKColor(228, 230, 234);

    /// <summary>
    /// Returns false so decorative silkscreen never intercepts chassis dragging or control clicks.
    /// </summary>
    public override bool HitTest(SKPoint point) => false;

    /// <summary>
    /// Renders pure vector panel icons, grouping brackets, text labels, channel digits, and the DIN-5 socket.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        using SKPaint linePaint = new() { Color = InkColor, Style = SKPaintStyle.Stroke, StrokeWidth = 1.4f, StrokeCap = SKStrokeCap.Round, StrokeJoin = SKStrokeJoin.Round, IsAntialias = true };

        RenderLeftButtonIcons(canvas, linePaint);
        RenderRecordIcon(canvas, linePaint);
        RenderBottomLeftBrackets(canvas, linePaint);
        RenderTrackSwitchBracket(canvas, linePaint);
        RenderBottomRightBrackets(canvas, linePaint);
        RenderDin5Socket(canvas, 1076.0f, 902.0f, linePaint);
        RenderVuLabels(canvas);
    }

    private void RenderLeftButtonIcons(SKCanvas canvas, SKPaint paint)
    {
        float x = 114.0f;
        float y1 = 602.0f;
        float r = 7.0f;
        canvas.DrawCircle(x, y1, r, paint);
        using (SKPath pauseIcon = new())
        {
            pauseIcon.MoveTo(x - r, y1);
            pauseIcon.LineTo(x - r * 0.5f, y1);
            pauseIcon.LineTo(x, y1 + r);

            pauseIcon.MoveTo(x + r, y1);
            pauseIcon.LineTo(x + r * 0.5f, y1);
            pauseIcon.LineTo(x, y1 + r);
            canvas.DrawPath(pauseIcon, paint);
        }

        float y2 = 646.0f;
        using (SKPath speaker = new())
        {
            speaker.MoveTo(x - 6.0f, y2 - 3.0f);
            speaker.LineTo(x - 2.0f, y2 - 3.0f);
            speaker.LineTo(x + 4.0f, y2 - 7.0f);
            speaker.LineTo(x + 4.0f, y2 + 7.0f);
            speaker.LineTo(x - 2.0f, y2 + 3.0f);
            speaker.LineTo(x - 6.0f, y2 + 3.0f);
            speaker.Close();
            canvas.DrawPath(speaker, paint);
        }

        float y3 = 690.0f;
        float stereoR = 5.8f;
        float leftCx = x - 3.2f;
        float rightCx = x + 3.2f;

        using (SKPath rightClip = new())
        {
            rightClip.AddCircle(rightCx, y3, stereoR);
            canvas.Save();
            canvas.ClipPath(rightClip, SKClipOperation.Difference, antialias: true);
            canvas.DrawCircle(leftCx, y3, stereoR, paint);
            canvas.Restore();
        }

        canvas.DrawCircle(rightCx, y3, stereoR, paint);

        using (SKPath trackBracket = new())
        {
            trackBracket.MoveTo(x, 701.0f);
            trackBracket.LineTo(x, 757.0f);
            trackBracket.LineTo(164.0f, 757.0f);
            canvas.DrawPath(trackBracket, paint);
        }

        SKFont smallFont = DeckFonts.GetSans(10.0f, true);
        DeckFonts.DrawText(canvas, "1-4", 147.0f, 752.0f, smallFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "3-2", 147.0f, 769.0f, smallFont, InkColor, SKTextAlign.Center);
    }

    private void RenderRecordIcon(SKCanvas canvas, SKPaint paint)
    {
        float x = 928.0f;
        float y = 658.0f;
        canvas.DrawRect(x - 8.0f, y - 6.0f, 16.0f, 10.0f, paint);

        using SKPath tri = new();
        tri.MoveTo(x - 4.0f, y + 6.0f);
        tri.LineTo(x + 4.0f, y + 6.0f);
        tri.LineTo(x, y + 11.0f);
        tri.Close();
        canvas.DrawPath(tri, paint);
    }

    private void RenderBottomLeftBrackets(SKCanvas canvas, SKPaint paint)
    {
        SKFont labelFont = DeckFonts.GetSans(10.5f, true);
        float lineY = 964.0f;
        float topTickY = 922.0f;

        canvas.DrawLine(108.0f, topTickY, 108.0f, lineY, paint);
        canvas.DrawLine(108.0f, lineY, 134.0f, lineY, paint);
        canvas.DrawLine(226.0f, lineY, 272.0f, lineY, paint);
        canvas.DrawLine(356.0f, lineY, 398.0f, lineY, paint);
        canvas.DrawLine(484.0f, lineY, 510.0f, lineY, paint);
        canvas.DrawLine(510.0f, topTickY, 510.0f, lineY, paint);

        DeckFonts.DrawText(canvas, "СЕТЬ", 180.0f, 960.0f, labelFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "ТЕМБР Н.Ч.", 180.0f, 974.0f, labelFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "ГРОМКОСТЬ", 314.0f, 968.0f, labelFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "ТЕМБР В.Ч.", 441.0f, 968.0f, labelFont, InkColor, SKTextAlign.Center);
    }

    private void RenderTrackSwitchBracket(SKCanvas canvas, SKPaint paint)
    {
        SKFont labelFont = DeckFonts.GetSans(10.5f, true);
        float topY = 878.0f;
        float botY = 964.0f;

        canvas.DrawLine(568.0f, topY, 620.0f, topY, paint);
        canvas.DrawLine(780.0f, topY, 832.0f, topY, paint);
        canvas.DrawLine(568.0f, topY, 568.0f, botY, paint);
        canvas.DrawLine(832.0f, topY, 832.0f, botY, paint);
        canvas.DrawLine(568.0f, botY, 608.0f, botY, paint);
        canvas.DrawLine(792.0f, botY, 832.0f, botY, paint);

        DeckFonts.DrawText(canvas, "1-4", 636.0f, 882.0f, labelFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "3-2", 764.0f, 882.0f, labelFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "ПЕРЕКЛЮЧЕНИЕ ДОРОЖЕК", 700.0f, 968.0f, labelFont, InkColor, SKTextAlign.Center);
    }

    private void RenderBottomRightBrackets(SKCanvas canvas, SKPaint paint)
    {
        SKFont labelFont = DeckFonts.GetSans(10.5f, true);
        float lineY = 964.0f;
        float topTickY = 922.0f;

        canvas.DrawLine(890.0f, topTickY, 890.0f, lineY, paint);
        canvas.DrawLine(890.0f, lineY, 916.0f, lineY, paint);
        canvas.DrawLine(988.0f, lineY, 1020.0f, lineY, paint);
        canvas.DrawLine(1134.0f, lineY, 1164.0f, lineY, paint);
        canvas.DrawLine(1236.0f, lineY, 1264.0f, lineY, paint);
        canvas.DrawLine(1264.0f, topTickY, 1264.0f, lineY, paint);

        DeckFonts.DrawText(canvas, "КАНАЛ 1", 952.0f, 968.0f, labelFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "УРОВЕНЬ ЗАПИСИ", 1077.0f, 968.0f, labelFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "КАНАЛ 2", 1200.0f, 968.0f, labelFont, InkColor, SKTextAlign.Center);
    }

    private void RenderDin5Socket(SKCanvas canvas, float cx, float cy, SKPaint paint)
    {
        canvas.DrawRect(cx - 7.0f, cy - 38.0f, 14.0f, 11.0f, paint);
        canvas.DrawCircle(cx, cy - 32.5f, 2.0f, paint);

        using (SKPaint outerRing = new() { Color = new SKColor(68, 72, 78), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, 22.0f, outerRing);
        }

        using (SKPaint socketWell = new() { Color = new SKColor(14, 15, 18), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, 17.0f, socketWell);
        }

        using (SKPaint pinPaint = new() { Color = new SKColor(185, 190, 196), IsAntialias = true })
        {
            for (int i = 0; i < 5; i++)
            {
                float deg = -180.0f + i * 45.0f;
                float rad = deg * (MathF.PI / 180.0f);
                canvas.DrawCircle(cx + MathF.Cos(rad) * 9.0f, cy + MathF.Sin(rad) * 9.0f, 2.1f, pinPaint);
            }
        }
    }

    private void RenderVuLabels(SKCanvas canvas)
    {
        SKFont numFont = DeckFonts.GetSans(11.0f, true);
        SKFont capFont = DeckFonts.GetSans(10.5f, true);

        DeckFonts.DrawText(canvas, "1", 1278.0f, 626.0f, numFont, InkColor, SKTextAlign.Left);
        DeckFonts.DrawText(canvas, "2", 1278.0f, 696.0f, numFont, InkColor, SKTextAlign.Left);
        DeckFonts.DrawText(canvas, "КАНАЛЫ", 1216.0f, 756.0f, capFont, InkColor, SKTextAlign.Center);
    }
}