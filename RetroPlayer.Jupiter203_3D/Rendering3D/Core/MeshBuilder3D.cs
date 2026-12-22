using System.Windows;
using System.Windows.Media.Media3D;

namespace RetroPlayer.Jupiter203_3D.Rendering3D.Core;

/// <summary>
/// Procedural MeshGeometry3D factory for building boxes, beveled housings, cylinders, fluted knobs, discs, and tape ribbons.
/// </summary>
public static class MeshBuilder3D
{
    /// <summary>
    /// Creates a single textured quad with UV coordinates mapped top-left (0,0) to bottom-right (1,1).
    /// </summary>
    public static MeshGeometry3D CreateTexturedQuad(Point3D bottomLeft, Point3D bottomRight, Point3D topRight, Point3D topLeft)
    {
        MeshGeometry3D mesh = new();
        AddQuad(mesh, bottomLeft, bottomRight, topRight, topLeft);
        mesh.Freeze();
        return mesh;
    }

    /// <summary>
    /// Creates an axis-aligned box with sharp per-face normals and selectable faces.
    /// </summary>
    public static MeshGeometry3D CreateBox(double minX, double maxX, double minY, double maxY, double minZ, double maxZ, bool includeFront = true, bool includeBack = true, bool includeLeft = true, bool includeRight = true, bool includeTop = true, bool includeBottom = true)
    {
        MeshGeometry3D mesh = new();

        if (includeFront)
        {
            AddQuad(mesh, new Point3D(minX, minY, maxZ), new Point3D(maxX, minY, maxZ), new Point3D(maxX, maxY, maxZ), new Point3D(minX, maxY, maxZ));
        }

        if (includeBack)
        {
            AddQuad(mesh, new Point3D(maxX, minY, minZ), new Point3D(minX, minY, minZ), new Point3D(minX, maxY, minZ), new Point3D(maxX, maxY, minZ));
        }

        if (includeRight)
        {
            AddQuad(mesh, new Point3D(maxX, minY, maxZ), new Point3D(maxX, minY, minZ), new Point3D(maxX, maxY, minZ), new Point3D(maxX, maxY, maxZ));
        }

        if (includeLeft)
        {
            AddQuad(mesh, new Point3D(minX, minY, minZ), new Point3D(minX, minY, maxZ), new Point3D(minX, maxY, maxZ), new Point3D(minX, maxY, minZ));
        }

        if (includeTop)
        {
            AddQuad(mesh, new Point3D(minX, maxY, maxZ), new Point3D(maxX, maxY, maxZ), new Point3D(maxX, maxY, minZ), new Point3D(minX, maxY, minZ));
        }

        if (includeBottom)
        {
            AddQuad(mesh, new Point3D(minX, minY, minZ), new Point3D(maxX, minY, minZ), new Point3D(maxX, minY, maxZ), new Point3D(minX, minY, maxZ));
        }

        mesh.Freeze();
        return mesh;
    }

    /// <summary>
    /// Creates a rectangular plate with chamfered bevel sides between backZ and frontZ.
    /// </summary>
    public static MeshGeometry3D CreateBeveledPlate(double minX, double maxX, double minY, double maxY, double backZ, double frontZ, double bevelInset, bool includeFrontFace = true)
    {
        MeshGeometry3D mesh = new();

        Point3D bBL = new(minX, minY, backZ);
        Point3D bBR = new(maxX, minY, backZ);
        Point3D bTR = new(maxX, maxY, backZ);
        Point3D bTL = new(minX, maxY, backZ);

        Point3D fBL = new(minX + bevelInset, minY + bevelInset, frontZ);
        Point3D fBR = new(maxX - bevelInset, minY + bevelInset, frontZ);
        Point3D fTR = new(maxX - bevelInset, maxY - bevelInset, frontZ);
        Point3D fTL = new(minX + bevelInset, maxY - bevelInset, frontZ);

        if (includeFrontFace)
        {
            AddQuad(mesh, fBL, fBR, fTR, fTL);
        }

        AddQuad(mesh, bBL, bBR, fBR, fBL);
        AddQuad(mesh, bBR, bTR, fTR, fBR);
        AddQuad(mesh, bTR, bTL, fTL, fTR);
        AddQuad(mesh, bTL, bBL, fBL, fTL);

        mesh.Freeze();
        return mesh;
    }

