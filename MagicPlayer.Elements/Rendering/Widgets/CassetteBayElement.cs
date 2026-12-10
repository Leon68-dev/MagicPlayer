using MagicPlayer.Elements.Models;
using MagicPlayer.Elements.Rendering.Abstractions;
using MagicPlayer.Elements.Rendering.Core;
using SkiaSharp;

namespace MagicPlayer.Elements.Rendering.Widgets;

/// <summary>
/// Cassette bay door widget with transparent window, spinning spools, tape progress, and click-to-open action.
/// </summary>
public class CassetteBayElement : DeckElementBase, IActionDeckElement
{
    public override bool IsInteractive => true;

    public DeckButtonAction Action { get; init; } = DeckButtonAction.OpenPlaylist;
    public event Action<DeckButtonAction, bool>? ActionTriggered;

    public float CornerRadius { get; init; } = 4.0f;
    public float WindowWidthRatio { get; init; } = 0.62f;
    public float WindowHeightRatio { get; init; } = 0.50f;
    public bool ShowCassetteWhenEmpty { get; init; } = true;
    public string EmptyText { get; init; } = "MK-60";

    public SKColor DoorColor { get; init; } = new SKColor(192, 196, 202);
    public SKColor DoorBorderColor { get; init; } = new SKColor(80, 84, 92);
    public SKColor WindowBezelColor { get; init; } = new SKColor(24, 26, 30);
    public SKColor CassetteShellColor { get; init; } = new SKColor(38, 40, 44);
    public SKColor TapeColor { get; init; } = new SKColor(68, 42, 26);
    public SKColor AccentColor { get; init; } = new SKColor(225, 145, 50);

    /// <summary>
    /// Captures pointer press when clicking inside the cassette bay.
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
    /// Fires the bound action (OpenPlaylist by default) when released over the cassette bay.
    /// </summary>
    public override bool OnPointerUp(SKPoint point, bool isRightButton)
    {
        if (!IsPressed)
        {
            return false;
        }

        IsPressed = false;
        if (HitTest(point) && Action != DeckButtonAction.None)
        {
            ActionTriggered?.Invoke(Action, isRightButton);
        }

        return true;
    }

    /// <summary>
    /// Renders the cassette door, framed window, cassette shell, animated reels, and glass reflection.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        using (SKShader doorShader = SKShader.CreateLinearGradient(new SKPoint(Bounds.Left, Bounds.Top), new SKPoint(Bounds.Left, Bounds.Bottom), new[] { ShiftColor(DoorColor, 16), ShiftColor(DoorColor, -18) }, SKShaderTileMode.Clamp))
        using (SKPaint doorPaint = new() { Shader = doorShader, IsAntialias = true })
        {
            canvas.DrawRoundRect(Bounds, CornerRadius, CornerRadius, doorPaint);
        }

        SKColor outerBorder = IsHovered ? AccentColor : DoorBorderColor;
        using (SKPaint borderPaint = new() { Color = outerBorder, Style = SKPaintStyle.Stroke, StrokeWidth = IsHovered ? 1.6f : 1.1f, IsAntialias = true })
        {
            canvas.DrawRoundRect(Bounds, CornerRadius, CornerRadius, borderPaint);
        }

        float winW = Bounds.Width * Math.Clamp(WindowWidthRatio, 0.3f, 0.9f);
        float winH = Bounds.Height * Math.Clamp(WindowHeightRatio, 0.3f, 0.85f);
        SKRect bezelRect = new(Bounds.MidX - winW * 0.5f, Bounds.MidY - winH * 0.5f, Bounds.MidX + winW * 0.5f, Bounds.MidY + winH * 0.5f);

        using (SKPaint bezelPaint = new() { Color = WindowBezelColor, IsAntialias = true })
        {
            canvas.DrawRoundRect(bezelRect, 4.0f, 4.0f, bezelPaint);
        }

        SKRect windowRect = new(bezelRect.Left + 5.0f, bezelRect.Top + 5.0f, bezelRect.Right - 5.0f, bezelRect.Bottom - 5.0f);
        if (windowRect.Width <= 10.0f || windowRect.Height <= 10.0f)
        {
            return;
        }

        canvas.Save();
        canvas.ClipRect(windowRect);

        using (SKPaint cavityPaint = new() { Color = new SKColor(18, 20, 22) })
        {
            canvas.DrawRect(windowRect, cavityPaint);
        }

        bool renderCassette = state.HasTrack || ShowCassetteWhenEmpty;
        if (renderCassette)
        {
            RenderCassetteInterior(canvas, windowRect, state);
        }
        else
        {
            float hubOffset = windowRect.Width * 0.24f;
            RenderEmptyCapstan(canvas, windowRect.MidX - hubOffset, windowRect.MidY, state.ReelAngle);
            RenderEmptyCapstan(canvas, windowRect.MidX + hubOffset, windowRect.MidY, state.ReelAngle);
        }

