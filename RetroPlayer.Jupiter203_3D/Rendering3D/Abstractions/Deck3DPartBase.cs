using System.Windows.Media.Media3D;
using RetroPlayer.Elements.Models;
using SkiaSharp;

namespace RetroPlayer.Jupiter203_3D.Rendering3D.Abstractions;

/// <summary>
/// Template Method base class for 3D deck parts providing logical-to-world coordinate conversion and hit-target registration.
/// </summary>
public abstract class Deck3DPartBase : IDeck3DPart
{
    public const double WorldScale = 0.01;
    public const double LogicalCenterX = 560.0;
    public const double LogicalCenterY = 594.0;

    public const double WoodBackZ = -2.35;
    public const double WoodFrontZ = 2.05;
    public const double FrontFaceZ = 2.50;

    public const double LowerPanelTopWorldY = -2.10;
    public const double LowerPanelBottomWorldY = -5.10;
    public const double LowerPanelBottomZ = 2.78;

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

    /// <summary>
    /// Returns true when the given world Y coordinate lies on the outward-slanted lower control strip.
    /// </summary>
    protected static bool IsOnLowerSlantedPanel(double worldY) => worldY < LowerPanelTopWorldY;

    /// <summary>
    /// Computes the outward tilt angle in degrees of the lower control panel.
    /// </summary>
    protected static double GetLowerPanelSlantDegrees() => Math.Atan2(LowerPanelBottomZ - FrontFaceZ, LowerPanelTopWorldY - LowerPanelBottomWorldY) * (180.0 / Math.PI);

    /// <summary>
    /// Computes the front surface Z coordinate at a given world Y, accounting for the slanted lower strip.
    /// </summary>
    protected static double GetPanelSurfaceZ(double worldY)
    {
        if (worldY >= LowerPanelTopWorldY)
        {
            return FrontFaceZ;
        }

        double t = Math.Clamp((LowerPanelTopWorldY - worldY) / (LowerPanelTopWorldY - LowerPanelBottomWorldY), 0.0, 1.0);
        return FrontFaceZ + t * (LowerPanelBottomZ - FrontFaceZ);
    }

}