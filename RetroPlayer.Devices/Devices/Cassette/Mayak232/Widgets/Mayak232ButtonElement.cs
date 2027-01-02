using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Core;
using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Devices.Devices.Cassette.Mayak232.Widgets;

/// <summary>
/// Pure vector silkscreen icon variants drawn above Mayak-232 push buttons without relying on fonts.
/// </summary>
public enum Mayak232ButtonIcon
{
    None,
    SpeakerMonitor,
    InputSource,
    MemoryMark,
    CircleDownTriangle,
    UpTriangleOverBar,
    DoubleLeftArrows,
    DoubleRightArrows,
    DownTriangleOverBar,
    CircleTapeHead
}

/// <summary>
/// Authentic Mayak-232 turned aluminum cylindrical push-button with recessed well, physical latching depth, and vector silkscreen legend.
/// </summary>
public class Mayak232ButtonElement : DeckButtonBase
{
    public Mayak232AuxState? AuxState { get; init; }
    public Mayak232TapeType? BoundTapeType { get; init; }
    public bool IsPowerSwitch { get; init; }
    public bool IsMemorySwitch { get; init; }
    public bool IsExternalInputSwitch { get; init; }

    public Mayak232ButtonIcon TopIcon { get; init; } = Mayak232ButtonIcon.None;
    public float TopIconSize { get; init; } = 10.5f;
    public float TopIconOffset { get; init; } = 11.0f;
    public SKColor TopIconColor { get; init; } = new SKColor(220, 224, 232);

    public SKColor CapColor { get; init; } = new SKColor(194, 198, 206);
    public SKColor BezelColor { get; init; } = new SKColor(16, 17, 20);

    /// <summary>
    /// Performs circular hit-testing with slight padding around the button diameter.
    /// </summary>
    public override bool HitTest(SKPoint point)
    {
        float radius = MathF.Min(Bounds.Width, Bounds.Height) * 0.5f + 3.0f;
        float dx = point.X - Bounds.MidX;
        float dy = point.Y - Bounds.MidY;
        return dx * dx + dy * dy <= radius * radius;
    }

    /// <summary>
    /// Handles pointer release, toggling tape type or memory latches, or delegating standard deck actions to DeckButtonBase.
    /// </summary>
    public override bool OnPointerUp(SKPoint point, bool isRightButton)
    {
        if (!IsPressed)
        {
            return false;
        }

        if (BoundTapeType.HasValue && AuxState is not null)
        {
            IsPressed = false;
            if (HitTest(point))
            {
                AuxState.SelectedTapeType = BoundTapeType.Value;
            }
            return true;
        }

        if (IsMemorySwitch && AuxState is not null)
        {
            IsPressed = false;
            if (HitTest(point))
            {
                AuxState.ToggleMemory();
            }
            return true;
        }

        if (IsExternalInputSwitch && AuxState is not null)
        {
            IsPressed = false;
            if (HitTest(point))
            {
                AuxState.IsExternalInputSelected = !AuxState.IsExternalInputSelected;
            }
            return true;
        }

        return base.OnPointerUp(point, isRightButton);
    }

    /// <summary>
    /// Renders the recessed mounting collar, turned aluminum plunger cap, optional top vector icon, and optional text symbol.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        bool latched = IsButtonLatched(state);
        float depth = IsPressed ? 1.0f : (latched ? 0.72f : 0.0f);

        float cx = Bounds.MidX;
        float cy = Bounds.MidY;
        float radius = MathF.Min(Bounds.Width, Bounds.Height) * 0.5f;

        RenderBezel(canvas, cx, cy, radius);
        RenderPlungerCap(canvas, cx, cy, radius, depth, latched);

        if (TopIcon != Mayak232ButtonIcon.None)
        {
            RenderTopIcon(canvas, cx, Bounds.Top - TopIconOffset, latched);
        }

