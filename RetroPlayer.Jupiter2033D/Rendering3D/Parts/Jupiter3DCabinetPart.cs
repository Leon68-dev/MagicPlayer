using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using RetroPlayer.Jupiter2033D.Rendering3D.Abstractions;
using RetroPlayer.Jupiter2033D.Rendering3D.Core;
using RetroPlayer.Jupiter2033D.Rendering3D.Textures;
using SkiaSharp;

namespace RetroPlayer.Jupiter2033D.Rendering3D.Parts;

/// <summary>
/// Builds the authentic 3D mahogany cabinet, louvered side cheeks with DIN sockets, rear cover, rubber feet, top carry handle, and protruding black front bezel.
/// </summary>
public sealed class Jupiter3DCabinetPart : Deck3DPartBase
{
    private const double OuterLeftX = -5.40;
    private const double OuterRightX = 5.40;
    private const double InnerLeftX = -5.06;
    private const double InnerRightX = 5.06;

    private const double OuterTopY = 5.42;
    private const double CheekTopY = 5.50;
    private const double InnerTopY = 5.12;
    private const double InnerBottomY = -5.10;
    private const double OuterBottomY = -5.42;

    public Jupiter3DCabinetPart(BitmapSource liveFrontPanelBitmap)
    {
        Material verticalWood = Jupiter3DTextureFactory.CreateWoodMaterial(verticalGrain: true);
        Material horizontalWood = Jupiter3DTextureFactory.CreateWoodMaterial(verticalGrain: false);
        Material leftSideMaterial = Jupiter3DTextureFactory.CreateLeftSidePanelMaterial();
        Material rightSideMaterial = Jupiter3DTextureFactory.CreateRightSidePanelMaterial();
        Material rightSocketMaterial = Jupiter3DTextureFactory.CreateRightSocketPanelMaterial();
        Material backCoverMaterial = Jupiter3DTextureFactory.CreateBackPanelMaterial();
        Material darkPlastic = SkiaTextureHelper.CreateSolidMaterial(Color.FromRgb(24, 25, 28), isGlossy: true, specularPower: 32.0, specularAlpha: 45);
        Material rubberMaterial = SkiaTextureHelper.CreateSolidMaterial(Color.FromRgb(18, 19, 22), isGlossy: false);
        Material chromeMaterial = SkiaTextureHelper.CreateSolidMaterial(Color.FromRgb(210, 215, 222), isGlossy: true, specularPower: 72.0, specularAlpha: 160);
        Material liveFrontMaterial = SkiaTextureHelper.CreateMaterialFromBitmap(liveFrontPanelBitmap, isGlossy: false);

        BuildWoodenCheeks(verticalWood, leftSideMaterial, rightSideMaterial, rightSocketMaterial, darkPlastic);
        BuildWoodenBridgesAndScrews(horizontalWood, chromeMaterial);
        BuildBackPanelAndRearBumpers(backCoverMaterial, rubberMaterial);
        BuildBottomRubberFeet(rubberMaterial);
        BuildTopCarryHandle(chromeMaterial, rubberMaterial);
        BuildProtrudingFrontHousing(darkPlastic, liveFrontMaterial);
    }

