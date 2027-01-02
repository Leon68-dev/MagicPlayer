using RetroPlayer.Base.ViewModels;
using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Nota203.Widgets;

/// <summary>
/// Purely vector-drawn icon types used on Nota-203 transport, speed, and lock keys.
/// </summary>
public enum NotaKeyIconKind
{
    None,
    PlayDownBar,
    RewindArrows,
    StopUpBar,
    FastForwardArrows,
    PauseTarget,
    Speed9,
    Speed19,
    HorizontalThreeSpoke
}

/// <summary>
/// Nota-203 vertical pill-ribbed mechanical key or horizontal lock bar with purely vector-drawn symbols.
/// </summary>
public class NotaKeyElement : DeckButtonBase
{
    public NotaKeyIconKind IconKind { get; init; } = NotaKeyIconKind.None;
    public bool IsHorizontalBar { get; init; }
    public int SpeedValue { get; init; }
    public NotaSpeedState? SpeedState { get; init; }
    public NotaTransportState? TransportState { get; init; }
    public SKColor KeyWellColor { get; init; } = new SKColor(12, 13, 16);
    public SKColor AmberGlowColor { get; init; } = new SKColor(235, 140, 38);

    /// <summary>
    /// Handles pointer release, updating tape speed for 9/19 keys or delegating standard actions to DeckButtonBase.
    /// </summary>
    public override bool OnPointerUp(SKPoint point, bool isRightButton)
    {
        if (IsPressed && SpeedValue > 0 && SpeedState is not null)
        {
            IsPressed = false;
            if (HitTest(point))
            {
                SpeedState.TapeSpeed = SpeedValue;
            }
            return true;
        }

        return base.OnPointerUp(point, isRightButton);
    }

    /// <summary>
    /// Renders the deep recessed slot, optional speed indicator glow, 3D key body, tactile dot ribs, and vector icon.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        if (IsHorizontalBar)
        {
            RenderHorizontalBar(canvas, state);
            return;
        }

        bool latched = IsNotaKeyLatched(state);
        float depth = IsPressed ? 1.0f : (latched ? 0.72f : 0.0f);
        float slotRadius = Bounds.Width * 0.5f;

        SKRect wellRect = new(Bounds.Left - 3.0f, Bounds.Top - 8.0f, Bounds.Right + 3.0f, Bounds.Bottom + 6.0f);
        using (SKPaint wellPaint = new() { Color = KeyWellColor, IsAntialias = true })
        {
            canvas.DrawRoundRect(wellRect, slotRadius + 3.0f, slotRadius + 3.0f, wellPaint);
        }

        if (SpeedValue > 0 && latched && state.IsPowered)
        {
            SKPoint glowCenter = new(wellRect.MidX, wellRect.Top + 14.0f);
            using SKShader glowShader = SKShader.CreateRadialGradient(glowCenter, 20.0f, new[] { AmberGlowColor.WithAlpha(210), AmberGlowColor.WithAlpha(0) }, SKShaderTileMode.Clamp);
            using SKPaint glowPaint = new() { Shader = glowShader, IsAntialias = true };
            canvas.DrawCircle(glowCenter, 20.0f, glowPaint);
        }

        float sinkY = depth * 6.5f;
        float lipHeight = MathF.Max(1.5f, (1.0f - depth * 0.80f) * 8.0f);
        SKRect faceRect = new(Bounds.Left, Bounds.Top + sinkY, Bounds.Right, Bounds.Bottom - lipHeight + sinkY);
        float faceRadius = faceRect.Width * 0.5f;

        SKColor baseColor = BodyColor;
        if (IsHovered && !IsPressed)
        {
            baseColor = ShiftColor(baseColor, 16);
        }
        else if (depth > 0.0f)
        {
            baseColor = ShiftColor(baseColor, (int)(-12 * depth));
        }

        if (lipHeight > 1.8f)
        {
            SKRect lipRect = new(faceRect.Left, faceRect.Bottom - faceRadius, faceRect.Right, faceRect.Bottom + lipHeight);
            using SKPaint lipPaint = new() { Color = ShiftColor(baseColor, -24), IsAntialias = true };
            canvas.DrawRoundRect(lipRect, faceRadius, faceRadius, lipPaint);
        }

