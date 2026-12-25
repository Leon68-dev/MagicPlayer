using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace RetroPlayer.Astra11013D.Rendering3D.Core;

/// <summary>
/// Procedural geometry builder producing frozen MeshGeometry3D primitives for the 3D Astra-110-1 deck.
/// </summary>
public static class MeshBuilder3D
{
    /// <summary>
    /// Creates an axis-aligned rectangular box with explicit UVs on all six faces.
    /// </summary>
    public static MeshGeometry3D CreateBox(double minX, double maxX, double minY, double maxY, double minZ, double maxZ)
    {
        MeshGeometry3D mesh = new();

        AddQuad(mesh, new Point3D(minX, minY, maxZ), new Point3D(maxX, minY, maxZ), new Point3D(maxX, maxY, maxZ), new Point3D(minX, maxY, maxZ), new Vector3D(0, 0, 1));
        AddQuad(mesh, new Point3D(maxX, minY, minZ), new Point3D(minX, minY, minZ), new Point3D(minX, maxY, minZ), new Point3D(maxX, maxY, minZ), new Vector3D(0, 0, -1));
        AddQuad(mesh, new Point3D(minX, minY, minZ), new Point3D(minX, minY, maxZ), new Point3D(minX, maxY, maxZ), new Point3D(minX, maxY, minZ), new Vector3D(-1, 0, 0));
        AddQuad(mesh, new Point3D(maxX, minY, maxZ), new Point3D(maxX, minY, minZ), new Point3D(maxX, maxY, minZ), new Point3D(maxX, maxY, maxZ), new Vector3D(1, 0, 0));
        AddQuad(mesh, new Point3D(minX, maxY, maxZ), new Point3D(maxX, maxY, maxZ), new Point3D(maxX, maxY, minZ), new Point3D(minX, maxY, minZ), new Vector3D(0, 1, 0));
        AddQuad(mesh, new Point3D(minX, minY, minZ), new Point3D(maxX, minY, minZ), new Point3D(maxX, minY, maxZ), new Point3D(minX, minY, maxZ), new Vector3D(0, -1, 0));

        mesh.Freeze();
        return mesh;
    }

    /// <summary>
    /// Creates a box whose top and bottom faces can share distinct front Z coordinates to match slanted panels.
    /// </summary>
    public static MeshGeometry3D CreateSteppedBox(double minX, double maxX, double minY, double maxY, double backZ, double frontTopZ, double frontBottomZ)
    {
        MeshGeometry3D mesh = new();

        Vector3D frontNormal = ComputeNormal(new Point3D(minX, minY, frontBottomZ), new Point3D(maxX, minY, frontBottomZ), new Point3D(maxX, maxY, frontTopZ));

        AddQuad(mesh, new Point3D(minX, minY, frontBottomZ), new Point3D(maxX, minY, frontBottomZ), new Point3D(maxX, maxY, frontTopZ), new Point3D(minX, maxY, frontTopZ), frontNormal);
        AddQuad(mesh, new Point3D(maxX, minY, backZ), new Point3D(minX, minY, backZ), new Point3D(minX, maxY, backZ), new Point3D(maxX, maxY, backZ), new Vector3D(0, 0, -1));
        AddQuad(mesh, new Point3D(minX, minY, backZ), new Point3D(minX, minY, frontBottomZ), new Point3D(minX, maxY, frontTopZ), new Point3D(minX, maxY, backZ), new Vector3D(-1, 0, 0));
        AddQuad(mesh, new Point3D(maxX, minY, frontBottomZ), new Point3D(maxX, minY, backZ), new Point3D(maxX, maxY, backZ), new Point3D(maxX, maxY, frontTopZ), new Vector3D(1, 0, 0));
        AddQuad(mesh, new Point3D(minX, maxY, frontTopZ), new Point3D(maxX, maxY, frontTopZ), new Point3D(maxX, maxY, backZ), new Point3D(minX, maxY, backZ), new Vector3D(0, 1, 0));
        AddQuad(mesh, new Point3D(minX, minY, backZ), new Point3D(maxX, minY, backZ), new Point3D(maxX, minY, frontBottomZ), new Point3D(minX, minY, frontBottomZ), new Vector3D(0, -1, 0));

        mesh.Freeze();
        return mesh;
    }

