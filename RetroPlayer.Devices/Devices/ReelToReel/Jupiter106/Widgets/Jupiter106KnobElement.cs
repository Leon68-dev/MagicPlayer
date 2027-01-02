using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Core;
using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Devices.Devices.ReelToReel.Jupiter106.Widgets;

/// <summary>
/// Scale numbering layout used around Jupiter MK-106S rotary knobs.
/// </summary>
public enum Jupiter106KnobScaleKind
{
    ZeroToTen,
    BalanceFiveZeroFive
}

/// <summary>
/// Jupiter MK-106S fluted rotary knob with blue-banded radial dial ring, white tick marks, and bright chamfer edge.
/// </summary>
public class Jupiter106KnobElement : KnobElement
{
    private float _dragStartY;
    private float _dragStartValue;
    private bool _hasStartValue;
    private float _passiveValue = 0.5f;

    public Jupiter106KnobScaleKind ScaleKind { get; init; } = Jupiter106KnobScaleKind.ZeroToTen;
    public SKColor BlueRingColor { get; init; } = new SKColor(34, 88, 152);
    public float ScaleFontSize { get; init; } = 9.0f;

    /// <summary>
    /// Captures the starting Y coordinate for smooth vertical dragging.
    /// </summary>
    protected override void BeginDrag(SKPoint point)
    {
        _dragStartY = point.Y;
        _hasStartValue = false;
    }

    /// <summary>
    /// Handles pointer press, supporting right-click reset for both active and decorative knobs.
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
    /// Updates the bound DSP parameter or the passive decorative angle during vertical drag.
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
    /// Renders the signature blue-ring graduation scale, drop shadow, fluted knob body, silver bevel, and pointer line.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        float value = Target == DeckControlTarget.None ? _passiveValue : GetNormalizedValue(state);
        float cx = Bounds.MidX;
        float cy = Bounds.MidY;
        float outerRadius = MathF.Min(Bounds.Width, Bounds.Height) * 0.5f;
        float knobRadius = ShowScale ? outerRadius * 0.48f : outerRadius * 0.80f;

        if (ShowScale)
        {
            RenderBlueBandedScale(canvas, cx, cy, knobRadius);
        }

        using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 155), MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 3.5f), IsAntialias = true })
        {
            canvas.DrawCircle(cx + 2.0f, cy + 4.5f, knobRadius + 1.5f, shadowPaint);
        }

        using (SKPaint baseFlange = new() { Color = new SKColor(18, 19, 22), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, knobRadius, baseFlange);
        }

        RenderFlutedRibs(canvas, cx, cy, knobRadius);

        float chromeR = knobRadius * 0.82f;
        using (SKShader chromeShader = SKShader.CreateLinearGradient(new SKPoint(cx - chromeR, cy - chromeR), new SKPoint(cx + chromeR, cy + chromeR), new[] { new SKColor(232, 236, 242), new SKColor(84, 88, 96), new SKColor(218, 222, 228) }, new[] { 0.0f, 0.52f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint chromePaint = new() { Shader = chromeShader, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, chromeR, chromePaint);
        }

        float capR = knobRadius * 0.72f;
        SKColor capTop = ShiftColor(KnobColor, IsHovered || IsPressed ? 24 : 12);
        SKColor capBot = ShiftColor(KnobColor, -12);
        using (SKShader capShader = SKShader.CreateLinearGradient(new SKPoint(cx, cy - capR), new SKPoint(cx, cy + capR), new[] { capTop, capBot }, SKShaderTileMode.Clamp))
        using (SKPaint capPaint = new() { Shader = capShader, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, capR, capPaint);
        }

        SKColor ringColor = IsPressed ? AccentColor : (IsHovered ? new SKColor(200, 205, 212) : new SKColor(52, 56, 62));
        using (SKPaint ringPaint = new() { Color = ringColor, Style = SKPaintStyle.Stroke, StrokeWidth = IsPressed ? 1.6f : 1.0f, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, knobRadius, ringPaint);
        }

        float angleRad = (135.0f + value * 270.0f) * (MathF.PI / 180.0f);
        float cos = MathF.Cos(angleRad);
        float sin = MathF.Sin(angleRad);
        float innerR = capR * 0.36f;
        float pointerOuterR = chromeR * 0.94f;

        using SKPaint pointerPaint = new() { Color = IsPressed ? AccentColor : PointerColor, StrokeWidth = 2.4f, StrokeCap = SKStrokeCap.Round, IsAntialias = true };
        canvas.DrawLine(cx + cos * innerR, cy + sin * innerR, cx + cos * pointerOuterR, cy + sin * pointerOuterR, pointerPaint);
    }

    private void RenderBlueBandedScale(SKCanvas canvas, float cx, float cy, float knobRadius)
    {
        float ringMidR = knobRadius + 6.5f;
        SKRect arcRect = new(cx - ringMidR, cy - ringMidR, cx + ringMidR, cy + ringMidR);

        using (SKPaint blueBand = new() { Color = BlueRingColor, Style = SKPaintStyle.Stroke, StrokeWidth = 8.5f, IsAntialias = true })
        {
            canvas.DrawArc(arcRect, 132.0f, 276.0f, false, blueBand);
        }

        SKFont numFont = DeckFonts.GetSans(ScaleFontSize, true);
        SKFontMetrics fm = numFont.Metrics;
        float textCenterYOffset = -(fm.Ascent + fm.Descent) * 0.5f;

        // 20 steps = 11 major numbered ticks + 10 minor halfway ticks
        for (int i = 0; i <= 20; i++)
        {
            float t = i / 20.0f;
            float deg = 135.0f + t * 270.0f;
            float rad = deg * (MathF.PI / 180.0f);
            float cos = MathF.Cos(rad);
            float sin = MathF.Sin(rad);
            bool isMajor = i % 2 == 0;

            float rIn = knobRadius + (isMajor ? 2.0f : 4.0f);
            float rOut = knobRadius + (isMajor ? 12.0f : 9.5f);

            using SKPaint tickPaint = new() { Color = ScaleColor, StrokeWidth = isMajor ? 1.8f : 1.0f, IsAntialias = true };
            canvas.DrawLine(cx + cos * rIn, cy + sin * rIn, cx + cos * rOut, cy + sin * rOut, tickPaint);

            if (!isMajor)
            {
                continue;
            }

            int majorIndex = i / 2;
            string label = ScaleKind == Jupiter106KnobScaleKind.ZeroToTen ? majorIndex.ToString() : Math.Abs(majorIndex - 5).ToString();
            float textR = knobRadius + 20.5f;
            DeckFonts.DrawText(canvas, label, cx + cos * textR, cy + sin * textR + textCenterYOffset, numFont, ScaleColor, SKTextAlign.Center);
        }

        if (ScaleKind == Jupiter106KnobScaleKind.BalanceFiveZeroFive)
        {
            SKFont chFont = DeckFonts.GetSans(MathF.Max(7.5f, ScaleFontSize - 1.0f), true);
            float sideOffset = knobRadius + 26.0f;
            float bottomY = cy + knobRadius + 22.0f;
            DeckFonts.DrawText(canvas, "ЛК", cx - sideOffset, bottomY, chFont, ScaleColor, SKTextAlign.Center);
            DeckFonts.DrawText(canvas, "ПК", cx + sideOffset, bottomY, chFont, ScaleColor, SKTextAlign.Center);
        }
    }

    private static void RenderFlutedRibs(SKCanvas canvas, float cx, float cy, float radius)
    {
        using SKPaint ribPaint = new() { Color = new SKColor(68, 72, 78, 165), StrokeWidth = 2.0f, IsAntialias = true };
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