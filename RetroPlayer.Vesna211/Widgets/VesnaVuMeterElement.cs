using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Core;
using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Vesna211.Widgets;

/// <summary>
/// Shared runtime mode state for Vesna-211 dual VU meters (authentic single battery/playback meter vs dual live audio meters).
/// </summary>
public sealed class VesnaVuMeterMode
{
    public bool IsDualLive { get; set; }
}

/// <summary>
/// Vesna-211 specific edgewise VU meter inheriting VuMeterElement with curved acrylic lens, cylindrical drum scale, and vintage ЗАПИСЬ/БАТ markings.
/// </summary>
public class VesnaVuMeterElement : VuMeterElement
{
    public VesnaVuMeterMode? MeterMode { get; init; }
    public bool IsBatteryMeter { get; init; }
    public bool EnableDualModeOnClick { get; init; }
    public float BatteryLevel { get; init; } = 0.60f;

    public override bool IsInteractive => MeterMode is not null;

    /// <summary>
    /// Captures pointer press when clicking on the interactive meter housing.
    /// </summary>
    public override bool OnPointerDown(SKPoint point, bool isRightButton)
    {
        if (!IsInteractive || !HitTest(point))
        {
            return false;
        }

        IsPressed = true;
        return true;
    }

    /// <summary>
    /// Switches the shared meter display mode when released over the meter housing.
    /// </summary>
    public override bool OnPointerUp(SKPoint point, bool isRightButton)
    {
        if (!IsPressed)
        {
            return false;
        }

        IsPressed = false;
        if (MeterMode is not null && HitTest(point))
        {
            MeterMode.IsDualLive = EnableDualModeOnClick;
        }

        return true;
    }

    /// <summary>
    /// Renders the recessed housing, clear domed acrylic lens, cylindrical ЗАПИСЬ/БАТ scale, vertical needle, and lens highlights.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        float level = ResolveDisplayLevel(state);

        RenderOuterRecess(canvas);

        SKRect lensRect = new(Bounds.Left + 1.5f, Bounds.Top + 1.5f, Bounds.Right - 1.5f, Bounds.Bottom - 1.5f);
        RenderAcrylicHousing(canvas, lensRect);

        SKRect scaleRect = new(lensRect.Left + 4.0f, lensRect.Top + 3.5f, lensRect.Right - 4.0f, lensRect.Bottom - 3.5f);
        if (scaleRect.Width <= 8.0f || scaleRect.Height <= 8.0f)
        {
            return;
        }

        canvas.Save();
        using (SKRoundRect clip = new(scaleRect, 1.5f, 1.5f))
        {
            canvas.ClipRoundRect(clip);
        }

        RenderCylindricalBackdrop(canvas, scaleRect, state.IsPowered);
        RenderScaleArtwork(canvas, scaleRect, state.IsPowered);
        RenderVerticalNeedle(canvas, scaleRect, level);
        RenderCylinderEdgeShadows(canvas, scaleRect);

        canvas.Restore();

