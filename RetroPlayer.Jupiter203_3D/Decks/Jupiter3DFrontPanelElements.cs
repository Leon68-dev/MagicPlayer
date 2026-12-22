using RetroPlayer.Base.ViewModels;
using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using RetroPlayer.Elements.Rendering.Core;
using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Jupiter203_3D.Decks;

/// <summary>
/// Renders only the modular nearly-black front panel surface, seams, screws, and counter recess onto the front texture while 3D cabinet geometry handles wood, handle, and feet.
/// </summary>
public sealed class Jupiter3DFrontFaceElement : ChassisElement
{
    public float SideWoodWidth { get; init; } = 34.0f;
    public float TopWoodHeight { get; init; } = 30.0f;
    public float BottomWoodHeight { get; init; } = 32.0f;
    public float MiddleStripTopY { get; init; } = 608.0f;
    public float LowerStripTopY { get; init; } = 804.0f;

    public override bool HitTest(SKPoint point) => GetFrontPanelRect().Contains(point);

    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        SKRect faceRect = GetFrontPanelRect();
        RenderBlackFrontPanel(canvas, faceRect);
        RenderCornerScrews(canvas, faceRect);
        RenderCounterPocket(canvas, faceRect);
        RenderPanelSectionFrames(canvas, faceRect);
    }

    private SKRect GetFrontPanelRect() => new(Bounds.Left + SideWoodWidth, Bounds.Top + TopWoodHeight, Bounds.Right - SideWoodWidth, Bounds.Bottom - BottomWoodHeight);

    private void RenderBlackFrontPanel(SKCanvas canvas, SKRect faceRect)
    {
        using (SKShader bodyShader = SKShader.CreateLinearGradient(new SKPoint(faceRect.MidX, faceRect.Top), new SKPoint(faceRect.MidX, faceRect.Bottom), new[] { ShiftColor(BodyColor, 8), BodyColor, ShiftColor(BodyColor, -6) }, new[] { 0.0f, 0.50f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint bodyPaint = new() { Shader = bodyShader, IsAntialias = true })
        {
            canvas.DrawRect(faceRect, bodyPaint);
        }

        using (SKPaint darkLine = new() { Color = new SKColor(0, 0, 0, 16), StrokeWidth = 1.0f })
        using (SKPaint lightLine = new() { Color = new SKColor(255, 255, 255, 6), StrokeWidth = 1.0f })
        {
            for (float y = faceRect.Top + 2.0f; y < faceRect.Bottom; y += 3.0f)
            {
                canvas.DrawLine(faceRect.Left, y, faceRect.Right, y, ((int)y % 2 == 0) ? lightLine : darkLine);
            }
        }

        using SKPaint bevelLine = new() { Color = BevelColor, Style = SKPaintStyle.Stroke, StrokeWidth = 1.2f, IsAntialias = true };
        canvas.DrawRect(new SKRect(faceRect.Left + 2.0f, faceRect.Top + 2.0f, faceRect.Right - 2.0f, faceRect.Bottom - 2.0f), bevelLine);
    }

    private static void RenderCornerScrews(SKCanvas canvas, SKRect faceRect)
    {
        SKPoint[] screws = { new(faceRect.Left + 28.0f, faceRect.Top + 30.0f), new(faceRect.Right - 28.0f, faceRect.Top + 30.0f) };

        using SKPaint wellPaint = new() { Color = new SKColor(10, 11, 13), IsAntialias = true };
        using SKPaint headPaint = new() { Color = new SKColor(68, 72, 78), IsAntialias = true };
        using SKPaint slotPaint = new() { Color = new SKColor(14, 15, 18), StrokeWidth = 1.5f, IsAntialias = true };

        foreach (SKPoint p in screws)
        {
            canvas.DrawCircle(p, 7.0f, wellPaint);
            canvas.DrawCircle(p, 5.2f, headPaint);
            canvas.DrawLine(p.X - 3.2f, p.Y - 1.4f, p.X + 3.2f, p.Y + 1.4f, slotPaint);
        }
    }

    private static void RenderCounterPocket(SKCanvas canvas, SKRect faceRect)
    {
        SKRect pocket = new(faceRect.MidX - 78.0f, faceRect.Top + 20.0f, faceRect.MidX + 78.0f, faceRect.Top + 62.0f);
        using (SKPaint pocketFill = new() { Color = new SKColor(12, 13, 16), IsAntialias = true })
        {
            canvas.DrawRoundRect(pocket, 4.0f, 4.0f, pocketFill);
        }

        using SKPaint pocketRim = new() { Color = new SKColor(68, 72, 78, 135), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true };
        canvas.DrawRoundRect(pocket, 4.0f, 4.0f, pocketRim);
    }

    private void RenderPanelSectionFrames(SKCanvas canvas, SKRect faceRect)
    {
        using SKPaint groovePaint = new() { Color = new SKColor(8, 9, 11, 210), Style = SKPaintStyle.Stroke, StrokeWidth = 2.4f, IsAntialias = true };
        using SKPaint highlightPaint = new() { Color = new SKColor(82, 86, 94, 100), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true };

        canvas.DrawLine(faceRect.Left + 4.0f, MiddleStripTopY, faceRect.Right - 4.0f, MiddleStripTopY, groovePaint);
        canvas.DrawLine(faceRect.Left + 4.0f, MiddleStripTopY + 2.0f, faceRect.Right - 4.0f, MiddleStripTopY + 2.0f, highlightPaint);

        canvas.DrawLine(faceRect.Left + 4.0f, LowerStripTopY, faceRect.Right - 4.0f, LowerStripTopY, groovePaint);
        canvas.DrawLine(faceRect.Left + 4.0f, LowerStripTopY + 2.0f, faceRect.Right - 4.0f, LowerStripTopY + 2.0f, highlightPaint);

        SKRect midLeft = new(62.0f, 616.0f, 392.0f, 796.0f);
        SKRect midRight = new(728.0f, 616.0f, 1058.0f, 796.0f);
        DrawSubPanelPlate(canvas, midLeft, groovePaint, highlightPaint, isGlossy: false);
        DrawSubPanelPlate(canvas, midRight, groovePaint, highlightPaint, isGlossy: false);

        SKRect lowLeft = new(62.0f, 814.0f, 596.0f, 1094.0f);
        SKRect lowMid = new(604.0f, 814.0f, 718.0f, 1094.0f);
        SKRect lowRight = new(726.0f, 814.0f, 1058.0f, 1094.0f);

        DrawSubPanelPlate(canvas, lowLeft, groovePaint, highlightPaint, isGlossy: false);
        DrawSubPanelPlate(canvas, lowMid, groovePaint, highlightPaint, isGlossy: false);
        DrawSubPanelPlate(canvas, lowRight, groovePaint, highlightPaint, isGlossy: true);
    }

    private void DrawSubPanelPlate(SKCanvas canvas, SKRect rect, SKPaint groovePaint, SKPaint highlightPaint, bool isGlossy)
    {
        SKColor topCol = isGlossy ? ShiftColor(BodyColor, 14) : ShiftColor(BodyColor, 5);
        SKColor botCol = ShiftColor(BodyColor, -4);

        using (SKShader fillShader = SKShader.CreateLinearGradient(new SKPoint(rect.Left, rect.Top), new SKPoint(rect.Left, rect.Bottom), new[] { topCol, botCol }, SKShaderTileMode.Clamp))
        using (SKPaint fillPaint = new() { Shader = fillShader, IsAntialias = true })
        {
            canvas.DrawRoundRect(rect, 3.0f, 3.0f, fillPaint);
        }

        if (isGlossy)
        {
            using SKShader glareShader = SKShader.CreateLinearGradient(new SKPoint(rect.Left, rect.Top), new SKPoint(rect.Right, rect.Bottom), new[] { new SKColor(255, 255, 255, 16), new SKColor(255, 255, 255, 0), new SKColor(255, 255, 255, 8) }, new[] { 0.0f, 0.5f, 1.0f }, SKShaderTileMode.Clamp);
            using SKPaint glarePaint = new() { Shader = glareShader, IsAntialias = true };
            canvas.DrawRoundRect(rect, 3.0f, 3.0f, glarePaint);
        }

        canvas.DrawRoundRect(rect, 3.0f, 3.0f, groovePaint);
        canvas.DrawRoundRect(new SKRect(rect.Left + 1.5f, rect.Top + 1.5f, rect.Right - 1.5f, rect.Bottom - 1.5f), 2.5f, 2.5f, highlightPaint);
    }

    private static SKColor ShiftColor(SKColor color, int delta)
    {
        byte r = (byte)Math.Clamp(color.Red + delta, 0, 255);
        byte g = (byte)Math.Clamp(color.Green + delta, 0, 255);
        byte b = (byte)Math.Clamp(color.Blue + delta, 0, 255);
        return new SKColor(r, g, b, color.Alpha);
    }
}

/// <summary>
/// Logical reel interaction widget drawing only the recessed turntable pocket on the flat panel texture while 3D assemblies render the actual spools and tape.
/// </summary>
public sealed class Jupiter3DReelSlotElement : TranslucentReelElementBase
{
    private bool _hasMountedReel;

    public override bool HitTest(SKPoint point)
    {
        float reelRadius = MathF.Min(Bounds.Width, Bounds.Height) * 0.5f;
        float turntableR = MathF.Min(TurntableRadius, reelRadius * TurntableScaleRatio);
        float activeRadius = _hasMountedReel ? reelRadius : turntableR + 8.0f;
        float dx = point.X - Bounds.MidX;
        float dy = point.Y - Bounds.MidY;
        return dx * dx + dy * dy <= activeRadius * activeRadius;
    }

    public override bool OnPointerUp(SKPoint point, bool isRightButton)
    {
        if (IsPressed && CycleStyleOnClick && _hasMountedReel && ReelState is not null && !isRightButton && HitTest(point))
        {
            IsPressed = false;
            ReelState.CycleNext();
            return true;
        }

        return base.OnPointerUp(point, isRightButton);
    }

    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        _hasMountedReel = state.HasTrack;
        float reelRadius = MathF.Min(Bounds.Width, Bounds.Height) * 0.5f;
        float turntableR = MathF.Min(TurntableRadius, reelRadius * TurntableScaleRatio);
        RenderTurntable(canvas, Bounds.MidX, Bounds.MidY, turntableR, state.ReelAngle);
    }

    protected override void RenderTurntable(SKCanvas canvas, float cx, float cy, float turntableRadius, float angleDeg)
    {
        using (SKPaint pocketPaint = new() { Color = new SKColor(10, 11, 13), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, turntableRadius + 6.0f, pocketPaint);
        }

        using SKPaint pocketRim = new() { Color = new SKColor(58, 62, 68), Style = SKPaintStyle.Stroke, StrokeWidth = 1.4f, IsAntialias = true };
        canvas.DrawCircle(cx, cy, turntableRadius + 6.0f, pocketRim);
    }
}

