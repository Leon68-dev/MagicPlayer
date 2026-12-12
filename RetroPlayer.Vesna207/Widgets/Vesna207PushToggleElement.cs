using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using SkiaSharp;

namespace RetroPlayer.Vesna207.Widgets;

/// <summary>
/// Functional behavior variants for Vesna-207 round push-toggle buttons.
/// </summary>
public enum Vesna207SwitchKind
{
    NoiseReduction,
    StereoMono,
    Backlight,
    ChromeTape,
    Aruz,
    ResetCounter
}

/// <summary>
/// Vesna-207 round plunger push-button supporting single-button Stereo/Mono toggling and local auxiliary latches.
/// </summary>
public class Vesna207PushToggleElement : DeckElementBase, IActionDeckElement
{
    private bool _isMonoSnapshot;

    public override bool IsInteractive => true;

    public Vesna207SwitchKind SwitchKind { get; init; } = Vesna207SwitchKind.ResetCounter;
    public Vesna207AuxState? AuxState { get; init; }
    public bool IsMetallicCap { get; init; } = true;
    public SKColor CapColor { get; init; } = new SKColor(178, 182, 188);
    public SKColor BezelColor { get; init; } = new SKColor(28, 30, 34);
    public SKColor AccentColor { get; init; } = new SKColor(225, 145, 50);

    public DeckButtonAction Action => SwitchKind switch
    {
        Vesna207SwitchKind.NoiseReduction => DeckButtonAction.ToggleNoiseReduction,
        Vesna207SwitchKind.StereoMono => _isMonoSnapshot ? DeckButtonAction.SetStereo : DeckButtonAction.SetMono,
        Vesna207SwitchKind.ResetCounter => DeckButtonAction.ResetCounter,
        _ => DeckButtonAction.None
    };

    public event Action<DeckButtonAction, bool>? ActionTriggered;

    /// <summary>
    /// Performs forgiving circular hit-testing around the small plunger cap.
    /// </summary>
    public override bool HitTest(SKPoint point)
    {
        float radius = MathF.Min(Bounds.Width, Bounds.Height) * 0.5f + 2.5f;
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
    /// Toggles auxiliary switch states or fires the bound deck action upon release.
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

        switch (SwitchKind)
        {
            case Vesna207SwitchKind.Backlight when AuxState is not null:
                AuxState.IsBacklightEnabled = !AuxState.IsBacklightEnabled;
                break;

            case Vesna207SwitchKind.ChromeTape when AuxState is not null:
                AuxState.IsChromeTape = !AuxState.IsChromeTape;
                break;

            case Vesna207SwitchKind.Aruz when AuxState is not null:
                AuxState.IsAruzEnabled = !AuxState.IsAruzEnabled;
                break;

            default:
                DeckButtonAction action = Action;
                if (action != DeckButtonAction.None)
                {
                    ActionTriggered?.Invoke(action, isRightButton);
                }
                break;
        }

        return true;
    }

    /// <summary>
    /// Renders the recessed bezel, cylindrical plunger body, top cap highlight, and latched ring indicator.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        _isMonoSnapshot = state.IsMono;
        bool latched = IsLatched(state);
        float depth = IsPressed ? 1.0f : (latched ? 0.65f : 0.0f);

        float cx = Bounds.MidX;
        float cy = Bounds.MidY;
        float radius = MathF.Min(Bounds.Width, Bounds.Height) * 0.5f;

        using (SKPaint wellPaint = new() { Color = BezelColor, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, radius + 1.8f, wellPaint);
        }

        float sinkY = depth * 1.4f;
        float capRadius = MathF.Max(2.5f, radius - depth * 0.6f);
        float capCenterY = cy + sinkY;

        using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 110), IsAntialias = true })
        {
            canvas.DrawCircle(cx, capCenterY + 1.2f, capRadius, shadowPaint);
        }

        SKColor baseColor = CapColor;
        if (IsHovered && !IsPressed)
        {
            baseColor = ShiftColor(baseColor, 18);
        }
        else if (depth > 0.0f)
        {
            baseColor = ShiftColor(baseColor, (int)(-18 * depth));
        }

        SKColor topColor = ShiftColor(baseColor, IsMetallicCap ? 34 : 18);
        SKColor botColor = ShiftColor(baseColor, IsMetallicCap ? -34 : -20);
        using (SKShader capShader = SKShader.CreateLinearGradient(new SKPoint(cx, capCenterY - capRadius), new SKPoint(cx, capCenterY + capRadius), new[] { topColor, botColor }, SKShaderTileMode.Clamp))
        using (SKPaint capPaint = new() { Shader = capShader, IsAntialias = true })
        {
            canvas.DrawCircle(cx, capCenterY, capRadius, capPaint);
        }

        SKColor rimColor = latched ? AccentColor : (IsHovered ? new SKColor(220, 224, 230) : new SKColor(82, 86, 94));
        using (SKPaint rimPaint = new() { Color = rimColor, Style = SKPaintStyle.Stroke, StrokeWidth = latched ? 1.3f : 0.85f, IsAntialias = true })
        {
            canvas.DrawCircle(cx, capCenterY, capRadius, rimPaint);
        }

        using SKPaint glarePaint = new() { Color = new SKColor(255, 255, 255, IsMetallicCap ? (byte)135 : (byte)65), IsAntialias = true };
        canvas.DrawCircle(cx - capRadius * 0.28f, capCenterY - capRadius * 0.28f, MathF.Max(1.0f, capRadius * 0.26f), glarePaint);
    }

    private bool IsLatched(DeckRenderState state) => SwitchKind switch
    {
        Vesna207SwitchKind.NoiseReduction => state.IsNoiseReductionEnabled,
        Vesna207SwitchKind.StereoMono => state.IsMono,
        Vesna207SwitchKind.Backlight => AuxState?.IsBacklightEnabled ?? false,
        Vesna207SwitchKind.ChromeTape => AuxState?.IsChromeTape ?? false,
        Vesna207SwitchKind.Aruz => AuxState?.IsAruzEnabled ?? false,
        _ => false
    };

    private static SKColor ShiftColor(SKColor color, int delta)
    {
        byte r = (byte)Math.Clamp(color.Red + delta, 0, 255);
        byte g = (byte)Math.Clamp(color.Green + delta, 0, 255);
        byte b = (byte)Math.Clamp(color.Blue + delta, 0, 255);
        return new SKColor(r, g, b, color.Alpha);
    }
}