    /// <summary>
    /// Creates a single flat textured quad facing outward along +Z.
    /// </summary>
    public static MeshGeometry3D CreateQuadZ(double minX, double maxX, double minY, double maxY, double z)
    {
        MeshGeometry3D mesh = new();
        AddQuad(mesh, new Point3D(minX, minY, z), new Point3D(maxX, minY, z), new Point3D(maxX, maxY, z), new Point3D(minX, maxY, z), new Vector3D(0, 0, 1));
        mesh.Freeze();
        return mesh;
    }

    /// <summary>
    /// Creates a multi-strip seamless front panel mesh from ordered (worldY, worldZ, vCoord) profile points top-to-bottom.
    /// </summary>
    public static MeshGeometry3D CreateProfiledFrontMesh(double minX, double maxX, IReadOnlyList<(double Y, double Z, double V)> profileTopToBottom)
    {
        MeshGeometry3D mesh = new();

        for (int i = 0; i < profileTopToBottom.Count - 1; i++)
        {
            (double topY, double topZ, double topV) = profileTopToBottom[i];
            (double botY, double botZ, double botV) = profileTopToBottom[i + 1];

            Point3D bl = new(minX, botY, botZ);
            Point3D br = new(maxX, botY, botZ);
            Point3D tr = new(maxX, topY, topZ);
            Point3D tl = new(minX, topY, topZ);
            Vector3D normal = ComputeNormal(bl, br, tr);

            AddQuadUv(mesh, bl, br, tr, tl, normal, new Point(0.0, botV), new Point(1.0, botV), new Point(1.0, topV), new Point(0.0, topV));
        }

        mesh.Freeze();
        return mesh;
    }

    /// <summary>
    /// Creates a smooth cylinder along the Z axis with optional front and back caps.
    /// </summary>
    public static MeshGeometry3D CreateCylinderZ(double cx, double cy, double radius, double minZ, double maxZ, int segments = 32, bool capFront = true, bool capBack = true)
    {
        return CreateFrustumZ(cx, cy, radius, radius, minZ, maxZ, segments, capFront, capBack);
    }

    /// <summary>
    /// Creates a smooth truncated cone (frustum) along the Z axis with optional front and back caps.
    /// </summary>
    public static MeshGeometry3D CreateFrustumZ(double cx, double cy, double backRadius, double frontRadius, double minZ, double maxZ, int segments = 32, bool capFront = true, bool capBack = true)
    {
        MeshGeometry3D mesh = new();
        double dz = maxZ - minZ;
        double dr = backRadius - frontRadius;
        double slopeLen = Math.Sqrt(dz * dz + dr * dr);
        double normalZ = slopeLen > 1e-6 ? dr / slopeLen : 0.0;
        double normalR = slopeLen > 1e-6 ? dz / slopeLen : 1.0;

        int sideStart = mesh.Positions.Count;
        for (int i = 0; i <= segments; i++)
        {
            double u = (double)i / segments;
            double angle = u * Math.PI * 2.0;
            double cos = Math.Cos(angle);
            double sin = Math.Sin(angle);
            Vector3D n = new(cos * normalR, sin * normalR, normalZ);

            mesh.Positions.Add(new Point3D(cx + cos * backRadius, cy + sin * backRadius, minZ));
            mesh.Normals.Add(n);
            mesh.TextureCoordinates.Add(new Point(u, 1.0));

            mesh.Positions.Add(new Point3D(cx + cos * frontRadius, cy + sin * frontRadius, maxZ));
            mesh.Normals.Add(n);
            mesh.TextureCoordinates.Add(new Point(u, 0.0));
        }

        for (int i = 0; i < segments; i++)
        {
            int b0 = sideStart + i * 2;
            int f0 = b0 + 1;
            int b1 = b0 + 2;
            int f1 = b0 + 3;

            mesh.TriangleIndices.Add(b0);
            mesh.TriangleIndices.Add(b1);
            mesh.TriangleIndices.Add(f1);

            mesh.TriangleIndices.Add(b0);
            mesh.TriangleIndices.Add(f1);
            mesh.TriangleIndices.Add(f0);
        }

        if (capFront && frontRadius > 1e-5)
        {
            AddCapDiskZ(mesh, cx, cy, frontRadius, maxZ, segments, true);
        }

        if (capBack && backRadius > 1e-5)
        {
            AddCapDiskZ(mesh, cx, cy, backRadius, minZ, segments, false);
        }

        mesh.Freeze();
        return mesh;
    }

