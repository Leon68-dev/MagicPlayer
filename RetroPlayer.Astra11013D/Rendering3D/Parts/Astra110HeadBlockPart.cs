using System.Windows.Media.Media3D;
using RetroPlayer.Astra11013D.Rendering3D.Abstractions;
using RetroPlayer.Astra11013D.Rendering3D.Core;
using RetroPlayer.Astra11013D.Rendering3D.Textures;

namespace RetroPlayer.Astra11013D.Rendering3D.Parts;

/// <summary>
/// Builds the protruding 3D Astra-110-1 head block ("box"), brushed nameplate, recessed head cavity with magnetic heads, and left tension roller.
/// </summary>
public sealed class Astra110HeadBlockPart : Deck3DPartBase
{
    public const float HeadBlockLeftLogicalX = 446.0f;
    public const float HeadBlockRightLogicalX = 794.0f;
    public const float TensionRollerLogicalX = 212.0f;
    public const float TensionRollerLogicalY = 542.0f;
    public const float TensionRollerLogicalRadius = 10.5f;

    public const double HeadBackZ = 1.92;
    public const double HeadFrontZ = LowerPanelTopZ;

    public Astra110HeadBlockPart()
    {
        BuildHeadBlockShell();
        BuildInternalHeads();
        BuildTensionRoller();
    }

    private void BuildHeadBlockShell()
    {
        double minX = ToWorldX(HeadBlockLeftLogicalX);
        double maxX = ToWorldX(HeadBlockRightLogicalX);

        double hoodTopY = ToWorldY(556.0);
        double hoodBottomY = ToWorldY(612.0);
        double badgeBottomY = ToWorldY(668.0);
        double trimBottomY = ToWorldY(680.0);
        double slotBottomY = ToWorldY(698.0);
        double trayBottomY = ToWorldY(712.0);

        Material charcoal = Astra110TextureFactory.CreateCharcoalCabinetMaterial();
        Material deepBlack = SkiaTextureHelper.CreateSolidMaterial(16, 17, 19, 10.0, 18);
        Material aluminum = Astra110TextureFactory.CreateBrushedAluminumMaterial();
        Material badgeMat = Astra110TextureFactory.CreateHeadBlockBadgeMaterial();

        // Flat-topped dark charcoal hood with a subtle 0.05 front chamfer, flush with the lower control panel plane.
        AddMesh(MeshBuilder3D.CreateBox(minX, maxX, hoodBottomY, hoodTopY - 0.05, HeadBackZ, HeadFrontZ), charcoal, Deck3DHitZone.Body);
        AddMesh(MeshBuilder3D.CreateSteppedBox(minX, maxX, hoodTopY - 0.05, hoodTopY, HeadBackZ, HeadFrontZ - 0.05, HeadFrontZ), charcoal, Deck3DHitZone.Body);

        // Side walls and central backing of the badge band.
        AddMesh(MeshBuilder3D.CreateBox(minX, maxX, badgeBottomY, hoodBottomY, HeadBackZ, HeadFrontZ - 0.015), charcoal, Deck3DHitZone.Body);

        // Front brushed aluminum nameplate ("стерео / астра•110•1").
        AddMesh(MeshBuilder3D.CreateQuadZ(minX + 0.04, maxX - 0.04, badgeBottomY + 0.01, hoodBottomY - 0.01, HeadFrontZ), badgeMat, Deck3DHitZone.Body);

        // Thin aluminum top bevel strip directly beneath the hood front lip.
        AddMesh(MeshBuilder3D.CreateBox(minX + 0.02, maxX - 0.02, hoodBottomY - 0.015, hoodBottomY + 0.015, HeadFrontZ - 0.03, HeadFrontZ + 0.005), aluminum, Deck3DHitZone.Body);

        // Dark charcoal horizontal molding immediately below the nameplate.
        AddMesh(MeshBuilder3D.CreateBox(minX, maxX, trimBottomY, badgeBottomY, HeadBackZ, HeadFrontZ - 0.005), charcoal, Deck3DHitZone.Body);

        // Recessed dark cavity backing (no magnetic tape drawn inside the head block slot).
        AddMesh(MeshBuilder3D.CreateBox(minX + 0.06, maxX - 0.06, slotBottomY, trimBottomY, HeadBackZ, HeadFrontZ - 0.44), deepBlack, Deck3DHitZone.Body);

        // Left and right side pillars enclosing the recessed head slot.
        AddMesh(MeshBuilder3D.CreateBox(minX, minX + 0.16, slotBottomY, trimBottomY, HeadBackZ, HeadFrontZ - 0.04), charcoal, Deck3DHitZone.Body);
        AddMesh(MeshBuilder3D.CreateBox(maxX - 0.16, maxX, slotBottomY, trimBottomY, HeadBackZ, HeadFrontZ - 0.04), charcoal, Deck3DHitZone.Body);

        // Bottom molded tray flush with the lower panel plane (no forward protrusion).
        AddMesh(MeshBuilder3D.CreateBox(minX - 0.04, maxX + 0.04, trayBottomY, slotBottomY, HeadBackZ, HeadFrontZ), charcoal, Deck3DHitZone.Body);
        AddMesh(MeshBuilder3D.CreateBox(minX + 0.02, maxX - 0.02, slotBottomY - 0.02, slotBottomY + 0.01, HeadFrontZ - 0.03, HeadFrontZ + 0.005), aluminum, Deck3DHitZone.Body);
    }