/// <summary>
/// Jupiter-203 recessed rectangular analog VU meter with warm amber-red incandescent lamp glow and bright pivoting needle.
/// </summary>
public sealed class Jupiter3DVuMeterElement : VuMeterElement
{
    public SKColor PocketColor { get; init; } = new SKColor(12, 13, 15);

    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        float level = state.IsPowered ? Math.Clamp(state.GetIndicatorLevel(Source), 0.0f, 1.0f) : 0.0f;

        RenderPocketBezel(canvas);

        SKRect windowRect = new(Bounds.Left + 5.0f, Bounds.Top + 5.0f, Bounds.Right - 5.0f, Bounds.Bottom - 5.0f);
        if (windowRect.Width <= 12.0f || windowRect.Height <= 12.0f)
        {
            return;
        }

        canvas.Save();
        using (SKRoundRect clip = new(windowRect, 2.0f, 2.0f))
        {
            canvas.ClipRoundRect(clip);
        }

        RenderBacklitFace(canvas, windowRect, state.IsPowered);
        RenderArcScale(canvas, windowRect, state.IsPowered);
        RenderNeedle(canvas, windowRect, level, state.IsPowered);
        RenderGlassOverlay(canvas, windowRect);

        canvas.Restore();

        using SKPaint innerRim = new() { Color = new SKColor(68, 72, 78, 125), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true };
        canvas.DrawRoundRect(windowRect, 2.0f, 2.0f, innerRim);
    }

    private void RenderPocketBezel(SKCanvas canvas)
    {
        using (SKPaint pocketPaint = new() { Color = PocketColor, IsAntialias = true })
        {
            canvas.DrawRoundRect(Bounds, 4.0f, 4.0f, pocketPaint);
        }

        using SKPaint rimPaint = new() { Color = new SKColor(78, 82, 90, 145), Style = SKPaintStyle.Stroke, StrokeWidth = 1.2f, IsAntialias = true };
        canvas.DrawRoundRect(Bounds, 4.0f, 4.0f, rimPaint);
    }

    private static void RenderBacklitFace(SKCanvas canvas, SKRect rect, bool isPowered)
    {
        using (SKPaint darkBase = new() { Color = isPowered ? new SKColor(42, 18, 12) : new SKColor(26, 27, 30) })
        {
            canvas.DrawRect(rect, darkBase);
        }

        if (!isPowered)
        {
            return;
        }

        SKPoint lampCenter = new(rect.MidX, rect.Top + rect.Height * 0.44f);
        float glowRadius = rect.Width * 0.62f;
        using SKShader lampShader = SKShader.CreateRadialGradient(lampCenter, glowRadius, new[] { new SKColor(255, 190, 82, 235), new SKColor(225, 86, 26, 175), new SKColor(95, 22, 14, 90), new SKColor(34, 12, 10, 0) }, new[] { 0.0f, 0.36f, 0.72f, 1.0f }, SKShaderTileMode.Clamp);
        using SKPaint lampPaint = new() { Shader = lampShader };
        canvas.DrawRect(rect, lampPaint);
    }

    private static void RenderArcScale(SKCanvas canvas, SKRect rect, bool isPowered)
    {
        float pivotX = rect.MidX;
        float pivotY = rect.Bottom + rect.Height * 0.36f;
        float arcR = rect.Height * 0.94f;
        SKRect arcBounds = new(pivotX - arcR, pivotY - arcR, pivotX + arcR, pivotY + arcR);

        SKColor normalColor = isPowered ? new SKColor(252, 226, 182) : new SKColor(125, 128, 132);
        SKColor hotColor = isPowered ? new SKColor(242, 62, 42) : new SKColor(135, 72, 68);

        using (SKPaint normalArc = new() { Color = normalColor, Style = SKPaintStyle.Stroke, StrokeWidth = 1.5f, IsAntialias = true })
        {
            canvas.DrawArc(arcBounds, -128.0f, 54.0f, false, normalArc);
        }

        using (SKPaint hotArc = new() { Color = hotColor, Style = SKPaintStyle.Stroke, StrokeWidth = 2.8f, IsAntialias = true })
        {
            canvas.DrawArc(arcBounds, -74.0f, 22.0f, false, hotArc);
        }

        string[] marks = { "20", "10", "5", "0", "3" };
        float[] markTs = { 0.08f, 0.28f, 0.48f, 0.71f, 0.94f };
        SKFont numFont = DeckFonts.GetSans(7.5f, true);

        for (int i = 0; i <= 8; i++)
        {
            float t = i / 8.0f;
            float deg = -128.0f + t * 76.0f;
            float rad = deg * (MathF.PI / 180.0f);
            float cos = MathF.Cos(rad);
            float sin = MathF.Sin(rad);
            bool isHot = t >= 0.71f;
            float rIn = arcR - (i % 2 == 0 ? 5.5f : 3.5f);
            float rOut = arcR + 1.5f;

            using SKPaint tickPaint = new() { Color = isHot ? hotColor : normalColor, StrokeWidth = i % 2 == 0 ? 1.2f : 0.9f, IsAntialias = true };
            canvas.DrawLine(pivotX + cos * rIn, pivotY + sin * rIn, pivotX + cos * rOut, pivotY + sin * rOut, tickPaint);
        }

        for (int i = 0; i < marks.Length; i++)
        {
            float deg = -128.0f + markTs[i] * 76.0f;
            float rad = deg * (MathF.PI / 180.0f);
            float textR = arcR + 9.0f;
            SKColor col = markTs[i] >= 0.71f ? hotColor : normalColor;
            DeckFonts.DrawText(canvas, marks[i], pivotX + MathF.Cos(rad) * textR, pivotY + MathF.Sin(rad) * textR + 2.0f, numFont, col, SKTextAlign.Center);
        }

        SKFont dbFont = DeckFonts.GetSans(7.5f, true);
        DeckFonts.DrawText(canvas, "дБ", rect.MidX, rect.Bottom - rect.Height * 0.16f, dbFont, normalColor, SKTextAlign.Center);
    }

    private static void RenderNeedle(SKCanvas canvas, SKRect rect, float level, bool isPowered)
    {
        float pivotX = rect.MidX;
        float pivotY = rect.Bottom + rect.Height * 0.36f;
        float needleLen = rect.Height * 1.18f;
        float angleDeg = -90.0f + (-38.0f + level * 76.0f);
        float rad = angleDeg * (MathF.PI / 180.0f);
        float tipX = pivotX + MathF.Cos(rad) * needleLen;
        float tipY = pivotY + MathF.Sin(rad) * needleLen;

        using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 85), StrokeWidth = 2.0f, IsAntialias = true })
        {
            canvas.DrawLine(pivotX + 1.5f, pivotY, tipX + 1.5f, tipY + 1.0f, shadowPaint);
        }

        SKColor needleColor = isPowered ? new SKColor(246, 240, 232) : new SKColor(156, 160, 166);
        using SKPaint needlePaint = new() { Color = needleColor, StrokeWidth = 1.6f, StrokeCap = SKStrokeCap.Round, IsAntialias = true };
        canvas.DrawLine(pivotX, pivotY, tipX, tipY, needlePaint);
    }

    private static void RenderGlassOverlay(SKCanvas canvas, SKRect rect)
    {
        using (SKPaint innerShadow = new() { Color = new SKColor(0, 0, 0, 95), Style = SKPaintStyle.Stroke, StrokeWidth = 3.5f })
        {
            canvas.DrawRect(rect, innerShadow);
        }

        using SKShader glareShader = SKShader.CreateLinearGradient(new SKPoint(rect.Left, rect.Top), new SKPoint(rect.Right, rect.Top + rect.Height * 0.45f), new[] { new SKColor(255, 255, 255, 42), new SKColor(255, 255, 255, 0) }, SKShaderTileMode.Clamp);
        using SKPaint glarePaint = new() { Shader = glareShader };
        canvas.DrawRect(new SKRect(rect.Left, rect.Top, rect.Right, rect.Top + rect.Height * 0.45f), glarePaint);
    }
}

