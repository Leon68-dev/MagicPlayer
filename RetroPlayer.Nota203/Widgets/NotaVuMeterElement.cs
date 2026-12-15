using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Core;
using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Nota203.Widgets;

/// <summary>
/// Nota-203 recessed analog needle VU meter with warm top incandescent glow, segmented dB bar, and lower channel pill badge.
/// </summary>
public class NotaVuMeterElement : VuMeterElement
{
    public string ChannelCaption { get; init; } = "I КАНАЛ";
    public SKColor PocketColor { get; init; } = new SKColor(18, 20, 23);

    /// <summary>
    /// Renders the recessed bezel pocket, illuminated scale dial, segmented blocks, pivoting needle, and lower channel badge.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        float level = state.IsPowered ? Math.Clamp(state.GetIndicatorLevel(Source), 0.0f, 1.0f) : 0.0f;

        RenderPocketHousing(canvas);

        SKRect windowRect = new(Bounds.Left + 11.0f, Bounds.Top + 26.0f, Bounds.Right - 11.0f, Bounds.Bottom - 44.0f);
        if (windowRect.Width <= 12.0f || windowRect.Height <= 12.0f)
        {
            return;
        }

        RenderDialWindow(canvas, windowRect, level, state.IsPowered);
        RenderChannelBadge(canvas, windowRect);
    }

    private void RenderPocketHousing(SKCanvas canvas)
    {
        using (SKPaint pocketPaint = new() { Color = PocketColor, IsAntialias = true })
        {
            canvas.DrawRoundRect(Bounds, 4.0f, 4.0f, pocketPaint);
        }

        using (SKPaint outerRim = new() { Color = new SKColor(72, 76, 84, 150), Style = SKPaintStyle.Stroke, StrokeWidth = 1.2f, IsAntialias = true })
        {
            canvas.DrawRoundRect(Bounds, 4.0f, 4.0f, outerRim);
        }

        // Sloping bottom bevel lip
        SKRect lowerLip = new(Bounds.Left + 3.0f, Bounds.Bottom - 42.0f, Bounds.Right - 3.0f, Bounds.Bottom - 2.0f);
        using SKShader lipShader = SKShader.CreateLinearGradient(new SKPoint(lowerLip.Left, lowerLip.Top), new SKPoint(lowerLip.Left, lowerLip.Bottom), new[] { new SKColor(42, 44, 48), new SKColor(28, 30, 34) }, SKShaderTileMode.Clamp);
        using SKPaint lipPaint = new() { Shader = lipShader, IsAntialias = true };
        canvas.DrawRoundRect(lowerLip, 2.0f, 2.0f, lipPaint);
    }

    private void RenderDialWindow(SKCanvas canvas, SKRect windowRect, float level, bool isPowered)
    {
        canvas.Save();
        using (SKRoundRect clip = new(windowRect, 2.0f, 2.0f))
        {
            canvas.ClipRoundRect(clip);
        }

        SKColor baseTop = isPowered ? new SKColor(238, 232, 220) : new SKColor(68, 70, 74);
        SKColor baseBot = isPowered ? new SKColor(218, 212, 198) : new SKColor(52, 54, 58);
        using (SKShader faceShader = SKShader.CreateLinearGradient(new SKPoint(windowRect.Left, windowRect.Top), new SKPoint(windowRect.Left, windowRect.Bottom), new[] { baseTop, baseBot }, SKShaderTileMode.Clamp))
        using (SKPaint facePaint = new() { Shader = faceShader })
        {
            canvas.DrawRect(windowRect, facePaint);
        }

        if (isPowered)
        {
            SKPoint lampPos = new(windowRect.MidX, windowRect.Top + 3.0f);
            float glowR = windowRect.Width * 0.58f;
            using SKShader bulbShader = SKShader.CreateRadialGradient(lampPos, glowR, new[] { new SKColor(255, 232, 175, 220), new SKColor(255, 195, 110, 95), new SKColor(255, 180, 90, 0) }, new[] { 0.0f, 0.35f, 1.0f }, SKShaderTileMode.Clamp);
            using SKPaint bulbPaint = new() { Shader = bulbShader };
            canvas.DrawRect(windowRect, bulbPaint);
        }

        RenderScaleMarkings(canvas, windowRect, isPowered);
        RenderNeedle(canvas, windowRect, level, isPowered);

        // Top and side inner cavity shadows
        using (SKPaint shadowEdge = new() { Color = new SKColor(0, 0, 0, 70), Style = SKPaintStyle.Stroke, StrokeWidth = 3.0f })
        {
            canvas.DrawRect(windowRect, shadowEdge);
        }

        canvas.Restore();

        using SKPaint frameBorder = new() { Color = new SKColor(14, 15, 18), Style = SKPaintStyle.Stroke, StrokeWidth = 1.2f, IsAntialias = true };
        canvas.DrawRoundRect(windowRect, 2.0f, 2.0f, frameBorder);
    }

    private void RenderScaleMarkings(SKCanvas canvas, SKRect rect, bool isPowered)
    {
        string[] labels = { "-20", "10", "5", "2", "0", "2", "4", "6" };
        float[] tPositions = { 0.11f, 0.25f, 0.37f, 0.48f, 0.59f, 0.70f, 0.80f, 0.90f };

        SKFont numFont = DeckFonts.GetSans(8.0f, true);
        SKColor darkInk = isPowered ? new SKColor(58, 60, 64) : new SKColor(122, 124, 128);
        SKColor redInk = isPowered ? new SKColor(175, 66, 58) : new SKColor(135, 86, 82);
        float numY = rect.Top + rect.Height * 0.34f;

        for (int i = 0; i < labels.Length; i++)
        {
            float x = rect.Left + rect.Width * tPositions[i];
            SKColor col = i >= 4 ? redInk : darkInk;
            DeckFonts.DrawText(canvas, labels[i], x, numY, numFont, col, SKTextAlign.Center);
        }

        // Dark grey segmented blocks (-20 to 0)
        float barTop = rect.Top + rect.Height * 0.45f;
        float barBot = rect.Top + rect.Height * 0.68f;
        using SKPaint darkBlockPaint = new() { Color = isPowered ? new SKColor(72, 74, 78) : new SKColor(102, 104, 108), IsAntialias = true };

        float[] blockStarts = { 0.06f, 0.19f, 0.32f, 0.43f, 0.52f };
        float[] blockWidths = { 0.09f, 0.09f, 0.08f, 0.06f, 0.04f };
        for (int i = 0; i < blockStarts.Length; i++)
        {
            float x1 = rect.Left + rect.Width * blockStarts[i];
            float x2 = x1 + rect.Width * blockWidths[i];
            float slant = 2.5f;
            using SKPath block = new();
            block.MoveTo(x1, barTop);
            block.LineTo(x2, barTop);
            block.LineTo(x2 + slant, barBot);
            block.LineTo(x1 + slant, barBot);
            block.Close();
            canvas.DrawPath(block, darkBlockPaint);
        }

        // Red overload slashes and final triangle block (0 to +6)
        using SKPaint redPaint = new() { Color = isPowered ? new SKColor(202, 56, 48) : new SKColor(135, 75, 72), IsAntialias = true };
        float[] slashStarts = { 0.61f, 0.68f, 0.75f };
        foreach (float s in slashStarts)
        {
            float x1 = rect.Left + rect.Width * s;
            float w = rect.Width * 0.032f;
            using SKPath slash = new();
            slash.MoveTo(x1 + 3.0f, barTop);
            slash.LineTo(x1 + 3.0f + w, barTop);
            slash.LineTo(x1 + w, barBot);
            slash.LineTo(x1, barBot);
            slash.Close();
            canvas.DrawPath(slash, redPaint);
        }

        float triLeft = rect.Left + rect.Width * 0.82f;
        float triRight = rect.Left + rect.Width * 0.93f;
        using SKPath redEnd = new();
        redEnd.MoveTo(triLeft + 4.0f, barTop);
        redEnd.LineTo(triRight - 1.0f, barTop);
        redEnd.LineTo(triRight + 2.0f, barBot);
        redEnd.LineTo(triLeft, barBot);
        redEnd.Close();
        canvas.DrawPath(redEnd, redPaint);
    }

    private static void RenderNeedle(SKCanvas canvas, SKRect rect, float level, bool isPowered)
    {
        float pivotX = rect.MidX;
        float pivotY = rect.Bottom + rect.Height * 0.45f;
        float needleLen = rect.Height * 1.25f;
        float angleDeg = -90.0f + (-42.0f + level * 84.0f);
        float rad = angleDeg * (MathF.PI / 180.0f);
        float tipX = pivotX + MathF.Cos(rad) * needleLen;
        float tipY = pivotY + MathF.Sin(rad) * needleLen;

        using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 55), StrokeWidth = 2.0f, IsAntialias = true })
        {
            canvas.DrawLine(pivotX + 1.5f, pivotY, tipX + 1.5f, tipY + 1.0f, shadowPaint);
        }

        SKColor needleCol = isPowered ? new SKColor(68, 70, 74) : new SKColor(125, 128, 132);
        using SKPaint needlePaint = new() { Color = needleCol, StrokeWidth = 1.6f, StrokeCap = SKStrokeCap.Round, IsAntialias = true };
        canvas.DrawLine(pivotX, pivotY, tipX, tipY, needlePaint);
    }

    private void RenderChannelBadge(SKCanvas canvas, SKRect windowRect)
    {
        SKRect badgeRect = new(windowRect.Left + 8.0f, Bounds.Bottom - 30.0f, windowRect.Right - 8.0f, Bounds.Bottom - 12.0f);
        using (SKPaint pillFill = new() { Color = new SKColor(38, 40, 44), IsAntialias = true })
        {
            canvas.DrawRoundRect(badgeRect, badgeRect.Height * 0.5f, badgeRect.Height * 0.5f, pillFill);
        }

        using (SKPaint pillEdge = new() { Color = new SKColor(72, 76, 82), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true })
        {
            canvas.DrawRoundRect(badgeRect, badgeRect.Height * 0.5f, badgeRect.Height * 0.5f, pillEdge);
        }

        SKFont font = DeckFonts.GetSans(9.5f, true);
        DeckFonts.DrawCenteredText(canvas, ChannelCaption, badgeRect, font, new SKColor(232, 234, 238));
    }

}