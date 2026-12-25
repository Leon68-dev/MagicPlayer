using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using SkiaSharp;

namespace RetroPlayer.Astra11013D.Widgets;

/// <summary>
/// Physical button form factors used on the Astra-110-1 deck.
/// </summary>
public enum Astra110ButtonStyle
{
    SilverCylinder,
    CounterResetBlackKey
}

/// <summary>
/// Track switch slot identity for the 1-4 and 3-2 stereo/mono buttons.
/// </summary>
public enum Astra110TrackSlot
{
    Track14,
    Track32
}

/// <summary>
/// Visual-only decorative button roles on the Astra-110-1 panel.
/// </summary>
public enum Astra110DecorativeButtonRole
{
    None,
    InputSource,
    SpeakerSwitch,
    TapeMonitor,
    RecordLatch
}

/// <summary>
/// Interactive silver cylindrical push button and black counter-reset key for the Astra-110-1 deck.
/// </summary>
public class Astra110PushButtonElement : DeckElementBase, IActionDeckElement
{
    public override bool IsInteractive => true;

    public Astra110ButtonStyle ButtonStyle { get; init; } = Astra110ButtonStyle.SilverCylinder;
    public DeckButtonAction Action { get; init; } = DeckButtonAction.None;
    public bool HasRedCenterDot { get; init; }

    public Astra110TrackSwitchState? TrackState { get; init; }
    public Astra110TrackSlot? TrackSlot { get; init; }
    public Astra110DecorativeButtonsState? DecorativeState { get; init; }
    public Astra110DecorativeButtonRole DecorativeRole { get; init; } = Astra110DecorativeButtonRole.None;

    public SKColor AccentColor { get; init; } = new SKColor(225, 145, 50);

    public event Action<DeckButtonAction, bool>? ActionTriggered;

    /// <summary>
    /// Performs circular hit-testing for cylindrical push buttons and rectangular for the counter reset key.
    /// </summary>
    public override bool HitTest(SKPoint point)
    {
        if (ButtonStyle == Astra110ButtonStyle.CounterResetBlackKey)
        {
            return base.HitTest(point);
        }

        float radius = MathF.Min(Bounds.Width, Bounds.Height) * 0.5f + 2.0f;
        float dx = point.X - Bounds.MidX;
        float dy = point.Y - Bounds.MidY;
        return dx * dx + dy * dy <= radius * radius;
    }

    /// <summary>
    /// Captures pointer press inside the button bounds.
    /// </summary>
    public override bool OnPointerDown(SKPoint point, bool isRightButton)
    {
        if (!HitTest(point))
        {
            return false;
        }

        IsPressed = true;
        return true;
    }

    /// <summary>
    /// Toggles track stereo/mono latches, decorative latches, or fires the bound transport/power action on release.
    /// </summary>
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

        if (TrackState is not null && TrackSlot is not null)
        {
            bool isMono = TrackSlot.Value == Astra110TrackSlot.Track14 ? TrackState.ToggleTrack14() : TrackState.ToggleTrack32();
            ActionTriggered?.Invoke(isMono ? DeckButtonAction.SetMono : DeckButtonAction.SetStereo, isRightButton);
            return true;
        }

        if (DecorativeState is not null && DecorativeRole != Astra110DecorativeButtonRole.None)
        {
            ToggleDecorativeLatch();
            return true;
        }

        if (Action != DeckButtonAction.None)
        {
            ActionTriggered?.Invoke(Action, isRightButton);
        }