/// <summary>
/// Scale numbering layout used around Jupiter-203 rotary knobs.
/// </summary>
public enum Jupiter3DKnobScaleKind
{
    ZeroToEight,
    SymmetricFourZeroFour
}

/// <summary>
/// Logical knob element rendering only the stepped bracket scale on the flat panel texture while driving a 3D fluted knob mesh.
/// </summary>
public sealed class Jupiter3DKnobElement : KnobElement
{
    private float _dragStartY;
    private float _dragStartValue;
    private bool _hasStartValue;
    private float _passiveValue = 0.5f;

    public Jupiter3DKnobScaleKind ScaleKind { get; init; } = Jupiter3DKnobScaleKind.ZeroToEight;
    public float ScaleFontSize { get; init; } = 9.5f;

    public float GetDisplayValue(DeckRenderState state) => Target == DeckControlTarget.None ? _passiveValue : GetNormalizedValue(state);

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

    protected override void BeginDrag(SKPoint point)
    {
        _dragStartY = point.Y;
        _hasStartValue = false;
    }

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

    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        float cx = Bounds.MidX;
        float cy = Bounds.MidY;
        float outerRadius = MathF.Min(Bounds.Width, Bounds.Height) * 0.5f;
        float knobRadius = ShowScale ? outerRadius * 0.52f : outerRadius * 0.82f;

