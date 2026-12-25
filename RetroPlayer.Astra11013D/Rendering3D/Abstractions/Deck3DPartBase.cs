using System.Windows.Media.Media3D;
using RetroPlayer.Elements.Models;
using SkiaSharp;

namespace RetroPlayer.Astra11013D.Rendering3D.Abstractions;

/// <summary>
/// Template Method base class for 3D Astra-110-1 parts providing logical-to-world coordinates, stepped Z profile, and hit-target registration.
/// </summary>
public abstract class Deck3DPartBase : IDeck3DPart
{
    public const double WorldScale = 0.01;
    public const double LogicalCenterX = 620.0;
    public const double LogicalCenterY = 529.0;

    public const double CabinetBackZ = -0.50;
    public const double CabinetFrontZ = 2.08;
    public const double UpperPlateZ = 1.96;
    public const double MiddleBarZ = 2.17;
    public const double LowerPanelTopZ = 2.68;
    public const double LowerPanelBottomZ = LowerPanelTopZ;

    public const double UpperPlateTopLogicalY = 36.0;
    public const double UpperPlateBottomLogicalY = 568.0;
    public const double MiddleBarTopLogicalY = 598.0;
    public const double MiddleBarBottomLogicalY = 668.0;
    public const double LowerPanelTopLogicalY = 716.0;
    public const double LowerPanelBottomLogicalY = 1016.0;

    public const double UpperPlateTopWorldY = (LogicalCenterY - UpperPlateTopLogicalY) * WorldScale;
    public const double UpperPlateBottomWorldY = (LogicalCenterY - UpperPlateBottomLogicalY) * WorldScale;
    public const double MiddleBarTopWorldY = (LogicalCenterY - MiddleBarTopLogicalY) * WorldScale;
    public const double MiddleBarBottomWorldY = (LogicalCenterY - MiddleBarBottomLogicalY) * WorldScale;
    public const double LowerPanelTopWorldY = (LogicalCenterY - LowerPanelTopLogicalY) * WorldScale;
    public const double LowerPanelBottomWorldY = (LogicalCenterY - LowerPanelBottomLogicalY) * WorldScale;

    private readonly Dictionary<GeometryModel3D, Deck3DHitTarget> _localTargets = new();

    protected Model3DGroup Group { get; } = new();

    public Model3D Model => Group;

    /// <summary>
    /// Updates dynamic 3D transforms or materials for the current render state.
    /// </summary>
    public virtual void Update(DeckRenderState state)
    {
    }

    /// <summary>
    /// Registers all interactive or structural hit targets owned by this part.
    /// </summary>
    public void RegisterHitTargets(IDictionary<GeometryModel3D, Deck3DHitTarget> hitTargets)
    {
        foreach (KeyValuePair<GeometryModel3D, Deck3DHitTarget> entry in _localTargets)
        {
            hitTargets[entry.Key] = entry.Value;
        }
    }

    /// <summary>
    /// Converts a 2D logical X coordinate to 3D world X.
    /// </summary>
    protected static double ToWorldX(double logicalX) => (logicalX - LogicalCenterX) * WorldScale;

    /// <summary>
    /// Converts a 2D logical Y coordinate to 3D world Y (upward positive).
    /// </summary>
    protected static double ToWorldY(double logicalY) => (LogicalCenterY - logicalY) * WorldScale;

    /// <summary>
    /// Converts a 2D logical dimension to 3D world units.
    /// </summary>
    protected static double ToWorldSize(double logicalSize) => logicalSize * WorldScale;

    /// <summary>
    /// Converts a 3D world X coordinate back to 2D logical X.
    /// </summary>
    protected static float ToLogicalX(double worldX) => (float)(worldX / WorldScale + LogicalCenterX);

    /// <summary>
    /// Converts a 3D world Y coordinate back to 2D logical Y.
    /// </summary>
    protected static float ToLogicalY(double worldY) => (float)(LogicalCenterY - worldY / WorldScale);