    private void BuildInternalHeads()
    {
        Material chrome = SkiaTextureHelper.CreateMetallicMaterial(212, 216, 222, 255, 255, 255, 110.0);
        Material brass = SkiaTextureHelper.CreateMetallicMaterial(188, 162, 108, 255, 244, 210, 88.0);
        Material shield = SkiaTextureHelper.CreateMetallicMaterial(150, 154, 160, 236, 240, 245, 76.0);

        double headBaseY = ToWorldY(698.0);
        double headTopY = ToWorldY(682.0);
        double guideZ = HeadFrontZ - 0.24;

        // Vertical chrome tape guide posts flanking the magnetic heads.
        double[] postLogicalX = [476.0, 764.0];
        foreach (double lx in postLogicalX)
        {
            double wx = ToWorldX(lx);
            AddMesh(CreateVerticalCylinder(wx, headBaseY, headTopY + 0.02, guideZ, 0.045), chrome, Deck3DHitZone.Body);
        }

        // Three magnetic head stacks (erase, record, playback).
        (double LogicalX, Material Mat)[] heads =
        [
            (538.0, shield),
            (620.0, brass),
            (702.0, chrome)
        ];

        foreach ((double lx, Material mat) in heads)
        {
            double wx = ToWorldX(lx);
            AddMesh(MeshBuilder3D.CreateBox(wx - 0.14, wx + 0.14, headBaseY, headTopY, HeadFrontZ - 0.44, HeadFrontZ - 0.22), mat, Deck3DHitZone.Body);
            AddMesh(MeshBuilder3D.CreateBox(wx - 0.08, wx + 0.08, headBaseY + 0.01, headTopY - 0.01, HeadFrontZ - 0.22, HeadFrontZ - 0.18), chrome, Deck3DHitZone.Body);
        }
    }

    private void BuildTensionRoller()
    {
        double rx = ToWorldX(TensionRollerLogicalX);
        double ry = ToWorldY(TensionRollerLogicalY);
        double radius = ToWorldSize(TensionRollerLogicalRadius);

        Material chrome = SkiaTextureHelper.CreateMetallicMaterial(222, 226, 232, 255, 255, 255, 128.0);
        Material steelDark = SkiaTextureHelper.CreateMetallicMaterial(84, 88, 94, 210, 214, 220, 72.0);
        Material slotDark = SkiaTextureHelper.CreateSolidMaterial(14, 15, 17, 6.0, 12);

        // Curved recessed tension slot with raised ends and a lower center dip.
        const int arcSegments = 14;
        const double slotHalfWidth = 0.068;
        (double X, double Y)[] arcPoints = new (double X, double Y)[arcSegments + 1];
        for (int i = 0; i <= arcSegments; i++)
        {
            double t = (double)i / arcSegments;
            double x = rx + 0.56 * t;
            double y = ry + 0.015 - 0.025 * Math.Sin(t * Math.PI);
            arcPoints[i] = (x, y);
        }

        AddMesh(CreateCurvedSlotMesh(arcPoints, slotHalfWidth, UpperPlateZ - 0.01, UpperPlateZ + 0.018), slotDark, Deck3DHitZone.Body);
        AddMesh(MeshBuilder3D.CreateCylinderZ(arcPoints[0].X, arcPoints[0].Y, slotHalfWidth, UpperPlateZ - 0.01, UpperPlateZ + 0.018, 18), slotDark, Deck3DHitZone.Body);
        AddMesh(MeshBuilder3D.CreateCylinderZ(arcPoints[^1].X, arcPoints[^1].Y, slotHalfWidth, UpperPlateZ - 0.01, UpperPlateZ + 0.018, 18), slotDark, Deck3DHitZone.Body);

        // Steel pivot shaft rising to match the raised turntable and tape ribbon depth.
        AddMesh(MeshBuilder3D.CreateCylinderZ(rx, ry, radius * 0.85, UpperPlateZ, UpperPlateZ + 0.39, 24), steelDark, Deck3DHitZone.Body);

        // Lower retaining collar directly beneath the magnetic tape.
        AddMesh(MeshBuilder3D.CreateCylinderZ(rx, ry, radius * 1.18, UpperPlateZ + 0.36, UpperPlateZ + 0.39, 24), chrome, Deck3DHitZone.Body);

        // Main polished chrome tension roller spanning the raised magnetic tape Z depth.
        AddMesh(MeshBuilder3D.CreateCylinderZ(rx, ry, radius, UpperPlateZ + 0.39, UpperPlateZ + 0.63, 28), chrome, Deck3DHitZone.Body);

        // Upper retaining cap rim and center pin.
        AddMesh(MeshBuilder3D.CreateCylinderZ(rx, ry, radius * 1.18, UpperPlateZ + 0.63, UpperPlateZ + 0.67, 24), chrome, Deck3DHitZone.Body);
        AddMesh(MeshBuilder3D.CreateCylinderZ(rx, ry, radius * 0.48, UpperPlateZ + 0.67, UpperPlateZ + 0.70, 18), steelDark, Deck3DHitZone.Body);
    }