        if (ShowScale)
        {
            RenderSteppedBracketScale(canvas, cx, cy, knobRadius);
        }

        using SKPaint recessPaint = new() { Color = new SKColor(10, 11, 13), IsAntialias = true };
        canvas.DrawCircle(cx, cy, knobRadius + 2.0f, recessPaint);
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

            string label = ScaleKind == Jupiter3DKnobScaleKind.ZeroToEight ? i.ToString() : Math.Abs(i - 4).ToString();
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
}

/// <summary>
/// Operating role for Jupiter-203 middle-strip rotary selectors.
/// </summary>
public enum Jupiter3DSelectorRole
{
    ModeDial,
    TransportControl
}

/// <summary>
/// Logical rotary selector element drawing only silkscreen labels and recessed well on the front texture while exposing angle and plunge depth to the 3D scene.
/// </summary>
public sealed class Jupiter3DSelectorSwitchElement : DeckElementBase, IActionDeckElement
{
    private DeckButtonAction _pendingAction = DeckButtonAction.None;

    public override bool IsInteractive => true;

    public Jupiter3DSelectorRole Role { get; init; } = Jupiter3DSelectorRole.TransportControl;
    public DeckButtonAction Action { get; init; } = DeckButtonAction.PlayPause;
    public Jupiter3DModeDialState? ModeDialState { get; init; }
    public Jupiter3DTransportState? TransportState { get; init; }
    public SKColor InkColor { get; init; } = new SKColor(232, 234, 238);