    /// <summary>
    /// Creates a revolved profile mesh along the Z axis from ordered (radius, z) control points for concave cups and turned rims.
    /// </summary>
    public static MeshGeometry3D CreateRevolvedProfileZ(double cx, double cy, IReadOnlyList<(double Radius, double Z)> profile, int segments = 48)
    {
        MeshGeometry3D mesh = new();

        for (int p = 0; p < profile.Count - 1; p++)
        {
            double r0 = profile[p].Radius;
            double z0 = profile[p].Z;
            double r1 = profile[p + 1].Radius;
            double z1 = profile[p + 1].Z;

            double dr = r1 - r0;
            double dz = z1 - z0;
            double len = Math.Sqrt(dr * dr + dz * dz);
            if (len < 1e-6)
            {
                continue;
            }

            // Outward normal for CCW profile marching from front inner edge around the cavity.
            double nr = dz / len;
            double nz = -dr / len;
            double v0 = (double)p / (profile.Count - 1);
            double v1 = (double)(p + 1) / (profile.Count - 1);

            int ringStart = mesh.Positions.Count;
            for (int i = 0; i <= segments; i++)
            {
                double u = (double)i / segments;
                double angle = u * Math.PI * 2.0;
                double cos = Math.Cos(angle);
                double sin = Math.Sin(angle);
                Vector3D n = new(cos * nr, sin * nr, nz);

                mesh.Positions.Add(new Point3D(cx + cos * r0, cy + sin * r0, z0));
                mesh.Normals.Add(n);
                mesh.TextureCoordinates.Add(new Point(u, v0));

                mesh.Positions.Add(new Point3D(cx + cos * r1, cy + sin * r1, z1));
                mesh.Normals.Add(n);
                mesh.TextureCoordinates.Add(new Point(u, v1));
            }

            for (int i = 0; i < segments; i++)
            {
                int a0 = ringStart + i * 2;
                int b0 = a0 + 1;
                int a1 = a0 + 2;
                int b1 = a0 + 3;

                mesh.TriangleIndices.Add(a0);
                mesh.TriangleIndices.Add(b0);
                mesh.TriangleIndices.Add(b1);

                mesh.TriangleIndices.Add(a0);
                mesh.TriangleIndices.Add(b1);
                mesh.TriangleIndices.Add(a1);
            }
        }

        mesh.Freeze();
        return mesh;
    }

    /// <summary>
    /// Creates a flat circular annulus (ring) facing +Z with planar UVs mapped to the outer radius.
    /// </summary>
    public static MeshGeometry3D CreateAnnulusDiskZ(double cx, double cy, double innerRadius, double outerRadius, double z, int segments = 48, bool faceFront = true)
    {
        MeshGeometry3D mesh = new();
        Vector3D normal = new(0, 0, faceFront ? 1 : -1);

        for (int i = 0; i <= segments; i++)
        {
            double angle = ((double)i / segments) * Math.PI * 2.0;
            double cos = Math.Cos(angle);
            double sin = Math.Sin(angle);

            double ix = cos * innerRadius;
            double iy = sin * innerRadius;
            double ox = cos * outerRadius;
            double oy = sin * outerRadius;

            mesh.Positions.Add(new Point3D(cx + ix, cy + iy, z));
            mesh.Normals.Add(normal);
            mesh.TextureCoordinates.Add(new Point(0.5 + ix / (outerRadius * 2.0), 0.5 - iy / (outerRadius * 2.0)));

            mesh.Positions.Add(new Point3D(cx + ox, cy + oy, z));
            mesh.Normals.Add(normal);
            mesh.TextureCoordinates.Add(new Point(0.5 + ox / (outerRadius * 2.0), 0.5 - oy / (outerRadius * 2.0)));
        }

        for (int i = 0; i < segments; i++)
        {
            int i0 = i * 2;
            int o0 = i0 + 1;
            int i1 = i0 + 2;
            int o1 = i0 + 3;

            if (faceFront)
            {
                mesh.TriangleIndices.Add(i0);
                mesh.TriangleIndices.Add(o0);
                mesh.TriangleIndices.Add(o1);

                mesh.TriangleIndices.Add(i0);
                mesh.TriangleIndices.Add(o1);
                mesh.TriangleIndices.Add(i1);
            }
            else
            {
                mesh.TriangleIndices.Add(i0);
                mesh.TriangleIndices.Add(o1);
                mesh.TriangleIndices.Add(o0);

                mesh.TriangleIndices.Add(i0);
                mesh.TriangleIndices.Add(i1);
                mesh.TriangleIndices.Add(o1);
            }
        }

        mesh.Freeze();
        return mesh;
    }

