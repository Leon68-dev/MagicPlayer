using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using SkiaSharp;

namespace RetroPlayer.Elements.Rendering.Widgets;

/// <summary>
/// Speaker grille widget supporting slotted metal plates, horizontal ribs, dot matrices, and circular housings.
/// </summary>
public class SpeakerGrilleElement : DeckElementBase
{
    public SpeakerGrilleStyle Style { get; init; } = SpeakerGrilleStyle.RoundedSlots;
    public bool IsCircular { get; init; }
    public int Columns { get; init; } = 3;
    public int Rows { get; init; } = 15;
    public bool HasPlate { get; init; } = true;
    public bool HasAcousticBacking { get; init; } = true;

    public SKColor PlateColor { get; init; } = new SKColor(186, 190, 196);
    public SKColor SlotColor { get; init; } = new SKColor(20, 22, 26);
    public SKColor BorderColor { get; init; } = new SKColor(92, 96, 104);

    /// <summary>
    /// Renders the speaker plate, optional speaker cone backing, and acoustic cutouts.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        if (HasPlate)
        {
            RenderPlate(canvas);
        }

        canvas.Save();
        ClipToHousing(canvas);

        switch (Style)
        {
            case SpeakerGrilleStyle.HorizontalRibs:
                RenderHorizontalRibs(canvas);
                break;

            case SpeakerGrilleStyle.DotMatrix:
                RenderDotMatrix(canvas);
                break;

            default:
                RenderRoundedSlots(canvas);
                break;
        }

        canvas.Restore();
    }

    private void RenderPlate(SKCanvas canvas)
    {
        SKColor top = ShiftColor(PlateColor, 16);
        SKColor bottom = ShiftColor(PlateColor, -18);

        using SKShader shader = SKShader.CreateLinearGradient(new SKPoint(Bounds.Left, Bounds.Top), new SKPoint(Bounds.Left, Bounds.Bottom), new[] { top, bottom }, SKShaderTileMode.Clamp);
        using SKPaint fillPaint = new() { Shader = shader, IsAntialias = true };
        using SKPaint borderPaint = new() { Color = BorderColor, Style = SKPaintStyle.Stroke, StrokeWidth = 1.1f, IsAntialias = true };

        if (IsCircular)
        {
            float r = MathF.Min(Bounds.Width, Bounds.Height) * 0.5f;
            canvas.DrawCircle(Bounds.MidX, Bounds.MidY, r, fillPaint);
            canvas.DrawCircle(Bounds.MidX, Bounds.MidY, r, borderPaint);
        }
        else
        {
            canvas.DrawRoundRect(Bounds, 4.0f, 4.0f, fillPaint);
            canvas.DrawRoundRect(Bounds, 4.0f, 4.0f, borderPaint);
        }
    }

    private void ClipToHousing(SKCanvas canvas)
    {
        if (IsCircular)
        {
            float r = MathF.Min(Bounds.Width, Bounds.Height) * 0.5f - 4.0f;
            using SKPath circlePath = new();
            circlePath.AddCircle(Bounds.MidX, Bounds.MidY, MathF.Max(2.0f, r));
            canvas.ClipPath(circlePath, antialias: true);
            return;
        }

        SKRect inner = new(Bounds.Left + 5.0f, Bounds.Top + 5.0f, Bounds.Right - 5.0f, Bounds.Bottom - 5.0f);
        canvas.ClipRect(inner);
    }

    private void RenderRoundedSlots(SKCanvas canvas)
    {
        int cols = Math.Max(1, Columns);
        int rows = Math.Max(1, Rows);

        float padX = 10.0f;
        float padY = 10.0f;
        float gapX = 7.0f;
        float gapY = 4.2f;

        float usableW = MathF.Max(10.0f, Bounds.Width - padX * 2.0f - gapX * (cols - 1));
        float usableH = MathF.Max(10.0f, Bounds.Height - padY * 2.0f - gapY * (rows - 1));
        float slotW = usableW / cols;
        float slotH = usableH / rows;
        float corner = MathF.Min(slotW, slotH) * 0.45f;

        using SKPaint slotPaint = new() { Color = SlotColor, IsAntialias = true };
        using SKPaint rimPaint = new() { Color = new SKColor(255, 255, 255, 65), Style = SKPaintStyle.Stroke, StrokeWidth = 0.7f, IsAntialias = true };

        float coneRadius = MathF.Min(Bounds.Width, Bounds.Height) * 0.36f;

        for (int r = 0; r < rows; r++)
        {
            float top = Bounds.Top + padY + r * (slotH + gapY);
            for (int c = 0; c < cols; c++)
            {
                float left = Bounds.Left + padX + c * (slotW + gapX);
                SKRect slotRect = new(left, top, left + slotW, top + slotH);

                if (HasAcousticBacking)
                {
                    float dx = slotRect.MidX - Bounds.MidX;
                    float dy = slotRect.MidY - Bounds.MidY;
                    bool overCone = dx * dx + dy * dy <= coneRadius * coneRadius;
                    slotPaint.Color = overCone ? ShiftColor(SlotColor, -6) : ShiftColor(SlotColor, 14);
                }

                canvas.DrawRoundRect(slotRect, corner, corner, slotPaint);
                canvas.DrawRoundRect(slotRect, corner, corner, rimPaint);
            }
        }
    }

    private void RenderHorizontalRibs(SKCanvas canvas)
    {
        int rows = Math.Max(3, Rows);
        float padX = 8.0f;
        float padY = 8.0f;
        float step = (Bounds.Height - padY * 2.0f) / rows;
        float slotH = MathF.Max(1.8f, step * 0.48f);

        using SKPaint slotPaint = new() { Color = SlotColor, IsAntialias = true };
        using SKPaint highlightPaint = new() { Color = new SKColor(255, 255, 255, 45), StrokeWidth = 0.8f };

        for (int r = 0; r < rows; r++)
        {
            float top = Bounds.Top + padY + r * step;
            SKRect bar = new(Bounds.Left + padX, top, Bounds.Right - padX, top + slotH);
            canvas.DrawRoundRect(bar, 1.5f, 1.5f, slotPaint);
            canvas.DrawLine(bar.Left, bar.Bottom + 0.6f, bar.Right, bar.Bottom + 0.6f, highlightPaint);
        }
    }

    private void RenderDotMatrix(SKCanvas canvas)
    {
        int cols = Math.Max(2, Columns);
        int rows = Math.Max(2, Rows);
        float pad = 8.0f;
        float stepX = (Bounds.Width - pad * 2.0f) / Math.Max(1, cols - 1);
        float stepY = (Bounds.Height - pad * 2.0f) / Math.Max(1, rows - 1);
        float radius = Math.Clamp(MathF.Min(stepX, stepY) * 0.28f, 1.2f, 3.8f);

        using SKPaint dotPaint = new() { Color = SlotColor, IsAntialias = true };
        for (int r = 0; r < rows; r++)
        {
            float y = Bounds.Top + pad + r * stepY;
            for (int c = 0; c < cols; c++)
            {
                float x = Bounds.Left + pad + c * stepX;
                canvas.DrawCircle(x, y, radius, dotPaint);
            }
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