    public event Action<DeckButtonAction, bool>? ActionTriggered;

    public SKPoint GetDialCenter() => Role == Jupiter3DSelectorRole.ModeDial ? new SKPoint(Bounds.MidX, Bounds.MidY + 8.0f) : new SKPoint(Bounds.MidX - 8.0f, Bounds.MidY + 12.0f);

    public float GetDialRadius() => MathF.Min(Bounds.Width, Bounds.Height) * 0.28f;

    public float GetAngleDegrees(DeckRenderState state)
    {
        if (Role == Jupiter3DSelectorRole.ModeDial)
        {
            Jupiter3DModeDialPosition pos = ModeDialState?.Position ?? Jupiter3DModeDialPosition.Speed19;
            return pos switch
            {
                Jupiter3DModeDialPosition.Off => 0.0f,
                Jupiter3DModeDialPosition.Speed19 => -90.0f,
                Jupiter3DModeDialPosition.Amplifier => 90.0f,
                _ => 180.0f
            };
        }

        if (TransportState is not null)
        {
            if (TransportState.SeekMode == DeckSeekMode.Rewind)
            {
                return -52.0f;
            }

            if (TransportState.SeekMode == DeckSeekMode.FastForward)
            {
                return 52.0f;
            }
        }

        return state.Status switch
        {
            PlaybackStatus.Playing => 52.0f,
            PlaybackStatus.Paused => 52.0f,
            _ => 0.0f
        };
    }

    public bool IsPushedIn(DeckRenderState state) => Role == Jupiter3DSelectorRole.TransportControl && (TransportState?.SeekMode ?? DeckSeekMode.None) == DeckSeekMode.None && (state.Status == PlaybackStatus.Playing || state.Status == PlaybackStatus.Paused);

    public override bool OnPointerDown(SKPoint point, bool isRightButton)
    {
        if (!HitTest(point))
        {
            return false;
        }

        IsPressed = true;
        _pendingAction = ResolveTransportZoneAction(point);
        return true;
    }

    public override bool OnPointerUp(SKPoint point, bool isRightButton)
    {
        if (!IsPressed)
        {
            return false;
        }

        IsPressed = false;
        if (!HitTest(point))
        {
            return true;
        }

        if (Role == Jupiter3DSelectorRole.ModeDial && ModeDialState is not null)
        {
            ApplyModeDialClick(point);
            return true;
        }

        DeckButtonAction actionToFire = _pendingAction != DeckButtonAction.None ? _pendingAction : Action;
        if (actionToFire != DeckButtonAction.None)
        {
            ActionTriggered?.Invoke(actionToFire, isRightButton);
        }

        return true;
    }

    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        SKPoint center = GetDialCenter();
        float radius = GetDialRadius();

        if (Role == Jupiter3DSelectorRole.ModeDial)
        {
            RenderModeDialLabels(canvas, center, radius);
        }
        else
        {
            RenderTransportLabels(canvas, center, radius);
        }

