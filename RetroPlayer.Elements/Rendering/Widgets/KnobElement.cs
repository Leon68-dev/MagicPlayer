using RetroPlayer.Elements.Models;
using SkiaSharp;

namespace RetroPlayer.Elements.Rendering.Widgets;

/// <summary>
/// Rotary knob control widget with radial graduation ticks and vertical-drag adjustment.
/// </summary>
public class KnobElement : DeckAdjustableBase
{
    private float _dragStartY;
    private float _dragStartValue;
    private bool _hasStartValue;

    public bool ShowScale { get; init; } = true;
    public int TickCount { get; init; } = 11;
    public float DragSensitivityPixels { get; init; } = 140.0f;
    public bool HasMetallicSkirt { get; init; } = true;

    public SKColor KnobColor { get; init; } = new SKColor(36, 38, 42);
    public SKColor SkirtColor { get; init; } = new SKColor(175, 180, 188);
    public SKColor PointerColor { get; init; } = new SKColor(240, 240, 240);

    /// <summary>
    /// Performs circular hit-testing around the knob center.
    /// </summary>
    public override bool HitTest(SKPoint point)
    {
        float radius = MathF.Min(Bounds.Width, Bounds.Height) * 0.5f;
        float dx = point.X - Bounds.MidX;
        float dy = point.Y - Bounds.MidY;
        return dx * dx + dy * dy <= radius * radius;
    }

    /// <summary>
    /// Captures the starting pointer Y coordinate for smooth relative dragging.
    /// </summary>
    protected override void BeginDrag(SKPoint point)
    {
        _dragStartY = point.Y;
        _hasStartValue = false;
    }

    /// <summary>
    /// Adjusts the normalized knob value smoothly based on vertical drag delta.
    /// </summary>
    protected override void UpdateDrag(SKPoint point, DeckRenderState state)
    {
        if (!_hasStartValue)
        {
            _dragStartValue = GetNormalizedValue(state);
            _hasStartValue = true;
        }

        float delta = (_dragStartY - point.Y) / MathF.Max(20.0f, DragSensitivityPixels);
        EmitValue(_dragStartValue + delta);
    }

    /// <summary>
    /// Renders the radial scale ticks, machined skirt, inner cap, and rotating pointer.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        float value = GetNormalizedValue(state);
        float cx = Bounds.MidX;
        float cy = Bounds.MidY;
        float outerRadius = MathF.Min(Bounds.Width, Bounds.Height) * 0.5f;
        float knobRadius = ShowScale ? outerRadius * 0.72f : outerRadius * 0.88f;

        if (ShowScale)
        {
            RenderRadialScale(canvas, cx, cy, knobRadius + 3.0f, outerRadius);
        }

        using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 115), IsAntialias = true })
        {
            canvas.DrawCircle(cx + 1.0f, cy + 2.5f, knobRadius, shadowPaint);
        }

        if (HasMetallicSkirt)
        {
            using SKShader skirtShader = SKShader.CreateLinearGradient(new SKPoint(cx, cy - knobRadius), new SKPoint(cx, cy + knobRadius), new[] { ShiftColor(SkirtColor, 26), ShiftColor(SkirtColor, -34) }, SKShaderTileMode.Clamp);
            using SKPaint skirtPaint = new() { Shader = skirtShader, IsAntialias = true };
            canvas.DrawCircle(cx, cy, knobRadius, skirtPaint);
        }

        float capRadius = HasMetallicSkirt ? knobRadius * 0.78f : knobRadius;
        SKColor capTop = ShiftColor(KnobColor, IsHovered || IsPressed ? 24 : 16);
        SKColor capBottom = ShiftColor(KnobColor, -18);
        using (SKShader capShader = SKShader.CreateLinearGradient(new SKPoint(cx, cy - capRadius), new SKPoint(cx, cy + capRadius), new[] { capTop, capBottom }, SKShaderTileMode.Clamp))
        using (SKPaint capPaint = new() { Shader = capShader, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, capRadius, capPaint);
        }

        SKColor ringColor = IsPressed ? AccentColor : (IsHovered ? new SKColor(180, 185, 192) : new SKColor(65, 68, 74));
        using (SKPaint ringPaint = new() { Color = ringColor, Style = SKPaintStyle.Stroke, StrokeWidth = IsPressed ? 1.5f : 1.0f, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, knobRadius, ringPaint);
        }

        float angleRad = (135.0f + value * 270.0f) * (MathF.PI / 180.0f);
        float cos = MathF.Cos(angleRad);
        float sin = MathF.Sin(angleRad);
        float innerR = capRadius * 0.25f;
        float outerR = capRadius * 0.86f;

        using SKPaint pointerPaint = new() { Color = IsPressed ? AccentColor : PointerColor, StrokeWidth = 2.2f, StrokeCap = SKStrokeCap.Round, IsAntialias = true };
        canvas.DrawLine(cx + cos * innerR, cy + sin * innerR, cx + cos * outerR, cy + sin * outerR, pointerPaint);
    }

    private void RenderRadialScale(SKCanvas canvas, float cx, float cy, float innerRadius, float outerRadius)
    {
        int steps = Math.Max(2, TickCount - 1);
        using SKPaint tickPaint = new() { Color = ScaleColor, StrokeWidth = 1.1f, IsAntialias = true };

        for (int i = 0; i <= steps; i++)
        {
            float t = (float)i / steps;
            float angleRad = (135.0f + t * 270.0f) * (MathF.PI / 180.0f);
            float cos = MathF.Cos(angleRad);
            float sin = MathF.Sin(angleRad);
            bool isMajor = i == 0 || i == steps || i * 2 == steps;
            float r2 = isMajor ? outerRadius : innerRadius + (outerRadius - innerRadius) * 0.6f;

            canvas.DrawLine(cx + cos * innerRadius, cy + sin * innerRadius, cx + cos * r2, cy + sin * r2, tickPaint);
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