        return true;
    }

    /// <summary>
    /// Renders either the lathe-turned silver cylindrical button or the black counter reset key.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        bool latched = IsButtonLatched(state);
        float depth = IsPressed ? 1.0f : (latched ? 0.65f : 0.0f);

        if (ButtonStyle == Astra110ButtonStyle.CounterResetBlackKey)
        {
            RenderCounterResetKey(canvas, depth);
            return;
        }

        RenderSilverCylinderButton(canvas, depth, latched);
    }

    private void RenderSilverCylinderButton(SKCanvas canvas, float depth, bool latched)
    {
        float cx = Bounds.MidX;
        float cy = Bounds.MidY;
        float outerR = MathF.Min(Bounds.Width, Bounds.Height) * 0.5f;

        // Recessed mounting bushing ring (continuous black bezel around all buttons)
        float wellR = outerR + 2.4f;
        using (SKPaint wellPaint = new() { Color = new SKColor(20, 22, 24), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, wellR, wellPaint);
        }

        float barrelOffset = (1.0f - depth * 0.7f) * 1.8f;
        float capCy = cy - (1.0f - depth) * 0.6f + depth * 0.8f;
        float bodyR = outerR - 1.0f - depth * 0.5f;
        float barrelBottomCy = capCy + barrelOffset;

        // Inner cast shadow inside the black bushing well
        float shadowShift = (1.0f - depth * 0.65f) * 1.4f;
        using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 140), IsAntialias = true })
        {
            canvas.DrawCircle(cx + shadowShift * 0.35f, barrelBottomCy + shadowShift, bodyR, shadowPaint);
        }

        // Turned aluminum cylindrical side wall visible beneath the flat front face
        using SKPath barrelPath = new();
        barrelPath.MoveTo(cx - bodyR, capCy);
        barrelPath.LineTo(cx - bodyR, barrelBottomCy);
        barrelPath.ArcTo(new SKRect(cx - bodyR, barrelBottomCy - bodyR, cx + bodyR, barrelBottomCy + bodyR), 180.0f, -180.0f, false);
        barrelPath.LineTo(cx + bodyR, capCy);
        barrelPath.Close();

        using (SKShader barrelShader = SKShader.CreateLinearGradient(new SKPoint(cx - bodyR, capCy), new SKPoint(cx + bodyR, capCy), new[] { new SKColor(92, 96, 102), new SKColor(214, 218, 222), new SKColor(242, 244, 248), new SKColor(166, 170, 176), new SKColor(82, 86, 92) }, new[] { 0.0f, 0.28f, 0.46f, 0.72f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint barrelPaint = new() { Shader = barrelShader, IsAntialias = true })
        {
            canvas.DrawPath(barrelPath, barrelPaint);
        }

        using (SKPaint barrelOutline = new() { Color = new SKColor(42, 46, 52), Style = SKPaintStyle.Stroke, StrokeWidth = 0.9f, IsAntialias = true })
        {
            canvas.DrawPath(barrelPath, barrelOutline);
        }

        // Narrow machined outer chamfer bezel around the flat circular cap
        using (SKShader chamferShader = SKShader.CreateLinearGradient(new SKPoint(cx, capCy - bodyR), new SKPoint(cx, capCy + bodyR), new[] { new SKColor(244, 246, 248), new SKColor(168, 172, 178), new SKColor(112, 116, 122) }, new[] { 0.0f, 0.5f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint chamferPaint = new() { Shader = chamferShader, IsAntialias = true })
        {
            canvas.DrawCircle(cx, capCy, bodyR, chamferPaint);
        }

        // Flat brushed-aluminum top face (linear sheen without spherical dome highlight)
        float faceR = bodyR * 0.84f;
        SKColor faceTop = IsHovered ? new SKColor(238, 241, 244) : (latched ? new SKColor(198, 202, 207) : new SKColor(224, 227, 231));
        SKColor faceBot = IsHovered ? new SKColor(214, 218, 222) : (latched ? new SKColor(176, 180, 186) : new SKColor(200, 204, 209));
        using (SKShader faceShader = SKShader.CreateLinearGradient(new SKPoint(cx, capCy - faceR), new SKPoint(cx, capCy + faceR), new[] { faceTop, faceBot }, SKShaderTileMode.Clamp))
        using (SKPaint facePaint = new() { Shader = faceShader, IsAntialias = true })
        {
            canvas.DrawCircle(cx, capCy, faceR, facePaint);
        }

        using (SKPaint chamferSeam = new() { Color = new SKColor(136, 140, 146, 150), Style = SKPaintStyle.Stroke, StrokeWidth = 0.9f, IsAntialias = true })
        {
            canvas.DrawCircle(cx, capCy, faceR, chamferSeam);
        }

        using (SKPaint topFaceHighlight = new() { Color = new SKColor(255, 255, 255, 160), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true })
        {
            canvas.DrawArc(new SKRect(cx - faceR + 0.5f, capCy - faceR + 0.5f, cx + faceR - 0.5f, capCy + faceR - 0.5f), -160.0f, 140.0f, false, topFaceHighlight);
        }

        if (HasRedCenterDot)
        {
            using SKPaint dotPaint = new() { Color = new SKColor(214, 38, 32), IsAntialias = true };
            canvas.DrawCircle(cx, capCy, 3.2f, dotPaint);
        }

        SKColor outerRing = IsHovered ? AccentColor : new SKColor(34, 36, 40);
        using SKPaint borderPaint = new() { Color = outerRing, Style = SKPaintStyle.Stroke, StrokeWidth = IsHovered ? 1.6f : 1.0f, IsAntialias = true };
        canvas.DrawCircle(cx, capCy, bodyR, borderPaint);
    }

    private void RenderCounterResetKey(SKCanvas canvas, float depth)
    {
        float sink = depth * 1.8f;
        SKRect keyRect = new(Bounds.Left, Bounds.Top + sink, Bounds.Right, Bounds.Bottom + sink);

        SKColor topCol = IsHovered ? new SKColor(62, 64, 68) : new SKColor(42, 44, 48);
        SKColor botCol = new(16, 17, 19);
        using (SKShader shader = SKShader.CreateLinearGradient(new SKPoint(keyRect.Left, keyRect.Top), new SKPoint(keyRect.Left, keyRect.Bottom), new[] { topCol, botCol }, SKShaderTileMode.Clamp))
        using (SKPaint fillPaint = new() { Shader = shader, IsAntialias = true })
        {
            canvas.DrawRoundRect(keyRect, 2.0f, 2.0f, fillPaint);
        }

        SKColor borderCol = IsHovered ? AccentColor : new SKColor(82, 85, 90);
        using SKPaint borderPaint = new() { Color = borderCol, Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true };
        canvas.DrawRoundRect(keyRect, 2.0f, 2.0f, borderPaint);
    }

    private void ToggleDecorativeLatch()
    {
        if (DecorativeState is null)
        {
            return;
        }

        switch (DecorativeRole)
        {
            case Astra110DecorativeButtonRole.InputSource:
                DecorativeState.IsInputButtonLatched = !DecorativeState.IsInputButtonLatched;
                break;
            case Astra110DecorativeButtonRole.SpeakerSwitch:
                DecorativeState.IsSwitchButtonLatched = !DecorativeState.IsSwitchButtonLatched;
                break;
            case Astra110DecorativeButtonRole.TapeMonitor:
                DecorativeState.IsMonitorButtonLatched = !DecorativeState.IsMonitorButtonLatched;
                break;
            case Astra110DecorativeButtonRole.RecordLatch:
                DecorativeState.IsRecordButtonLatched = !DecorativeState.IsRecordButtonLatched;
                break;
        }
    }

    private bool IsButtonLatched(DeckRenderState state)
    {
        if (TrackState is not null && TrackSlot is not null)
        {
            return TrackSlot.Value == Astra110TrackSlot.Track14 ? TrackState.IsTrack14Pressed : TrackState.IsTrack32Pressed;
        }

        if (DecorativeState is not null && DecorativeRole != Astra110DecorativeButtonRole.None)
        {
            return DecorativeRole switch
            {
                Astra110DecorativeButtonRole.InputSource => DecorativeState.IsInputButtonLatched,
                Astra110DecorativeButtonRole.SpeakerSwitch => DecorativeState.IsSwitchButtonLatched,
                Astra110DecorativeButtonRole.TapeMonitor => DecorativeState.IsMonitorButtonLatched,
                Astra110DecorativeButtonRole.RecordLatch => DecorativeState.IsRecordButtonLatched,
                _ => false
            };
        }

        return state.IsActionActive(Action);
    }
}