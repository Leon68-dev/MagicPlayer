using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using RetroPlayer.Elements.Rendering.Core;
using SkiaSharp;

namespace RetroPlayer.Devices.Devices.ReelToReel.Jupiter106.Widgets;

/// <summary>
/// Central raised magnetic head block and left tape tension roller for the Jupiter MK-106S.
/// </summary>
public class Jupiter106HeadBlockElement : DeckElementBase
{
    public SKPoint TensionRollerCenter { get; init; } = new SKPoint(344.0f, 672.0f);
    public float TensionRollerRadius { get; init; } = 16.0f;
    public SKColor HousingColor { get; init; } = new SKColor(82, 83, 81);

    /// <summary>
    /// Renders the left tension roller, head block drop shadow, upper Юпитер housing, exposed head slot, and lower МК-106С cover.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        RenderLeftTensionRoller(canvas);

        SKRect dropRect = new(Bounds.Left + 4.0f, Bounds.Top + 6.0f, Bounds.Right + 4.0f, Bounds.Bottom + 8.0f);
        using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 145), MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 5.5f), IsAntialias = true })
        {
            canvas.DrawRoundRect(dropRect, 4.0f, 4.0f, shadowPaint);
        }

        float upperBottomY = Bounds.Top + 94.0f;
        float slitHeight = 32.0f;
        float lowerTopY = upperBottomY + slitHeight;

        SKRect upperPlate = new(Bounds.Left, Bounds.Top, Bounds.Right, upperBottomY);
        SKRect slitRect = new(Bounds.Left + 3.0f, upperBottomY, Bounds.Right - 3.0f, lowerTopY);
        SKRect lowerCover = new(Bounds.Left, lowerTopY, Bounds.Right, Bounds.Bottom);

        RenderUpperHousing(canvas, upperPlate);
        RenderHeadSlot(canvas, slitRect);
        RenderLowerCover(canvas, lowerCover);
    }

    private void RenderLeftTensionRoller(SKCanvas canvas)
    {
        float cx = TensionRollerCenter.X;
        float cy = TensionRollerCenter.Y;
        float r = TensionRollerRadius;

        // Brass pivot plate backing visible behind the tension guide roller
        using (SKPaint mountWell = new() { Color = new SKColor(18, 19, 20), IsAntialias = true })
        {
            canvas.DrawCircle(cx + 2.0f, cy + 2.0f, r + 6.5f, mountWell);
        }

        using (SKShader brassShader = SKShader.CreateLinearGradient(new SKPoint(cx - r, cy - r), new SKPoint(cx + r, cy + r), new[] { new SKColor(210, 196, 152), new SKColor(128, 114, 78) }, SKShaderTileMode.Clamp))
        using (SKPaint brassPaint = new() { Shader = brassShader, IsAntialias = true })
        {
            canvas.DrawCircle(cx + 2.5f, cy + 2.0f, r + 4.0f, brassPaint);
        }

        using (SKPaint rollerShadow = new() { Color = new SKColor(0, 0, 0, 130), IsAntialias = true })
        {
            canvas.DrawCircle(cx + 1.5f, cy + 3.0f, r, rollerShadow);
        }

        using (SKShader rimShader = SKShader.CreateLinearGradient(new SKPoint(cx - r, cy - r), new SKPoint(cx + r, cy + r), new[] { new SKColor(212, 216, 220), new SKColor(82, 86, 92), new SKColor(188, 192, 196) }, new[] { 0.0f, 0.52f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint rimPaint = new() { Shader = rimShader, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, r, rimPaint);
        }

        using (SKPaint innerCap = new() { Color = new SKColor(42, 44, 48), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, r * 0.62f, innerCap);
        }

        using SKPaint capRim = new() { Color = new SKColor(128, 132, 138, 145), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true };
        canvas.DrawCircle(cx, cy, r * 0.62f, capRim);
    }

    private void RenderUpperHousing(SKCanvas canvas, SKRect plateRect)
    {
        // Top beveled edge face
        SKRect topBevelRect = new(plateRect.Left, plateRect.Top, plateRect.Right, plateRect.Top + 14.0f);
        using (SKShader bevelShader = SKShader.CreateLinearGradient(new SKPoint(topBevelRect.Left, topBevelRect.Top), new SKPoint(topBevelRect.Left, topBevelRect.Bottom), new[] { ShiftColor(HousingColor, 24), ShiftColor(HousingColor, 6) }, SKShaderTileMode.Clamp))
        using (SKPaint bevelPaint = new() { Shader = bevelShader, IsAntialias = true })
        {
            canvas.DrawRoundRect(plateRect, 3.0f, 3.0f, bevelPaint);
        }

        SKRect frontFace = new(plateRect.Left, plateRect.Top + 12.0f, plateRect.Right, plateRect.Bottom);
        using (SKShader faceShader = SKShader.CreateLinearGradient(new SKPoint(frontFace.Left, frontFace.Top), new SKPoint(frontFace.Left, frontFace.Bottom), new[] { ShiftColor(HousingColor, 8), ShiftColor(HousingColor, -8) }, SKShaderTileMode.Clamp))
        using (SKPaint facePaint = new() { Shader = faceShader, IsAntialias = true })
        {
            canvas.DrawRoundRect(frontFace, 3.0f, 3.0f, facePaint);
        }

        using (SKPaint edgeHighlight = new() { Color = new SKColor(158, 160, 160, 150), StrokeWidth = 1.2f, IsAntialias = true })
        {
            canvas.DrawLine(plateRect.Left + 3.0f, plateRect.Top + 12.0f, plateRect.Right - 3.0f, plateRect.Top + 12.0f, edgeHighlight);
        }

        using (SKPaint borderPaint = new() { Color = new SKColor(22, 23, 24), Style = SKPaintStyle.Stroke, StrokeWidth = 1.4f, IsAntialias = true })
        {
            canvas.DrawRoundRect(plateRect, 3.0f, 3.0f, borderPaint);
        }

        // Embossed rectangular badge frame with outlined "Юпитер" wordmark
        SKRect badgeRect = new(plateRect.Left + 24.0f, plateRect.Top + 26.0f, plateRect.Left + 198.0f, plateRect.Top + 66.0f);
        using (SKPaint sunkenEdge = new() { Color = new SKColor(34, 35, 36), Style = SKPaintStyle.Stroke, StrokeWidth = 1.5f, IsAntialias = true })
        {
            canvas.DrawRoundRect(badgeRect, 2.0f, 2.0f, sunkenEdge);
        }

        using (SKPaint raisedEdge = new() { Color = new SKColor(126, 128, 128, 140), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true })
        {
            canvas.DrawRoundRect(new SKRect(badgeRect.Left + 1.0f, badgeRect.Top + 1.0f, badgeRect.Right + 1.0f, badgeRect.Bottom + 1.0f), 2.0f, 2.0f, raisedEdge);
        }

        using SKTypeface logoTypeface = SKTypeface.FromFamilyName("Segoe UI", SKFontStyle.Bold);
        using SKFont logoFont = new(logoTypeface, 28.0f) { Subpixel = true };
        SKFontMetrics fm = logoFont.Metrics;
        float baselineY = badgeRect.MidY - (fm.Ascent + fm.Descent) * 0.5f - 1.0f;

        using (SKPaint logoFill = new() { Color = ShiftColor(HousingColor, -4), IsAntialias = true })
        using (SKPaint logoOutline = new() { Color = new SKColor(208, 210, 212), Style = SKPaintStyle.Stroke, StrokeWidth = 1.15f, IsAntialias = true })
        {
            canvas.DrawText("Юпитер", badgeRect.MidX, baselineY, SKTextAlign.Center, logoFont, logoFill);
            canvas.DrawText("Юпитер", badgeRect.MidX, baselineY, SKTextAlign.Center, logoFont, logoOutline);
        }
    }

    private static void RenderHeadSlot(SKCanvas canvas, SKRect slitRect)
    {
        using (SKPaint cavityPaint = new() { Color = new SKColor(10, 11, 13) })
        {
            canvas.DrawRect(slitRect, cavityPaint);
        }

        // Top brass/beige mechanical chassis bar visible inside the upper slot gap
        using (SKPaint chassisBar = new() { Color = new SKColor(186, 174, 138), IsAntialias = true })
        {
            canvas.DrawRect(slitRect.Left + 6.0f, slitRect.Top + 2.0f, slitRect.Width - 12.0f, 8.0f, chassisBar);
        }

        // Left chrome tape guide post and magnetic heads (no continuous tape ribbon drawn inside the slot)
        using (SKPaint postPaint = new() { Color = new SKColor(196, 200, 206), IsAntialias = true })
        {
            canvas.DrawRect(slitRect.Left + 10.0f, slitRect.Top + 5.0f, 7.0f, slitRect.Height - 9.0f, postPaint);
        }

        using (SKPaint shieldPaint = new() { Color = new SKColor(126, 128, 132), IsAntialias = true })
        {
            canvas.DrawRoundRect(new SKRect(slitRect.MidX - 66.0f, slitRect.Top + 9.0f, slitRect.MidX - 28.0f, slitRect.Bottom - 4.0f), 2.0f, 2.0f, shieldPaint);
            canvas.DrawRoundRect(new SKRect(slitRect.MidX - 18.0f, slitRect.Top + 8.0f, slitRect.MidX + 22.0f, slitRect.Bottom - 3.0f), 2.0f, 2.0f, shieldPaint);
        }

        // Right capstan pinch roller and polished capstan shaft
        float rollerCx = slitRect.Right - 64.0f;
        using (SKPaint pinchRoller = new() { Color = new SKColor(28, 30, 32), IsAntialias = true })
        {
            canvas.DrawRoundRect(new SKRect(rollerCx - 16.0f, slitRect.Top + 4.0f, rollerCx + 16.0f, slitRect.Bottom - 3.0f), 3.0f, 3.0f, pinchRoller);
        }

        using (SKPaint capstanPin = new() { Color = new SKColor(225, 228, 232), IsAntialias = true })
        {
            canvas.DrawRect(rollerCx - 2.5f, slitRect.Top + 3.0f, 5.0f, slitRect.Height - 6.0f, capstanPin);
        }

        using SKPaint screwPaint = new() { Color = new SKColor(214, 218, 224), IsAntialias = true };
        canvas.DrawCircle(slitRect.Left + 34.0f, slitRect.MidY + 2.0f, 4.0f, screwPaint);
    }

    private void RenderLowerCover(SKCanvas canvas, SKRect coverRect)
    {
        using (SKShader shader = SKShader.CreateLinearGradient(new SKPoint(coverRect.Left, coverRect.Top), new SKPoint(coverRect.Left, coverRect.Bottom), new[] { ShiftColor(HousingColor, 10), ShiftColor(HousingColor, -8) }, SKShaderTileMode.Clamp))
        using (SKPaint paint = new() { Shader = shader, IsAntialias = true })
        {
            canvas.DrawRoundRect(coverRect, 3.0f, 3.0f, paint);
        }

        using (SKPaint topBevel = new() { Color = new SKColor(156, 160, 162, 165), StrokeWidth = 1.4f, IsAntialias = true })
        {
            canvas.DrawLine(coverRect.Left + 3.0f, coverRect.Top + 1.5f, coverRect.Right - 3.0f, coverRect.Top + 1.5f, topBevel);
        }

        using (SKPaint borderPaint = new() { Color = new SKColor(20, 21, 22), Style = SKPaintStyle.Stroke, StrokeWidth = 1.4f, IsAntialias = true })
        {
            canvas.DrawRoundRect(coverRect, 3.0f, 3.0f, borderPaint);
        }

        SKColor inkColor = new(235, 236, 238);
        SKFont subFont = DeckFonts.GetSans(9.5f, true);
        DeckFonts.DrawText(canvas, "ЭКВАЛАЙЗЕР", coverRect.Left + 24.0f, coverRect.Top + 26.0f, subFont, inkColor, SKTextAlign.Left);
        DeckFonts.DrawText(canvas, "СКВОЗНОЙ КАНАЛ", coverRect.Left + 24.0f, coverRect.Top + 42.0f, subFont, inkColor, SKTextAlign.Left);

        // Signature silver horizontal accent bar at lower-left
        SKRect accentBar = new(coverRect.Left + 22.0f, coverRect.Bottom - 18.0f, coverRect.Left + 148.0f, coverRect.Bottom - 13.0f);
        using (SKPaint barFill = new() { Color = new SKColor(216, 220, 224), IsAntialias = true })
        {
            canvas.DrawRoundRect(accentBar, 1.5f, 1.5f, barFill);
        }

        // Outlined "МК-106С" model emblem at lower-right
        SKFont modelFont = DeckFonts.GetSans(24.0f, true);
        using (SKPaint modelFill = new() { Color = ShiftColor(HousingColor, -6), IsAntialias = true })
        using (SKPaint modelOutline = new() { Color = new SKColor(236, 238, 240), Style = SKPaintStyle.Stroke, StrokeWidth = 1.25f, IsAntialias = true })
        {
            canvas.DrawText("МК-106С", coverRect.Right - 22.0f, coverRect.Bottom - 14.0f, SKTextAlign.Right, modelFont, modelFill);
            canvas.DrawText("МК-106С", coverRect.Right - 22.0f, coverRect.Bottom - 14.0f, SKTextAlign.Right, modelFont, modelOutline);
        }
    }

    private static SKColor ShiftColor(SKColor color, int delta)
    {
        byte r = (byte)Math.Clamp(color.Red + delta, 0, 255);
        byte g = (byte)Math.Clamp(color.Green + delta, 0, 255);
        byte b = (byte)Math.Clamp(color.Blue + delta, 0, 255);
        return new SKColor(r, g, b, color.Alpha);
    }
}