        using (SKShader faceShader = SKShader.CreateLinearGradient(new SKPoint(faceRect.Left, faceRect.Top), new SKPoint(faceRect.Left, faceRect.Bottom), new[] { ShiftColor(baseColor, 20), ShiftColor(baseColor, -12) }, SKShaderTileMode.Clamp))
        using (SKPaint facePaint = new() { Shader = faceShader, IsAntialias = true })
        {
            canvas.DrawRoundRect(faceRect, faceRadius, faceRadius, facePaint);
        }

        SKRect innerRim = new(faceRect.Left + 3.5f, faceRect.Top + 3.5f, faceRect.Right - 3.5f, faceRect.Bottom - 3.5f);
        SKColor rimColor = latched ? AccentColor.WithAlpha(180) : (IsHovered ? new SKColor(150, 155, 162, 160) : new SKColor(90, 94, 102, 110));
        using (SKPaint rimPaint = new() { Color = rimColor, Style = SKPaintStyle.Stroke, StrokeWidth = 1.1f, IsAntialias = true })
        {
            canvas.DrawRoundRect(innerRim, MathF.Max(2.0f, faceRadius - 3.5f), MathF.Max(2.0f, faceRadius - 3.5f), rimPaint);
        }

        RenderDotGripPattern(canvas, faceRect);

