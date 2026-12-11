using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Core;
using SkiaSharp;

namespace RetroPlayer.Elements.Rendering.Widgets;

/// <summary>
/// Versatile push button widget supporting rectangular, circular, and pill shapes.
/// </summary>
public class PushButtonElement : DeckButtonBase
{
    public ButtonShape Shape { get; init; } = ButtonShape.Rectangle;
    public float CornerRadius { get; init; } = 4.0f;
    public bool HasBezel { get; init; } = true;
    public SKColor BezelColor { get; init; } = new SKColor(24, 26, 30);
    public bool ShowActiveGlow { get; init; } = true;

    /// <summary>
    /// Performs accurate circular hit-testing for circular buttons and rectangular otherwise.
    /// </summary>
    public override bool HitTest(SKPoint point)
    {
        if (Shape != ButtonShape.Circle)
        {
            return base.HitTest(point);
        }

        float radius = MathF.Min(Bounds.Width, Bounds.Height) * 0.5f;
        float dx = point.X - Bounds.MidX;
        float dy = point.Y - Bounds.MidY;
        return dx * dx + dy * dy <= radius * radius;
    }

    /// <summary>
    /// Renders the button bezel, gradient cap, border highlight, and centered symbol.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        float depth = GetPressDepth(state);
        bool latched = IsLatched(state);
        float radius = ResolveRadius(Bounds);

        if (HasBezel)
        {
            SKRect bezelRect = new(Bounds.Left - 1.5f, Bounds.Top - 1.5f, Bounds.Right + 1.5f, Bounds.Bottom + 1.5f);
            using SKPaint bezelPaint = new() { Color = BezelColor, IsAntialias = true };
            DrawShape(canvas, bezelRect, radius + 1.5f, bezelPaint);
        }

        float sinkOffset = depth * 1.6f;
        SKRect capRect = new(Bounds.Left, Bounds.Top + sinkOffset, Bounds.Right, Bounds.Bottom + sinkOffset);

        SKColor baseColor = BodyColor;
        if (IsHovered && !IsPressed)
        {
            baseColor = ShiftColor(baseColor, 18);
        }
        else if (depth > 0.0f)
        {
            baseColor = ShiftColor(baseColor, (int)(-20 * depth));
        }

        SKColor topColor = ShiftColor(baseColor, depth > 0.5f ? -10 : 22);
        SKColor bottomColor = ShiftColor(baseColor, depth > 0.5f ? 8 : -22);

        using (SKShader shader = SKShader.CreateLinearGradient(new SKPoint(capRect.Left, capRect.Top), new SKPoint(capRect.Left, capRect.Bottom), new[] { topColor, bottomColor }, SKShaderTileMode.Clamp))
        using (SKPaint fillPaint = new() { Shader = shader, IsAntialias = true })
        {
            DrawShape(canvas, capRect, radius, fillPaint);
        }

        SKColor borderColor = latched && ShowActiveGlow ? AccentColor : (IsHovered ? new SKColor(175, 178, 185) : new SKColor(90, 94, 100));
        using (SKPaint borderPaint = new() { Color = borderColor, Style = SKPaintStyle.Stroke, StrokeWidth = latched ? 1.5f : 1.0f, IsAntialias = true })
        {
            DrawShape(canvas, capRect, radius, borderPaint);
        }

        if (!string.IsNullOrWhiteSpace(Symbol))
        {
            SKColor textColor = latched && ShowActiveGlow ? AccentColor : SymbolColor;
            SKFont font = DeckFonts.GetSans(SymbolFontSize, true);
            DeckFonts.DrawCenteredText(canvas, Symbol, capRect, font, textColor);
        }
    }

    private float ResolveRadius(SKRect rect) => Shape switch
    {
        ButtonShape.Circle => MathF.Min(rect.Width, rect.Height) * 0.5f,
        ButtonShape.Pill => MathF.Min(rect.Width, rect.Height) * 0.5f,
        _ => CornerRadius
    };

    private void DrawShape(SKCanvas canvas, SKRect rect, float radius, SKPaint paint)
    {
        if (Shape == ButtonShape.Circle)
        {
            float r = MathF.Min(rect.Width, rect.Height) * 0.5f;
            canvas.DrawCircle(rect.MidX, rect.MidY, r, paint);
            return;
        }

        canvas.DrawRoundRect(rect, radius, radius, paint);
    }

    private static SKColor ShiftColor(SKColor color, int delta)
    {
        byte r = (byte)Math.Clamp(color.Red + delta, 0, 255);
        byte g = (byte)Math.Clamp(color.Green + delta, 0, 255);
        byte b = (byte)Math.Clamp(color.Blue + delta, 0, 255);
        return new SKColor(r, g, b, color.Alpha);
    }
}