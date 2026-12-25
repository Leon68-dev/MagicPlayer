using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using SkiaSharp;

namespace RetroPlayer.Astra11013D.Rendering3D.Core;

/// <summary>
/// Converts procedural SkiaSharp drawings into frozen WPF textures and 3D materials.
/// </summary>
public static class SkiaTextureHelper
{
    /// <summary>
    /// Renders an SKCanvas drawing callback into a frozen BGRA32 BitmapSource.
    /// </summary>
    public static BitmapSource RenderToBitmapSource(int width, int height, Action<SKCanvas> drawAction)
    {
        SKImageInfo info = new(width, height, SKColorType.Bgra8888, SKAlphaType.Premul);
        using SKSurface surface = SKSurface.Create(info);
        surface.Canvas.Clear(SKColors.Transparent);
        drawAction(surface.Canvas);
        surface.Canvas.Flush();

        WriteableBitmap bitmap = new(width, height, 96.0, 96.0, PixelFormats.Pbgra32, null);
        bitmap.Lock();
        try
        {
            using SKImage image = surface.Snapshot();
            using SKPixmap? pixmap = image.PeekPixels();
            if (pixmap is not null)
            {
                image.ReadPixels(info, bitmap.BackBuffer, bitmap.BackBufferStride, 0, 0);
            }

            bitmap.AddDirtyRect(new Int32Rect(0, 0, width, height));
        }
        finally
        {
            bitmap.Unlock();
        }

        bitmap.Freeze();
        return bitmap;
    }

    /// <summary>
    /// Creates a reusable frozen matte/satin material with optional specular highlight from an SKCanvas texture.
    /// </summary>
    public static Material CreateTexturedMaterial(int width, int height, Action<SKCanvas> drawAction, double specularPower = 24.0, byte specularIntensity = 60, bool freeze = true)
    {
        BitmapSource source = RenderToBitmapSource(width, height, drawAction);
        return CreateImageMaterial(source, specularPower, specularIntensity, freeze);
    }

    /// <summary>
    /// Wraps an ImageSource into a DiffuseMaterial optionally combined with a SpecularMaterial in a MaterialGroup.
    /// </summary>
    public static Material CreateImageMaterial(ImageSource source, double specularPower = 0.0, byte specularIntensity = 0, bool freeze = true)
    {
        ImageBrush brush = new(source)
        {
            Stretch = Stretch.Fill
        };
        if (freeze && brush.CanFreeze)
        {
            brush.Freeze();
        }

        DiffuseMaterial diffuse = new(brush);
        if (specularIntensity == 0 || specularPower <= 0.0)
        {
            if (freeze && diffuse.CanFreeze)
            {
                diffuse.Freeze();
            }

            return diffuse;
        }

        SpecularMaterial specular = new(new SolidColorBrush(Color.FromArgb(specularIntensity, 255, 255, 255)), specularPower);
        MaterialGroup group = new();
        group.Children.Add(diffuse);
        group.Children.Add(specular);
        if (freeze && group.CanFreeze)
        {
            group.Freeze();
        }

        return group;
    }

    /// <summary>
    /// Creates a solid diffuse+specular material from RGB color values.
    /// </summary>
    public static Material CreateSolidMaterial(byte r, byte g, byte b, double specularPower = 32.0, byte specularIntensity = 70, byte alpha = 255)
    {
        Color color = Color.FromArgb(alpha, r, g, b);
        SolidColorBrush diffuseBrush = new(color);
        diffuseBrush.Freeze();

        DiffuseMaterial diffuse = new(diffuseBrush);
        if (specularIntensity == 0 || specularPower <= 0.0)
        {
            diffuse.Freeze();
            return diffuse;
        }

        SolidColorBrush specBrush = new(Color.FromArgb(specularIntensity, 255, 255, 255));
        specBrush.Freeze();

        MaterialGroup group = new();
        group.Children.Add(diffuse);
        group.Children.Add(new SpecularMaterial(specBrush, specularPower));
        group.Freeze();
        return group;
    }

    /// <summary>
    /// Creates a glossy metallic material (chrome, brushed steel, or dark gunmetal) tuned for Viewport3D lighting.
    /// </summary>
    public static Material CreateMetallicMaterial(byte r, byte g, byte b, byte specR = 255, byte specG = 255, byte specB = 255, double specularPower = 96.0)
    {
        SolidColorBrush diffuseBrush = new(Color.FromRgb(r, g, b));
        diffuseBrush.Freeze();

        SolidColorBrush specBrush = new(Color.FromRgb(specR, specG, specB));
        specBrush.Freeze();

        MaterialGroup group = new();
        group.Children.Add(new DiffuseMaterial(diffuseBrush));
        group.Children.Add(new SpecularMaterial(specBrush, specularPower));
        group.Freeze();
        return group;
    }

    /// <summary>
    /// Creates a glowing LED indicator material combining diffuse base, optional emissive tint, and tight specular highlight.
    /// </summary>
    public static Material CreateLedMaterial(byte r, byte g, byte b, bool isLit)
    {
        MaterialGroup group = new();
        if (isLit)
        {
            SolidColorBrush diff = new(Color.FromRgb(r, g, b));
            diff.Freeze();
            SolidColorBrush emit = new(Color.FromRgb((byte)Math.Min(255, r + 30), (byte)Math.Min(255, g + 30), (byte)Math.Min(255, b + 30)));
            emit.Freeze();
            group.Children.Add(new DiffuseMaterial(diff));
            group.Children.Add(new EmissiveMaterial(emit));
        }
        else
        {
            SolidColorBrush diff = new(Color.FromRgb((byte)(r / 4 + 18), (byte)(g / 4 + 16), (byte)(b / 4 + 16)));
            diff.Freeze();
            group.Children.Add(new DiffuseMaterial(diff));
        }

        SolidColorBrush spec = new(Color.FromArgb(200, 255, 255, 255));
        spec.Freeze();
        group.Children.Add(new SpecularMaterial(spec, 96.0));
        group.Freeze();
        return group;
    }
}