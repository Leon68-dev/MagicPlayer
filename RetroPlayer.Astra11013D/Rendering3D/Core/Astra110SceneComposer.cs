using RetroPlayer.Astra11013D.Decks;
using RetroPlayer.Astra11013D.Rendering3D.Abstractions;
using RetroPlayer.Astra11013D.Rendering3D.Parts;
using RetroPlayer.Astra11013D.Widgets;
using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using RetroPlayer.Elements.Rendering.Core;
using SkiaSharp;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace RetroPlayer.Astra11013D.Rendering3D.Core;

/// <summary>
/// Assembles the complete 3D Astra-110-1 scene, studio lighting, aspect-adaptive camera, Y-axis turntable rotation, and raycast hit registry.
/// </summary>
public sealed class Astra110SceneComposer
{
    private const double TargetVerticalFovDegrees = 23.5;

    private readonly List<IDeck3DPart> _parts = [];
    private readonly Dictionary<GeometryModel3D, Deck3DHitTarget> _hitTargets = new();
    private readonly AxisAngleRotation3D _yawRotation;
    private readonly List<IDeckElement> _sortedElements;

    public ModelVisual3D RootVisual { get; }
    public ModelVisual3D LightingVisual { get; }
    public PerspectiveCamera Camera { get; }

    public double YawAngleDegrees
    {
        get => _yawRotation.Angle;
        set => _yawRotation.Angle = NormalizeAngle(value);
    }

    public Astra110SceneComposer(Astra110DeckDefinition deck)
    {
        _sortedElements = deck.Elements.OrderBy(e => e.ZIndex).ToList();

        Camera = new PerspectiveCamera
        {
            Position = new Point3D(0.0, 0.72, 29.8),
            LookDirection = new Vector3D(0.0, -0.022, -1.0),
            UpDirection = new Vector3D(0.0, 1.0, 0.0),
            FieldOfView = 30.0,
            NearPlaneDistance = 1.0,
            FarPlaneDistance = 100.0
        };

        LightingVisual = BuildLighting();

        _yawRotation = new AxisAngleRotation3D(new Vector3D(0.0, 1.0, 0.0), 0.0);
        Model3DGroup deckGroup = new()
        {
            Transform = new RotateTransform3D(_yawRotation)
        };

        Astra110CabinetPart cabinet = new(RenderFrontTexture);
        Astra110HeadBlockPart headBlock = new();
        Astra110ControlsPart controls = new(deck);
        // Add transparent reel assembly last so WPF Viewport3D alpha-blends flanges over opaque geometry.
        Astra110ReelAssemblyPart reels = new(deck);

        AddPart(cabinet, deckGroup);
        AddPart(headBlock, deckGroup);
        AddPart(controls, deckGroup);
        AddPart(reels, deckGroup);

        RootVisual = new ModelVisual3D
        {
            Content = deckGroup
        };
    }

    /// <summary>
    /// Updates all 3D parts and the live SkiaSharp front panel texture for the current render state.
    /// </summary>
    public void Update(DeckRenderState state)
    {
        // Sync 3D reel mount state so left-click cycles reel styles when a track is loaded.
        foreach (IDeckElement element in _sortedElements)
        {
            if (element is Astra110ReelElement reel)
            {
                reel.IsMountedIn3D = state.HasTrack;
            }
        }

        foreach (IDeck3DPart part in _parts)
        {
            part.Update(state);
        }
    }

    /// <summary>
    /// Adjusts horizontal camera FOV from the viewport aspect ratio while maintaining a fixed vertical framing.
    /// </summary>
    public void UpdateCameraAspect(double viewportWidth, double viewportHeight)
    {
        if (viewportWidth <= 1.0 || viewportHeight <= 1.0)
        {
            return;
        }

        double aspect = viewportWidth / viewportHeight;
        double vFovRad = TargetVerticalFovDegrees * (Math.PI / 180.0);
        double hFovRad = 2.0 * Math.Atan(Math.Tan(vFovRad * 0.5) * aspect);
        Camera.FieldOfView = Math.Clamp(hFovRad * (180.0 / Math.PI), 14.0, 95.0);
    }

    /// <summary>
    /// Resolves a WPF 3D mesh raycast hit into its semantic zone and optional 2D logical deck coordinate.
    /// </summary>
    public bool TryResolveHit(RayMeshGeometry3DHitTestResult hit, out Deck3DHitTarget? target, out SKPoint? logicalPoint)
    {
        target = null;
        logicalPoint = null;

        if (hit.ModelHit is not GeometryModel3D model || !_hitTargets.TryGetValue(model, out target))
        {
            return false;
        }

        Point3D localPoint = ComputeBarycentricLocalPoint(hit);
        logicalPoint = target.ResolveLogicalPoint(localPoint);
        return true;
    }

    private void AddPart(IDeck3DPart part, Model3DGroup rootGroup)
    {
        _parts.Add(part);
        rootGroup.Children.Add(part.Model);
        part.RegisterHitTargets(_hitTargets);
    }