    private static MeshGeometry3D CreateCurvedSlotMesh(IReadOnlyList<(double X, double Y)> centerLine, double halfWidth, double minZ, double maxZ)
    {
        MeshGeometry3D mesh = new();
        int count = centerLine.Count;
        (double X, double Y)[] topEdge = new (double X, double Y)[count];
        (double X, double Y)[] botEdge = new (double X, double Y)[count];

        for (int i = 0; i < count; i++)
        {
            (double X, double Y) prev = centerLine[Math.Max(0, i - 1)];
            (double X, double Y) next = centerLine[Math.Min(count - 1, i + 1)];
            double dx = next.X - prev.X;
            double dy = next.Y - prev.Y;
            double len = Math.Sqrt(dx * dx + dy * dy);
            double nx = len > 1e-6 ? -dy / len : 0.0;
            double ny = len > 1e-6 ? dx / len : 1.0;

            topEdge[i] = (centerLine[i].X + nx * halfWidth, centerLine[i].Y + ny * halfWidth);
            botEdge[i] = (centerLine[i].X - nx * halfWidth, centerLine[i].Y - ny * halfWidth);
        }

        Vector3D frontNormal = new(0.0, 0.0, 1.0);
        for (int i = 0; i < count - 1; i++)
        {
            int start = mesh.Positions.Count;
            mesh.Positions.Add(new Point3D(botEdge[i].X, botEdge[i].Y, maxZ));
            mesh.Positions.Add(new Point3D(botEdge[i + 1].X, botEdge[i + 1].Y, maxZ));
            mesh.Positions.Add(new Point3D(topEdge[i + 1].X, topEdge[i + 1].Y, maxZ));
            mesh.Positions.Add(new Point3D(topEdge[i].X, topEdge[i].Y, maxZ));

            for (int k = 0; k < 4; k++)
            {
                mesh.Normals.Add(frontNormal);
                mesh.TextureCoordinates.Add(new System.Windows.Point(0.5, 0.5));
            }

            mesh.TriangleIndices.Add(start);
            mesh.TriangleIndices.Add(start + 1);
            mesh.TriangleIndices.Add(start + 2);
            mesh.TriangleIndices.Add(start);
            mesh.TriangleIndices.Add(start + 2);
            mesh.TriangleIndices.Add(start + 3);

            // Side rim walls along minZ..maxZ.
            int topWall = mesh.Positions.Count;
            mesh.Positions.Add(new Point3D(topEdge[i].X, topEdge[i].Y, maxZ));
            mesh.Positions.Add(new Point3D(topEdge[i + 1].X, topEdge[i + 1].Y, maxZ));
            mesh.Positions.Add(new Point3D(topEdge[i + 1].X, topEdge[i + 1].Y, minZ));
            mesh.Positions.Add(new Point3D(topEdge[i].X, topEdge[i].Y, minZ));

            Vector3D topWallN = new(0.0, 1.0, 0.0);
            for (int k = 0; k < 4; k++)
            {
                mesh.Normals.Add(topWallN);
                mesh.TextureCoordinates.Add(new System.Windows.Point(0.5, 0.5));
            }

            mesh.TriangleIndices.Add(topWall);
            mesh.TriangleIndices.Add(topWall + 1);
            mesh.TriangleIndices.Add(topWall + 2);
            mesh.TriangleIndices.Add(topWall);
            mesh.TriangleIndices.Add(topWall + 2);
            mesh.TriangleIndices.Add(topWall + 3);
        }

        mesh.Freeze();
        return mesh;
    }

    private static MeshGeometry3D CreateVerticalCylinder(double cx, double minY, double maxY, double cz, double radius)
    {
        MeshGeometry3D baseCyl = MeshBuilder3D.CreateCylinderZ(0.0, 0.0, radius, 0.0, maxY - minY, 16);
        MeshGeometry3D rotated = new();
        RotateTransform3D rot = new(new AxisAngleRotation3D(new Vector3D(1, 0, 0), -90.0));
        TranslateTransform3D tr = new(cx, minY, cz);

        foreach (System.Windows.Media.Media3D.Point3D p in baseCyl.Positions)
        {
            rotated.Positions.Add(tr.Transform(rot.Transform(p)));
        }

        foreach (Vector3D n in baseCyl.Normals)
        {
            rotated.Normals.Add(rot.Transform(n));
        }

        foreach (System.Windows.Point uv in baseCyl.TextureCoordinates)
        {
            rotated.TextureCoordinates.Add(uv);
        }

        foreach (int idx in baseCyl.TriangleIndices)
        {
            rotated.TriangleIndices.Add(idx);
        }

        rotated.Freeze();
        return rotated;
    }
}