        using SKPaint wellPaint = new() { Color = new SKColor(10, 11, 13), IsAntialias = true };
        canvas.DrawCircle(center, radius + 5.0f, wellPaint);
    }

    private void ApplyModeDialClick(SKPoint point)
    {
        if (ModeDialState is null)
        {
            return;
        }

        SKPoint center = GetDialCenter();
        float dx = point.X - center.X;
        float dy = point.Y - center.Y;
        float distSq = dx * dx + dy * dy;

        Jupiter3DModeDialPosition nextPosition;
        if (distSq <= 24.0f * 24.0f)
        {
            nextPosition = ModeDialState.Position switch
            {
                Jupiter3DModeDialPosition.Off => Jupiter3DModeDialPosition.Speed19,
                Jupiter3DModeDialPosition.Speed19 => Jupiter3DModeDialPosition.Speed9,
                Jupiter3DModeDialPosition.Speed9 => Jupiter3DModeDialPosition.Amplifier,
                _ => Jupiter3DModeDialPosition.Off
            };
        }
        else if (MathF.Abs(dy) >= MathF.Abs(dx))
        {
            nextPosition = dy < 0.0f ? Jupiter3DModeDialPosition.Off : Jupiter3DModeDialPosition.Speed9;
        }
        else
        {
            nextPosition = dx < 0.0f ? Jupiter3DModeDialPosition.Speed19 : Jupiter3DModeDialPosition.Amplifier;
        }

        ModeDialState.SelectPosition(nextPosition);
    }

    private DeckButtonAction ResolveTransportZoneAction(SKPoint point)
    {
        if (Role == Jupiter3DSelectorRole.ModeDial)
        {
            return DeckButtonAction.None;
        }

        SKPoint center = GetDialCenter();
        float dx = point.X - center.X;
        float dy = point.Y - center.Y;
        float distSq = dx * dx + dy * dy;

        if (distSq <= 22.0f * 22.0f)
        {
            return DeckButtonAction.PlayPause;
        }

        if (dx < -22.0f && dy < 24.0f)
        {
            return DeckButtonAction.Rewind;
        }

        if (MathF.Abs(dx) <= 28.0f && dy < 0.0f)
        {
            return DeckButtonAction.Stop;
        }

        if (dx > 22.0f)
        {
            return dy < -34.0f ? DeckButtonAction.FastForward : DeckButtonAction.Play;
        }

        return DeckButtonAction.PlayPause;
    }

    private void RenderModeDialLabels(SKCanvas canvas, SKPoint center, float radius)
    {
        SKFont labelFont = DeckFonts.GetSans(11.5f, true);
        SKFontMetrics nm = labelFont.Metrics;
        float vOffset = -(nm.Ascent + nm.Descent) * 0.5f;

        DeckFonts.DrawText(canvas, "ВЫКЛ", center.X, center.Y - radius - 18.0f, labelFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "19", center.X - radius - 22.0f, center.Y + vOffset, labelFont, InkColor, SKTextAlign.Right);
        DeckFonts.DrawText(canvas, "9", center.X, center.Y + radius + 24.0f, labelFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "У", center.X + radius + 22.0f, center.Y + vOffset, labelFont, InkColor, SKTextAlign.Left);
    }

    private void RenderTransportLabels(SKCanvas canvas, SKPoint center, float radius)
    {
        SKFont labelFont = DeckFonts.GetSans(11.0f, true);
        DeckFonts.DrawText(canvas, "СТОП", center.X, center.Y - radius - 22.0f, labelFont, InkColor, SKTextAlign.Center);
        DrawDoubleArrowsVector(canvas, center.X - radius - 28.0f, center.Y - radius - 4.0f, 15.0f, pointingRight: false, InkColor);
        DrawDoubleArrowsVector(canvas, center.X + radius + 30.0f, center.Y - radius - 4.0f, 15.0f, pointingRight: true, InkColor);
        DeckFonts.DrawText(canvas, "ПУСК", center.X + radius + 34.0f, center.Y - radius + 34.0f, labelFont, InkColor, SKTextAlign.Center);
    }

    private static void DrawDoubleArrowsVector(SKCanvas canvas, float cx, float cy, float size, bool pointingRight, SKColor color)
    {
        float halfH = size * 0.32f;
        float w = size * 0.44f;
        using SKPaint fillPaint = new() { Color = color, Style = SKPaintStyle.Fill, IsAntialias = true };
        using SKPath path = new();

        if (pointingRight)
        {
            path.MoveTo(cx - w, cy - halfH);
            path.LineTo(cx, cy);
            path.LineTo(cx - w, cy + halfH);
            path.Close();

            path.MoveTo(cx, cy - halfH);
            path.LineTo(cx + w, cy);
            path.LineTo(cx, cy + halfH);
            path.Close();
        }
        else
        {
            path.MoveTo(cx - w, cy);
            path.LineTo(cx, cy - halfH);
            path.LineTo(cx, cy + halfH);
            path.Close();

            path.MoveTo(cx, cy);
            path.LineTo(cx + w, cy - halfH);
            path.LineTo(cx + w, cy + halfH);
            path.Close();
        }

        canvas.DrawPath(path, fillPaint);
    }
}

