using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using RetroPlayer.Jupiter203_3D.Rendering3D.Abstractions;
using RetroPlayer.Jupiter203_3D.Rendering3D.Core;
using RetroPlayer.Jupiter203_3D.Rendering3D.Textures;
using SkiaSharp;

namespace RetroPlayer.Jupiter203_3D.Rendering3D.Parts;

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
        Material backCoverMaterial = Jupiter3DTextureFactory.CreateBackPanelMaterial();
        Material darkPlastic = SkiaTextureHelper.CreateSolidMaterial(Color.FromRgb(24, 25, 28), isGlossy: true, specularPower: 32.0, specularAlpha: 45);
        Material rubberMaterial = SkiaTextureHelper.CreateSolidMaterial(Color.FromRgb(18, 19, 22), isGlossy: false);
        Material chromeMaterial = SkiaTextureHelper.CreateSolidMaterial(Color.FromRgb(210, 215, 222), isGlossy: true, specularPower: 72.0, specularAlpha: 160);
        Material liveFrontMaterial = SkiaTextureHelper.CreateMaterialFromBitmap(liveFrontPanelBitmap, isGlossy: false);

        BuildWoodenCheeks(verticalWood, leftSideMaterial, rightSideMaterial);
        BuildWoodenBridgesAndScrews(horizontalWood, chromeMaterial);
        BuildBackPanelAndRearBumpers(backCoverMaterial, rubberMaterial);
        BuildBottomRubberFeet(rubberMaterial);
        BuildTopCarryHandle(chromeMaterial, rubberMaterial);
        BuildProtrudingFrontHousing(darkPlastic, liveFrontMaterial);
    }

    private void BuildWoodenCheeks(Material verticalWood, Material leftSideMaterial, Material rightSideMaterial)
    {
        // Left wooden cheek body (outer -X face carries left louvered grille & speaker/headphone niche)
        AddMesh(MeshBuilder3D.CreateBox(OuterLeftX, InnerLeftX, OuterBottomY, CheekTopY, WoodBackZ, WoodFrontZ, includeLeft: false), verticalWood, Deck3DHitZone.Body);
        AddMesh(MeshBuilder3D.CreateBox(OuterLeftX, InnerLeftX, OuterBottomY, CheekTopY, WoodBackZ, WoodFrontZ, includeFront: false, includeBack: false, includeLeft: true, includeRight: false, includeTop: false, includeBottom: false), leftSideMaterial, Deck3DHitZone.Body);

        // Right wooden cheek body (outer +X face carries right louvered grille & 4 DIN-5 mic/line sockets)
        AddMesh(MeshBuilder3D.CreateBox(InnerRightX, OuterRightX, OuterBottomY, CheekTopY, WoodBackZ, WoodFrontZ, includeRight: false), verticalWood, Deck3DHitZone.Body);
        AddMesh(MeshBuilder3D.CreateBox(InnerRightX, OuterRightX, OuterBottomY, CheekTopY, WoodBackZ, WoodFrontZ, includeFront: false, includeBack: false, includeLeft: false, includeRight: true, includeTop: false, includeBottom: false), rightSideMaterial, Deck3DHitZone.Body);
    }

    private void BuildWoodenBridgesAndScrews(Material horizontalWood, Material chromeMaterial)
    {
        AddMesh(MeshBuilder3D.CreateBox(InnerLeftX, InnerRightX, InnerTopY, OuterTopY, WoodBackZ, WoodFrontZ, includeLeft: false, includeRight: false), horizontalWood, Deck3DHitZone.Body);
        AddMesh(MeshBuilder3D.CreateBox(InnerLeftX, InnerRightX, OuterBottomY, InnerBottomY, WoodBackZ, WoodFrontZ, includeLeft: false, includeRight: false), horizontalWood, Deck3DHitZone.Body);

        // Four corner assembly screws visible on the top wooden panel
        double[] screwXs = { -4.65, 4.65 };
        double[] screwZs = { 1.45, -1.75 };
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
        double[] footZs = { 1.35, -1.65 };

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
        const double handleZ = 0.30;
        double[] postXs = { -1.78, 1.78 };
        Material handleBarMat = SkiaTextureHelper.CreateSolidMaterial(Color.FromRgb(26, 27, 30), isGlossy: true, specularPower: 56.0, specularAlpha: 120);
        Material handleRimMat = SkiaTextureHelper.CreateSolidMaterial(Color.FromRgb(128, 134, 142), isGlossy: true, specularPower: 64.0, specularAlpha: 140);

        foreach (double px in postXs)
        {
            AddMesh(MeshBuilder3D.CreateCylinderY(px, handleZ, OuterTopY, OuterTopY + 0.08, 0.18, segments: 24), chromeMaterial, Deck3DHitZone.TopHandle);
            AddMesh(MeshBuilder3D.CreateCylinderY(px, handleZ, OuterTopY + 0.06, OuterTopY + 0.68, 0.11, segments: 24), chromeMaterial, Deck3DHitZone.TopHandle);
        }

        // Sleek beveled handle grip bar elevated above perspective line of the top wood bridge
        AddMesh(MeshBuilder3D.CreateBeveledPlate(-2.22, 2.22, OuterTopY + 0.64, OuterTopY + 0.84, handleZ - 0.18, handleZ + 0.18, bevelInset: 0.03), handleBarMat, Deck3DHitZone.TopHandle);
        AddMesh(MeshBuilder3D.CreateBox(-2.20, 2.20, OuterTopY + 0.635, OuterTopY + 0.65, handleZ - 0.182, handleZ + 0.182), handleRimMat, Deck3DHitZone.TopHandle);
        AddMesh(MeshBuilder3D.CreateBox(-2.20, 2.20, OuterTopY + 0.83, OuterTopY + 0.845, handleZ - 0.182, handleZ + 0.182), handleRimMat, Deck3DHitZone.TopHandle);
    }

    private void BuildProtrudingFrontHousing(Material darkPlastic, Material liveFrontMaterial)
    {
        // Protruding black front bezel extending forward from the wooden frame (matching side-view photos)
        MeshGeometry3D outerBezel = MeshBuilder3D.CreateBeveledPlate(InnerLeftX - 0.04, InnerRightX + 0.04, InnerBottomY - 0.04, InnerTopY + 0.04, WoodFrontZ, FrontFaceZ, bevelInset: 0.04, includeFrontFace: false);
        AddMesh(outerBezel, darkPlastic, Deck3DHitZone.Body);

        // Two side mounting screw caps on the protruding black front bezel
        AddMesh(MeshBuilder3D.CreateBox(InnerLeftX - 0.10, InnerLeftX - 0.02, -1.04, -0.84, 2.16, 2.34), darkPlastic, Deck3DHitZone.Body);
        AddMesh(MeshBuilder3D.CreateBox(InnerRightX + 0.02, InnerRightX + 0.10, -1.04, -0.84, 2.16, 2.34), darkPlastic, Deck3DHitZone.Body);

        // Live SkiaSharp-textured front panel face mapping 3D raycast hits directly to 2D logical deck coordinates
        MeshGeometry3D frontQuad = MeshBuilder3D.CreateTexturedQuad(new Point3D(InnerLeftX, InnerBottomY, FrontFaceZ), new Point3D(InnerRightX, InnerBottomY, FrontFaceZ), new Point3D(InnerRightX, InnerTopY, FrontFaceZ), new Point3D(InnerLeftX, InnerTopY, FrontFaceZ));
        AddMesh(frontQuad, liveFrontMaterial, Deck3DHitZone.FrontInteractive, localPointToLogical: p => new SKPoint(ToLogicalX(p.X), ToLogicalY(p.Y)));
    }
}