    /// <summary>
    /// Returns true when the given world Y coordinate lies on the outward-slanted lower control module panel.
    /// </summary>
    protected static bool IsOnLowerSlantedPanel(double worldY) => worldY <= LowerPanelTopWorldY;

    /// <summary>
    /// Computes the outward tilt angle in degrees of the lower 3-module control panel.
    /// </summary>
    protected static double GetLowerPanelSlantDegrees() => Math.Atan2(LowerPanelBottomZ - LowerPanelTopZ, LowerPanelTopWorldY - LowerPanelBottomWorldY) * (180.0 / Math.PI);

    /// <summary>
    /// Computes the exact stepped front surface Z coordinate for any world Y across all three Astra-110-1 tiers.
    /// </summary>
    protected static double GetPanelSurfaceZ(double worldY)
    {
        if (worldY >= UpperPlateBottomWorldY)
        {
            return UpperPlateZ;
        }

        if (worldY > MiddleBarTopWorldY)
        {
            double t = (UpperPlateBottomWorldY - worldY) / (UpperPlateBottomWorldY - MiddleBarTopWorldY);
            return UpperPlateZ + t * (MiddleBarZ - UpperPlateZ);
        }

        if (worldY >= MiddleBarBottomWorldY)
        {
            return MiddleBarZ;
        }

        if (worldY > LowerPanelTopWorldY)
        {
            double t = (MiddleBarBottomWorldY - worldY) / (MiddleBarBottomWorldY - LowerPanelTopWorldY);
            return MiddleBarZ + t * (LowerPanelTopZ - MiddleBarZ);
        }

        double lowerT = Math.Clamp((LowerPanelTopWorldY - worldY) / (LowerPanelTopWorldY - LowerPanelBottomWorldY), 0.0, 1.0);
        return LowerPanelTopZ + lowerT * (LowerPanelBottomZ - LowerPanelTopZ);
    }

    /// <summary>
    /// Creates a mounting transform seating local Z=0 geometry flush on the surface at (cx, cy) and matching lower panel tilt.
    /// </summary>
    protected static Transform3D CreateSurfaceMountTransform(double cx, double cy)
    {
        double surfaceZ = GetPanelSurfaceZ(cy);
        if (!IsOnLowerSlantedPanel(cy))
        {
            return new TranslateTransform3D(0.0, 0.0, surfaceZ);
        }

        Transform3DGroup mount = new();
        mount.Children.Add(new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(1.0, 0.0, 0.0), -GetLowerPanelSlantDegrees()), cx, cy, 0.0));
        mount.Children.Add(new TranslateTransform3D(0.0, 0.0, surfaceZ));
        return mount;
    }

    /// <summary>
    /// Adds a GeometryModel3D to the part group and records its hit-test binding.
    /// </summary>
    protected GeometryModel3D AddMesh(MeshGeometry3D geometry, Material material, Deck3DHitZone zone, SKPoint? fixedLogicalPoint = null, Func<Point3D, SKPoint>? localPointToLogical = null, Material? backMaterial = null)
    {
        GeometryModel3D model = new(geometry, material);
        if (backMaterial is not null)
        {
            model.BackMaterial = backMaterial;
        }

        Group.Children.Add(model);
        _localTargets[model] = new Deck3DHitTarget
        {
            Zone = zone,
            FixedLogicalPoint = fixedLogicalPoint,
            LocalPointToLogical = localPointToLogical
        };

        return model;
    }

    /// <summary>
    /// Registers an existing GeometryModel3D that was already added inside a nested Model3DGroup.
    /// </summary>
    protected void RegisterNestedMesh(GeometryModel3D model, Deck3DHitZone zone, SKPoint? fixedLogicalPoint = null, Func<Point3D, SKPoint>? localPointToLogical = null)
    {
        _localTargets[model] = new Deck3DHitTarget
        {
            Zone = zone,
            FixedLogicalPoint = fixedLogicalPoint,
            LocalPointToLogical = localPointToLogical
        };
    }
}