    private void RenderFrontTexture(SKCanvas canvas, DeckRenderState state)
    {
        foreach (IDeckElement element in _sortedElements)
        {
            if (element.Id is "chassis" or "silkscreen" or "counter" or "vu_left" or "vu_right")
            {
                element.Render(canvas, state);
            }
        }

        DrawSliderSlots(canvas);
    }

    private static void DrawSliderSlots(SKCanvas canvas)
    {
        using SKPaint slotPaint = new() { Color = new SKColor(18, 20, 22), IsAntialias = true };
        using SKPaint bevelPaint = new() { Color = new SKColor(242, 244, 246, 150), Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true };
        using SKPaint tickPaint = new() { Color = new SKColor(28, 30, 34), StrokeWidth = 1.4f, IsAntialias = true };

        // Four vertical slider slots (Bass, Treble, Volume Left, Volume Right).
        float[] verticalCentersX = [179.0f, 223.0f, 269.0f, 313.0f];
        foreach (float cx in verticalCentersX)
        {
            SKRect slot = new(cx - 3.5f, 784.0f, cx + 3.5f, 966.0f);
            canvas.DrawRoundRect(slot, 2.0f, 2.0f, slotPaint);
            canvas.DrawRoundRect(slot, 2.0f, 2.0f, bevelPaint);
        }

        // Two horizontal record-level slider slots with 0..10 scales.
        SKRect[] horizontalBounds =
        [
            new SKRect(476.0f, 926.0f, 619.0f, 974.0f),
            new SKRect(621.0f, 926.0f, 764.0f, 974.0f)
        ];

        SKFont scaleFont = DeckFonts.GetSans(10.0f, bold: true);
        foreach (SKRect bounds in horizontalBounds)
        {
            float slotY = bounds.MidY + 5.0f;
            float leftX = bounds.Left + 16.5f;
            float rightX = bounds.Right - 16.5f;

            SKRect slot = new(leftX - 4.0f, slotY - 3.5f, rightX + 4.0f, slotY + 3.5f);
            canvas.DrawRoundRect(slot, 2.0f, 2.0f, slotPaint);
            canvas.DrawRoundRect(slot, 2.0f, 2.0f, bevelPaint);

            for (int i = 0; i <= 10; i++)
            {
                float x = leftX + (rightX - leftX) * (i / 10.0f);
                float tickTop = i % 5 == 0 ? slotY - 19.0f : slotY - 14.0f;
                canvas.DrawLine(x, tickTop, x, slotY - 6.0f, tickPaint);
                canvas.DrawLine(x, slotY + 6.0f, x, slotY + 11.0f, tickPaint);
            }

            DeckFonts.DrawText(canvas, "0", leftX, slotY - 22.0f, scaleFont, new SKColor(28, 30, 34), SKTextAlign.Center);
            DeckFonts.DrawText(canvas, "10", rightX, slotY - 22.0f, scaleFont, new SKColor(28, 30, 34), SKTextAlign.Center);
        }
    }

    private static ModelVisual3D BuildLighting()
    {
        Model3DGroup lights = new();
        lights.Children.Add(new AmbientLight(Color.FromRgb(124, 126, 130)));
        lights.Children.Add(new DirectionalLight(Color.FromRgb(255, 255, 255), new Vector3D(-0.38, -0.48, -1.0)));
        lights.Children.Add(new DirectionalLight(Color.FromRgb(168, 172, 178), new Vector3D(0.75, -0.20, -0.65)));
        lights.Children.Add(new DirectionalLight(Color.FromRgb(176, 178, 184), new Vector3D(0.35, -0.35, 0.95)));
        lights.Children.Add(new DirectionalLight(Color.FromRgb(110, 112, 118), new Vector3D(-0.75, 0.45, 0.65)));

        return new ModelVisual3D
        {
            Content = lights
        };
    }

    private static Point3D ComputeBarycentricLocalPoint(RayMeshGeometry3DHitTestResult hit)
    {
        MeshGeometry3D mesh = hit.MeshHit;
        if (mesh.Positions.Count == 0)
        {
            return hit.PointHit;
        }

        Point3D p1 = mesh.Positions[hit.VertexIndex1];
        Point3D p2 = mesh.Positions[hit.VertexIndex2];
        Point3D p3 = mesh.Positions[hit.VertexIndex3];

        double x = p1.X * hit.VertexWeight1 + p2.X * hit.VertexWeight2 + p3.X * hit.VertexWeight3;
        double y = p1.Y * hit.VertexWeight1 + p2.Y * hit.VertexWeight2 + p3.Y * hit.VertexWeight3;
        double z = p1.Z * hit.VertexWeight1 + p2.Z * hit.VertexWeight2 + p3.Z * hit.VertexWeight3;
        return new Point3D(x, y, z);
    }

    private static double NormalizeAngle(double degrees)
    {
        double result = degrees % 360.0;
        if (result > 180.0)
        {
            result -= 360.0;
        }
        else if (result < -180.0)
        {
            result += 360.0;
        }

        return result;
    }
}