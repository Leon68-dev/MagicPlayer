using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Core;
using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Nota203.Widgets;

/// <summary>
/// Nota-203 rotary control knob with fluted skirt, thin metallic ring, and 1-3-5-7 graduation markings.
/// </summary>
public class NotaKnobElement : KnobElement
{
    private float _dragStartY;
    private float _dragStartValue;
    private bool _hasStartValue;
    private float _passiveValue = 0.5f;

    public bool ShowNumbers { get; init; } = true;
    public float ScaleFontSize { get; init; } = 10.5f;

    /// <summary>
    /// Initializes passive visual value on first drag start.
    /// </summary>
    protected override void BeginDrag(SKPoint point)
    {
        _dragStartY = point.Y;
        _hasStartValue = false;
    }

    /// <summary>
    /// Handles pointer press, supporting right-click reset for both active and passive knobs.
    /// </summary>
    public override bool OnPointerDown(SKPoint point, bool isRightButton)
    {
        if (Target == DeckControlTarget.None && HitTest(point))
        {
            if (isRightButton)
            {
                if (ResetOnRightClick)
                {
                    _passiveValue = DefaultValue;
                }
                return true;
            }

            IsPressed = true;
            BeginDrag(point);
            return true;
        }

        return base.OnPointerDown(point, isRightButton);
    }

    /// <summary>
    /// Updates either the bound DSP control value or the visual-only passive knob angle during vertical dragging.
    /// </summary>
    protected override void UpdateDrag(SKPoint point, DeckRenderState state)
    {
        if (!_hasStartValue)
        {
            _dragStartValue = Target == DeckControlTarget.None ? _passiveValue : GetNormalizedValue(state);
            _hasStartValue = true;
        }

        float delta = (_dragStartY - point.Y) / MathF.Max(20.0f, DragSensitivityPixels);
        float nextValue = Math.Clamp(_dragStartValue + delta, 0.0f, 1.0f);

        if (Target == DeckControlTarget.None)
        {
            _passiveValue = nextValue;
            return;
        }

        EmitValue(nextValue);
    }

    /// <summary>
    /// Renders the 1-3-5-7 radial scale, drop shadow, fluted skirt, metallic chamfer, dark cap, and pointer line.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        float value = Target == DeckControlTarget.None ? _passiveValue : GetNormalizedValue(state);
        float cx = Bounds.MidX;
        float cy = Bounds.MidY;
        float outerRadius = MathF.Min(Bounds.Width, Bounds.Height) * 0.5f;
        float knobRadius = ShowScale ? outerRadius * 0.62f : outerRadius * 0.84f;

        if (ShowScale)
        {
            RenderNotaScale(canvas, cx, cy, knobRadius + 4.0f, outerRadius);
        }