        SKColor iconColor = IconKind == NotaKeyIconKind.PlayDownBar ? new SKColor(216, 86, 86) : SymbolColor;
        DrawVectorIcon(canvas, IconKind, faceRect.MidX, faceRect.Top + faceRect.Height * 0.25f, 15.0f, iconColor);
    }

    private void RenderHorizontalBar(SKCanvas canvas, DeckRenderState state)
    {
        bool latched = IsLatched(state);
        float radius = Bounds.Height * 0.5f;
        float depth = IsPressed ? 1.0f : (latched ? 0.65f : 0.0f);
        float sinkOffset = depth * 2.0f;

        SKRect wellRect = new(Bounds.Left - 2.0f, Bounds.Top - 2.0f, Bounds.Right + 2.0f, Bounds.Bottom + 3.0f);
        using (SKPaint wellPaint = new() { Color = KeyWellColor, IsAntialias = true })
        {
            canvas.DrawRoundRect(wellRect, radius + 2.0f, radius + 2.0f, wellPaint);
        }

        SKRect faceRect = new(Bounds.Left, Bounds.Top + sinkOffset, Bounds.Right, Bounds.Bottom + sinkOffset);
        SKColor baseCol = BodyColor;
        if (IsHovered && !IsPressed)
        {
            baseCol = ShiftColor(baseCol, 16);
        }
        else if (depth > 0.0f)
        {
            baseCol = ShiftColor(baseCol, (int)(-10 * depth));
        }

        SKColor topCol = ShiftColor(baseCol, 16);
        SKColor botCol = ShiftColor(baseCol, -14);
        using (SKShader shader = SKShader.CreateLinearGradient(new SKPoint(faceRect.Left, faceRect.Top), new SKPoint(faceRect.Left, faceRect.Bottom), new[] { topCol, botCol }, SKShaderTileMode.Clamp))
        using (SKPaint paint = new() { Shader = shader, IsAntialias = true })
        {
            canvas.DrawRoundRect(faceRect, radius, radius, paint);
        }

        SKColor borderColor = latched ? AccentColor.WithAlpha(185) : (IsHovered ? new SKColor(165, 170, 178) : new SKColor(85, 90, 98));
        using (SKPaint borderPaint = new() { Color = borderColor, Style = SKPaintStyle.Stroke, StrokeWidth = latched ? 1.3f : 1.1f, IsAntialias = true })
        {
            canvas.DrawRoundRect(faceRect, radius, radius, borderPaint);
        }

        DrawVectorIcon(canvas, IconKind, faceRect.MidX, faceRect.MidY, 14.0f, SymbolColor);
    }

    private bool IsNotaKeyLatched(DeckRenderState state)
    {
        if (SpeedValue > 0 && SpeedState is not null)
        {
            return SpeedState.TapeSpeed == SpeedValue;
        }

        if (TransportState is not null && TransportState.SeekMode != DeckSeekMode.None)
        {
            if (Action == DeckButtonAction.Rewind)
            {
                return TransportState.SeekMode == DeckSeekMode.Rewind;
            }

            if (Action == DeckButtonAction.FastForward)
            {
                return TransportState.SeekMode == DeckSeekMode.FastForward;
            }

            return false;
        }

        return IsLatched(state);
    }

    private static void RenderDotGripPattern(SKCanvas canvas, SKRect faceRect)
    {
        float startY = faceRect.Top + faceRect.Height * 0.56f;
        float rowStep = 6.5f;
        float colOffset = 6.5f;

        using SKPaint darkDot = new() { Color = new SKColor(14, 15, 18), IsAntialias = true };
        using SKPaint lightDot = new() { Color = new SKColor(92, 96, 104, 110), IsAntialias = true };

        for (int row = 0; row < 4; row++)
        {
            float y = startY + row * rowStep;
            for (int col = -1; col <= 1; col += 2)
            {
                float x = faceRect.MidX + col * colOffset;
                canvas.DrawRoundRect(new SKRect(x - 3.5f, y - 1.2f, x + 3.5f, y + 1.2f), 1.0f, 1.0f, darkDot);
                canvas.DrawLine(x - 2.5f, y + 1.5f, x + 2.5f, y + 1.5f, lightDot);
            }
        }
    }

    private static void DrawVectorIcon(SKCanvas canvas, NotaKeyIconKind kind, float cx, float cy, float size, SKColor color)
    {
        using SKPaint strokePaint = new() { Color = color, Style = SKPaintStyle.Stroke, StrokeWidth = 1.6f, StrokeCap = SKStrokeCap.Round, StrokeJoin = SKStrokeJoin.Round, IsAntialias = true };

        switch (kind)
        {
            case NotaKeyIconKind.PlayDownBar:
                DrawDownTriangleOverBar(canvas, cx, cy, size, strokePaint);
                break;

            case NotaKeyIconKind.RewindArrows:
                DrawDoubleArrows(canvas, cx, cy, size, pointingRight: false, strokePaint);
                break;

            case NotaKeyIconKind.StopUpBar:
                DrawUpTriangleOverBar(canvas, cx, cy, size, strokePaint);
                break;

            case NotaKeyIconKind.FastForwardArrows:
                DrawDoubleArrows(canvas, cx, cy, size, pointingRight: true, strokePaint);
                break;

            case NotaKeyIconKind.PauseTarget:
                DrawPauseTarget(canvas, cx, cy, size, strokePaint);
                break;

            case NotaKeyIconKind.Speed9:
                DrawVectorDigit9(canvas, cx, cy, size * 0.72f, strokePaint);
                break;

            case NotaKeyIconKind.Speed19:
                DrawVectorDigit1(canvas, cx - size * 0.30f, cy, size * 0.68f, strokePaint);
                DrawVectorDigit9(canvas, cx + size * 0.22f, cy, size * 0.68f, strokePaint);
                break;

            case NotaKeyIconKind.HorizontalThreeSpoke:
                DrawThreeSpokeCircle(canvas, cx, cy, size * 0.52f, strokePaint);
                break;
        }
    }

    private static void DrawDownTriangleOverBar(SKCanvas canvas, float cx, float cy, float size, SKPaint paint)
    {
        float halfW = size * 0.36f;
        float topY = cy - size * 0.38f;
        float tipY = cy + size * 0.16f;
        float barY = cy + size * 0.38f;

        using SKPath path = new();
        path.MoveTo(cx - halfW, topY);
        path.LineTo(cx + halfW, topY);
        path.LineTo(cx, tipY);
        path.Close();
        canvas.DrawPath(path, paint);
        canvas.DrawLine(cx - size * 0.44f, barY, cx + size * 0.44f, barY, paint);
    }

    private static void DrawUpTriangleOverBar(SKCanvas canvas, float cx, float cy, float size, SKPaint paint)
    {
        float halfW = size * 0.36f;
        float tipY = cy - size * 0.38f;
        float baseY = cy + size * 0.14f;
        float barY = cy + size * 0.38f;

        using SKPath path = new();
        path.MoveTo(cx, tipY);
        path.LineTo(cx + halfW, baseY);
        path.LineTo(cx - halfW, baseY);
        path.Close();
        canvas.DrawPath(path, paint);
        canvas.DrawCircle(cx, (tipY + baseY) * 0.58f, 1.3f, paint);
        canvas.DrawLine(cx - size * 0.44f, barY, cx + size * 0.44f, barY, paint);
    }

    private static void DrawDoubleArrows(SKCanvas canvas, float cx, float cy, float size, bool pointingRight, SKPaint paint)
    {
        float halfH = size * 0.30f;
        float width = size * 0.44f;

        using SKPath path = new();
        if (pointingRight)
        {
            path.MoveTo(cx - width, cy - halfH);
            path.LineTo(cx, cy);
            path.LineTo(cx - width, cy + halfH);
            path.Close();

            path.MoveTo(cx, cy - halfH);
            path.LineTo(cx + width, cy);
            path.LineTo(cx, cy + halfH);
            path.Close();
        }
        else
        {
            path.MoveTo(cx - width, cy);
            path.LineTo(cx, cy - halfH);
            path.LineTo(cx, cy + halfH);
            path.Close();

            path.MoveTo(cx, cy);
            path.LineTo(cx + width, cy - halfH);
            path.LineTo(cx + width, cy + halfH);
            path.Close();
        }

        canvas.DrawPath(path, paint);
    }

    private static void DrawPauseTarget(SKCanvas canvas, float cx, float cy, float size, SKPaint paint)
    {
        float r = size * 0.44f;
        canvas.DrawCircle(cx, cy, r, paint);
        using SKPath pauseIcon = new();
        pauseIcon.MoveTo(cx - r, cy);
        pauseIcon.LineTo(cx - r * 0.5f, cy);
        pauseIcon.LineTo(cx, cy + r);

        pauseIcon.MoveTo(cx + r, cy);
        pauseIcon.LineTo(cx + r * 0.5f, cy);
        pauseIcon.LineTo(cx, cy + r);
        canvas.DrawPath(pauseIcon, paint);
    }

    private static void DrawVectorDigit1(SKCanvas canvas, float cx, float cy, float h, SKPaint paint)
    {
        float topY = cy - h * 0.5f;
        float botY = cy + h * 0.5f;
        canvas.DrawLine(cx - h * 0.22f, topY + h * 0.24f, cx + h * 0.08f, topY, paint);
        canvas.DrawLine(cx + h * 0.08f, topY, cx + h * 0.08f, botY, paint);
    }

    private static void DrawVectorDigit9(SKCanvas canvas, float cx, float cy, float h, SKPaint paint)
    {
        float r = h * 0.26f;
        float loopCy = cy - h * 0.22f;
        canvas.DrawCircle(cx, loopCy, r, paint);
        using SKPath stem = new();
        stem.MoveTo(cx + r, loopCy);
        stem.LineTo(cx + r, cy + h * 0.28f);
        stem.QuadTo(cx + r, cy + h * 0.52f, cx - r * 0.7f, cy + h * 0.48f);
        canvas.DrawPath(stem, paint);
    }

    private static void DrawThreeSpokeCircle(SKCanvas canvas, float cx, float cy, float radius, SKPaint paint)
    {
        canvas.DrawCircle(cx, cy, radius, paint);
        for (int i = 0; i < 3; i++)
        {
            float rad = (-90.0f + i * 120.0f) * (MathF.PI / 180.0f);
            canvas.DrawLine(cx, cy, cx + MathF.Cos(rad) * radius, cy + MathF.Sin(rad) * radius, paint);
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