using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using SkiaSharp;

namespace RetroPlayer.Astra11013D.Widgets;

/// <summary>
/// Chrome two-position tape speed selector lever (9 / 19 cm/s) for the Astra-110-1 deck.
/// </summary>
public class Astra110SpeedSwitchElement : DeckElementBase
{
    public override bool IsInteractive => true;

    public Astra110SpeedState? SpeedState { get; init; }
    public SKColor AccentColor { get; init; } = new SKColor(225, 145, 50);

    /// <summary>
    /// Captures pointer press within the speed switch zone.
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
    /// Selects 9 cm/s on the left, 19 cm/s on the right, or toggles speed when clicking the center hub.
    /// </summary>
    public override bool OnPointerUp(SKPoint point, bool isRightButton)
    {
        if (!IsPressed)
        {
            return false;
        }

        IsPressed = false;
        if (!HitTest(point) || SpeedState is null)
        {
            return true;
        }

        float dx = point.X - Bounds.MidX;
        if (dx < -18.0f)
        {
            SpeedState.SelectSpeed(9);
        }
        else if (dx > 18.0f)
        {
            SpeedState.SelectSpeed(19);
        }
        else
        {
            SpeedState.ToggleSpeed();
        }

        return true;
    }

    /// <summary>
    /// Renders the recessed collar, metallic rotary boss, and tilted chrome speed lever arm.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        SKPoint center = new(Bounds.MidX, Bounds.MidY);
        float bossR = 16.5f;
        int speed = SpeedState?.TapeSpeed ?? 19;
        float angleDeg = speed == 9 ? -90.0f : 90.0f;

        // Recessed circular collar shadow
        using (SKPaint collarPaint = new() { Color = new SKColor(24, 26, 28), IsAntialias = true })
        {
            canvas.DrawCircle(center, bossR + 2.5f, collarPaint);
        }

        using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 120), IsAntialias = true })
        {
            canvas.DrawCircle(center.X + 2.0f, center.Y + 3.0f, bossR, shadowPaint);
        }

        // Rotating lever arm and brushed chrome pivot hub
        canvas.Save();
        canvas.Translate(center.X, center.Y);
        canvas.RotateDegrees(angleDeg);

        using SKPath armShadow = new();
        armShadow.MoveTo(-6.5f + 2.0f, 0.0f);
        armShadow.LineTo(-4.5f + 2.0f, -44.0f + 2.0f);
        armShadow.LineTo(4.5f + 2.0f, -44.0f + 2.0f);
        armShadow.LineTo(6.5f + 2.0f, 0.0f);
        armShadow.Close();
        using (SKPaint armShadowPaint = new() { Color = new SKColor(0, 0, 0, 115), IsAntialias = true })
        {
            canvas.DrawPath(armShadow, armShadowPaint);
        }

        using SKPath armPath = new();
        armPath.MoveTo(-6.5f, 0.0f);
        armPath.LineTo(-4.2f, -43.0f);
        armPath.LineTo(4.2f, -43.0f);
        armPath.LineTo(6.5f, 0.0f);
        armPath.Close();

        using (SKShader armShader = SKShader.CreateLinearGradient(new SKPoint(-6.0f, -43.0f), new SKPoint(6.0f, 0.0f), new[] { new SKColor(245, 247, 250), new SKColor(175, 180, 186), new SKColor(115, 120, 126) }, new[] { 0.0f, 0.55f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint armPaint = new() { Shader = armShader, IsAntialias = true })
        {
            canvas.DrawPath(armPath, armPaint);
        }

        using (SKPaint armBorder = new() { Color = new SKColor(62, 65, 70), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true })
        {
            canvas.DrawPath(armPath, armBorder);
        }

        // Front-facing turned chrome cylinder hub
        using (SKShader bossShader = SKShader.CreateRadialGradient(new SKPoint(-bossR * 0.3f, -bossR * 0.3f), bossR * 1.4f, new[] { new SKColor(246, 248, 250), new SKColor(186, 190, 196), new SKColor(106, 110, 118) }, new[] { 0.0f, 0.62f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint bossPaint = new() { Shader = bossShader, IsAntialias = true })
        {
            canvas.DrawCircle(0.0f, 0.0f, bossR, bossPaint);
        }

        SKColor rimCol = IsHovered ? AccentColor : new SKColor(72, 75, 82);
        using (SKPaint bossRim = new() { Color = rimCol, Style = SKPaintStyle.Stroke, StrokeWidth = IsHovered ? 1.8f : 1.1f, IsAntialias = true })
        {
            canvas.DrawCircle(0.0f, 0.0f, bossR, bossRim);
        }

        using (SKPaint innerRing = new() { Color = new SKColor(235, 238, 242, 165), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true })
        {
            canvas.DrawCircle(0.0f, 0.0f, bossR * 0.72f, innerRing);
        }

        canvas.Restore();
    }
}