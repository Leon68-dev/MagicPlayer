using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using RetroPlayer.Elements.Rendering.Core;
using SkiaSharp;

namespace RetroPlayer.Elements.Rendering.Widgets;

/// <summary>
/// Straight marking line drawn on a panel plate.
/// </summary>
public sealed record PanelLine(float X1, float Y1, float X2, float Y2, float StrokeWidth = 1.0f);

/// <summary>
/// Vintage grouping bracket with an optional centered caption that breaks the line cleanly.
/// </summary>
public sealed record PanelBracket(float X1, float X2, float Y, float TickHeight, string? Text = null, bool TickUp = true, float FontSize = 8.0f);

/// <summary>
/// Text caption placed on a panel plate.
/// </summary>
public sealed record PanelCaption(float X, float Y, string Text, float FontSize = 8.5f, bool Bold = true, SKTextAlign Align = SKTextAlign.Center);

/// <summary>
/// Decorative sub-panel plate widget with silkscreen captions, lines, and grouping brackets.
/// </summary>
public class PanelPlateElement : DeckElementBase
{
    public bool HasBackground { get; init; } = true;
    public bool HasBorder { get; init; } = true;
    public bool HasBrushedTexture { get; init; }
    public bool UseRelativeCoordinates { get; init; } = true;
    public float CornerRadius { get; init; } = 3.0f;

    public SKColor PlateColor { get; init; } = new SKColor(196, 200, 206);
    public SKColor BorderColor { get; init; } = new SKColor(86, 90, 98);
    public SKColor InkColor { get; init; } = new SKColor(28, 30, 34);

    public IReadOnlyList<PanelLine> Lines { get; init; } = Array.Empty<PanelLine>();
    public IReadOnlyList<PanelBracket> Brackets { get; init; } = Array.Empty<PanelBracket>();
    public IReadOnlyList<PanelCaption> Captions { get; init; } = Array.Empty<PanelCaption>();

    /// <summary>
    /// Renders the plate surface, borders, silkscreen lines, brackets, and captions.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        if (HasBackground)
        {
            using SKShader shader = SKShader.CreateLinearGradient(new SKPoint(Bounds.Left, Bounds.Top), new SKPoint(Bounds.Left, Bounds.Bottom), new[] { ShiftColor(PlateColor, 14), ShiftColor(PlateColor, -14) }, SKShaderTileMode.Clamp);
            using SKPaint bgPaint = new() { Shader = shader, IsAntialias = true };
            canvas.DrawRoundRect(Bounds, CornerRadius, CornerRadius, bgPaint);

            if (HasBrushedTexture)
            {
                RenderBrushedLines(canvas);
            }
        }

        if (HasBorder)
        {
            using SKPaint borderPaint = new() { Color = BorderColor, Style = SKPaintStyle.Stroke, StrokeWidth = 1.1f, IsAntialias = true };
            canvas.DrawRoundRect(Bounds, CornerRadius, CornerRadius, borderPaint);
        }

        float offsetX = UseRelativeCoordinates ? Bounds.Left : 0.0f;
        float offsetY = UseRelativeCoordinates ? Bounds.Top : 0.0f;

        using SKPaint inkPaint = new() { Color = InkColor, Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true };

        foreach (PanelLine line in Lines)
        {
            inkPaint.StrokeWidth = line.StrokeWidth;
            canvas.DrawLine(offsetX + line.X1, offsetY + line.Y1, offsetX + line.X2, offsetY + line.Y2, inkPaint);
        }

        inkPaint.StrokeWidth = 1.0f;
        foreach (PanelBracket bracket in Brackets)
        {
            RenderBracket(canvas, bracket, offsetX, offsetY, inkPaint);
        }

        foreach (PanelCaption caption in Captions)
        {
            SKFont font = DeckFonts.GetSans(caption.FontSize, caption.Bold);
            DeckFonts.DrawText(canvas, caption.Text, offsetX + caption.X, offsetY + caption.Y, font, InkColor, caption.Align);
        }
    }

    private void RenderBrushedLines(SKCanvas canvas)
    {
        canvas.Save();
        using SKRoundRect clip = new(Bounds, CornerRadius, CornerRadius);
        canvas.ClipRoundRect(clip);

        using SKPaint streak = new() { Color = new SKColor(255, 255, 255, 16), StrokeWidth = 1.0f };
        for (float y = Bounds.Top + 2.0f; y < Bounds.Bottom; y += 3.0f)
        {
            canvas.DrawLine(Bounds.Left, y, Bounds.Right, y, streak);
        }

        canvas.Restore();
    }

    private void RenderBracket(SKCanvas canvas, PanelBracket bracket, float offsetX, float offsetY, SKPaint inkPaint)
    {
        float x1 = offsetX + MathF.Min(bracket.X1, bracket.X2);
        float x2 = offsetX + MathF.Max(bracket.X1, bracket.X2);
        float y = offsetY + bracket.Y;
        float tickEndY = bracket.TickUp ? y - bracket.TickHeight : y + bracket.TickHeight;

        canvas.DrawLine(x1, y, x1, tickEndY, inkPaint);
        canvas.DrawLine(x2, y, x2, tickEndY, inkPaint);

        if (string.IsNullOrWhiteSpace(bracket.Text))
        {
            canvas.DrawLine(x1, y, x2, y, inkPaint);
            return;
        }

        SKFont font = DeckFonts.GetSans(bracket.FontSize, true);
        float textW = font.MeasureText(bracket.Text!);
        float midX = (x1 + x2) * 0.5f;
        float gapHalf = textW * 0.5f + 4.0f;

        if (midX - gapHalf > x1)
        {
            canvas.DrawLine(x1, y, midX - gapHalf, y, inkPaint);
        }

        if (midX + gapHalf < x2)
        {
            canvas.DrawLine(midX + gapHalf, y, x2, y, inkPaint);
        }

        SKFontMetrics metrics = font.Metrics;
        float baselineY = y - (metrics.Ascent + metrics.Descent) * 0.5f;
        DeckFonts.DrawText(canvas, bracket.Text!, midX, baselineY, font, InkColor, SKTextAlign.Center);
    }

    private static SKColor ShiftColor(SKColor color, int delta)
    {
        byte r = (byte)Math.Clamp(color.Red + delta, 0, 255);
        byte g = (byte)Math.Clamp(color.Green + delta, 0, 255);
        byte b = (byte)Math.Clamp(color.Blue + delta, 0, 255);
        return new SKColor(r, g, b, color.Alpha);
    }
}