using System.Windows.Media.Media3D;
using RetroPlayer.Elements.Models;
using SkiaSharp;

namespace RetroPlayer.Jupiter203_3D.Rendering3D.Abstractions;

/// <summary>
/// Semantic interaction zone associated with a 3D geometry mesh.
/// </summary>
public enum Deck3DHitZone
{
    None,
    TopHandle,
    Body,
    FrontInteractive
}

/// <summary>
/// Describes how a 3D raycast hit on a GeometryModel3D maps to window dragging, 3D rotation, or a 2D logical control point.
/// </summary>
public sealed class Deck3DHitTarget
{
    public Deck3DHitZone Zone { get; init; }
    public SKPoint? FixedLogicalPoint { get; init; }
    public Func<Point3D, SKPoint>? LocalPointToLogical { get; init; }

    /// <summary>
    /// Resolves the 2D logical deck coordinate from a barycentric local mesh point when applicable.
    /// </summary>
    public SKPoint? ResolveLogicalPoint(Point3D localMeshPoint)
    {
        if (LocalPointToLogical is not null)
        {
            return LocalPointToLogical(localMeshPoint);
        }

        return FixedLogicalPoint;
    }
}

/// <summary>
/// Contract for an independent 3D deck sub-assembly capable of building geometry, updating animations, and registering hit targets.
/// </summary>
public interface IDeck3DPart
{
    Model3D Model { get; }

    void Update(DeckRenderState state);

    void RegisterHitTargets(IDictionary<GeometryModel3D, Deck3DHitTarget> hitTargets);
}