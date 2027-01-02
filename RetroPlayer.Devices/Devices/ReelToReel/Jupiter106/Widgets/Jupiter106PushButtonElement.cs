using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using SkiaSharp;

namespace RetroPlayer.Devices.Devices.ReelToReel.Jupiter106.Widgets;

/// <summary>
/// Physical button styles used across the Jupiter MK-106S front panel.
/// </summary>
public enum Jupiter106ButtonStyle
{
    PowerBlueSquare,
    RecordRedSlim,
    BlackCapKey
}

/// <summary>
/// Decorative button roles for MK-106S controls that only latch visually.
/// </summary>
public enum Jupiter106DecorativeButtonRole
{
    None,
    RecordSafety,
    ControlMonitor,
    AuxBottom
}

/// <summary>
/// Jupiter MK-106S push button supporting the blue mains power button, red record tab, and stepped black rectangular keys.
/// </summary>
public class Jupiter106PushButtonElement : DeckElementBase, IActionDeckElement
{
    public override bool IsInteractive => true;

    public Jupiter106ButtonStyle ButtonStyle { get; init; } = Jupiter106ButtonStyle.BlackCapKey;
    public DeckButtonAction Action { get; init; } = DeckButtonAction.None;

    public Jupiter106MonoSwitchState? MonoState { get; init; }
    public Jupiter106MonoSelection? MonoSlot { get; init; }
    public Jupiter106DecorativeButtonsState? DecorativeState { get; init; }
    public Jupiter106DecorativeButtonRole DecorativeRole { get; init; } = Jupiter106DecorativeButtonRole.None;

    public SKColor AccentColor { get; init; } = new SKColor(68, 152, 224);

    public event Action<DeckButtonAction, bool>? ActionTriggered;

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
    /// Releases pointer press and toggles mono/stereo radio latches, decorative latches, or bound audio actions.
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

        if (MonoState is not null && MonoSlot is not null)
        {
            if (MonoState.Selection != MonoSlot.Value)
            {
                MonoState.Selection = MonoSlot.Value;
                DeckButtonAction modeAction = MonoSlot.Value == Jupiter106MonoSelection.Stereo ? DeckButtonAction.SetStereo : DeckButtonAction.SetMono;
                ActionTriggered?.Invoke(modeAction, isRightButton);
            }
            return true;
        }

        if (DecorativeState is not null && DecorativeRole != Jupiter106DecorativeButtonRole.None)
        {
            switch (DecorativeRole)
            {
                case Jupiter106DecorativeButtonRole.RecordSafety:
                    DecorativeState.IsRecordLatched = !DecorativeState.IsRecordLatched;
                    break;
                case Jupiter106DecorativeButtonRole.ControlMonitor:
                    DecorativeState.IsControlLatched = !DecorativeState.IsControlLatched;
                    break;
                case Jupiter106DecorativeButtonRole.AuxBottom:
                    DecorativeState.IsAuxButtonLatched = !DecorativeState.IsAuxButtonLatched;
                    break;
            }
            return true;
        }

        if (Action != DeckButtonAction.None)
        {
            ActionTriggered?.Invoke(Action, isRightButton);
        }

