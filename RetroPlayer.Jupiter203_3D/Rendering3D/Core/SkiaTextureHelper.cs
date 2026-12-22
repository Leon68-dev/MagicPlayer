using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using SkiaSharp;

namespace RetroPlayer.Jupiter203_3D.Rendering3D.Core;

/// <summary>
/// Converts SkiaSharp procedural drawings into frozen WPF BitmapSource textures and Viewport3D materials.
/// </summary>
public static class SkiaTextureHelper
{
    /// <summary>
    /// Creates a frozen Pbgra32 BitmapSource rendered procedurally via SkiaSharp.
    /// </summary>
    public static BitmapSource CreateFrozenBitmap(int width, int height, Action<SKCanvas, int, int> drawAction)
    {
        WriteableBitmap bitmap = new(width, height, 96.0, 96.0, PixelFormats.Pbgra32, null);
        RenderIntoBitmap(bitmap, drawAction);
        bitmap.Freeze();
        return bitmap;
    }

    /// <summary>
    /// Renders directly into an existing WriteableBitmap backbuffer via SkiaSharp with zero intermediate buffer allocation.
    /// </summary>
    public static void RenderIntoBitmap(WriteableBitmap bitmap, Action<SKCanvas, int, int> drawAction)
    {
        int width = bitmap.PixelWidth;
        int height = bitmap.PixelHeight;

        bitmap.Lock();
        try
        {
            SKImageInfo info = new(width, height, SKColorType.Bgra8888, SKAlphaType.Premul);
            using SKSurface surface = SKSurface.Create(info, bitmap.BackBuffer, bitmap.BackBufferStride);
            SKCanvas canvas = surface.Canvas;
            canvas.Clear(SKColors.Transparent);
            drawAction(canvas, width, height);
            canvas.Flush();

            bitmap.AddDirtyRect(new Int32Rect(0, 0, width, height));
        }
        finally
        {
            bitmap.Unlock();
        }
    }

    /// <summary>
    /// Creates a WPF DiffuseMaterial (optionally paired with SpecularMaterial for lacquered or metallic surfaces) from a SkiaSharp drawing.
    /// </summary>
    public static Material CreateTexturedMaterial(int width, int height, Action<SKCanvas, int, int> drawAction, bool isGlossy = false, double specularPower = 48.0, byte specularAlpha = 90)
    {
        BitmapSource source = CreateFrozenBitmap(width, height, drawAction);
        return CreateMaterialFromBitmap(source, isGlossy, specularPower, specularAlpha);
    }

    /// <summary>
    /// Wraps an existing BitmapSource in an ImageBrush-backed WPF Material.
    /// </summary>
    public static Material CreateMaterialFromBitmap(BitmapSource source, bool isGlossy = false, double specularPower = 48.0, byte specularAlpha = 90)
    {
        ImageBrush brush = new(source) { Stretch = Stretch.Fill };
        RenderOptions.SetBitmapScalingMode(brush, BitmapScalingMode.HighQuality);

        DiffuseMaterial diffuse = new(brush);
        if (!isGlossy)
        {
            return diffuse;
        }

        MaterialGroup group = new();
        group.Children.Add(diffuse);
        group.Children.Add(new SpecularMaterial(new SolidColorBrush(Color.FromArgb(specularAlpha, 255, 248, 240)), specularPower));
        return group;
    }

    /// <summary>
    /// Creates a solid-color WPF Material with optional metallic or glossy specular highlight.
    /// </summary>
    public static Material CreateSolidMaterial(Color color, bool isGlossy = false, double specularPower = 40.0, byte specularAlpha = 110)
    {
        DiffuseMaterial diffuse = new(new SolidColorBrush(color));
        if (!isGlossy)
        {
            return diffuse;
        }

        MaterialGroup group = new();
        group.Children.Add(diffuse);
        group.Children.Add(new SpecularMaterial(new SolidColorBrush(Color.FromArgb(specularAlpha, 255, 255, 255)), specularPower));
        return group;
    }
}