        RenderGlassGlare(canvas, windowRect);
        canvas.Restore();
    }

    private void RenderCassetteInterior(SKCanvas canvas, SKRect windowRect, DeckRenderState state)
    {
        using (SKPaint shellPaint = new() { Color = CassetteShellColor })
        {
            canvas.DrawRect(windowRect, shellPaint);
        }

        float stripH = MathF.Max(8.0f, windowRect.Height * 0.22f);
        SKRect labelStrip = new(windowRect.Left + 4.0f, windowRect.Top + 3.0f, windowRect.Right - 4.0f, windowRect.Top + 3.0f + stripH);
        using (SKPaint labelBg = new() { Color = new SKColor(225, 220, 205), IsAntialias = true })
        {
            canvas.DrawRoundRect(labelStrip, 1.5f, 1.5f, labelBg);
        }

        string caption = state.HasTrack && !string.IsNullOrWhiteSpace(state.CurrentTrackTitle) ? state.CurrentTrackTitle : EmptyText;
        SKFont labelFont = DeckFonts.GetSans(Math.Clamp(stripH * 0.68f, 6.5f, 10.5f), true);
        DeckFonts.DrawCenteredText(canvas, caption, labelStrip, labelFont, new SKColor(32, 34, 38));

        float hubOffset = windowRect.Width * 0.25f;
        float spoolCenterY = windowRect.MidY + stripH * 0.22f;
        float maxTapeRadius = MathF.Min(windowRect.Width * 0.21f, windowRect.Height * 0.36f);
        float minHubRadius = MathF.Max(6.0f, maxTapeRadius * 0.42f);

        float progress = Math.Clamp(state.TapeProgress, 0.0f, 1.0f);
        float leftTapeRadius = minHubRadius + (maxTapeRadius - minHubRadius) * (1.0f - progress * 0.8f);
        float rightTapeRadius = minHubRadius + (maxTapeRadius - minHubRadius) * (0.2f + progress * 0.8f);

        RenderSpool(canvas, windowRect.MidX - hubOffset, spoolCenterY, minHubRadius, leftTapeRadius, state.ReelAngle);
        RenderSpool(canvas, windowRect.MidX + hubOffset, spoolCenterY, minHubRadius, rightTapeRadius, state.ReelAngle * 1.08f);

        SKRect tapeWindow = new(windowRect.MidX - hubOffset * 0.45f, spoolCenterY - minHubRadius * 0.65f, windowRect.MidX + hubOffset * 0.45f, spoolCenterY + minHubRadius * 0.65f);
        using (SKPaint tapeWindowBg = new() { Color = new SKColor(16, 17, 19), IsAntialias = true })
        {
            canvas.DrawRoundRect(tapeWindow, 2.0f, 2.0f, tapeWindowBg);
        }

        using SKPaint tapeStrip = new() { Color = TapeColor, StrokeWidth = 2.5f };
        canvas.DrawLine(tapeWindow.Left + 2.0f, tapeWindow.MidY, tapeWindow.Right - 2.0f, tapeWindow.MidY, tapeStrip);
    }

    private static void RenderSpool(SKCanvas canvas, float cx, float cy, float hubRadius, float tapeRadius, float angleDeg)
    {
        using (SKPaint tapePaint = new() { Color = new SKColor(58, 36, 22), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, tapeRadius, tapePaint);
        }

        using (SKPaint tapeRing = new() { Color = new SKColor(85, 56, 36, 90), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, (hubRadius + tapeRadius) * 0.5f, tapeRing);
        }

        using (SKPaint hubPaint = new() { Color = new SKColor(232, 232, 228), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, hubRadius, hubPaint);
        }

        float innerHole = hubRadius * 0.52f;
        using (SKPaint holePaint = new() { Color = new SKColor(22, 24, 28), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, innerHole, holePaint);
        }

        using SKPaint toothPaint = new() { Color = new SKColor(232, 232, 228), StrokeWidth = 1.6f, IsAntialias = true };
        for (int i = 0; i < 6; i++)
        {
            float rad = (angleDeg + i * 60.0f) * (MathF.PI / 180.0f);
            float cos = MathF.Cos(rad);
            float sin = MathF.Sin(rad);
            canvas.DrawLine(cx + cos * (innerHole * 0.42f), cy + sin * (innerHole * 0.42f), cx + cos * innerHole, cy + sin * innerHole, toothPaint);
        }
    }

    private static void RenderEmptyCapstan(SKCanvas canvas, float cx, float cy, float angleDeg)
    {
        using (SKPaint ringPaint = new() { Color = new SKColor(95, 98, 105), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, 8.0f, ringPaint);
        }

        using (SKPaint corePaint = new() { Color = new SKColor(22, 24, 28), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, 4.5f, corePaint);
        }

        using SKPaint notchPaint = new() { Color = new SKColor(180, 184, 190), StrokeWidth = 1.4f, IsAntialias = true };
        for (int i = 0; i < 3; i++)
        {
            float rad = (angleDeg + i * 120.0f) * (MathF.PI / 180.0f);
            canvas.DrawLine(cx, cy, cx + MathF.Cos(rad) * 5.0f, cy + MathF.Sin(rad) * 5.0f, notchPaint);
        }
    }

    private static void RenderGlassGlare(SKCanvas canvas, SKRect rect)
    {
        using SKPath glarePath = new();
        glarePath.MoveTo(rect.Left, rect.Top);
        glarePath.LineTo(rect.Left + rect.Width * 0.55f, rect.Top);
        glarePath.LineTo(rect.Left + rect.Width * 0.18f, rect.Bottom);
        glarePath.LineTo(rect.Left, rect.Bottom);
        glarePath.Close();

        using SKPaint glarePaint = new() { Color = new SKColor(255, 255, 255, 26), IsAntialias = true };
        canvas.DrawPath(glarePath, glarePaint);
    }

    private static SKColor ShiftColor(SKColor color, int delta)
    {
        byte r = (byte)Math.Clamp(color.Red + delta, 0, 255);
        byte g = (byte)Math.Clamp(color.Green + delta, 0, 255);
        byte b = (byte)Math.Clamp(color.Blue + delta, 0, 255);
        return new SKColor(r, g, b, color.Alpha);
    }
}