    private void BuildWoodenCheeks(Material verticalWood, Material leftSideMaterial, Material rightSideMaterial, Material rightSocketMaterial, Material darkPlastic)
    {
        // Left wooden cheek body (outer -X face carries left louvered grille & speaker/headphone niche)
        AddMesh(MeshBuilder3D.CreateBox(OuterLeftX, InnerLeftX, OuterBottomY, CheekTopY, WoodBackZ, WoodFrontZ, includeLeft: false), verticalWood, Deck3DHitZone.Body);
        AddMesh(MeshBuilder3D.CreateBox(OuterLeftX, InnerLeftX, OuterBottomY, CheekTopY, WoodBackZ, WoodFrontZ, includeFront: false, includeBack: false, includeLeft: true, includeRight: false, includeTop: false, includeBottom: false), leftSideMaterial, Deck3DHitZone.Body);

        // Right wooden cheek body (outer +X face is split around the recessed DIN-5 connection niche)
        AddMesh(MeshBuilder3D.CreateBox(InnerRightX, OuterRightX, OuterBottomY, CheekTopY, WoodBackZ, WoodFrontZ, includeRight: false), verticalWood, Deck3DHitZone.Body);

        double spanZ = WoodFrontZ - WoodBackZ;
        double spanY = CheekTopY - OuterBottomY;
        double nicheMaxZ = WoodFrontZ - 0.14 * spanZ;
        double nicheMinZ = WoodFrontZ - 0.86 * spanZ;
        double nicheMaxY = CheekTopY - 0.675 * spanY;
        double nicheMinY = CheekTopY - 0.915 * spanY;
        const double recessDepth = 0.17;
        double recessX = OuterRightX - recessDepth;

        MeshGeometry3D outerRightWood = new();
        AddRightCheekStrip(outerRightWood, nicheMaxY, CheekTopY, WoodBackZ, WoodFrontZ);
        AddRightCheekStrip(outerRightWood, OuterBottomY, nicheMinY, WoodBackZ, WoodFrontZ);
        AddRightCheekStrip(outerRightWood, nicheMinY, nicheMaxY, nicheMaxZ, WoodFrontZ);
        AddRightCheekStrip(outerRightWood, nicheMinY, nicheMaxY, WoodBackZ, nicheMinZ);
        outerRightWood.Freeze();
        AddMesh(outerRightWood, rightSideMaterial, Deck3DHitZone.Body);

        // 4 dark cavity walls recessed ~6-7 mm inward
        MeshGeometry3D cavityWalls = new();
        System.Windows.Point uv0 = new(0.0, 1.0);
        System.Windows.Point uv1 = new(1.0, 1.0);
        System.Windows.Point uv2 = new(1.0, 0.0);
        System.Windows.Point uv3 = new(0.0, 0.0);
        AddCustomQuad(cavityWalls, new Point3D(recessX, nicheMaxY, nicheMaxZ), new Point3D(recessX, nicheMaxY, nicheMinZ), new Point3D(OuterRightX, nicheMaxY, nicheMinZ), new Point3D(OuterRightX, nicheMaxY, nicheMaxZ), uv0, uv1, uv2, uv3);
        AddCustomQuad(cavityWalls, new Point3D(OuterRightX, nicheMinY, nicheMaxZ), new Point3D(OuterRightX, nicheMinY, nicheMinZ), new Point3D(recessX, nicheMinY, nicheMinZ), new Point3D(recessX, nicheMinY, nicheMaxZ), uv0, uv1, uv2, uv3);
        AddCustomQuad(cavityWalls, new Point3D(OuterRightX, nicheMinY, nicheMaxZ), new Point3D(recessX, nicheMinY, nicheMaxZ), new Point3D(recessX, nicheMaxY, nicheMaxZ), new Point3D(OuterRightX, nicheMaxY, nicheMaxZ), uv0, uv1, uv2, uv3);
        AddCustomQuad(cavityWalls, new Point3D(recessX, nicheMinY, nicheMinZ), new Point3D(OuterRightX, nicheMinY, nicheMinZ), new Point3D(OuterRightX, nicheMaxY, nicheMinZ), new Point3D(recessX, nicheMaxY, nicheMinZ), uv0, uv1, uv2, uv3);
        cavityWalls.Freeze();
        AddMesh(cavityWalls, darkPlastic, Deck3DHitZone.Body);

        // Recessed 5-socket DIN-5 plate inside the right cheek cavity
        MeshGeometry3D socketPlate = MeshBuilder3D.CreateTexturedQuad(new Point3D(recessX, nicheMinY, nicheMaxZ), new Point3D(recessX, nicheMinY, nicheMinZ), new Point3D(recessX, nicheMaxY, nicheMinZ), new Point3D(recessX, nicheMaxY, nicheMaxZ));
        AddMesh(socketPlate, rightSocketMaterial, Deck3DHitZone.Body);
    }