        return true;
    }

    /// <summary>
    /// Renders the MK-106S push button according to its physical cap style and latch depth.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        bool latched = IsButtonLatched(state);
        float depth = IsPressed ? 1.0f : (latched ? 0.65f : 0.0f);

        switch (ButtonStyle)
        {
            case Jupiter106ButtonStyle.PowerBlueSquare:
                RenderPowerBlueButton(canvas, depth, latched);
                break;

            case Jupiter106ButtonStyle.RecordRedSlim:
                RenderRecordRedButton(canvas, depth, latched);
                break;

            default:
                RenderBlackCapKey(canvas, depth, latched);
                break;
        }
    }

    private void RenderPowerBlueButton(SKCanvas canvas, float depth, bool latched)
    {
        SKRect wellRect = new(Bounds.Left - 2.5f, Bounds.Top - 2.5f, Bounds.Right + 2.5f, Bounds.Bottom + 3.0f);
        using (SKPaint wellPaint = new() { Color = new SKColor(16, 18, 20), IsAntialias = true })
        {
            canvas.DrawRoundRect(wellRect, 2.5f, 2.5f, wellPaint);
        }

        float sink = depth * 2.0f;
        SKRect cap = new(Bounds.Left, Bounds.Top + sink, Bounds.Right, Bounds.Bottom + sink);

        SKColor topCol = IsHovered ? new SKColor(68, 160, 224) : new SKColor(52, 138, 200);
        SKColor botCol = latched ? new SKColor(34, 104, 162) : new SKColor(40, 116, 174);
        using (SKShader shader = SKShader.CreateLinearGradient(new SKPoint(cap.Left, cap.Top), new SKPoint(cap.Left, cap.Bottom), new[] { topCol, botCol }, SKShaderTileMode.Clamp))
        using (SKPaint fillPaint = new() { Shader = shader, IsAntialias = true })
        {
            canvas.DrawRoundRect(cap, 2.0f, 2.0f, fillPaint);
        }

        SKColor edgeCol = IsHovered ? new SKColor(165, 218, 250) : new SKColor(28, 78, 122);
        using (SKPaint borderPaint = new() { Color = edgeCol, Style = SKPaintStyle.Stroke, StrokeWidth = 1.1f, IsAntialias = true })
        {
            canvas.DrawRoundRect(cap, 2.0f, 2.0f, borderPaint);
        }

        // Embossed standard IEC power symbol inside the blue cap
        float r = MathF.Min(cap.Width, cap.Height) * 0.24f;
        using SKPaint iconPaint = new() { Color = new SKColor(22, 62, 98), Style = SKPaintStyle.Stroke, StrokeWidth = 1.7f, IsAntialias = true };
        canvas.DrawCircle(cap.MidX, cap.MidY + 0.5f, r, iconPaint);
        canvas.DrawLine(cap.MidX, cap.MidY - r * 0.55f, cap.MidX, cap.MidY + r * 0.55f, iconPaint);
    }

    private void RenderRecordRedButton(SKCanvas canvas, float depth, bool latched)
    {
        SKRect wellRect = new(Bounds.Left - 2.5f, Bounds.Top - 2.5f, Bounds.Right + 2.5f, Bounds.Bottom + 3.0f);
        using (SKPaint wellPaint = new() { Color = new SKColor(14, 15, 17), IsAntialias = true })
        {
            canvas.DrawRoundRect(wellRect, 2.0f, 2.0f, wellPaint);
        }

        float sink = depth * 2.0f;
        SKRect cap = new(Bounds.Left, Bounds.Top + sink, Bounds.Right, Bounds.Bottom + sink);
        SKColor topCol = IsHovered ? new SKColor(225, 62, 54) : new SKColor(198, 42, 36);
        SKColor botCol = latched ? new SKColor(148, 24, 20) : new SKColor(168, 30, 26);

        using (SKShader shader = SKShader.CreateLinearGradient(new SKPoint(cap.Left, cap.Top), new SKPoint(cap.Left, cap.Bottom), new[] { topCol, botCol }, SKShaderTileMode.Clamp))
        using (SKPaint fillPaint = new() { Shader = shader, IsAntialias = true })
        {
            canvas.DrawRoundRect(cap, 1.8f, 1.8f, fillPaint);
        }

        SKColor borderCol = latched ? new SKColor(255, 132, 120) : (IsHovered ? new SKColor(245, 175, 170) : new SKColor(82, 18, 16));
        using SKPaint borderPaint = new() { Color = borderCol, Style = SKPaintStyle.Stroke, StrokeWidth = latched ? 1.4f : 1.0f, IsAntialias = true };
        canvas.DrawRoundRect(cap, 1.8f, 1.8f, borderPaint);
    }

    private void RenderBlackCapKey(SKCanvas canvas, float depth, bool latched)
    {
        SKRect wellRect = new(Bounds.Left - 2.5f, Bounds.Top - 2.5f, Bounds.Right + 2.5f, Bounds.Bottom + 3.0f);
        using (SKPaint wellPaint = new() { Color = new SKColor(12, 13, 15), IsAntialias = true })
        {
            canvas.DrawRoundRect(wellRect, 2.0f, 2.0f, wellPaint);
        }

        float sink = depth * 2.4f;
        SKRect cap = new(Bounds.Left, Bounds.Top + sink, Bounds.Right, Bounds.Bottom + sink);

        SKColor topCol = IsHovered ? new SKColor(58, 60, 66) : new SKColor(42, 44, 48);
        SKColor botCol = depth > 0.4f ? new SKColor(22, 24, 26) : new SKColor(16, 17, 20);
        using (SKShader shader = SKShader.CreateLinearGradient(new SKPoint(cap.Left, cap.Top), new SKPoint(cap.Left, cap.Bottom), new[] { topCol, botCol }, SKShaderTileMode.Clamp))
        using (SKPaint fillPaint = new() { Shader = shader, IsAntialias = true })
        {
            canvas.DrawRoundRect(cap, 2.0f, 2.0f, fillPaint);
        }

        // Characteristic bright horizontal top chamfer ridge visible on MK-106S push keys
        using (SKPaint ridgePaint = new() { Color = new SKColor(175, 178, 184, 155), StrokeWidth = 2.0f })
        {
            canvas.DrawLine(cap.Left + 2.0f, cap.Top + 2.0f, cap.Right - 2.0f, cap.Top + 2.0f, ridgePaint);
        }

        SKColor rimCol = latched ? AccentColor : (IsHovered ? new SKColor(175, 180, 186) : new SKColor(72, 75, 80));
        using SKPaint borderPaint = new() { Color = rimCol, Style = SKPaintStyle.Stroke, StrokeWidth = latched ? 1.4f : 1.0f, IsAntialias = true };
        canvas.DrawRoundRect(cap, 2.0f, 2.0f, borderPaint);
    }

    private bool IsButtonLatched(DeckRenderState state)
    {
        if (MonoState is not null && MonoSlot is not null)
        {
            return MonoState.Selection == MonoSlot.Value;
        }

        if (DecorativeState is not null && DecorativeRole != Jupiter106DecorativeButtonRole.None)
        {
            return DecorativeRole switch
            {
                Jupiter106DecorativeButtonRole.RecordSafety => DecorativeState.IsRecordLatched,
                Jupiter106DecorativeButtonRole.ControlMonitor => DecorativeState.IsControlLatched,
                Jupiter106DecorativeButtonRole.AuxBottom => DecorativeState.IsAuxButtonLatched,
                _ => false
            };
        }

        return state.IsActionActive(Action);
    }

}