    /// <summary>
    /// Creates a domed hemispherical lens along +Z used for power and peak LED indicators.
    /// </summary>
    public static MeshGeometry3D CreateDomeZ(double cx, double cy, double radius, double height, double baseZ, int slices = 20, int stacks = 8)
    {
        MeshGeometry3D mesh = new();

        for (int st = 0; st <= stacks; st++)
        {
            double phi = ((double)st / stacks) * (Math.PI * 0.5);
            double sinPhi = Math.Sin(phi);
            double cosPhi = Math.Cos(phi);

            for (int sl = 0; sl <= slices; sl++)
            {
                double theta = ((double)sl / slices) * Math.PI * 2.0;
                double cosT = Math.Cos(theta);
                double sinT = Math.Sin(theta);

                double x = cx + radius * cosPhi * cosT;
                double y = cy + radius * cosPhi * sinT;
                double z = baseZ + height * sinPhi;

                Vector3D n = new(cosPhi * cosT, cosPhi * sinT, sinPhi);
                n.Normalize();

                mesh.Positions.Add(new Point3D(x, y, z));
                mesh.Normals.Add(n);
                mesh.TextureCoordinates.Add(new Point((double)sl / slices, 1.0 - (double)st / stacks));
            }
        }

        int stride = slices + 1;
        for (int st = 0; st < stacks; st++)
        {
            for (int sl = 0; sl < slices; sl++)
            {
                int a = st * stride + sl;
                int b = a + 1;
                int c = a + stride + 1;
                int d = a + stride;

                mesh.TriangleIndices.Add(a);
                mesh.TriangleIndices.Add(b);
                mesh.TriangleIndices.Add(c);

                mesh.TriangleIndices.Add(a);
                mesh.TriangleIndices.Add(c);
                mesh.TriangleIndices.Add(d);
            }
        }

        mesh.Freeze();
        return mesh;
    }

    /// <summary>
    /// Creates a 3D magnetic tape ribbon extruded between minZ and maxZ along an ordered polyline of (X, Y) path points.
    /// </summary>
    public static MeshGeometry3D CreateTapeRibbon(IReadOnlyList<Point> pathPoints, double minZ, double maxZ)
    {
        MeshGeometry3D mesh = new();

        for (int i = 0; i < pathPoints.Count - 1; i++)
        {
            Point a = pathPoints[i];
            Point b = pathPoints[i + 1];

            double dx = b.X - a.X;
            double dy = b.Y - a.Y;
            double len = Math.Sqrt(dx * dx + dy * dy);
            if (len < 1e-6)
            {
                continue;
            }

            Vector3D normal = new(-dy / len, dx / len, 0.0);
            Point3D p0 = new(a.X, a.Y, minZ);
            Point3D p1 = new(b.X, b.Y, minZ);
            Point3D p2 = new(b.X, b.Y, maxZ);
            Point3D p3 = new(a.X, a.Y, maxZ);

            AddQuad(mesh, p0, p1, p2, p3, normal);
        }

        mesh.Freeze();
        return mesh;
    }

