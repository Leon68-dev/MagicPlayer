using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Core;
using SkiaSharp;

namespace RetroPlayer.Elements.Rendering.Widgets;

/// <summary>
/// Mechanical tape transport key widget with physical depression and recessed key well.
/// </summary>
public class MechanicalKeyElement : DeckButtonBase
{
    public MechanicalKeyStyle Style { get; init; } = MechanicalKeyStyle.PianoRect;
    public float CornerRadius { get; init; } = 3.0f;
    public bool ShowRibs { get; init; } = true;
    public SKColor KeyWellColor { get; init; } = new SKColor(16, 18, 20);
    public SKColor ChamferHighlightColor { get; init; } = new SKColor(175, 180, 188);

    /// <summary>
    /// Renders the recessed key slot, 3D depressed key body, grip ribs, and symbol.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        float depth = GetPressDepth(state);
        bool latched = IsLatched(state);
        float radius = Style == MechanicalKeyStyle.PillRibbed ? MathF.Min(Bounds.Width, Bounds.Height) * 0.5f : CornerRadius;

        SKRect wellRect = new(Bounds.Left - 1.5f, Bounds.Top - 1.5f, Bounds.Right + 1.5f, Bounds.Bottom + 2.5f);
        using (SKPaint wellPaint = new() { Color = KeyWellColor, IsAntialias = true })
        {
            canvas.DrawRoundRect(wellRect, radius + 1.0f, radius + 1.0f, wellPaint);
        }

        float sinkY = depth * 3.5f;
        float lipHeight = MathF.Max(1.0f, (1.0f - depth * 0.75f) * 5.0f);
        SKRect faceRect = new(Bounds.Left, Bounds.Top + sinkY, Bounds.Right, Bounds.Bottom - lipHeight + sinkY);

        SKColor baseColor = BodyColor;
        if (IsHovered && !IsPressed)
        {
            baseColor = ShiftColor(baseColor, 16);
        }
        else if (depth > 0.0f)
        {
            baseColor = ShiftColor(baseColor, (int)(-18 * depth));
        }

        if (lipHeight > 1.2f)
        {
            SKRect lipRect = new(faceRect.Left, faceRect.Bottom - radius, faceRect.Right, faceRect.Bottom + lipHeight);
            using SKPaint lipPaint = new() { Color = ShiftColor(baseColor, -42), IsAntialias = true };
            canvas.DrawRoundRect(lipRect, radius, radius, lipPaint);
        }

        SKColor topColor = ShiftColor(baseColor, depth > 0.5f ? -4 : 24);
        SKColor bottomColor = ShiftColor(baseColor, depth > 0.5f ? 8 : -16);
        using (SKShader faceShader = SKShader.CreateLinearGradient(new SKPoint(faceRect.Left, faceRect.Top), new SKPoint(faceRect.Left, faceRect.Bottom), new[] { topColor, bottomColor }, SKShaderTileMode.Clamp))
        using (SKPaint facePaint = new() { Shader = faceShader, IsAntialias = true })
        {
            canvas.DrawRoundRect(faceRect, radius, radius, facePaint);
        }

        if (ShowRibs)
        {
            RenderGripRibs(canvas, faceRect);
        }

        SKColor edgeColor = latched ? AccentColor : (IsHovered ? ChamferHighlightColor : ShiftColor(baseColor, 34));
        using (SKPaint edgePaint = new() { Color = edgeColor, Style = SKPaintStyle.Stroke, StrokeWidth = latched ? 1.4f : 1.0f, IsAntialias = true })
        {
            canvas.DrawRoundRect(faceRect, radius, radius, edgePaint);
        }

        if (!string.IsNullOrWhiteSpace(Symbol))
        {
            SKColor symbolColor = latched ? AccentColor : SymbolColor;
            SKFont font = DeckFonts.GetSans(SymbolFontSize, true);
            DeckFonts.DrawCenteredText(canvas, Symbol, faceRect, font, symbolColor);
        }
    }

    private void RenderGripRibs(SKCanvas canvas, SKRect faceRect)
    {
        using SKPaint darkRib = new() { Color = new SKColor(0, 0, 0, 55), StrokeWidth = 1.0f, IsAntialias = false };
        using SKPaint lightRib = new() { Color = new SKColor(255, 255, 255, 32), StrokeWidth = 1.0f, IsAntialias = false };

        if (Style == MechanicalKeyStyle.PillRibbed)
        {
            float startX = faceRect.Left + 8.0f;
            float endX = faceRect.Right - 8.0f;
            float y = faceRect.Bottom - 6.0f;
            for (int i = 0; i < 3; i++)
            {
                float ribY = y - i * 3.0f;
                canvas.DrawLine(startX, ribY, endX, ribY, darkRib);
                canvas.DrawLine(startX, ribY + 1.0f, endX, ribY + 1.0f, lightRib);
            }
            return;
        }

        float insetX = MathF.Min(5.0f, faceRect.Width * 0.18f);
        float topRibY = faceRect.Top + 4.5f;
        for (int i = 0; i < 3; i++)
        {
            float ribY = topRibY + i * 2.5f;
            canvas.DrawLine(faceRect.Left + insetX, ribY, faceRect.Right - insetX, ribY, darkRib);
            canvas.DrawLine(faceRect.Left + insetX, ribY + 0.8f, faceRect.Right - insetX, ribY + 0.8f, lightRib);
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