        if (!string.IsNullOrWhiteSpace(Symbol))
        {
            SKFont font = DeckFonts.GetSans(SymbolFontSize, true);
            DeckFonts.DrawText(canvas, Symbol, cx, Bounds.Top - TopIconOffset + 3.0f, font, TopIconColor, SKTextAlign.Center);
        }
    }

    private bool IsButtonLatched(DeckRenderState state)
    {
        if (BoundTapeType.HasValue)
        {
            return AuxState?.SelectedTapeType == BoundTapeType.Value;
        }

        if (IsMemorySwitch)
        {
            return AuxState?.IsMemoryEnabled ?? false;
        }

        if (IsExternalInputSwitch)
        {
            return AuxState?.IsExternalInputSelected ?? false;
        }

        if (IsPowerSwitch)
        {
            return AuxState?.IsPowerOn ?? true;
        }

        return IsLatched(state);
    }

    private void RenderBezel(SKCanvas canvas, float cx, float cy, float radius)
    {
        using (SKPaint wellPaint = new() { Color = BezelColor, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, radius + 2.4f, wellPaint);
        }

        using SKPaint outerRim = new() { Color = new SKColor(52, 56, 62), Style = SKPaintStyle.Stroke, StrokeWidth = 0.9f, IsAntialias = true };
        canvas.DrawCircle(cx, cy, radius + 2.4f, outerRim);
    }

    private void RenderPlungerCap(SKCanvas canvas, float cx, float cy, float radius, float depth, bool latched)
    {
        float sinkY = depth * 1.4f;
        float capRadius = MathF.Max(3.5f, radius - depth * 1.0f);
        float capY = cy + sinkY;

        using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 145), IsAntialias = true })
        {
            canvas.DrawCircle(cx + 0.5f, capY + 1.5f, capRadius + 0.8f, shadowPaint);
        }

        SKColor baseColor = CapColor;
        if (IsHovered && !IsPressed)
        {
            baseColor = ShiftColor(baseColor, 20);
        }
        else if (depth > 0.0f)
        {
            baseColor = ShiftColor(baseColor, (int)(-24 * depth));
        }

        // Machined aluminum outer cylinder skirt
        SKColor topCol = ShiftColor(baseColor, 24);
        SKColor botCol = ShiftColor(baseColor, -34);
        using (SKShader skirtShader = SKShader.CreateLinearGradient(new SKPoint(cx, capY - capRadius), new SKPoint(cx, capY + capRadius), new[] { topCol, baseColor, botCol }, new[] { 0.0f, 0.45f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint skirtPaint = new() { Shader = skirtShader, IsAntialias = true })
        {
            canvas.DrawCircle(cx, capY, capRadius, skirtPaint);
        }

        // Front concave lathe face with radial metallic sheen
        float faceRadius = capRadius * 0.78f;
        SKColor darkSheen = ShiftColor(baseColor, -24);
        SKColor midSheen = ShiftColor(baseColor, 14);
        SKColor brightSheen = ShiftColor(baseColor, 44);

        SKColor[] sweepColors = { darkSheen, midSheen, brightSheen, midSheen, darkSheen, midSheen, brightSheen, midSheen, darkSheen };
        using (SKShader faceShader = SKShader.CreateSweepGradient(new SKPoint(cx, capY), sweepColors))
        using (SKPaint facePaint = new() { Shader = faceShader, IsAntialias = true })
        {
            canvas.DrawCircle(cx, capY, faceRadius, facePaint);
        }

        SKColor rimColor = IsHovered ? new SKColor(245, 248, 255) : (latched ? new SKColor(95, 100, 108) : new SKColor(135, 140, 148));
        using SKPaint rimPaint = new() { Color = rimColor, Style = SKPaintStyle.Stroke, StrokeWidth = IsHovered ? 1.2f : 0.85f, IsAntialias = true };
        canvas.DrawCircle(cx, capY, faceRadius, rimPaint);
    }

    private void RenderTopIcon(SKCanvas canvas, float cx, float cy, bool latched)
    {
        SKColor color = latched ? new SKColor(255, 255, 255) : TopIconColor;
        using SKPaint strokePaint = new() { Color = color, Style = SKPaintStyle.Stroke, StrokeWidth = 1.15f, StrokeCap = SKStrokeCap.Round, StrokeJoin = SKStrokeJoin.Round, IsAntialias = true };

        float s = TopIconSize;

        switch (TopIcon)
        {
            case Mayak232ButtonIcon.SpeakerMonitor:
                using (SKPath spk = new())
                {
                    spk.MoveTo(cx - s * 0.35f, cy - s * 0.16f);
                    spk.LineTo(cx - s * 0.10f, cy - s * 0.16f);
                    spk.LineTo(cx + s * 0.25f, cy - s * 0.38f);
                    spk.LineTo(cx + s * 0.25f, cy + s * 0.38f);
                    spk.LineTo(cx - s * 0.10f, cy + s * 0.16f);
                    spk.LineTo(cx - s * 0.35f, cy + s * 0.16f);
                    spk.Close();
                    canvas.DrawPath(spk, strokePaint);
                }
                break;

            case Mayak232ButtonIcon.InputSource:
                float lineY = cy - 1.5f;
                float spanEndX = cx + 120.0f;
                float midX = (cx + spanEndX) * 0.5f;

                canvas.DrawLine(cx, lineY, midX - 18.0f, lineY, strokePaint);
                canvas.DrawLine(midX + 18.0f, lineY, spanEndX, lineY, strokePaint);

                float micLeft = midX - 14.0f;
                float micTop = lineY - 9.0f;
                float micBot = lineY - 0.5f;
                using (SKPath micPath = new())
                {
                    micPath.MoveTo(micLeft, micTop);
                    micPath.LineTo(micLeft, micBot);
                    micPath.LineTo(micLeft + 2.0f, micBot);
                    micPath.CubicTo(micLeft + 6.8f, micBot, micLeft + 6.8f, micTop, micLeft + 2.0f, micTop);
                    micPath.Close();
                    canvas.DrawPath(micPath, strokePaint);
                }

                canvas.DrawLine(midX - 4.5f, lineY + 0.5f, midX + 1.5f, lineY - 9.5f, strokePaint);

                float antX = midX + 9.0f;
                canvas.DrawRect(antX - 3.2f, lineY - 5.5f, 6.4f, 5.0f, strokePaint);
                using (SKPath antPath = new())
                {
                    antPath.MoveTo(antX, lineY - 5.5f);
                    antPath.LineTo(antX, lineY - 10.5f);
                    antPath.MoveTo(antX - 3.2f, lineY - 12.2f);
                    antPath.LineTo(antX, lineY - 8.5f);
                    antPath.LineTo(antX + 3.2f, lineY - 12.2f);
                    canvas.DrawPath(antPath, strokePaint);
                }
                break;

            case Mayak232ButtonIcon.MemoryMark:
                canvas.DrawLine(cx - s * 0.42f, cy - s * 0.32f, cx - s * 0.42f, cy + s * 0.32f, strokePaint);
                canvas.DrawCircle(cx, cy, s * 0.24f, strokePaint);
                canvas.DrawLine(cx + s * 0.42f, cy - s * 0.32f, cx + s * 0.42f, cy + s * 0.32f, strokePaint);
                break;

            case Mayak232ButtonIcon.CircleDownTriangle:
                float rStop = s * 0.44f;
                canvas.DrawCircle(cx, cy, rStop, strokePaint);
                using (SKPath stopTri = new())
                {
                    stopTri.MoveTo(cx - rStop * 0.85f, cy - rStop * 0.46f);
                    stopTri.LineTo(cx + rStop * 0.85f, cy - rStop * 0.46f);
                    stopTri.LineTo(cx, cy + rStop * 0.96f);
                    stopTri.Close();
                    canvas.DrawPath(stopTri, strokePaint);
                }
                break;

            case Mayak232ButtonIcon.UpTriangleOverBar:
                using (SKPath playUp = new())
                {
                    playUp.MoveTo(cx, cy - s * 0.38f);
                    playUp.LineTo(cx + s * 0.34f, cy + s * 0.14f);
                    playUp.LineTo(cx - s * 0.34f, cy + s * 0.14f);
                    playUp.Close();
                    canvas.DrawPath(playUp, strokePaint);
                    canvas.DrawLine(cx - s * 0.42f, cy + s * 0.36f, cx + s * 0.42f, cy + s * 0.36f, strokePaint);
                }
                break;

            case Mayak232ButtonIcon.DoubleLeftArrows:
                DrawDoubleArrows(canvas, cx, cy, s, right: false, strokePaint);
                break;

            case Mayak232ButtonIcon.DoubleRightArrows:
                DrawDoubleArrows(canvas, cx, cy, s, right: true, strokePaint);
                break;

            case Mayak232ButtonIcon.DownTriangleOverBar:
                using (SKPath recDown = new())
                {
                    recDown.MoveTo(cx - s * 0.34f, cy - s * 0.38f);
                    recDown.LineTo(cx + s * 0.34f, cy - s * 0.38f);
                    recDown.LineTo(cx, cy + s * 0.14f);
                    recDown.Close();
                    canvas.DrawPath(recDown, strokePaint);
                    canvas.DrawLine(cx - s * 0.42f, cy + s * 0.36f, cx + s * 0.42f, cy + s * 0.36f, strokePaint);
                }
                break;

            case Mayak232ButtonIcon.CircleTapeHead:
                float rPause = s * 0.44f;
                canvas.DrawCircle(cx, cy, rPause, strokePaint);
                using (SKPath pauseIcon = new())
                {
                    pauseIcon.MoveTo(cx - rPause, cy);
                    pauseIcon.LineTo(cx - rPause * 0.5f, cy);
                    pauseIcon.LineTo(cx, cy + rPause);

                    pauseIcon.MoveTo(cx + rPause, cy);
                    pauseIcon.LineTo(cx + rPause * 0.5f, cy);
                    pauseIcon.LineTo(cx, cy + rPause);
                    canvas.DrawPath(pauseIcon, strokePaint);
                }
                break;
        }
    }

    private static void DrawDoubleArrows(SKCanvas canvas, float cx, float cy, float size, bool right, SKPaint strokePaint)
    {
        float halfH = size * 0.28f;
        float w = size * 0.42f;

        using SKPath path = new();
        if (right)
        {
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
            path.MoveTo(cx - w, cy);
            path.LineTo(cx, cy - halfH);
            path.LineTo(cx, cy + halfH);
            path.Close();

            path.MoveTo(cx, cy);
            path.LineTo(cx + w, cy - halfH);
            path.LineTo(cx + w, cy + halfH);
            path.Close();
        }

        canvas.DrawPath(path, strokePaint);
    }

    private static SKColor ShiftColor(SKColor color, int delta)
    {
        byte r = (byte)Math.Clamp(color.Red + delta, 0, 255);
        byte g = (byte)Math.Clamp(color.Green + delta, 0, 255);
        byte b = (byte)Math.Clamp(color.Blue + delta, 0, 255);
        return new SKColor(r, g, b, color.Alpha);
    }
}