using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Core;
using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Jupiter203.Widgets;

/// <summary>
/// Scale numbering layout used around Jupiter-203 rotary knobs.
/// </summary>
public enum JupiterKnobScaleKind
{
    ZeroToEight,
    SymmetricFourZeroFour
}

/// <summary>
/// Jupiter-203 fluted rotary knob with bright silver chamfer ring and stepped elbow bracket scale markings.
/// </summary>
public class JupiterKnobElement : KnobElement
{
    private float _dragStartY;
    private float _dragStartValue;
    private bool _hasStartValue;
    private float _passiveValue = 0.5f;

    public JupiterKnobScaleKind ScaleKind { get; init; } = JupiterKnobScaleKind.ZeroToEight;
    public float ScaleFontSize { get; init; } = 9.5f;

    /// <summary>
    /// Initializes passive visual value when constructed or dragged.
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
    /// Updates either the bound DSP parameter or the passive visual-only angle during vertical drag.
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
    /// Renders the stepped elbow scale markings, drop shadow, fluted skirt, silver bevel ring, inner cap, and pointer mark.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        float value = Target == DeckControlTarget.None ? _passiveValue : GetNormalizedValue(state);
        float cx = Bounds.MidX;
        float cy = Bounds.MidY;
        float outerRadius = MathF.Min(Bounds.Width, Bounds.Height) * 0.5f;
        float knobRadius = ShowScale ? outerRadius * 0.52f : outerRadius * 0.82f;

        if (ShowScale)
        {
            RenderSteppedBracketScale(canvas, cx, cy, knobRadius);
        }

        using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 155), MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 3.2f), IsAntialias = true })
        {
            canvas.DrawCircle(cx + 2.0f, cy + 4.5f, knobRadius + 1.5f, shadowPaint);
        }

        using (SKPaint baseFlange = new() { Color = new SKColor(18, 19, 22), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, knobRadius, baseFlange);
        }

        RenderFlutedRibs(canvas, cx, cy, knobRadius);

        float chromeR = knobRadius * 0.80f;
        using (SKShader chromeShader = SKShader.CreateLinearGradient(new SKPoint(cx - chromeR, cy - chromeR), new SKPoint(cx + chromeR, cy + chromeR), new[] { new SKColor(238, 242, 248), new SKColor(105, 110, 118), new SKColor(230, 234, 240) }, new[] { 0.0f, 0.52f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint chromePaint = new() { Shader = chromeShader, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, chromeR, chromePaint);
        }

        float capR = knobRadius * 0.69f;
        SKColor capTop = ShiftColor(KnobColor, IsHovered || IsPressed ? 24 : 14);
        SKColor capBot = ShiftColor(KnobColor, -12);
        using (SKShader capShader = SKShader.CreateLinearGradient(new SKPoint(cx, cy - capR), new SKPoint(cx, cy + capR), new[] { capTop, capBot }, SKShaderTileMode.Clamp))
        using (SKPaint capPaint = new() { Shader = capShader, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, capR, capPaint);
        }

        SKColor ringColor = IsPressed ? AccentColor : (IsHovered ? new SKColor(205, 210, 218) : new SKColor(58, 62, 68));
        using (SKPaint ringPaint = new() { Color = ringColor, Style = SKPaintStyle.Stroke, StrokeWidth = IsPressed ? 1.6f : 1.0f, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, knobRadius, ringPaint);
        }

        float angleRad = (135.0f + value * 270.0f) * (MathF.PI / 180.0f);
        float cos = MathF.Cos(angleRad);
        float sin = MathF.Sin(angleRad);
        float innerR = capR * 0.42f;
        float pointerOuterR = chromeR * 0.94f;

        using SKPaint pointerPaint = new() { Color = IsPressed ? AccentColor : PointerColor, StrokeWidth = 2.6f, StrokeCap = SKStrokeCap.Round, IsAntialias = true };
        canvas.DrawLine(cx + cos * innerR, cy + sin * innerR, cx + cos * pointerOuterR, cy + sin * pointerOuterR, pointerPaint);
    }

    private void RenderSteppedBracketScale(SKCanvas canvas, float cx, float cy, float knobRadius)
    {
        using SKPaint linePaint = new() { Color = ScaleColor, Style = SKPaintStyle.Stroke, StrokeWidth = 1.25f, StrokeCap = SKStrokeCap.Square, StrokeJoin = SKStrokeJoin.Miter, IsAntialias = true };
        SKFont numFont = DeckFonts.GetSans(ScaleFontSize, true);
        SKFontMetrics metrics = numFont.Metrics;
        float textVCenter = -(metrics.Ascent + metrics.Descent) * 0.5f;

        float rStart = knobRadius + 4.5f;
        float rElbow = knobRadius + 11.0f;
        float colOffset = knobRadius + 21.0f;

        for (int i = 0; i <= 8; i++)
        {
            float t = i / 8.0f;
            float deg = 135.0f + t * 270.0f;
            float rad = deg * (MathF.PI / 180.0f);
            float cos = MathF.Cos(rad);
            float sin = MathF.Sin(rad);

            string label = ScaleKind == JupiterKnobScaleKind.ZeroToEight ? i.ToString() : Math.Abs(i - 4).ToString();

            float x1 = cx + cos * rStart;
            float y1 = cy + sin * rStart;

            if (i == 4)
            {
                float topY = cy - knobRadius - 15.0f;
                canvas.DrawLine(cx, cy - rStart, cx, topY, linePaint);
                DeckFonts.DrawText(canvas, label, cx, topY - 4.0f, numFont, ScaleColor, SKTextAlign.Center);
                continue;
            }

            float ex = cx + cos * rElbow;
            float ey = cy + sin * rElbow;
            bool isLeft = i < 4;
            float endX = isLeft ? MathF.Min(ex - 4.0f, cx - colOffset) : MathF.Max(ex + 4.0f, cx + colOffset);

            canvas.DrawLine(x1, y1, ex, ey, linePaint);
            canvas.DrawLine(ex, ey, endX, ey, linePaint);

            float textX = isLeft ? endX - 3.5f : endX + 3.5f;
            SKTextAlign align = isLeft ? SKTextAlign.Right : SKTextAlign.Left;
            DeckFonts.DrawText(canvas, label, textX, ey + textVCenter, numFont, ScaleColor, align);
        }
    }

    private static void RenderFlutedRibs(SKCanvas canvas, float cx, float cy, float radius)
    {
        using SKPaint ribPaint = new() { Color = new SKColor(72, 76, 82, 165), StrokeWidth = 2.0f, IsAntialias = true };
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