        RenderAcrylicGlare(canvas, lensRect, scaleRect);
    }

    private float ResolveDisplayLevel(DeckRenderState state)
    {
        if (!state.IsPowered)
        {
            return 0.0f;
        }

        if (MeterMode is not null && !MeterMode.IsDualLive)
        {
            if (!IsBatteryMeter)
            {
                return 0.0f;
            }

            return state.Status == PlaybackStatus.Playing ? BatteryLevel : 0.0f;
        }

        return Math.Clamp(state.GetIndicatorLevel(Source), 0.0f, 1.0f);
    }

    private void RenderOuterRecess(SKCanvas canvas)
    {
        using SKPaint recessPaint = new() { Color = BezelColor, IsAntialias = true };
        canvas.DrawRoundRect(Bounds, 3.0f, 3.0f, recessPaint);

        SKColor rimColor = IsHovered ? new SKColor(150, 155, 165) : new SKColor(58, 62, 68);
        using SKPaint rimPaint = new() { Color = rimColor, Style = SKPaintStyle.Stroke, StrokeWidth = IsHovered ? 1.1f : 0.8f, IsAntialias = true };
        canvas.DrawRoundRect(Bounds, 3.0f, 3.0f, rimPaint);
    }

    private static void RenderAcrylicHousing(SKCanvas canvas, SKRect lensRect)
    {
        using (SKShader frameShader = SKShader.CreateLinearGradient(new SKPoint(lensRect.Left, lensRect.Top), new SKPoint(lensRect.Left, lensRect.Bottom), new[] { new SKColor(92, 96, 102), new SKColor(46, 49, 54), new SKColor(82, 86, 92) }, new[] { 0.0f, 0.5f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint framePaint = new() { Shader = frameShader, IsAntialias = true })
        {
            canvas.DrawRoundRect(lensRect, 2.5f, 2.5f, framePaint);
        }

        using SKPaint outerEdge = new() { Color = new SKColor(150, 154, 162, 130), Style = SKPaintStyle.Stroke, StrokeWidth = 0.9f, IsAntialias = true };
        canvas.DrawRoundRect(lensRect, 2.5f, 2.5f, outerEdge);
    }

    private static void RenderCylindricalBackdrop(SKCanvas canvas, SKRect scaleRect, bool isPowered)
    {
        SKColor edgeColor = isPowered ? new SKColor(168, 162, 152) : new SKColor(72, 74, 78);
        SKColor midColor = isPowered ? new SKColor(242, 237, 226) : new SKColor(102, 104, 108);

        using SKShader drumShader = SKShader.CreateLinearGradient(new SKPoint(scaleRect.Left, scaleRect.Top), new SKPoint(scaleRect.Left, scaleRect.Bottom), new[] { edgeColor, midColor, midColor, edgeColor }, new[] { 0.0f, 0.25f, 0.75f, 1.0f }, SKShaderTileMode.Clamp);
        using SKPaint drumPaint = new() { Shader = drumShader };
        canvas.DrawRect(scaleRect, drumPaint);
    }

    private void RenderScaleArtwork(SKCanvas canvas, SKRect scaleRect, bool isPowered)
    {
        float w = scaleRect.Width;
        float h = scaleRect.Height;
        float x0 = scaleRect.Left;
        float y0 = scaleRect.Top;

        SKColor redColor = isPowered ? OverloadColor : new SKColor(138, 62, 58);
        using SKPaint redFill = new() { Color = redColor, Style = SKPaintStyle.Fill, IsAntialias = true };
        using SKPaint redStroke = new() { Color = redColor, Style = SKPaintStyle.Stroke, StrokeWidth = 0.9f, StrokeCap = SKStrokeCap.Round, StrokeJoin = SKStrokeJoin.Round, IsAntialias = true };

        // Middle-left tapered red ribbon ending in a right-pointing tip
        using (SKPath midRibbon = new())
        {
            midRibbon.MoveTo(x0, y0 + h * 0.45f);
            midRibbon.LineTo(x0 + w * 0.44f, y0 + h * 0.37f);
            midRibbon.LineTo(x0 + w * 0.58f, y0 + h * 0.50f);
            midRibbon.LineTo(x0 + w * 0.44f, y0 + h * 0.64f);
            midRibbon.LineTo(x0, y0 + h * 0.64f);
            midRibbon.Close();
            canvas.DrawPath(midRibbon, redFill);
        }

        // Top-right red overload bar
        SKRect overloadBar = new(x0 + w * 0.57f, y0 + h * 0.14f, x0 + w * 0.96f, y0 + h * 0.34f);
        canvas.DrawRect(overloadBar, redFill);

        // Top-left "ЗАПИСЬ" and vector right chevron
        float fontSize = Math.Clamp(h * 0.23f, 4.4f, 7.0f);
        SKFont labelFont = DeckFonts.GetSans(fontSize, true);
        SKFontMetrics metrics = labelFont.Metrics;

        float topTextCenterY = y0 + h * 0.25f;
        float topBaseline = topTextCenterY - (metrics.Ascent + metrics.Descent) * 0.5f;
        DeckFonts.DrawText(canvas, "ЗАПИСЬ", x0 + w * 0.05f, topBaseline, labelFont, redColor, SKTextAlign.Left);

        float arrowRightTipX = x0 + w * 0.52f;
        float arrowRightTailX = x0 + w * 0.43f;
        canvas.DrawLine(arrowRightTailX, topTextCenterY, arrowRightTipX, topTextCenterY, redStroke);
        canvas.DrawLine(arrowRightTipX - 2.6f, topTextCenterY - 1.8f, arrowRightTipX, topTextCenterY, redStroke);
        canvas.DrawLine(arrowRightTipX - 2.6f, topTextCenterY + 1.8f, arrowRightTipX, topTextCenterY, redStroke);

        // Bottom-right vector left chevron and "БАТ"
        float botTextCenterY = y0 + h * 0.77f;
        float botBaseline = botTextCenterY - (metrics.Ascent + metrics.Descent) * 0.5f;

        float arrowLeftTipX = x0 + w * 0.60f;
        float arrowLeftTailX = x0 + w * 0.69f;
        canvas.DrawLine(arrowLeftTipX, botTextCenterY, arrowLeftTailX, botTextCenterY, redStroke);
        canvas.DrawLine(arrowLeftTipX + 2.6f, botTextCenterY - 1.8f, arrowLeftTipX, botTextCenterY, redStroke);
        canvas.DrawLine(arrowLeftTipX + 2.6f, botTextCenterY + 1.8f, arrowLeftTipX, botTextCenterY, redStroke);

        DeckFonts.DrawText(canvas, "БАТ", x0 + w * 0.71f, botBaseline, labelFont, redColor, SKTextAlign.Left);

        // Subtle thin red reference rule under "ЗАПИСЬ" and above bottom edge
        using SKPaint rulePaint = new() { Color = redColor.WithAlpha(165), StrokeWidth = 0.7f, IsAntialias = true };
        canvas.DrawLine(x0 + w * 0.57f, y0 + h * 0.89f, x0 + w * 0.96f, y0 + h * 0.89f, rulePaint);
    }

    private void RenderVerticalNeedle(SKCanvas canvas, SKRect scaleRect, float level)
    {
        float padX = 4.5f;
        float minX = scaleRect.Left + padX;
        float maxX = scaleRect.Right - padX;
        float needleX = minX + level * (maxX - minX);

        using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 70), StrokeWidth = 1.6f, IsAntialias = true })
        {
            canvas.DrawLine(needleX + 1.2f, scaleRect.Top + 1.0f, needleX + 1.2f, scaleRect.Bottom - 1.0f, shadowPaint);
        }

        using SKPaint needlePaint = new() { Color = NeedleColor, StrokeWidth = 1.5f, IsAntialias = true };
        canvas.DrawLine(needleX, scaleRect.Top + 0.5f, needleX, scaleRect.Bottom - 0.5f, needlePaint);
    }

    private static void RenderCylinderEdgeShadows(SKCanvas canvas, SKRect scaleRect)
    {
        using SKPaint sideShadow = new() { Color = new SKColor(0, 0, 0, 85), StrokeWidth = 2.0f };
        canvas.DrawLine(scaleRect.Left + 0.5f, scaleRect.Top, scaleRect.Left + 0.5f, scaleRect.Bottom, sideShadow);
        canvas.DrawLine(scaleRect.Right - 0.5f, scaleRect.Top, scaleRect.Right - 0.5f, scaleRect.Bottom, sideShadow);
    }

    private static void RenderAcrylicGlare(SKCanvas canvas, SKRect lensRect, SKRect scaleRect)
    {
        using (SKPaint topGlare = new() { Color = new SKColor(255, 255, 255, 72), StrokeWidth = 1.2f, IsAntialias = true })
        {
            canvas.DrawLine(scaleRect.Left + 1.5f, lensRect.Top + 2.2f, scaleRect.Right - 1.5f, lensRect.Top + 2.2f, topGlare);
        }

        using (SKPaint midGlare = new() { Color = new SKColor(255, 255, 255, 42), StrokeWidth = 1.0f, IsAntialias = true })
        {
            canvas.DrawLine(scaleRect.Left + 2.0f, scaleRect.Top + 3.0f, scaleRect.Right - 2.0f, scaleRect.Top + 3.0f, midGlare);
        }

        using (SKPaint botGlare = new() { Color = new SKColor(255, 255, 255, 58), StrokeWidth = 1.1f, IsAntialias = true })
        {
            canvas.DrawLine(scaleRect.Left + 1.5f, lensRect.Bottom - 2.2f, scaleRect.Right - 1.5f, lensRect.Bottom - 2.2f, botGlare);
        }
    }
}