        using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 140), MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 3.2f), IsAntialias = true })
        {
            canvas.DrawCircle(cx + 2.0f, cy + 4.5f, knobRadius + 1.5f, shadowPaint);
        }

        // Outer fluted skirt
        using (SKPaint baseFlange = new() { Color = new SKColor(20, 22, 25), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, knobRadius, baseFlange);
        }

        RenderFlutedRibs(canvas, cx, cy, knobRadius);

        // Thin brushed silver rim around inner cap
        float chromeR = knobRadius * 0.80f;
        using (SKShader chromeShader = SKShader.CreateLinearGradient(new SKPoint(cx - chromeR, cy - chromeR), new SKPoint(cx + chromeR, cy + chromeR), new[] { new SKColor(218, 222, 228), new SKColor(98, 102, 110), new SKColor(208, 212, 218) }, new[] { 0.0f, 0.5f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint chromePaint = new() { Shader = chromeShader, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, chromeR, chromePaint);
        }

        // Recessed dark cap
        float capR = knobRadius * 0.72f;
        SKColor capTop = ShiftColor(KnobColor, IsHovered || IsPressed ? 22 : 12);
        SKColor capBot = ShiftColor(KnobColor, -14);
        using (SKShader capShader = SKShader.CreateLinearGradient(new SKPoint(cx, cy - capR), new SKPoint(cx, cy + capR), new[] { capTop, capBot }, SKShaderTileMode.Clamp))
        using (SKPaint capPaint = new() { Shader = capShader, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, capR, capPaint);
        }

        SKColor ringColor = IsPressed ? AccentColor : (IsHovered ? new SKColor(195, 200, 208) : new SKColor(62, 66, 72));
        using (SKPaint ringPaint = new() { Color = ringColor, Style = SKPaintStyle.Stroke, StrokeWidth = IsPressed ? 1.7f : 1.0f, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, knobRadius, ringPaint);
        }

        // Rotating white pointer line
        float angleRad = (135.0f + value * 270.0f) * (MathF.PI / 180.0f);
        float cos = MathF.Cos(angleRad);
        float sin = MathF.Sin(angleRad);
        float innerR = capR * 0.22f;
        float pointerOuterR = chromeR * 0.96f;

        using SKPaint pointerPaint = new() { Color = IsPressed ? AccentColor : PointerColor, StrokeWidth = 2.6f, StrokeCap = SKStrokeCap.Round, IsAntialias = true };
        canvas.DrawLine(cx + cos * innerR, cy + sin * innerR, cx + cos * pointerOuterR, cy + sin * pointerOuterR, pointerPaint);
    }

    private void RenderNotaScale(SKCanvas canvas, float cx, float cy, float innerRadius, float outerRadius)
    {
        // Arc and 7 graduation marks (1, dot, 3, dot, 5, dot, 7)
        float arcR = innerRadius + (outerRadius - innerRadius) * 0.22f;
        SKRect arcRect = new(cx - arcR, cy - arcR, cx + arcR, cy + arcR);
        using (SKPaint arcPaint = new() { Color = ScaleColor.WithAlpha(185), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true })
        {
            canvas.DrawArc(arcRect, 135.0f, 270.0f, false, arcPaint);
        }

        using SKPaint dotPaint = new() { Color = ScaleColor, IsAntialias = true };
        using SKPaint tickPaint = new() { Color = ScaleColor, StrokeWidth = 1.3f, IsAntialias = true };
        SKFont numFont = DeckFonts.GetSans(ScaleFontSize, true);
        SKFontMetrics metrics = numFont.Metrics;
        float textRadius = innerRadius + (outerRadius - innerRadius) * 0.72f;

        for (int i = 0; i <= 6; i++)
        {
            float t = i / 6.0f;
            float rad = (135.0f + t * 270.0f) * (MathF.PI / 180.0f);
            float cos = MathF.Cos(rad);
            float sin = MathF.Sin(rad);
            bool isNumbered = i % 2 == 0;

            if (isNumbered)
            {
                canvas.DrawLine(cx + cos * arcR, cy + sin * arcR, cx + cos * (arcR + 4.5f), cy + sin * (arcR + 4.5f), tickPaint);
                if (ShowNumbers)
                {
                    string mark = (i + 1).ToString();
                    float tx = cx + cos * textRadius;
                    float ty = cy + sin * textRadius - (metrics.Ascent + metrics.Descent) * 0.5f;
                    DeckFonts.DrawText(canvas, mark, tx, ty, numFont, ScaleColor, SKTextAlign.Center);
                }
            }
            else
            {
                canvas.DrawCircle(cx + cos * (arcR + 3.5f), cy + sin * (arcR + 3.5f), 1.6f, dotPaint);
            }
        }
    }

    private static void RenderFlutedRibs(SKCanvas canvas, float cx, float cy, float radius)
    {
        using SKPaint ribPaint = new() { Color = new SKColor(76, 80, 86, 170), StrokeWidth = 2.0f, IsAntialias = true };
        float rIn = radius * 0.80f;
        for (int i = 0; i < 20; i++)
        {
            float rad = i * (360.0f / 20.0f) * (MathF.PI / 180.0f);
            canvas.DrawLine(cx + MathF.Cos(rad) * rIn, cy + MathF.Sin(rad) * rIn, cx + MathF.Cos(rad) * radius, cy + MathF.Sin(rad) * radius, ribPaint);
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