    /// <summary>
    /// Creates a cylinder or frustum along the Z axis with UV-mapped circular caps.
    /// </summary>
    public static MeshGeometry3D CreateCylinderZ(double cx, double cy, double zBack, double zFront, double radiusBack, double radiusFront, int segments = 48, bool capBack = false, bool capFront = true)
    {
        MeshGeometry3D mesh = new();
        double step = 2.0 * Math.PI / segments;

        for (int i = 0; i < segments; i++)
        {
            double a0 = i * step;
            double a1 = (i + 1) * step;
            double c0 = Math.Cos(a0);
            double s0 = Math.Sin(a0);
            double c1 = Math.Cos(a1);
            double s1 = Math.Sin(a1);

            Point3D p0b = new(cx + c0 * radiusBack, cy + s0 * radiusBack, zBack);
            Point3D p1b = new(cx + c1 * radiusBack, cy + s1 * radiusBack, zBack);
            Point3D p1f = new(cx + c1 * radiusFront, cy + s1 * radiusFront, zFront);
            Point3D p0f = new(cx + c0 * radiusFront, cy + s0 * radiusFront, zFront);

            AddQuad(mesh, p0b, p1b, p1f, p0f);
        }

        if (capFront)
        {
            int centerIndex = mesh.Positions.Count;
            mesh.Positions.Add(new Point3D(cx, cy, zFront));
            mesh.TextureCoordinates.Add(new Point(0.5, 0.5));

            for (int i = 0; i <= segments; i++)
            {
                double a = i * step;
                double c = Math.Cos(a);
                double s = Math.Sin(a);
                mesh.Positions.Add(new Point3D(cx + c * radiusFront, cy + s * radiusFront, zFront));
                mesh.TextureCoordinates.Add(new Point(0.5 + 0.5 * c, 0.5 - 0.5 * s));
            }

            for (int i = 0; i < segments; i++)
            {
                mesh.TriangleIndices.Add(centerIndex);
                mesh.TriangleIndices.Add(centerIndex + 1 + i);
                mesh.TriangleIndices.Add(centerIndex + 2 + i);
            }
        }

        if (capBack)
        {
            int centerIndex = mesh.Positions.Count;
            mesh.Positions.Add(new Point3D(cx, cy, zBack));
            mesh.TextureCoordinates.Add(new Point(0.5, 0.5));

            for (int i = 0; i <= segments; i++)
            {
                double a = i * step;
                double c = Math.Cos(a);
                double s = Math.Sin(a);
                mesh.Positions.Add(new Point3D(cx + c * radiusBack, cy + s * radiusBack, zBack));
                mesh.TextureCoordinates.Add(new Point(0.5 - 0.5 * c, 0.5 - 0.5 * s));
            }

            for (int i = 0; i < segments; i++)
            {
                mesh.TriangleIndices.Add(centerIndex);
                mesh.TriangleIndices.Add(centerIndex + 2 + i);
                mesh.TriangleIndices.Add(centerIndex + 1 + i);
            }
        }

        mesh.Freeze();
        return mesh;
    }

    /// <summary>
    /// Creates a fluted rotary knob skirt along the Z axis with radial grip ribs.
    /// </summary>
    public static MeshGeometry3D CreateFlutedKnobSkirtZ(double cx, double cy, double zBack, double zFront, double radiusBack, double radiusFront, int flutes = 20, double fluteDepth = 0.025)
    {
        MeshGeometry3D mesh = new();
        int steps = flutes * 4;
        double stepAngle = 2.0 * Math.PI / steps;

        for (int i = 0; i < steps; i++)
        {
            double a0 = i * stepAngle;
            double a1 = (i + 1) * stepAngle;

            double wave0 = Math.Cos(a0 * flutes) * 0.5 + 0.5;
            double wave1 = Math.Cos(a1 * flutes) * 0.5 + 0.5;

            double rb0 = radiusBack - wave0 * fluteDepth;
            double rb1 = radiusBack - wave1 * fluteDepth;
            double rf0 = radiusFront - wave0 * (fluteDepth * 0.75);
            double rf1 = radiusFront - wave1 * (fluteDepth * 0.75);

            Point3D p0b = new(cx + Math.Cos(a0) * rb0, cy + Math.Sin(a0) * rb0, zBack);
            Point3D p1b = new(cx + Math.Cos(a1) * rb1, cy + Math.Sin(a1) * rb1, zBack);
            Point3D p1f = new(cx + Math.Cos(a1) * rf1, cy + Math.Sin(a1) * rf1, zFront);
            Point3D p0f = new(cx + Math.Cos(a0) * rf0, cy + Math.Sin(a0) * rf0, zFront);

            AddQuad(mesh, p0b, p1b, p1f, p0f);
        }

        mesh.Freeze();
        return mesh;
    }