    /// <summary>
    /// Creates a 3D chamfered rectangular knob or handle bar extruded along +Z with a slightly smaller front face.
    /// </summary>
    public static MeshGeometry3D CreateChamferedBarZ(double cx, double cy, double backWidth, double backHeight, double frontWidth, double frontHeight, double minZ, double maxZ)
    {
        MeshGeometry3D mesh = new();

        double bw = backWidth * 0.5;
        double bh = backHeight * 0.5;
        double fw = frontWidth * 0.5;
        double fh = frontHeight * 0.5;

        Point3D blb = new(cx - bw, cy - bh, minZ);
        Point3D brb = new(cx + bw, cy - bh, minZ);
        Point3D trb = new(cx + bw, cy + bh, minZ);
        Point3D tlb = new(cx - bw, cy + bh, minZ);

        Point3D blf = new(cx - fw, cy - fh, maxZ);
        Point3D brf = new(cx + fw, cy - fh, maxZ);
        Point3D trf = new(cx + fw, cy + fh, maxZ);
        Point3D tlf = new(cx - fw, cy + fh, maxZ);

        AddQuad(mesh, blf, brf, trf, tlf, new Vector3D(0, 0, 1));
        AddQuad(mesh, brb, blb, tlb, trb, new Vector3D(0, 0, -1));
        AddQuad(mesh, blb, blf, tlf, tlb, ComputeNormal(blb, blf, tlf));
        AddQuad(mesh, brf, brb, trb, trf, ComputeNormal(brf, brb, trb));
        AddQuad(mesh, tlf, trf, trb, tlb, ComputeNormal(tlf, trf, trb));
        AddQuad(mesh, blb, brb, brf, blf, ComputeNormal(blb, brb, brf));

        mesh.Freeze();
        return mesh;
    }

    private static void AddCapDiskZ(MeshGeometry3D mesh, double cx, double cy, double radius, double z, int segments, bool faceFront)
    {
        int centerIndex = mesh.Positions.Count;
        Vector3D normal = new(0, 0, faceFront ? 1 : -1);

        mesh.Positions.Add(new Point3D(cx, cy, z));
        mesh.Normals.Add(normal);
        mesh.TextureCoordinates.Add(new Point(0.5, 0.5));

        int ringStart = mesh.Positions.Count;
        for (int i = 0; i <= segments; i++)
        {
            double angle = ((double)i / segments) * Math.PI * 2.0;
            double cos = Math.Cos(angle);
            double sin = Math.Sin(angle);

            mesh.Positions.Add(new Point3D(cx + cos * radius, cy + sin * radius, z));
            mesh.Normals.Add(normal);
            mesh.TextureCoordinates.Add(new Point(0.5 + cos * 0.5, 0.5 - sin * 0.5));
        }

        for (int i = 0; i < segments; i++)
        {
            int a = ringStart + i;
            int b = a + 1;

            if (faceFront)
            {
                mesh.TriangleIndices.Add(centerIndex);
                mesh.TriangleIndices.Add(a);
                mesh.TriangleIndices.Add(b);
            }
            else
            {
                mesh.TriangleIndices.Add(centerIndex);
                mesh.TriangleIndices.Add(b);
                mesh.TriangleIndices.Add(a);
            }
        }
    }

    private static void AddQuad(MeshGeometry3D mesh, Point3D p0, Point3D p1, Point3D p2, Point3D p3, Vector3D normal)
    {
        AddQuadUv(mesh, p0, p1, p2, p3, normal, new Point(0, 1), new Point(1, 1), new Point(1, 0), new Point(0, 0));
    }

    private static void AddQuadUv(MeshGeometry3D mesh, Point3D p0, Point3D p1, Point3D p2, Point3D p3, Vector3D normal, Point uv0, Point uv1, Point uv2, Point uv3)
    {
        int start = mesh.Positions.Count;

        mesh.Positions.Add(p0);
        mesh.Positions.Add(p1);
        mesh.Positions.Add(p2);
        mesh.Positions.Add(p3);

        mesh.Normals.Add(normal);
        mesh.Normals.Add(normal);
        mesh.Normals.Add(normal);
        mesh.Normals.Add(normal);

        mesh.TextureCoordinates.Add(uv0);
        mesh.TextureCoordinates.Add(uv1);
        mesh.TextureCoordinates.Add(uv2);
        mesh.TextureCoordinates.Add(uv3);

        mesh.TriangleIndices.Add(start);
        mesh.TriangleIndices.Add(start + 1);
        mesh.TriangleIndices.Add(start + 2);

        mesh.TriangleIndices.Add(start);
        mesh.TriangleIndices.Add(start + 2);
        mesh.TriangleIndices.Add(start + 3);
    }

    private static Vector3D ComputeNormal(Point3D p0, Point3D p1, Point3D p2)
    {
        Vector3D u = p1 - p0;
        Vector3D v = p2 - p0;
        Vector3D n = Vector3D.CrossProduct(u, v);
        if (n.LengthSquared > 1e-12)
        {
            n.Normalize();
        }
        return n;
    }
}