/// <summary>
/// Physical button style for Jupiter-203 controls.
/// </summary>
public enum Jupiter3DButtonStyle
{
    SilverPin,
    RecordKey
}

/// <summary>
/// Logical push button drawing only its recessed chassis pocket onto the front texture while exposing press/latch depth to the 3D control meshes.
/// </summary>
public sealed class Jupiter3DPushButtonElement : DeckElementBase, IActionDeckElement
{
    public override bool IsInteractive => true;

    public Jupiter3DButtonStyle ButtonStyle { get; init; } = Jupiter3DButtonStyle.SilverPin;
    public DeckButtonAction Action { get; init; } = DeckButtonAction.None;
    public Jupiter3DTrackSwitchState? TrackState { get; init; }
    public Jupiter3DTrackButtonMode? TrackMode { get; init; }
    public Jupiter3DDecorativeButtonsState? DecorativeState { get; init; }
    public bool IsAutostopButton { get; init; }
    public bool IsRecordButton { get; init; }

    public event Action<DeckButtonAction, bool>? ActionTriggered;

    public float GetNormalizedDepth(DeckRenderState state) => IsPressed ? 1.0f : (IsButtonLatched(state) ? 0.65f : 0.0f);

    public bool IsButtonLatched(DeckRenderState state)
    {
        if (TrackState is not null && TrackMode is not null)
        {
            return TrackState.SelectedMode == TrackMode.Value;
        }

        if (DecorativeState is not null)
        {
            if (IsAutostopButton)
            {
                return DecorativeState.IsAutostopLatched;
            }

            if (IsRecordButton)
            {
                return DecorativeState.IsRecordLatched;
            }
        }

        return state.IsActionActive(Action);
    }

    public override bool HitTest(SKPoint point)
    {
        if (ButtonStyle == Jupiter3DButtonStyle.RecordKey)
        {
            return Bounds.Contains(point);
        }

        float radius = MathF.Min(Bounds.Width, Bounds.Height) * 0.5f + 4.0f;
        float dx = point.X - Bounds.MidX;
        float dy = point.Y - Bounds.MidY;
        return dx * dx + dy * dy <= radius * radius;
    }

    public override bool OnPointerDown(SKPoint point, bool isRightButton)
    {
        if (!HitTest(point))
        {
            return false;
        }

        IsPressed = true;
        return true;
    }

    public override bool OnPointerUp(SKPoint point, bool isRightButton)
    {
        if (!IsPressed)
        {
            return false;
        }

        IsPressed = false;
        if (!HitTest(point))
        {
            return true;
        }

        if (TrackState is not null && TrackMode is not null)
        {
            if (TrackState.SelectedMode != TrackMode.Value)
            {
                TrackState.SelectedMode = TrackMode.Value;
                DeckButtonAction trackAction = TrackMode.Value == Jupiter3DTrackButtonMode.Stereo ? DeckButtonAction.SetStereo : DeckButtonAction.SetMono;
                ActionTriggered?.Invoke(trackAction, isRightButton);
            }
            return true;
        }

        if (DecorativeState is not null)
        {
            if (IsAutostopButton)
            {
                DecorativeState.IsAutostopLatched = !DecorativeState.IsAutostopLatched;
                return true;
            }

            if (IsRecordButton)
            {
                DecorativeState.IsRecordLatched = !DecorativeState.IsRecordLatched;
                return true;
            }
        }

        if (Action != DeckButtonAction.None)
        {
            ActionTriggered?.Invoke(Action, isRightButton);
        }

        return true;
    }

    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        if (ButtonStyle == Jupiter3DButtonStyle.RecordKey)
        {
            SKRect wellRect = new(Bounds.Left - 3.0f, Bounds.Top - 3.0f, Bounds.Right + 3.0f, Bounds.Bottom + 4.0f);
            using (SKPaint wellPaint = new() { Color = new SKColor(10, 11, 13), IsAntialias = true })
            {
                canvas.DrawRoundRect(wellRect, 4.0f, 4.0f, wellPaint);
            }

            using SKPaint wellEdge = new() { Color = new SKColor(78, 82, 90, 135), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true };
            canvas.DrawRoundRect(wellRect, 4.0f, 4.0f, wellEdge);
            return;
        }

        float r = MathF.Min(Bounds.Width, Bounds.Height) * 0.5f;
        using SKPaint pinWell = new() { Color = new SKColor(10, 11, 13), IsAntialias = true };
        canvas.DrawCircle(Bounds.MidX, Bounds.MidY, r + 4.5f, pinWell);
    }
}

/// <summary>
/// Silkscreen typography, dividing lines, and pure vector icons for the Jupiter-203 Stereo front panel texture.
/// </summary>
public sealed class Jupiter3DSilkscreenElement : DeckElementBase
{
    public SKColor InkColor { get; init; } = new SKColor(230, 232, 236);

