using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using RetroPlayer.Elements.Models;
using RetroPlayer.Jupiter203_3D.Decks;
using RetroPlayer.Jupiter203_3D.Rendering3D.Abstractions;
using RetroPlayer.Jupiter203_3D.Rendering3D.Parts;
using SkiaSharp;

namespace RetroPlayer.Jupiter203_3D.Rendering3D.Core;

/// <summary>
/// Composes the 3D Jupiter-203 Stereo scene graph, studio lighting, camera, Y-axis rotation rig, and hit-target lookup.
/// </summary>
public sealed class Jupiter3DSceneComposer
{
    private readonly List<IDeck3DPart> _parts = new();
    private readonly Dictionary<GeometryModel3D, Deck3DHitTarget> _hitTargets = new();
    private readonly AxisAngleRotation3D _yawRotation = new(new Vector3D(0.0, 1.0, 0.0), 0.0);
    private const double TargetVerticalFovDegrees = 26.0;
    public Model3DGroup DeckRootGroup { get; } = new();
    public Model3DGroup LightsGroup { get; } = new();
    public PerspectiveCamera Camera { get; }

    public double YawAngleDegrees
    {
        get => _yawRotation.Angle;
        set => _yawRotation.Angle = NormalizeAngle(value);
    }

    public Jupiter3DSceneComposer(Jupiter3DFrontDeckDefinition deck, BitmapSource liveFrontPanelBitmap)
    {
        Camera = new PerspectiveCamera(new Point3D(0.0, 0.80, 28.8), new Vector3D(0.0, -0.018, -1.0), new Vector3D(0.0, 1.0, 0.0), TargetVerticalFovDegrees);
        DeckRootGroup.Transform = new RotateTransform3D(_yawRotation, 0.0, 0.0, 0.0);

        BuildLighting();

        // Order matters for alpha blending: opaque cabinet/headblock/controls first, translucent reels last
        AddPart(new Jupiter3DCabinetPart(liveFrontPanelBitmap));
        AddPart(new Jupiter3DHeadBlockPart());
        AddPart(new Jupiter3DControlsPart(deck));
        AddPart(new Jupiter3DReelAssemblyPart(deck));
    }

    /// <summary>
    /// Updates all animated 3D sub-assemblies from the latest deck render state.
    /// </summary>
    public void Update(DeckRenderState state)
    {
        foreach (IDeck3DPart part in _parts)
        {
            part.Update(state);
        }
    }

    /// <summary>
    /// Resolves a Viewport3D raycast result into its semantic hit zone and optional 2D logical deck coordinate.
    /// </summary>
    public (Deck3DHitZone Zone, SKPoint? LogicalPoint) ResolveHit(RayMeshGeometry3DHitTestResult hit)
    {
        if (hit.ModelHit is not GeometryModel3D geometry || !_hitTargets.TryGetValue(geometry, out Deck3DHitTarget? target))
        {
            return (Deck3DHitZone.None, null);
        }

        Point3D localPoint = ComputeBarycentricPoint(hit);
        return (target.Zone, target.ResolveLogicalPoint(localPoint));
    }

    private void AddPart(IDeck3DPart part)
    {
        _parts.Add(part);
        DeckRootGroup.Children.Add(part.Model);
        part.RegisterHitTargets(_hitTargets);
    }

    private void BuildLighting()
    {
        LightsGroup.Children.Add(new AmbientLight(Color.FromRgb(108, 108, 112)));
        LightsGroup.Children.Add(new DirectionalLight(Color.FromRgb(205, 200, 194), new Vector3D(0.42, -0.48, -0.78)));
        LightsGroup.Children.Add(new DirectionalLight(Color.FromRgb(125, 130, 138), new Vector3D(-0.55, -0.22, 0.72)));
        LightsGroup.Children.Add(new DirectionalLight(Color.FromRgb(70, 72, 76), new Vector3D(0.0, -1.0, -0.15)));
    }

    private static Point3D ComputeBarycentricPoint(RayMeshGeometry3DHitTestResult hit)
    {
        Point3D p1 = hit.MeshHit.Positions[hit.VertexIndex1];
        Point3D p2 = hit.MeshHit.Positions[hit.VertexIndex2];
        Point3D p3 = hit.MeshHit.Positions[hit.VertexIndex3];

        double w1 = hit.VertexWeight1;
        double w2 = hit.VertexWeight2;
        double w3 = hit.VertexWeight3;

        return new Point3D(p1.X * w1 + p2.X * w2 + p3.X * w3, p1.Y * w1 + p2.Y * w2 + p3.Y * w3, p1.Z * w1 + p2.Z * w2 + p3.Z * w3);
    }

    private static double NormalizeAngle(double angle)
    {
        double wrapped = angle % 360.0;
        return wrapped < 0.0 ? wrapped + 360.0 : wrapped;
    }

    /// <summary>
    /// Adjusts horizontal FieldOfView dynamically from viewport dimensions to keep constant vertical framing even when maximized.
    /// </summary>
    public void UpdateViewportAspect(double width, double height)
    {
        if (width <= 0.0 || height <= 0.0)
        {
            return;
        }

        double effectiveAspect = Math.Max(1.0, width / height);
        double halfVerticalRad = TargetVerticalFovDegrees * (Math.PI / 360.0);
        double halfHorizontalRad = Math.Atan(Math.Tan(halfVerticalRad) * effectiveAspect);
        Camera.FieldOfView = halfHorizontalRad * (360.0 / Math.PI);
    }
}