    private static void AddRightCheekStrip(MeshGeometry3D mesh, double minY, double maxY, double minZ, double maxZ)
    {
        double spanZ = WoodFrontZ - WoodBackZ;
        double spanY = CheekTopY - OuterBottomY;
        double u0 = (WoodFrontZ - maxZ) / spanZ;
        double u1 = (WoodFrontZ - minZ) / spanZ;
        double v0 = (CheekTopY - maxY) / spanY;
        double v1 = (CheekTopY - minY) / spanY;

        AddCustomQuad(mesh, new Point3D(OuterRightX, minY, maxZ), new Point3D(OuterRightX, minY, minZ), new Point3D(OuterRightX, maxY, minZ), new Point3D(OuterRightX, maxY, maxZ), new System.Windows.Point(u0, v1), new System.Windows.Point(u1, v1), new System.Windows.Point(u1, v0), new System.Windows.Point(u0, v0));
    }

    private void BuildWoodenBridgesAndScrews(Material horizontalWood, Material chromeMaterial)
    {
        AddMesh(MeshBuilder3D.CreateBox(InnerLeftX, InnerRightX, InnerTopY, OuterTopY, WoodBackZ, WoodFrontZ, includeLeft: false, includeRight: false), horizontalWood, Deck3DHitZone.Body);
        AddMesh(MeshBuilder3D.CreateBox(InnerLeftX, InnerRightX, OuterBottomY, InnerBottomY, WoodBackZ, WoodFrontZ, includeLeft: false, includeRight: false), horizontalWood, Deck3DHitZone.Body);

        // Four corner assembly screws visible on the top wooden panel
        double[] screwXs = { -4.65, 4.65 };
        double[] screwZs = { 1.45, -0.54 };
        foreach (double sx in screwXs)
        {
            foreach (double sz in screwZs)
            {
                AddMesh(MeshBuilder3D.CreateCylinderY(sx, sz, OuterTopY, OuterTopY + 0.025, 0.08, segments: 16), chromeMaterial, Deck3DHitZone.Body);
            }
        }
    }

    private void BuildBackPanelAndRearBumpers(Material backCoverMaterial, Material rubberMaterial)
    {
        // Recessed charcoal rear cover facing -Z
        MeshGeometry3D backQuad = MeshBuilder3D.CreateTexturedQuad(new Point3D(InnerRightX, InnerBottomY, WoodBackZ + 0.04), new Point3D(InnerLeftX, InnerBottomY, WoodBackZ + 0.04), new Point3D(InnerLeftX, InnerTopY, WoodBackZ + 0.04), new Point3D(InnerRightX, InnerTopY, WoodBackZ + 0.04));
        AddMesh(backQuad, backCoverMaterial, Deck3DHitZone.Body);

        // 4 protruding rear rubber bumper feet for horizontal desk operation
        double[] bumperXs = { -4.68, 4.68 };
        double[] bumperYs = { 3.92, -3.72 };
        foreach (double bx in bumperXs)
        {
            foreach (double by in bumperYs)
            {
                AddMesh(MeshBuilder3D.CreateBox(bx - 0.14, bx + 0.14, by - 0.24, by + 0.24, WoodBackZ - 0.14, WoodBackZ + 0.04), rubberMaterial, Deck3DHitZone.Body);
            }
        }
    }

    private void BuildBottomRubberFeet(Material rubberMaterial)
    {
        double[] footXs = { -4.72, -4.02, 4.02, 4.72 };
        double[] footZs = { 1.35, -0.44 };

        // Left and right front/rear rubber feet under the bottom wooden frame
        for (int i = 0; i < 2; i++)
        {
            double minX = footXs[i * 2];
            double maxX = footXs[i * 2 + 1];
            foreach (double fz in footZs)
            {
                AddMesh(MeshBuilder3D.CreateBox(minX, maxX, OuterBottomY - 0.18, OuterBottomY, fz - 0.24, fz + 0.24), rubberMaterial, Deck3DHitZone.Body);
            }
        }
    }

