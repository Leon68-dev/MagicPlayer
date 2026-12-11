using RetroPlayer.Elements.Models;
using SkiaSharp;

namespace RetroPlayer.Elements.Rendering.Core;

/// <summary>
/// Computes forward and inverse SkiaSharp matrices for deck rotation and viewport scaling.
/// </summary>
public static class DeckTransformHelper
{
    /// <summary>
    /// Returns the rotation angle in degrees corresponding to the enum value.
    /// </summary>
    public static float GetAngleDegrees(DeckRotation rotation) => rotation switch
    {
        DeckRotation.Deg90 => 90.0f,
        DeckRotation.Deg180 => 180.0f,
        DeckRotation.Deg270 => 270.0f,
        _ => 0.0f
    };

    /// <summary>
    /// Returns the effective logical dimensions after applying the specified rotation.
    /// </summary>
    public static SKSize GetRotatedSize(float logicalWidth, float logicalHeight, DeckRotation rotation)
    {
        if (rotation == DeckRotation.Deg90 || rotation == DeckRotation.Deg270)
        {
            return new SKSize(logicalHeight, logicalWidth);
        }

        return new SKSize(logicalWidth, logicalHeight);
    }

    /// <summary>
    /// Builds the matrix transforming local deck coordinates into canvas pixel coordinates.
    /// </summary>
    public static SKMatrix BuildDeckToCanvasMatrix(float logicalWidth, float logicalHeight, float canvasWidth, float canvasHeight, DeckRotation rotation)
    {
        if (logicalWidth <= 0.0f || logicalHeight <= 0.0f || canvasWidth <= 0.0f || canvasHeight <= 0.0f)
        {
            return SKMatrix.CreateIdentity();
        }

        SKSize rotated = GetRotatedSize(logicalWidth, logicalHeight, rotation);
        float scale = MathF.Min(canvasWidth / rotated.Width, canvasHeight / rotated.Height);

        SKMatrix matrix = SKMatrix.CreateTranslation(-logicalWidth * 0.5f, -logicalHeight * 0.5f);
        matrix = SKMatrix.Concat(SKMatrix.CreateRotationDegrees(GetAngleDegrees(rotation)), matrix);
        matrix = SKMatrix.Concat(SKMatrix.CreateScale(scale, scale), matrix);
        matrix = SKMatrix.Concat(SKMatrix.CreateTranslation(canvasWidth * 0.5f, canvasHeight * 0.5f), matrix);
        return matrix;
    }

    /// <summary>
    /// Maps a point in canvas pixel space back to local deck coordinates.
    /// </summary>
    public static bool TryMapCanvasToDeck(SKPoint canvasPoint, float logicalWidth, float logicalHeight, float canvasWidth, float canvasHeight, DeckRotation rotation, out SKPoint deckPoint)
    {
        SKMatrix forward = BuildDeckToCanvasMatrix(logicalWidth, logicalHeight, canvasWidth, canvasHeight, rotation);
        if (!forward.TryInvert(out SKMatrix inverse))
        {
            deckPoint = canvasPoint;
            return false;
        }

        deckPoint = inverse.MapPoint(canvasPoint);
        return true;
    }
}