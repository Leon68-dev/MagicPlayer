using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using RetroPlayer.Elements.Rendering.Core;
using SkiaSharp;

namespace RetroPlayer.Astra11013D.Widgets;

/// <summary>
/// Central raised head block ("астра•110•1 стерео") and left tape tension guide roller.
/// </summary>
public class Astra110HeadBlockElement : DeckElementBase
{
    public SKPoint TensionRollerCenter { get; init; } = new SKPoint(282.0f, 524.0f);
    public float TensionRollerRadius { get; init; } = 10.5f;
    public SKColor HoodColor { get; init; } = new SKColor(54, 56, 58);

    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        RenderTensionRoller(canvas);

        SKRect shadowRect = new(Bounds.Left + 3.0f, Bounds.Top + 6.0f, Bounds.Right + 3.0f, Bounds.Bottom + 10.0f);
        using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 140), MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 5.0f), IsAntialias = true })
        {
            canvas.DrawRoundRect(shadowRect, 5.0f, 5.0f, shadowPaint);
        }

        float hoodBottomY = Bounds.Top + 58.0f;
        float plateBottomY = hoodBottomY + 58.0f;
        float lipBottomY = plateBottomY + 14.0f;
        float trayTopY = Bounds.Bottom - 8.0f;

        SKRect hoodRect = new(Bounds.Left, Bounds.Top, Bounds.Right, hoodBottomY);
        SKRect nameplateRect = new(Bounds.Left, hoodBottomY, Bounds.Right, plateBottomY);
        SKRect lowerLipRect = new(Bounds.Left, plateBottomY, Bounds.Right, lipBottomY);
        SKRect slotRect = new(Bounds.Left + 8.0f, lipBottomY, Bounds.Right - 8.0f, trayTopY);

        RenderUpperHood(canvas, hoodRect);
        RenderBrushedNameplate(canvas, nameplateRect);
        RenderLowerHeadSlot(canvas, lowerLipRect, slotRect);
    }

    private void RenderTensionRoller(SKCanvas canvas)
    {
        float cx = TensionRollerCenter.X;
        float cy = TensionRollerCenter.Y;
        float r = TensionRollerRadius;

        using (SKPaint shadow = new() { Color = new SKColor(0, 0, 0, 130), IsAntialias = true })
        {
            canvas.DrawCircle(cx + 1.5f, cy + 2.5f, r, shadow);
        }

        using (SKShader rollerShader = SKShader.CreateRadialGradient(new SKPoint(cx - r * 0.3f, cy - r * 0.3f), r * 1.4f, new[] { new SKColor(242, 244, 248), new SKColor(152, 156, 162), new SKColor(74, 78, 84) }, new[] { 0.0f, 0.6f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint rollerPaint = new() { Shader = rollerShader, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, r, rollerPaint);
        }

        using (SKPaint innerCollar = new() { Color = new SKColor(52, 54, 58), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, r * 0.52f, innerCollar);
        }

        using SKPaint centerPin = new() { Color = new SKColor(210, 214, 220), IsAntialias = true };
        canvas.DrawCircle(cx, cy, r * 0.24f, centerPin);
    }

    private void RenderUpperHood(SKCanvas canvas, SKRect rect)
    {
        using (SKShader hoodShader = SKShader.CreateLinearGradient(new SKPoint(rect.Left, rect.Top), new SKPoint(rect.Left, rect.Bottom), new[] { ShiftColor(HoodColor, 16), HoodColor, ShiftColor(HoodColor, -14) }, new[] { 0.0f, 0.35f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint hoodPaint = new() { Shader = hoodShader, IsAntialias = true })
        {
            canvas.DrawRoundRect(rect, 5.0f, 5.0f, hoodPaint);
        }

        using (SKPaint topHighlight = new() { Color = new SKColor(125, 128, 134, 120), StrokeWidth = 1.2f })
        {
            canvas.DrawLine(rect.Left + 6.0f, rect.Top + 2.0f, rect.Right - 6.0f, rect.Top + 2.0f, topHighlight);
        }

        using SKPaint borderPaint = new() { Color = new SKColor(22, 23, 25), Style = SKPaintStyle.Stroke, StrokeWidth = 1.3f, IsAntialias = true };
        canvas.DrawRoundRect(rect, 5.0f, 5.0f, borderPaint);
    }

    private static void RenderBrushedNameplate(SKCanvas canvas, SKRect rect)
    {
        using (SKShader plateShader = SKShader.CreateLinearGradient(new SKPoint(rect.Left, rect.Top), new SKPoint(rect.Right, rect.Bottom), new[] { new SKColor(224, 227, 230), new SKColor(208, 211, 215), new SKColor(220, 223, 227) }, new[] { 0.0f, 0.5f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint platePaint = new() { Shader = plateShader })
        {
            canvas.DrawRect(rect, platePaint);
        }

        using (SKPaint grainPaint = new() { Color = new SKColor(255, 255, 255, 20), StrokeWidth = 1.0f })
        {
            for (float y = rect.Top + 2.0f; y < rect.Bottom; y += 2.5f)
            {
                canvas.DrawLine(rect.Left, y, rect.Right, y, grainPaint);
            }
        }

        using (SKPaint seamPaint = new() { Color = new SKColor(26, 28, 30), StrokeWidth = 1.5f })
        {
            canvas.DrawLine(rect.Left, rect.Top, rect.Right, rect.Top, seamPaint);
            canvas.DrawLine(rect.Left, rect.Bottom, rect.Right, rect.Bottom, seamPaint);
        }

        // Vector factory emblem on the left side of the nameplate
        DrawFactoryEmblem(canvas, rect.Left + 36.0f, rect.MidY + 2.0f, 12.5f);

        // "стерео" sub-caption above "110-1"
        SKFont stereoFont = DeckFonts.GetSans(9.5f, true);
        DeckFonts.DrawText(canvas, "стерео", rect.Left + 222.0f, rect.Top + 17.0f, stereoFont, new SKColor(34, 36, 40), SKTextAlign.Center);

        // Signature outlined "астра•110•1" lettering
        using SKTypeface titleTypeface = SKTypeface.FromFamilyName("Segoe UI", SKFontStyle.Bold);
        using SKFont titleFont = new(titleTypeface, 28.0f) { Subpixel = true };

        float textX = rect.Left + 192.0f;
        float textY = rect.Top + 44.0f;

        using (SKPaint fillPaint = new() { Color = new SKColor(228, 231, 234), IsAntialias = true })
        using (SKPaint outlinePaint = new() { Color = new SKColor(32, 34, 38), Style = SKPaintStyle.Stroke, StrokeWidth = 1.35f, IsAntialias = true })
        {
            canvas.DrawText("астра•110•1", textX, textY, SKTextAlign.Center, titleFont, fillPaint);
            canvas.DrawText("астра•110•1", textX, textY, SKTextAlign.Center, titleFont, outlinePaint);
        }
    }

    private static void DrawFactoryEmblem(SKCanvas canvas, float cx, float cy, float radius)
    {
        using SKPaint inkStroke = new() { Color = new SKColor(34, 36, 40), Style = SKPaintStyle.Stroke, StrokeWidth = 1.35f, IsAntialias = true };
        canvas.DrawCircle(cx, cy, radius, inkStroke);
        canvas.DrawCircle(cx, cy, radius * 0.62f, inkStroke);

        // Three-way interlocking geometric arcs inside the factory mark
        for (int i = 0; i < 3; i++)
        {
            float rad = (i * 120.0f - 90.0f) * (MathF.PI / 180.0f);
            float vx = cx + MathF.Cos(rad) * (radius * 0.85f);
            float vy = cy + MathF.Sin(rad) * (radius * 0.85f);
            canvas.DrawLine(cx, cy, vx, vy, inkStroke);
        }
    }

    private static void RenderLowerHeadSlot(SKCanvas canvas, SKRect lipRect, SKRect slotRect)
    {
        // Dark matte lower bar directly beneath the brushed nameplate
        using (SKShader lipShader = SKShader.CreateLinearGradient(new SKPoint(lipRect.Left, lipRect.Top), new SKPoint(lipRect.Left, lipRect.Bottom), new[] { new SKColor(52, 54, 56), new SKColor(34, 36, 38) }, SKShaderTileMode.Clamp))
        using (SKPaint lipPaint = new() { Shader = lipShader })
        {
            canvas.DrawRect(lipRect, lipPaint);
        }

        using (SKPaint lipHighlight = new() { Color = new SKColor(96, 99, 104, 135), StrokeWidth = 1.0f })
        {
            canvas.DrawLine(lipRect.Left + 2.0f, lipRect.Bottom - 1.0f, lipRect.Right - 2.0f, lipRect.Bottom - 1.0f, lipHighlight);
        }

        // Molded dark charcoal bottom tray collar framing the recessed head slot
        float trayBottomY = slotRect.Bottom + 11.0f;
        float flareX = 5.0f;
        using SKPath trayPath = new();
        trayPath.MoveTo(lipRect.Left + 2.0f, slotRect.Top);
        trayPath.LineTo(lipRect.Right - 2.0f, slotRect.Top);
        trayPath.LineTo(lipRect.Right + flareX, trayBottomY);
        trayPath.LineTo(lipRect.Left - flareX, trayBottomY);
        trayPath.Close();

        using (SKPaint trayShadow = new() { Color = new SKColor(0, 0, 0, 125), IsAntialias = true })
        {
            canvas.Save();
            canvas.Translate(0.0f, 3.0f);
            canvas.DrawPath(trayPath, trayShadow);
            canvas.Restore();
        }

        using (SKShader trayShader = SKShader.CreateLinearGradient(new SKPoint(lipRect.Left, slotRect.Top), new SKPoint(lipRect.Left, trayBottomY), new[] { new SKColor(46, 48, 50), new SKColor(62, 64, 68), new SKColor(34, 36, 38) }, new[] { 0.0f, 0.72f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint trayPaint = new() { Shader = trayShader, IsAntialias = true })
        {
            canvas.DrawPath(trayPath, trayPaint);
        }

        // Deep shadowed head cavity recessed inside the tray collar (no tape line drawn)
        using (SKPaint cavityPaint = new() { Color = new SKColor(10, 11, 13) })
        {
            canvas.DrawRect(slotRect, cavityPaint);
        }

        using (SKPaint guidePaint = new() { Color = new SKColor(112, 116, 122, 105), IsAntialias = true })
        {
            canvas.DrawRect(slotRect.Left + 20.0f, slotRect.Top + 2.0f, 4.5f, slotRect.Height - 3.0f, guidePaint);
            canvas.DrawRect(slotRect.Right - 24.5f, slotRect.Top + 2.0f, 4.5f, slotRect.Height - 3.0f, guidePaint);
        }

        using (SKPaint headPaint = new() { Color = new SKColor(68, 70, 74, 130), IsAntialias = true })
        {
            canvas.DrawRoundRect(new SKRect(slotRect.MidX - 58.0f, slotRect.Top + 3.0f, slotRect.MidX - 24.0f, slotRect.Bottom - 1.0f), 1.5f, 1.5f, headPaint);
            canvas.DrawRoundRect(new SKRect(slotRect.MidX - 10.0f, slotRect.Top + 2.0f, slotRect.MidX + 24.0f, slotRect.Bottom - 1.0f), 1.5f, 1.5f, headPaint);
            canvas.DrawRoundRect(new SKRect(slotRect.MidX + 42.0f, slotRect.Top + 3.0f, slotRect.MidX + 68.0f, slotRect.Bottom - 1.0f), 1.5f, 1.5f, headPaint);
        }

        // Crisp bevel highlights on the tray rim and bottom shelf edge
        using (SKPaint innerShelfHighlight = new() { Color = new SKColor(112, 116, 122, 145), StrokeWidth = 1.1f, IsAntialias = true })
        {
            canvas.DrawLine(slotRect.Left - 2.0f, slotRect.Bottom + 1.0f, slotRect.Right + 2.0f, slotRect.Bottom + 1.0f, innerShelfHighlight);
        }

        using (SKPaint frontRimHighlight = new() { Color = new SKColor(126, 130, 136, 155), StrokeWidth = 1.3f, IsAntialias = true })
        {
            canvas.DrawLine(lipRect.Left - flareX + 2.0f, trayBottomY - 2.0f, lipRect.Right + flareX - 2.0f, trayBottomY - 2.0f, frontRimHighlight);
        }

        using SKPaint trayOutline = new() { Color = new SKColor(18, 19, 21), Style = SKPaintStyle.Stroke, StrokeWidth = 1.1f, IsAntialias = true };
        canvas.DrawPath(trayPath, trayOutline);
    }

    private static SKColor ShiftColor(SKColor color, int delta)
    {
        byte r = (byte)Math.Clamp(color.Red + delta, 0, 255);
        byte g = (byte)Math.Clamp(color.Green + delta, 0, 255);
        byte b = (byte)Math.Clamp(color.Blue + delta, 0, 255);
        return new SKColor(r, g, b, color.Alpha);
    }
}