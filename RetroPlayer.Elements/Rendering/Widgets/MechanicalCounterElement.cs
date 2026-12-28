using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using RetroPlayer.Elements.Rendering.Core;
using SkiaSharp;
using System.Diagnostics;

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

    private static readonly string[] DigitStrings = ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9"];

    private bool _hasInitializedValue;
    private double _displayValue;
    private double _rollStartValue;
    private double _rollTargetValue;
    private int _lastRawCounter;
    private float _rollProgress = 1.0f;
    private long _lastTimestamp;
    private long _lastTickTimestamp;
    private double _estimatedTickInterval = 1.0;
    private bool _isContinuousRoll;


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

        float cellGap = IsDigitalVfd ? 0.5f : 1.5f;
        float cellWidth = (inner.Width - cellGap * (count - 1)) / count;
        float fontSize = Math.Clamp(inner.Height * 0.72f, 8.0f, 18.0f);
        SKFont font = DeckFonts.GetMono(fontSize);

        if (IsDigitalVfd)
        {
            string text = value.ToString().PadLeft(count, '0');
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

        double displayValue = UpdateDisplayValue(value, mod, state.Status == PlaybackStatus.Playing);

        for (int i = 0; i < count; i++)
        {
            float left = inner.Left + i * (cellWidth + cellGap);
            SKRect drumRect = new(left, inner.Top, left + cellWidth, inner.Bottom);
            double place = Math.Pow(10.0, count - 1 - i);
            double remainder = displayValue - Math.Floor(displayValue / (place * 10.0)) * (place * 10.0);
            int baseDigit = (int)Math.Floor(remainder / place) % 10;
            double lowerDigits = remainder - baseDigit * place;
            double carryThreshold = place - 1.0;
            double carry = lowerDigits >= carryThreshold ? (lowerDigits - carryThreshold) : 0.0;
            double drumPos = baseDigit + Math.Clamp(carry, 0.0, 1.0);

            DrawRollingDrum(canvas, drumRect, drumPos, font);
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

    private double UpdateDisplayValue(int targetValue, int mod, bool isPlaying)
    {
        long now = Stopwatch.GetTimestamp();
        if (!_hasInitializedValue)
        {
            _hasInitializedValue = true;
            _displayValue = targetValue;
            _rollStartValue = targetValue;
            _rollTargetValue = targetValue;
            _lastRawCounter = targetValue;
            _rollProgress = 1.0f;
            _lastTimestamp = now;
            _lastTickTimestamp = now;
            return _displayValue;
        }

        double dt = Math.Clamp((double)(now - _lastTimestamp) / Stopwatch.Frequency, 0.0, 0.1);
        _lastTimestamp = now;

        if (targetValue != _lastRawCounter)
        {
            double tickElapsed = (double)(now - _lastTickTimestamp) / Stopwatch.Frequency;
            _lastTickTimestamp = now;

            double normalizedDisplay = ((_displayValue % mod) + mod) % mod;
            double diff = targetValue - normalizedDisplay;
            if (diff < -mod * 0.5)
            {
                diff += mod;
            }
            else if (diff > mod * 0.5)
            {
                diff -= mod;
            }

            if (isPlaying && Math.Abs(diff) <= 1.5)
            {
                if (tickElapsed is >= 0.15 and <= 3.0)
                {
                    _estimatedTickInterval = _estimatedTickInterval * 0.6 + tickElapsed * 0.4;
                }

                _isContinuousRoll = true;
                _rollStartValue = normalizedDisplay;
                _rollTargetValue = normalizedDisplay + diff;
            }
            else
            {
                _isContinuousRoll = false;
                if (Math.Abs(diff) > 3.0)
                {
                    _rollStartValue = targetValue - Math.Sign(diff) * 2.0;
                    _rollTargetValue = targetValue;
                }
                else
                {
                    _rollStartValue = normalizedDisplay;
                    _rollTargetValue = normalizedDisplay + diff;
                }
            }

            _rollProgress = 0.0f;
            _lastRawCounter = targetValue;
        }

        if (_rollProgress < 1.0f)
        {
            double duration = _isContinuousRoll && isPlaying ? Math.Max(0.45, _estimatedTickInterval * 1.02) : 0.30;
            _rollProgress = Math.Min(1.0f, _rollProgress + (float)(dt / duration));
            float factor = _isContinuousRoll ? _rollProgress : (_rollProgress * _rollProgress * (3.0f - 2.0f * _rollProgress));
            _displayValue = _rollStartValue + (_rollTargetValue - _rollStartValue) * factor;
        }
        else
        {
            _displayValue = targetValue;
        }

        return ((_displayValue % mod) + mod) % mod;
    }

    private void DrawRollingDrum(SKCanvas canvas, SKRect drumRect, double drumPos, SKFont font)
    {
        int baseDigit = ((int)Math.Floor(drumPos) % 10 + 10) % 10;
        int nextDigit = (baseDigit + 1) % 10;
        float fraction = (float)(drumPos - Math.Floor(drumPos));

        canvas.Save();
        using (SKPath clipPath = new())
        {
            clipPath.AddRoundRect(drumRect, 1.0f, 1.0f);
            canvas.ClipPath(clipPath, SKClipOperation.Intersect, true);
        }

        using (SKShader drumShader = SKShader.CreateLinearGradient(new SKPoint(drumRect.Left, drumRect.Top), new SKPoint(drumRect.Left, drumRect.Bottom), new[] { ShiftColor(DrumColor, -18), ShiftColor(DrumColor, 24), ShiftColor(DrumColor, -20) }, new[] { 0.0f, 0.5f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint drumPaint = new() { Shader = drumShader, IsAntialias = true })
        {
            canvas.DrawRect(drumRect, drumPaint);
        }

        float travel = drumRect.Height * 0.85f;
        SKRect localRect = new(-drumRect.Width * 0.5f, -drumRect.Height * 0.5f, drumRect.Width * 0.5f, drumRect.Height * 0.5f);

        for (int pass = 0; pass < 2; pass++)
        {
            int digit = pass == 0 ? baseDigit : nextDigit;
            // Roll downward on forward increment and upward on rewind.
            float offset = pass == 0 ? fraction * travel : -(1.0f - fraction) * travel;
            if (MathF.Abs(offset) >= drumRect.Height)
            {
                continue;
            }

            // Compress vertically and dim edges to simulate a rotating cylindrical drum.
            float normY = Math.Clamp(offset / (drumRect.Height * 0.55f), -1.0f, 1.0f);
            float scaleY = Math.Max(0.25f, MathF.Cos(normY * 1.15f));
            byte alpha = (byte)Math.Clamp((int)(DigitColor.Alpha * (1.0f - MathF.Abs(normY) * 0.55f)), 40, 255);
            SKColor shadedColor = new(DigitColor.Red, DigitColor.Green, DigitColor.Blue, alpha);

            canvas.Save();
            canvas.Translate(drumRect.MidX, drumRect.MidY + offset);
            canvas.Scale(1.0f, scaleY);
            DeckFonts.DrawCenteredText(canvas, DigitStrings[digit], localRect, font, shadedColor);
            canvas.Restore();
        }

        using (SKShader shadowShader = SKShader.CreateLinearGradient(new SKPoint(drumRect.Left, drumRect.Top), new SKPoint(drumRect.Left, drumRect.Bottom), new[] { new SKColor(0, 0, 0, 100), new SKColor(0, 0, 0, 0), new SKColor(0, 0, 0, 0), new SKColor(0, 0, 0, 110) }, new[] { 0.0f, 0.24f, 0.76f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint shadowPaint = new() { Shader = shadowShader })
        {
            canvas.DrawRect(drumRect, shadowPaint);
        }

        canvas.Restore();
    }

}