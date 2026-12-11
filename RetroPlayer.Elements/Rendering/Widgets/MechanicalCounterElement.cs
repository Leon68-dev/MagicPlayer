using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using RetroPlayer.Elements.Rendering.Core;
using SkiaSharp;

namespace RetroPlayer.Elements.Rendering.Widgets;

/// <summary>
/// Mechanical rolling-drum tape counter widget (or digital VFD counter variant).
/// </summary>
public class MechanicalCounterElement : DeckElementBase
{
    public int Digits { get; init; } = 3;
    public bool IsDigitalVfd { get; init; }

    public SKColor FrameColor { get; init; } = new SKColor(22, 24, 28);
    public SKColor DrumColor { get; init; } = new SKColor(16, 18, 20);
    public SKColor DigitColor { get; init; } = new SKColor(235, 235, 235);

    /// <summary>
    /// Renders the counter bezel, individual digit drums, and current counter value.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        using (SKPaint framePaint = new() { Color = FrameColor, IsAntialias = true })
        {
            canvas.DrawRoundRect(Bounds, 3.0f, 3.0f, framePaint);
        }

        SKRect inner = new(Bounds.Left + 2.5f, Bounds.Top + 2.5f, Bounds.Right - 2.5f, Bounds.Bottom - 2.5f);
        if (inner.Width <= 4.0f || inner.Height <= 4.0f)
        {
            return;
        }

        int count = Math.Clamp(Digits, 2, 6);
        int mod = (int)Math.Pow(10, count);
        int value = Math.Abs(state.CounterValue) % mod;
        string text = value.ToString().PadLeft(count, '0');

        float cellGap = IsDigitalVfd ? 0.5f : 1.5f;
        float cellWidth = (inner.Width - cellGap * (count - 1)) / count;
        float fontSize = Math.Clamp(inner.Height * 0.72f, 8.0f, 18.0f);
        SKFont font = DeckFonts.GetMono(fontSize);

        if (IsDigitalVfd)
        {
            using SKPaint vfdBg = new() { Color = new SKColor(12, 24, 18) };
            canvas.DrawRect(inner, vfdBg);

            SKColor glowDigit = state.IsPowered ? new SKColor(115, 245, 165) : new SKColor(38, 65, 48);
            for (int i = 0; i < count; i++)
            {
                SKRect cell = new(inner.Left + i * (cellWidth + cellGap), inner.Top, inner.Left + i * (cellWidth + cellGap) + cellWidth, inner.Bottom);
                DeckFonts.DrawCenteredText(canvas, text[i].ToString(), cell, font, glowDigit);
            }
            return;
        }

        for (int i = 0; i < count; i++)
        {
            float left = inner.Left + i * (cellWidth + cellGap);
            SKRect drumRect = new(left, inner.Top, left + cellWidth, inner.Bottom);

            using (SKShader drumShader = SKShader.CreateLinearGradient(new SKPoint(drumRect.Left, drumRect.Top), new SKPoint(drumRect.Left, drumRect.Bottom), new[] { ShiftColor(DrumColor, -10), ShiftColor(DrumColor, 20), ShiftColor(DrumColor, -12) }, new[] { 0.0f, 0.5f, 1.0f }, SKShaderTileMode.Clamp))
            using (SKPaint drumPaint = new() { Shader = drumShader, IsAntialias = true })
            {
                canvas.DrawRoundRect(drumRect, 1.0f, 1.0f, drumPaint);
            }

            DeckFonts.DrawCenteredText(canvas, text[i].ToString(), drumRect, font, DigitColor);
        }

        using SKPaint glassPaint = new() { Color = new SKColor(255, 255, 255, 28) };
        canvas.DrawRect(new SKRect(inner.Left, inner.Top, inner.Right, inner.Top + inner.Height * 0.35f), glassPaint);
    }

    private static SKColor ShiftColor(SKColor color, int delta)
    {
        byte r = (byte)Math.Clamp(color.Red + delta, 0, 255);
        byte g = (byte)Math.Clamp(color.Green + delta, 0, 255);
        byte b = (byte)Math.Clamp(color.Blue + delta, 0, 255);
        return new SKColor(r, g, b, color.Alpha);
    }
}