    private void BuildTopCarryHandle(Material chromeMaterial, Material rubberMaterial)
    {
        const double handleZ = 0.55;
        double[] postXs = { -1.78, 1.78 };
        Material handleBarMat = SkiaTextureHelper.CreateSolidMaterial(Color.FromRgb(26, 27, 30), isGlossy: true, specularPower: 56.0, specularAlpha: 120);
        Material handleRimMat = SkiaTextureHelper.CreateSolidMaterial(Color.FromRgb(135, 140, 148), isGlossy: true, specularPower: 64.0, specularAlpha: 140);

        foreach (double px in postXs)
        {
            AddMesh(MeshBuilder3D.CreateCylinderY(px, handleZ, OuterTopY, OuterTopY + 0.08, 0.18, segments: 24), chromeMaterial, Deck3DHitZone.TopHandle);
            AddMesh(MeshBuilder3D.CreateCylinderY(px, handleZ, OuterTopY + 0.06, OuterTopY + 0.64, 0.11, segments: 24), chromeMaterial, Deck3DHitZone.TopHandle);
        }

        // Solid 6-face handle grip bar with subtle metallic rim strips matching the 2D handle proportions
        AddMesh(MeshBuilder3D.CreateBox(-2.22, 2.22, OuterTopY + 0.62, OuterTopY + 0.84, handleZ - 0.19, handleZ + 0.19), handleBarMat, Deck3DHitZone.TopHandle);
        AddMesh(MeshBuilder3D.CreateBox(-2.20, 2.20, OuterTopY + 0.615, OuterTopY + 0.635, handleZ - 0.195, handleZ + 0.195), handleRimMat, Deck3DHitZone.TopHandle);
        AddMesh(MeshBuilder3D.CreateBox(-2.20, 2.20, OuterTopY + 0.83, OuterTopY + 0.85, handleZ - 0.195, handleZ + 0.195), handleRimMat, Deck3DHitZone.TopHandle);
    }

    private void BuildProtrudingFrontHousing(Material darkPlastic, Material liveFrontMaterial)
    {
        // Protruding black front bezel with vertical upper section and outward-slanted lower control section
        MeshGeometry3D outerShell = BuildSlantedHousingShell();
        AddMesh(outerShell, darkPlastic, Deck3DHitZone.Body);

        // Two side mounting screw caps on the protruding black front bezel
        AddMesh(MeshBuilder3D.CreateBox(InnerLeftX - 0.10, InnerLeftX - 0.02, -1.04, -0.84, 2.16, 2.34), darkPlastic, Deck3DHitZone.Body);
        AddMesh(MeshBuilder3D.CreateBox(InnerRightX + 0.02, InnerRightX + 0.10, -1.04, -0.84, 2.16, 2.34), darkPlastic, Deck3DHitZone.Body);

        double vSplit = (InnerTopY - LowerPanelTopWorldY) / (InnerTopY - InnerBottomY);

        // Combined single MeshGeometry3D spanning full [0..1, 0..1] UV space across vertical upper and slanted lower panels
        MeshGeometry3D combinedFrontMesh = new();
        AddCustomQuad(combinedFrontMesh, new Point3D(InnerLeftX, LowerPanelTopWorldY, FrontFaceZ), new Point3D(InnerRightX, LowerPanelTopWorldY, FrontFaceZ), new Point3D(InnerRightX, InnerTopY, FrontFaceZ), new Point3D(InnerLeftX, InnerTopY, FrontFaceZ), new System.Windows.Point(0.0, vSplit), new System.Windows.Point(1.0, vSplit), new System.Windows.Point(1.0, 0.0), new System.Windows.Point(0.0, 0.0));
        AddCustomQuad(combinedFrontMesh, new Point3D(InnerLeftX, InnerBottomY, LowerPanelBottomZ), new Point3D(InnerRightX, InnerBottomY, LowerPanelBottomZ), new Point3D(InnerRightX, LowerPanelTopWorldY, FrontFaceZ), new Point3D(InnerLeftX, LowerPanelTopWorldY, FrontFaceZ), new System.Windows.Point(0.0, 1.0), new System.Windows.Point(1.0, 1.0), new System.Windows.Point(1.0, vSplit), new System.Windows.Point(0.0, vSplit));
        combinedFrontMesh.Freeze();

        AddMesh(combinedFrontMesh, liveFrontMaterial, Deck3DHitZone.FrontInteractive, localPointToLogical: p => new SKPoint(ToLogicalX(p.X), ToLogicalY(p.Y)));
    }