    /// <summary>
    /// Creates a vertical cylinder along the Y axis (used for handle mounting posts).
    /// </summary>
    public static MeshGeometry3D CreateCylinderY(double cx, double cz, double yBottom, double yTop, double radius, int segments = 24)
    {
        MeshGeometry3D mesh = new();
        double step = 2.0 * Math.PI / segments;

        for (int i = 0; i < segments; i++)
        {
            double a0 = i * step;
            double a1 = (i + 1) * step;

            Point3D p0b = new(cx + Math.Cos(a0) * radius, yBottom, cz + Math.Sin(a0) * radius);
            Point3D p1b = new(cx + Math.Cos(a1) * radius, yBottom, cz + Math.Sin(a1) * radius);
            Point3D p1t = new(cx + Math.Cos(a1) * radius, yTop, cz + Math.Sin(a1) * radius);
            Point3D p0t = new(cx + Math.Cos(a0) * radius, yTop, cz + Math.Sin(a0) * radius);

            AddQuad(mesh, p1b, p0b, p0t, p1t);
        }

        mesh.Freeze();
        return mesh;
    }

    /// <summary>
    /// Creates a flat circular ring facing +Z with UV coordinates mapped to the bounding square.
    /// </summary>
    public static MeshGeometry3D CreateAnnulusDiscZ(double cx, double cy, double z, double innerRadius, double outerRadius, int segments = 64)
    {
        MeshGeometry3D mesh = new();
        double step = 2.0 * Math.PI / segments;

        for (int i = 0; i < segments; i++)
        {
            double a0 = i * step;
            double a1 = (i + 1) * step;
            double c0 = Math.Cos(a0);
            double s0 = Math.Sin(a0);
            double c1 = Math.Cos(a1);
            double s1 = Math.Sin(a1);

            Point3D i0 = new(cx + c0 * innerRadius, cy + s0 * innerRadius, z);
            Point3D o0 = new(cx + c0 * outerRadius, cy + s0 * outerRadius, z);
            Point3D o1 = new(cx + c1 * outerRadius, cy + s1 * outerRadius, z);
            Point3D i1 = new(cx + c1 * innerRadius, cy + s1 * innerRadius, z);

            int baseIdx = mesh.Positions.Count;
            mesh.Positions.Add(i0);
            mesh.Positions.Add(o0);
            mesh.Positions.Add(o1);
            mesh.Positions.Add(i1);

            double rRatio = innerRadius / outerRadius;
            mesh.TextureCoordinates.Add(new Point(0.5 + 0.5 * rRatio * c0, 0.5 - 0.5 * rRatio * s0));
            mesh.TextureCoordinates.Add(new Point(0.5 + 0.5 * c0, 0.5 - 0.5 * s0));
            mesh.TextureCoordinates.Add(new Point(0.5 + 0.5 * c1, 0.5 - 0.5 * s1));
            mesh.TextureCoordinates.Add(new Point(0.5 + 0.5 * rRatio * c1, 0.5 - 0.5 * rRatio * s1));

            mesh.TriangleIndices.Add(baseIdx);
            mesh.TriangleIndices.Add(baseIdx + 1);
            mesh.TriangleIndices.Add(baseIdx + 2);
            mesh.TriangleIndices.Add(baseIdx);
            mesh.TriangleIndices.Add(baseIdx + 2);
            mesh.TriangleIndices.Add(baseIdx + 3);
        }

        mesh.Freeze();
        return mesh;
    }

