using System.Collections.Concurrent;
using SkiaSharp;

namespace MagicPlayer.Elements.Rendering.Core;

/// <summary>
/// Flyweight cache for SkiaSharp typefaces, fonts, and crisp text helpers.
/// </summary>
public static class DeckFonts
{
    private static readonly SKTypeface SansNormalTypeface = SKTypeface.FromFamilyName("Segoe UI", SKFontStyle.Normal);
    private static readonly SKTypeface SansBoldTypeface = SKTypeface.FromFamilyName("Segoe UI", SKFontStyle.Bold);
    private static readonly SKTypeface MonoBoldTypeface = SKTypeface.FromFamilyName("Consolas", SKFontStyle.Bold);

    private static readonly ConcurrentDictionary<(int Kind, int SizeTenths), SKFont> FontCache = new();

    /// <summary>
    /// Gets a cached sans-serif font for the requested size.
    /// </summary>
    public static SKFont GetSans(float size, bool bold = false) => GetOrCreate(bold ? 1 : 0, bold ? SansBoldTypeface : SansNormalTypeface, size);

    /// <summary>
    /// Gets a cached monospace bold font for counters and technical markings.
    /// </summary>
    public static SKFont GetMono(float size) => GetOrCreate(2, MonoBoldTypeface, size);

    /// <summary>
    /// Draws single-line text at the specified baseline coordinates.
    /// </summary>
    public static void DrawText(SKCanvas canvas, string text, float x, float y, SKFont font, SKColor color, SKTextAlign align = SKTextAlign.Center)
    {
        if (string.IsNullOrEmpty(text))
        {
            return;
        }

        using SKPaint paint = new() { Color = color, IsAntialias = true };
        canvas.DrawText(text, x, y, align, font, paint);
    }

    /// <summary>
    /// Draws text centered both horizontally and vertically inside the given rectangle.
    /// </summary>
    public static void DrawCenteredText(SKCanvas canvas, string text, SKRect rect, SKFont font, SKColor color)
    {
        if (string.IsNullOrEmpty(text))
        {
            return;
        }

        SKFontMetrics metrics = font.Metrics;
        float baselineY = rect.MidY - (metrics.Ascent + metrics.Descent) * 0.5f;
        DrawText(canvas, text, rect.MidX, baselineY, font, color, SKTextAlign.Center);
    }

    private static SKFont GetOrCreate(int kind, SKTypeface typeface, float size)
    {
        int sizeTenths = Math.Max(10, (int)MathF.Round(size * 10.0f));
        return FontCache.GetOrAdd((kind, sizeTenths), key => new SKFont(typeface, key.SizeTenths / 10.0f) { Subpixel = true });
    }
}