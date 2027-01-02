using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Devices.Devices.Cassette.Vesna207.Widgets;

/// <summary>
/// Vesna-207 top-mounted cylindrical rotary knob viewed from the front with vertical knurling and rotating front index line.
/// </summary>
public class Vesna207TopKnobElement : DeckAdjustableBase
{
    private float _dragStartX;
    private float _dragStartY;
    private float _dragStartValue;
    private bool _hasStartValue;

    public float DragSensitivityPixels { get; init; } = 120.0f;
    public SKColor KnobColor { get; init; } = new SKColor(28, 30, 34);
    public SKColor RimColor { get; init; } = new SKColor(175, 180, 188);
    public SKColor PointerColor { get; init; } = new SKColor(236, 238, 242);

    /// <summary>
    /// Captures starting pointer coordinates for relative drag rotation.
    /// </summary>
    protected override void BeginDrag(SKPoint point)
    {
        _dragStartX = point.X;
        _dragStartY = point.Y;
        _hasStartValue = false;
    }

    /// <summary>
    /// Updates the knob value smoothly from horizontal or vertical drag motion.
    /// </summary>
    protected override void UpdateDrag(SKPoint point, DeckRenderState state)
    {
        if (!_hasStartValue)
        {
            _dragStartValue = GetNormalizedValue(state);
            _hasStartValue = true;
        }

        float delta = ((point.X - _dragStartX) + (_dragStartY - point.Y)) / MathF.Max(20.0f, DragSensitivityPixels);
        EmitValue(_dragStartValue + delta);
    }

    /// <summary>
    /// Renders the base collar, cylindrical body, vertical knurling ribs, top metallic rim, and rotating index marker.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        float value = GetNormalizedValue(state);
        float bodyLeft = Bounds.Left + 2.0f;
        float bodyRight = Bounds.Right - 2.0f;
        float bodyTop = Bounds.Top + 3.0f;
        float bodyBottom = Bounds.Bottom - 2.0f;
        float width = MathF.Max(8.0f, bodyRight - bodyLeft);
        float centerX = (bodyLeft + bodyRight) * 0.5f;

        // Subtle base collar where the knob shaft meets the upper deck
        SKRect collarRect = new(bodyLeft - 1.5f, bodyBottom - 3.5f, bodyRight + 1.5f, bodyBottom + 2.0f);
        using (SKPaint collarPaint = new() { Color = new SKColor(12, 13, 16, 180), IsAntialias = true })
        {
            canvas.DrawRoundRect(collarRect, 2.0f, 2.0f, collarPaint);
        }

        // Cylindrical barrel with horizontal lighting gradient
        SKRect barrelRect = new(bodyLeft, bodyTop, bodyRight, bodyBottom);
        SKColor baseColor = IsHovered || IsPressed ? ShiftColor(KnobColor, 14) : KnobColor;

        using (SKShader barrelShader = SKShader.CreateLinearGradient(new SKPoint(barrelRect.Left, barrelRect.Top), new SKPoint(barrelRect.Right, barrelRect.Top), new[] { ShiftColor(baseColor, -14), ShiftColor(baseColor, 22), ShiftColor(baseColor, 6), ShiftColor(baseColor, -16) }, new[] { 0.0f, 0.30f, 0.65f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint barrelPaint = new() { Shader = barrelShader, IsAntialias = true })
        {
            canvas.DrawRoundRect(barrelRect, 2.5f, 2.5f, barrelPaint);
        }

        // Vertical knurling flutes along the cylinder surface
        canvas.Save();
        using (SKRoundRect clip = new(barrelRect, 2.5f, 2.5f))
        {
            canvas.ClipRoundRect(clip);
        }

        using (SKPaint fluteDark = new() { Color = new SKColor(0, 0, 0, 95), StrokeWidth = 1.0f })
        using (SKPaint fluteLight = new() { Color = new SKColor(255, 255, 255, 22), StrokeWidth = 0.8f })
        {
            for (float x = barrelRect.Left + 3.0f; x < barrelRect.Right - 2.0f; x += 4.2f)
            {
                canvas.DrawLine(x, barrelRect.Top + 3.0f, x, barrelRect.Bottom - 1.0f, fluteDark);
                canvas.DrawLine(x + 1.1f, barrelRect.Top + 3.0f, x + 1.1f, barrelRect.Bottom - 1.0f, fluteLight);
            }
        }

        // Rotating front white index mark projecting onto the cylindrical face
        float angleRad = (-68.0f + value * 136.0f) * (MathF.PI / 180.0f);
        float markerX = centerX + MathF.Sin(angleRad) * (width * 0.44f);
        SKColor markerColor = IsPressed ? AccentColor : PointerColor;
        using (SKPaint markerPaint = new() { Color = markerColor, StrokeWidth = 1.9f, StrokeCap = SKStrokeCap.Round, IsAntialias = true })
        {
            canvas.DrawLine(markerX, barrelRect.Top + 2.5f, markerX, barrelRect.Top + MathF.Min(11.0f, barrelRect.Height * 0.52f), markerPaint);
        }

        canvas.Restore();

        // Top metallic beveled lip
        SKRect topCapRect = new(barrelRect.Left + 0.5f, barrelRect.Top - 1.5f, barrelRect.Right - 0.5f, barrelRect.Top + 4.5f);
        using (SKShader capShader = SKShader.CreateLinearGradient(new SKPoint(topCapRect.Left, topCapRect.Top), new SKPoint(topCapRect.Right, topCapRect.Top), new[] { ShiftColor(RimColor, -28), ShiftColor(RimColor, 26), ShiftColor(RimColor, -24) }, new[] { 0.0f, 0.38f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint capPaint = new() { Shader = capShader, IsAntialias = true })
        {
            canvas.DrawOval(topCapRect, capPaint);
        }

        SKRect innerTopRect = new(topCapRect.Left + 2.0f, topCapRect.Top + 0.8f, topCapRect.Right - 2.0f, topCapRect.Bottom - 0.8f);
        using (SKPaint innerTopPaint = new() { Color = ShiftColor(baseColor, -4), IsAntialias = true })
        {
            canvas.DrawOval(innerTopRect, innerTopPaint);
        }

        SKColor borderColor = IsPressed ? AccentColor : (IsHovered ? new SKColor(185, 190, 198) : new SKColor(70, 74, 80));
        using SKPaint borderPaint = new() { Color = borderColor, Style = SKPaintStyle.Stroke, StrokeWidth = IsPressed ? 1.3f : 0.85f, IsAntialias = true };
        canvas.DrawRoundRect(barrelRect, 2.5f, 2.5f, borderPaint);
    }

    private static SKColor ShiftColor(SKColor color, int delta)
    {
        byte r = (byte)Math.Clamp(color.Red + delta, 0, 255);
        byte g = (byte)Math.Clamp(color.Green + delta, 0, 255);
        byte b = (byte)Math.Clamp(color.Blue + delta, 0, 255);
        return new SKColor(r, g, b, color.Alpha);
    }
}