    private static MeshGeometry3D BuildSlantedHousingShell()
    {
        MeshGeometry3D mesh = new();
        double bL = InnerLeftX - 0.04;
        double bR = InnerRightX + 0.04;
        double bT = InnerTopY + 0.04;
        double bB = InnerBottomY - 0.04;

        System.Windows.Point uv0 = new(0.0, 1.0);
        System.Windows.Point uv1 = new(1.0, 1.0);
        System.Windows.Point uv2 = new(1.0, 0.0);
        System.Windows.Point uv3 = new(0.0, 0.0);

        // Top bezel wall
        AddCustomQuad(mesh, new Point3D(InnerLeftX, InnerTopY, FrontFaceZ), new Point3D(InnerRightX, InnerTopY, FrontFaceZ), new Point3D(bR, bT, WoodFrontZ), new Point3D(bL, bT, WoodFrontZ), uv0, uv1, uv2, uv3);

        // Left bezel walls (upper vertical + lower slanted)
        AddCustomQuad(mesh, new Point3D(bL, LowerPanelTopWorldY, WoodFrontZ), new Point3D(InnerLeftX, LowerPanelTopWorldY, FrontFaceZ), new Point3D(InnerLeftX, InnerTopY, FrontFaceZ), new Point3D(bL, bT, WoodFrontZ), uv0, uv1, uv2, uv3);
        AddCustomQuad(mesh, new Point3D(bL, bB, WoodFrontZ), new Point3D(InnerLeftX, InnerBottomY, LowerPanelBottomZ), new Point3D(InnerLeftX, LowerPanelTopWorldY, FrontFaceZ), new Point3D(bL, LowerPanelTopWorldY, WoodFrontZ), uv0, uv1, uv2, uv3);

        // Right bezel walls (upper vertical + lower slanted)
        AddCustomQuad(mesh, new Point3D(InnerRightX, LowerPanelTopWorldY, FrontFaceZ), new Point3D(bR, LowerPanelTopWorldY, WoodFrontZ), new Point3D(bR, bT, WoodFrontZ), new Point3D(InnerRightX, InnerTopY, FrontFaceZ), uv0, uv1, uv2, uv3);
        AddCustomQuad(mesh, new Point3D(InnerRightX, InnerBottomY, LowerPanelBottomZ), new Point3D(bR, bB, WoodFrontZ), new Point3D(bR, LowerPanelTopWorldY, WoodFrontZ), new Point3D(InnerRightX, LowerPanelTopWorldY, FrontFaceZ), uv0, uv1, uv2, uv3);

        // Bottom bezel wall
        AddCustomQuad(mesh, new Point3D(bL, bB, WoodFrontZ), new Point3D(bR, bB, WoodFrontZ), new Point3D(InnerRightX, InnerBottomY, LowerPanelBottomZ), new Point3D(InnerLeftX, InnerBottomY, LowerPanelBottomZ), uv0, uv1, uv2, uv3);

        mesh.Freeze();
        return mesh;
    }

    private static void AddCustomQuad(MeshGeometry3D mesh, Point3D bl, Point3D br, Point3D tr, Point3D tl, System.Windows.Point uvBL, System.Windows.Point uvBR, System.Windows.Point uvTR, System.Windows.Point uvTL)
    {
        int i = mesh.Positions.Count;
        mesh.Positions.Add(bl);
        mesh.Positions.Add(br);
        mesh.Positions.Add(tr);
        mesh.Positions.Add(tl);

        mesh.TextureCoordinates.Add(uvBL);
        mesh.TextureCoordinates.Add(uvBR);
        mesh.TextureCoordinates.Add(uvTR);
        mesh.TextureCoordinates.Add(uvTL);

        mesh.TriangleIndices.Add(i);
        mesh.TriangleIndices.Add(i + 1);
        mesh.TriangleIndices.Add(i + 2);
        mesh.TriangleIndices.Add(i);
        mesh.TriangleIndices.Add(i + 2);
        mesh.TriangleIndices.Add(i + 3);
    }

}