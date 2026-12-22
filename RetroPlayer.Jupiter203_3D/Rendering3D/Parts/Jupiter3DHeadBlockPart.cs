using System.Windows.Media;
using System.Windows.Media.Media3D;
using RetroPlayer.Jupiter203_3D.Rendering3D.Abstractions;
using RetroPlayer.Jupiter203_3D.Rendering3D.Core;
using RetroPlayer.Jupiter203_3D.Rendering3D.Textures;

namespace RetroPlayer.Jupiter203_3D.Rendering3D.Parts;

/// <summary>
/// Builds the protruding 3D central magnetic head block ("коробочка") with beveled ЮПИТЕР / СТЕРЕО 203 covers and recessed head slit.
/// </summary>
public sealed class Jupiter3DHeadBlockPart : Deck3DPartBase
{
    public Jupiter3DHeadBlockPart()
    {
        Material housingDark = SkiaTextureHelper.CreateSolidMaterial(Color.FromRgb(26, 27, 30), isGlossy: true, specularPower: 38.0, specularAlpha: 55);
        Material cavityDark = SkiaTextureHelper.CreateSolidMaterial(Color.FromRgb(10, 11, 13), isGlossy: false);
        Material bracketGray = SkiaTextureHelper.CreateSolidMaterial(Color.FromRgb(68, 72, 78), isGlossy: true, specularPower: 36.0, specularAlpha: 65);
        Material chromeMat = SkiaTextureHelper.CreateSolidMaterial(Color.FromRgb(210, 214, 222), isGlossy: true, specularPower: 76.0, specularAlpha: 165);
        Material brassHeadMat = SkiaTextureHelper.CreateSolidMaterial(Color.FromRgb(166, 150, 118), isGlossy: true, specularPower: 64.0, specularAlpha: 130);

        Material upperFrontMat = Jupiter3DTextureFactory.CreateHeadBlockUpperMaterial();
        Material lowerFrontMat = Jupiter3DTextureFactory.CreateHeadBlockLowerMaterial();

        double leftX = ToWorldX(396.0);
        double rightX = ToWorldX(724.0);
        double upperTopY = ToWorldY(602.0);
        double slitTopY = ToWorldY(674.0);
        double slitBotY = ToWorldY(706.0);
        double lowerBotY = ToWorldY(816.0);

        const double blockFrontZ = FrontFaceZ + 0.62;
        const double bevel = 0.05;

        // Top lip tab at the top center of the head block
        AddMesh(MeshBuilder3D.CreateBeveledPlate(ToWorldX(482.0), ToWorldX(638.0), upperTopY - 0.02, ToWorldY(592.0), FrontFaceZ, blockFrontZ - 0.14, 0.03), housingDark, Deck3DHitZone.Body);

        // Upper beveled housing (ЮПИТЕР + bird emblem)
        AddMesh(MeshBuilder3D.CreateBeveledPlate(leftX, rightX, slitTopY, upperTopY, FrontFaceZ, blockFrontZ, bevel, includeFrontFace: false), housingDark, Deck3DHitZone.Body);
        AddMesh(MeshBuilder3D.CreateTexturedQuad(new Point3D(leftX + bevel, slitTopY + bevel, blockFrontZ), new Point3D(rightX - bevel, slitTopY + bevel, blockFrontZ), new Point3D(rightX - bevel, upperTopY - bevel, blockFrontZ), new Point3D(leftX + bevel, upperTopY - bevel, blockFrontZ)), upperFrontMat, Deck3DHitZone.Body);

        // Recessed head slit interior, chrome guide posts, shield bar, and brass magnetic heads
        BuildHeadSlitHardware(leftX, rightX, slitBotY, slitTopY, cavityDark, bracketGray, chromeMat, brassHeadMat);

        // Lower beveled housing (СТЕРЕО 203)
        AddMesh(MeshBuilder3D.CreateBeveledPlate(leftX, rightX, lowerBotY, slitBotY, FrontFaceZ, blockFrontZ, bevel, includeFrontFace: false), housingDark, Deck3DHitZone.Body);
        AddMesh(MeshBuilder3D.CreateTexturedQuad(new Point3D(leftX + bevel, lowerBotY + bevel, blockFrontZ), new Point3D(rightX - bevel, lowerBotY + bevel, blockFrontZ), new Point3D(rightX - bevel, slitBotY - bevel, blockFrontZ), new Point3D(leftX + bevel, slitBotY - bevel, blockFrontZ)), lowerFrontMat, Deck3DHitZone.Body);
    }

    private void BuildHeadSlitHardware(double leftX, double rightX, double slitBotY, double slitTopY, Material cavityDark, Material bracketGray, Material chromeMat, Material brassHeadMat)
    {
        AddMesh(MeshBuilder3D.CreateBox(leftX + 0.04, rightX - 0.04, slitBotY, slitTopY, FrontFaceZ, FrontFaceZ + 0.14), cavityDark, Deck3DHitZone.Body);

        // Left and right chrome tape guide posts inside the head block throat
        AddMesh(MeshBuilder3D.CreateCylinderY(ToWorldX(410.0), FrontFaceZ + 0.24, slitBotY + 0.02, slitTopY - 0.02, 0.045, segments: 16), chromeMat, Deck3DHitZone.Body);
        AddMesh(MeshBuilder3D.CreateCylinderY(ToWorldX(710.0), FrontFaceZ + 0.24, slitBotY + 0.02, slitTopY - 0.02, 0.045, segments: 16), chromeMat, Deck3DHitZone.Body);

        // Shield bracket and dual brass magnetic head pole pieces
        AddMesh(MeshBuilder3D.CreateBox(ToWorldX(472.0), ToWorldX(648.0), slitTopY - 0.12, slitTopY - 0.04, FrontFaceZ + 0.12, FrontFaceZ + 0.30), bracketGray, Deck3DHitZone.Body);
        AddMesh(MeshBuilder3D.CreateBox(ToWorldX(514.0), ToWorldX(550.0), slitBotY + 0.04, slitTopY - 0.08, FrontFaceZ + 0.14, FrontFaceZ + 0.34), brassHeadMat, Deck3DHitZone.Body);
        AddMesh(MeshBuilder3D.CreateBox(ToWorldX(576.0), ToWorldX(614.0), slitBotY + 0.04, slitTopY - 0.06, FrontFaceZ + 0.14, FrontFaceZ + 0.34), brassHeadMat, Deck3DHitZone.Body);
        AddMesh(MeshBuilder3D.CreateCylinderZ(ToWorldX(595.0), (slitBotY + slitTopY) * 0.5, FrontFaceZ + 0.33, FrontFaceZ + 0.37, 0.04, 0.04, segments: 14), chromeMat, Deck3DHitZone.Body);
    }
}