    public override bool HitTest(SKPoint point) => false;

    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        using SKPaint linePaint = new() { Color = InkColor, Style = SKPaintStyle.Stroke, StrokeWidth = 1.4f, StrokeCap = SKStrokeCap.Round, StrokeJoin = SKStrokeJoin.Round, IsAntialias = true };

        RenderPausePinIcon(canvas, linePaint);
        RenderToneAndVolumeLabels(canvas, linePaint);
        RenderLowerLeftDividersAndLabels(canvas, linePaint);
        RenderTrackAndRecordLabels(canvas, linePaint);
        RenderVuAndRecordLevelLabels(canvas);
    }

    private static void RenderPausePinIcon(SKCanvas canvas, SKPaint paint)
    {
        float cx = 1004.0f;
        float cy = 766.0f;
        float r = 7.0f;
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

    private void RenderToneAndVolumeLabels(SKCanvas canvas, SKPaint paint)
    {
        SKFont labelFont = DeckFonts.GetSans(10.5f, true);
        float y = 840.0f;

        DeckFonts.DrawText(canvas, "ГРОМКОСТЬ", 144.0f, y, labelFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "ВЧ", 272.0f, y, labelFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "ТЕМБР", 336.0f, y, labelFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "НЧ", 400.0f, y, labelFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "БАЛАНС", 528.0f, y, labelFont, InkColor, SKTextAlign.Center);

        float dashY = y - 4.0f;
        canvas.DrawLine(287.0f, dashY, 307.0f, dashY, paint);
        canvas.DrawLine(365.0f, dashY, 385.0f, dashY, paint);
    }

    private void RenderLowerLeftDividersAndLabels(SKCanvas canvas, SKPaint paint)
    {
        canvas.DrawLine(82.0f, 998.0f, 576.0f, 998.0f, paint);
        canvas.DrawLine(374.0f, 998.0f, 374.0f, 1080.0f, paint);

        using (SKPaint socketWell = new() { Color = new SKColor(10, 11, 13), IsAntialias = true })
        {
            canvas.DrawCircle(132.0f, 1044.0f, 21.0f, socketWell);
        }

        SKFont labelFont = DeckFonts.GetSans(10.0f, true);
        DeckFonts.DrawText(canvas, "ТФ", 176.0f, 1048.0f, labelFont, InkColor, SKTextAlign.Center);
        DrawSpeakerIcon(canvas, 266.0f, 1044.0f, paint);
        DeckFonts.DrawText(canvas, "АВТОСТОП", 460.0f, 1048.0f, labelFont, InkColor, SKTextAlign.Center);
    }

    private void RenderTrackAndRecordLabels(SKCanvas canvas, SKPaint paint)
    {
        SKFont labelFont = DeckFonts.GetSans(10.5f, true);
        DeckFonts.DrawText(canvas, "1-4", 676.0f, 852.0f, labelFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "3-2", 676.0f, 894.0f, labelFont, InkColor, SKTextAlign.Center);

        float cx = 676.0f;
        float cy = 932.0f;
        canvas.DrawCircle(cx - 4.5f, cy, 5.2f, paint);
        canvas.DrawCircle(cx + 4.5f, cy, 5.2f, paint);

        DeckFonts.DrawText(canvas, "ЗАПИСЬ", 661.0f, 1004.0f, labelFont, InkColor, SKTextAlign.Center);
    }

    private void RenderVuAndRecordLevelLabels(SKCanvas canvas)
    {
        SKFont romanFont = DeckFonts.GetSans(10.5f, true);
        SKFont capFont = DeckFonts.GetSans(10.5f, true);

        DeckFonts.DrawText(canvas, "I", 817.0f, 932.0f, romanFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "II", 967.0f, 932.0f, romanFont, InkColor, SKTextAlign.Center);

        DeckFonts.DrawText(canvas, "УРОВЕНЬ", 817.0f, 954.0f, capFont, InkColor, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "ЗАПИСИ", 967.0f, 954.0f, capFont, InkColor, SKTextAlign.Center);
    }

    private static void DrawSpeakerIcon(SKCanvas canvas, float cx, float cy, SKPaint paint)
    {
        using SKPath speaker = new();
        speaker.MoveTo(cx - 5.5f, cy - 3.0f);
        speaker.LineTo(cx - 1.5f, cy - 3.0f);
        speaker.LineTo(cx + 4.5f, cy - 7.0f);
        speaker.LineTo(cx + 4.5f, cy + 7.0f);
        speaker.LineTo(cx - 1.5f, cy + 3.0f);
        speaker.LineTo(cx - 5.5f, cy + 3.0f);
        speaker.Close();
        canvas.DrawPath(speaker, paint);
    }
}

/// <summary>
/// Non-drawing logical blocker matching the 3D central head block area so clicks on it do not pass through to panel background elements.
/// </summary>
public sealed class Jupiter3DHeadBlockBlockerElement : DeckElementBase
{
    public override bool HitTest(SKPoint point) => Bounds.Contains(point);

    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
    }
}