    /// <summary>
    /// Creates a flat circular disc facing +Z with UV coordinates mapped cleanly across the full diameter.
    /// </summary>
    public static MeshGeometry3D CreateFlatDiscZ(double cx, double cy, double z, double radius, int segments = 64)
    {
        MeshGeometry3D mesh = new();
        double step = 2.0 * Math.PI / segments;

        mesh.Positions.Add(new Point3D(cx, cy, z));
        mesh.TextureCoordinates.Add(new Point(0.5, 0.5));

        for (int i = 0; i <= segments; i++)
        {
            double a = i * step;
            double c = Math.Cos(a);
            double s = Math.Sin(a);
            mesh.Positions.Add(new Point3D(cx + c * radius, cy + s * radius, z));
            mesh.TextureCoordinates.Add(new Point(0.5 + 0.5 * c, 0.5 - 0.5 * s));
        }

        for (int i = 0; i < segments; i++)
        {
            mesh.TriangleIndices.Add(0);
            mesh.TriangleIndices.Add(1 + i);
            mesh.TriangleIndices.Add(2 + i);
        }

        mesh.Freeze();
        return mesh;
    }

    /// <summary>
    /// Creates or updates a 3D magnetic tape ribbon strip running between two XY endpoints across Z depth.
    /// </summary>
    public static MeshGeometry3D CreateTapeRibbonMesh(double x1, double y1, double x2, double y2, double zBack, double zFront)
    {
        MeshGeometry3D mesh = new();
        UpdateTapeRibbonMesh(mesh, x1, y1, x2, y2, zBack, zFront);
        return mesh;
    }

    /// <summary>
    /// Updates vertices of an existing tape ribbon mesh in-place without reallocating a new MeshGeometry3D each frame.
    /// </summary>
    public static void UpdateTapeRibbonMesh(MeshGeometry3D mesh, double x1, double y1, double x2, double y2, double zBack, double zFront)
    {
        double dx = x2 - x1;
        double dy = y2 - y1;
        double len = Math.Max(0.0001, Math.Sqrt(dx * dx + dy * dy));
        double nx = -dy / len * 0.012;
        double ny = dx / len * 0.012;

        mesh.Positions.Clear();
        mesh.TextureCoordinates.Clear();
        mesh.TriangleIndices.Clear();

        Point3D a0 = new(x1 - nx, y1 - ny, zBack);
        Point3D a1 = new(x2 - nx, y2 - ny, zBack);
        Point3D a2 = new(x2 - nx, y2 - ny, zFront);
        Point3D a3 = new(x1 - nx, y1 - ny, zFront);

        Point3D b0 = new(x1 + nx, y1 + ny, zBack);
        Point3D b1 = new(x2 + nx, y2 + ny, zBack);
        Point3D b2 = new(x2 + nx, y2 + ny, zFront);
        Point3D b3 = new(x1 + nx, y1 + ny, zFront);

        AddQuad(mesh, a0, a1, a2, a3);
        AddQuad(mesh, b1, b0, b3, b2);
        AddQuad(mesh, a3, a2, b2, b3);
        AddQuad(mesh, b0, b1, a1, a0);
    }

    private static void AddQuad(MeshGeometry3D mesh, Point3D bl, Point3D br, Point3D tr, Point3D tl)
    {
        int i = mesh.Positions.Count;
        mesh.Positions.Add(bl);
        mesh.Positions.Add(br);
        mesh.Positions.Add(tr);
        mesh.Positions.Add(tl);

        mesh.TextureCoordinates.Add(new Point(0.0, 1.0));
        mesh.TextureCoordinates.Add(new Point(1.0, 1.0));
        mesh.TextureCoordinates.Add(new Point(1.0, 0.0));
        mesh.TextureCoordinates.Add(new Point(0.0, 0.0));

        mesh.TriangleIndices.Add(i);
        mesh.TriangleIndices.Add(i + 1);
        mesh.TriangleIndices.Add(i + 2);
        mesh.TriangleIndices.Add(i);
        mesh.TriangleIndices.Add(i + 2);
        mesh.TriangleIndices.Add(i + 3);
    }
}