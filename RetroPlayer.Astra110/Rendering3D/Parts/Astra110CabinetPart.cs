using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using RetroPlayer.Astra110.Rendering3D.Abstractions;
using RetroPlayer.Astra110.Rendering3D.Core;
using RetroPlayer.Astra110.Rendering3D.Textures;
using RetroPlayer.Elements.Models;
using SkiaSharp;

namespace RetroPlayer.Astra110.Rendering3D.Parts;

/// <summary>
/// Builds the 3D Astra-110-1 dark charcoal cabinet, ventilated top frame (drag zone), recessed side panels with passport socket bays, rear cover, feet, and live stepped front texture.
/// </summary>
public sealed class Astra110CabinetPart : Deck3DPartBase
{
    public const int FrontTextureWidth = 1136;
    public const int FrontTextureHeight = 980;
    public const float FrontLogicalOriginX = 52.0f;
    public const float FrontLogicalOriginY = 36.0f;

    private const double OuterLeftX = -5.96;
    private const double OuterRightX = 5.96;
    private const double InnerLeftX = -5.68;
    private const double InnerRightX = 5.68;
    private const double CoreLeftX = -5.76;
    private const double CoreRightX = 5.76;
    private const double SideRecessDepth = 0.18;
    private const double OuterTopY = 5.05;
    private const double OuterBottomY = -5.05;
    private const double PanelMidZ = (CabinetBackZ + CabinetFrontZ) * 0.5;
    private const double CabinetDepth = CabinetFrontZ - CabinetBackZ;
    private const double CabinetWidth = OuterRightX - OuterLeftX;

    private readonly WriteableBitmap _frontBitmap;
    private readonly SKImageInfo _frontInfo;
    private readonly Action<SKCanvas, DeckRenderState> _renderFrontCallback;

    public Astra110CabinetPart(Action<SKCanvas, DeckRenderState> renderFrontCallback)
    {
        _renderFrontCallback = renderFrontCallback;
        _frontInfo = new SKImageInfo(FrontTextureWidth, FrontTextureHeight, SKColorType.Bgra8888, SKAlphaType.Premul);
        _frontBitmap = new WriteableBitmap(FrontTextureWidth, FrontTextureHeight, 96.0, 96.0, PixelFormats.Pbgra32, null);

        BuildCabinetGeometry();
        BuildExteriorPanels();
        BuildSteppedFrontStructure();
        BuildFeet();
        BuildFrontTextureMesh();
    }

    /// <summary>
    /// Redraws the live stepped front panel texture directly into the WPF WriteableBitmap back buffer.
    /// </summary>
    public override void Update(DeckRenderState state)
    {
        _frontBitmap.Lock();
        try
        {
            using SKSurface? surface = SKSurface.Create(_frontInfo, _frontBitmap.BackBuffer, _frontBitmap.BackBufferStride);
            if (surface is not null)
            {
                SKCanvas canvas = surface.Canvas;
                canvas.Clear(new SKColor(42, 44, 47));
                canvas.Save();
                canvas.Translate(-FrontLogicalOriginX, -FrontLogicalOriginY);
                _renderFrontCallback(canvas, state);
                canvas.Restore();
                canvas.Flush();
            }

            _frontBitmap.AddDirtyRect(new Int32Rect(0, 0, FrontTextureWidth, FrontTextureHeight));
        }
        finally
        {
            _frontBitmap.Unlock();
        }
    }

    private void BuildCabinetGeometry()
    {
        Material charcoal = Astra110TextureFactory.CreateCharcoalCabinetMaterial();
        Material deepCharcoal = SkiaTextureHelper.CreateSolidMaterial(26, 28, 30, 14.0, 26);

        // Inner cabinet core inset slightly along X to leave physical clearance for recessed side bays.
        AddMesh(MeshBuilder3D.CreateBox(CoreLeftX, CoreRightX, OuterBottomY, UpperPlateTopWorldY, CabinetBackZ, UpperPlateZ), charcoal, Deck3DHitZone.Body);

        // Rear and bottom perimeter ribs sealing the outer shell around the inset core.
        AddMesh(MeshBuilder3D.CreateBox(OuterLeftX, OuterRightX, OuterBottomY, UpperPlateTopWorldY, CabinetBackZ, CabinetBackZ + 0.18), charcoal, Deck3DHitZone.Body);
        AddMesh(MeshBuilder3D.CreateBox(OuterLeftX, OuterRightX, OuterBottomY, OuterBottomY + 0.18, CabinetBackZ, UpperPlateZ), deepCharcoal, Deck3DHitZone.Body);

        // Left and right outer side cheeks framing the recessed upper plate.
        AddMesh(MeshBuilder3D.CreateBox(OuterLeftX, InnerLeftX, OuterBottomY, OuterTopY, UpperPlateZ, CabinetFrontZ), charcoal, Deck3DHitZone.Body);
        AddMesh(MeshBuilder3D.CreateBox(InnerRightX, OuterRightX, OuterBottomY, OuterTopY, UpperPlateZ, CabinetFrontZ), charcoal, Deck3DHitZone.Body);

        // Top outer frame lip (interactive window drag handle zone).
        AddMesh(MeshBuilder3D.CreateBox(OuterLeftX, OuterRightX, UpperPlateTopWorldY, OuterTopY, CabinetBackZ, CabinetFrontZ), charcoal, Deck3DHitZone.TopFrame);

        // Bottom molding under the lower 3-module panel.
        AddMesh(MeshBuilder3D.CreateBox(OuterLeftX, OuterRightX, OuterBottomY, LowerPanelBottomWorldY, UpperPlateZ, LowerPanelBottomZ - 0.02), deepCharcoal, Deck3DHitZone.Body);
    }

    private void BuildExteriorPanels()
    {
        Material cavityWallMat = SkiaTextureHelper.CreateSolidMaterial(22, 24, 26, 12.0, 20);

        // Top ventilated cover overlaid on top of the frame with TopFrame drag binding.
        Material topMat = Astra110TextureFactory.CreateTopCoverMaterial();
        GeometryModel3D topQuad = CreateTransformedQuad(CabinetWidth, CabinetDepth, topMat, new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(1, 0, 0), -90.0)), new Vector3D(0.0, OuterTopY + 0.004, PanelMidZ), Deck3DHitZone.TopFrame);
        Group.Children.Add(topQuad);

        // Left (-X) side panel with physically recessed handle pocket and passport Fig. 2 socket bay.
        Material leftMat = Astra110TextureFactory.CreateLeftSideMaterial();
        BuildRecessedSidePanel(isLeftSide: true, leftMat, cavityWallMat);

        // Right (+X) side panel with physically recessed handle pocket and passport Fig. 1 socket bay.
        Material rightMat = Astra110TextureFactory.CreateRightSideMaterial();
        BuildRecessedSidePanel(isLeftSide: false, rightMat, cavityWallMat);

        // Rear (-Z) cover matching real rear photo with louver strips, 8-hole motor vent, and cord/fuse bay.
        Material backMat = Astra110TextureFactory.CreateBackCoverMaterial();
        GeometryModel3D backQuad = CreateTransformedQuad(CabinetWidth, OuterTopY - OuterBottomY, backMat, new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0, 1, 0), 180.0)), new Vector3D(0.0, 0.0, CabinetBackZ - 0.004), Deck3DHitZone.Body);
        Group.Children.Add(backQuad);
    }

    private void BuildRecessedSidePanel(bool isLeftSide, Material sideMaterial, Material cavityWallMaterial)
    {
        double outerX = isLeftSide ? OuterLeftX - 0.004 : OuterRightX + 0.004;
        double innerX = isLeftSide ? OuterLeftX + SideRecessDepth : OuterRightX - SideRecessDepth;

        // Texture coordinates matching Astra110TextureFactory (460 x 1024) for top handle pocket and bottom socket bay.
        const double uH1 = 78.0 / 460.0;
        const double uH2 = 382.0 / 460.0;
        const double vH1 = 66.0 / 1024.0;
        const double vH2 = 154.0 / 1024.0;

        const double uB1 = 104.0 / 460.0;
        const double uB2 = 356.0 / 460.0;
        const double vB1 = 754.0 / 1024.0;
        const double vB2 = 930.0 / 1024.0;

        MeshGeometry3D sideMesh = new();
        MeshGeometry3D wallMesh = new();

        // Top solid band above handle recess.
        AddSidePatch(sideMesh, outerX, isLeftSide, 0.0, 1.0, 0.0, vH1);

        // Handle recess band: outer side pillars + recessed pocket back face + cavity walls.
        AddSidePatch(sideMesh, outerX, isLeftSide, 0.0, uH1, vH1, vH2);
        AddSidePatch(sideMesh, outerX, isLeftSide, uH2, 1.0, vH1, vH2);
        AddSidePatch(sideMesh, innerX, isLeftSide, uH1, uH2, vH1, vH2);
        AddSideRecessWalls(wallMesh, outerX, innerX, isLeftSide, uH1, uH2, vH1, vH2);

        // Middle band containing the horizontal speaker louvers.
        AddSidePatch(sideMesh, outerX, isLeftSide, 0.0, 1.0, vH2, vB1);

        // Socket bay band: outer side pillars + recessed socket plate + cavity walls.
        AddSidePatch(sideMesh, outerX, isLeftSide, 0.0, uB1, vB1, vB2);
        AddSidePatch(sideMesh, outerX, isLeftSide, uB2, 1.0, vB1, vB2);
        AddSidePatch(sideMesh, innerX, isLeftSide, uB1, uB2, vB1, vB2);
        AddSideRecessWalls(wallMesh, outerX, innerX, isLeftSide, uB1, uB2, vB1, vB2);

        // Bottom solid band below socket bay.
        AddSidePatch(sideMesh, outerX, isLeftSide, 0.0, 1.0, vB2, 1.0);

        sideMesh.Freeze();
        wallMesh.Freeze();

        AddMesh(sideMesh, sideMaterial, Deck3DHitZone.Body);
        AddMesh(wallMesh, cavityWallMaterial, Deck3DHitZone.Body);
    }

    private void BuildSteppedFrontStructure()
    {
        Material charcoal = Astra110TextureFactory.CreateCharcoalCabinetMaterial();
        Material boltDark = SkiaTextureHelper.CreateSolidMaterial(32, 34, 38, 32.0, 68);

        // Upper shoulder backing behind the middle bar transition.
        AddMesh(MeshBuilder3D.CreateSteppedBox(InnerLeftX, InnerRightX, MiddleBarTopWorldY, UpperPlateBottomWorldY, UpperPlateZ - 0.02, UpperPlateZ, MiddleBarZ - 0.015), charcoal, Deck3DHitZone.Body);

        // Middle bar body backing.
        AddMesh(MeshBuilder3D.CreateBox(InnerLeftX, InnerRightX, MiddleBarBottomWorldY, MiddleBarTopWorldY, UpperPlateZ - 0.02, MiddleBarZ - 0.015), charcoal, Deck3DHitZone.Body);

        // Lower slanted visor connecting middle bar to the lower 3-module control panel.
        AddMesh(MeshBuilder3D.CreateSteppedBox(InnerLeftX, InnerRightX, LowerPanelTopWorldY, MiddleBarBottomWorldY, UpperPlateZ - 0.02, MiddleBarZ - 0.015, LowerPanelTopZ - 0.015), charcoal, Deck3DHitZone.Body);

        // Solid backing block behind the lower 3-module control panel.
        AddMesh(MeshBuilder3D.CreateSteppedBox(InnerLeftX, InnerRightX, LowerPanelBottomWorldY, LowerPanelTopWorldY, UpperPlateZ - 0.02, LowerPanelTopZ - 0.015, LowerPanelBottomZ - 0.015), charcoal, Deck3DHitZone.Body);

        // Side chassis bolt caps protruding from the lower housing cheeks (visible in side photographs).
        MeshGeometry3D leftBolt = MeshBuilder3D.CreateCylinderZ(0.0, 0.0, 0.14, 0.0, 0.09, 20);
        GeometryModel3D leftBoltModel = new(leftBolt, boltDark)
        {
            Transform = CreateBoltTransform(InnerLeftX - 0.01, -2.55, 2.38, -90.0)
        };
        Group.Children.Add(leftBoltModel);
        RegisterNestedMesh(leftBoltModel, Deck3DHitZone.Body);

        GeometryModel3D rightBoltModel = new(leftBolt, boltDark)
        {
            Transform = CreateBoltTransform(InnerRightX + 0.01, -2.55, 2.38, 90.0)
        };
        Group.Children.Add(rightBoltModel);
        RegisterNestedMesh(rightBoltModel, Deck3DHitZone.Body);
    }

    private void BuildFeet()
    {
        Material rubber = SkiaTextureHelper.CreateSolidMaterial(22, 24, 26, 10.0, 20);
        Material metalTrim = SkiaTextureHelper.CreateMetallicMaterial(168, 172, 178, 240, 242, 245, 72.0);

        double[] footX = [-4.98, 4.98];
        foreach (double x in footX)
        {
            // Front rubber foot with metallic front accent visible on rear/front photos (no bottom handle).
            AddMesh(MeshBuilder3D.CreateBox(x - 0.50, x + 0.50, OuterBottomY - 0.24, OuterBottomY, 0.65, 2.15), rubber, Deck3DHitZone.Body);
            AddMesh(MeshBuilder3D.CreateBox(x - 0.44, x + 0.44, OuterBottomY - 0.22, OuterBottomY - 0.02, 2.14, 2.20), metalTrim, Deck3DHitZone.Body);

            // Rear support foot pad.
            AddMesh(MeshBuilder3D.CreateBox(x - 0.46, x + 0.46, OuterBottomY - 0.24, OuterBottomY, CabinetBackZ + 0.12, -1.00), rubber, Deck3DHitZone.Body);
        }
    }

    private void BuildFrontTextureMesh()
    {
        double v1 = (UpperPlateBottomLogicalY - FrontLogicalOriginY) / FrontTextureHeight;
        double v2 = (MiddleBarTopLogicalY - FrontLogicalOriginY) / FrontTextureHeight;
        double v3 = (MiddleBarBottomLogicalY - FrontLogicalOriginY) / FrontTextureHeight;
        double v4 = (LowerPanelTopLogicalY - FrontLogicalOriginY) / FrontTextureHeight;

        (double Y, double Z, double V)[] profile =
        [
            (UpperPlateTopWorldY, UpperPlateZ + 0.005, 0.0),
            (UpperPlateBottomWorldY, UpperPlateZ + 0.005, v1),
            (MiddleBarTopWorldY, MiddleBarZ, v2),
            (MiddleBarBottomWorldY, MiddleBarZ, v3),
            (LowerPanelTopWorldY, LowerPanelTopZ, v4),
            (LowerPanelBottomWorldY, LowerPanelBottomZ, 1.0)
        ];

        MeshGeometry3D frontMesh = MeshBuilder3D.CreateProfiledFrontMesh(InnerLeftX, InnerRightX, profile);
        Material frontMat = SkiaTextureHelper.CreateImageMaterial(_frontBitmap, 26.0, 56, freeze: false);

        AddMesh(
            frontMesh,
            frontMat,
            Deck3DHitZone.FrontInteractive,
            localPointToLogical: p => new SKPoint(ToLogicalX(p.X), ToLogicalY(p.Y)));
    }

    private GeometryModel3D CreateTransformedQuad(double width, double height, Material material, RotateTransform3D rotation, Vector3D translation, Deck3DHitZone zone)
    {
        MeshGeometry3D quad = MeshBuilder3D.CreateQuadZ(-width * 0.5, width * 0.5, -height * 0.5, height * 0.5, 0.0);
        Transform3DGroup transform = new();
        transform.Children.Add(rotation);
        transform.Children.Add(new TranslateTransform3D(translation));

        GeometryModel3D model = new(quad, material)
        {
            Transform = transform
        };
        RegisterNestedMesh(model, zone);
        return model;
    }

    private static void AddSidePatch(MeshGeometry3D mesh, double x, bool isLeftSide, double u0, double u1, double v0, double v1)
    {
        double z0 = SideUtoWorldZ(u0, isLeftSide);
        double z1 = SideUtoWorldZ(u1, isLeftSide);
        double topY = SideVtoWorldY(v0);
        double botY = SideVtoWorldY(v1);
        Vector3D normal = new(isLeftSide ? -1.0 : 1.0, 0.0, 0.0);

        AddWallQuad(
            mesh,
            new Point3D(x, botY, z0),
            new Point3D(x, botY, z1),
            new Point3D(x, topY, z1),
            new Point3D(x, topY, z0),
            normal,
            new Point(u0, v1),
            new Point(u1, v1),
            new Point(u1, v0),
            new Point(u0, v0));
    }

    private static void AddSideRecessWalls(MeshGeometry3D mesh, double outerX, double innerX, bool isLeftSide, double u0, double u1, double v0, double v1)
    {
        double minX = Math.Min(outerX, innerX);
        double maxX = Math.Max(outerX, innerX);
        double za = SideUtoWorldZ(u0, isLeftSide);
        double zb = SideUtoWorldZ(u1, isLeftSide);
        double minZ = Math.Min(za, zb);
        double maxZ = Math.Max(za, zb);
        double topY = SideVtoWorldY(v0);
        double botY = SideVtoWorldY(v1);

        // Top ceiling facing downward (-Y).
        AddWallQuad(mesh, new Point3D(minX, topY, minZ), new Point3D(maxX, topY, minZ), new Point3D(maxX, topY, maxZ), new Point3D(minX, topY, maxZ), new Vector3D(0, -1, 0), new Point(0.5, 0.5), new Point(0.5, 0.5), new Point(0.5, 0.5), new Point(0.5, 0.5));
        // Bottom floor facing upward (+Y).
        AddWallQuad(mesh, new Point3D(minX, botY, maxZ), new Point3D(maxX, botY, maxZ), new Point3D(maxX, botY, minZ), new Point3D(minX, botY, minZ), new Vector3D(0, 1, 0), new Point(0.5, 0.5), new Point(0.5, 0.5), new Point(0.5, 0.5), new Point(0.5, 0.5));
        // Rear inner wall facing forward (+Z).
        AddWallQuad(mesh, new Point3D(minX, botY, minZ), new Point3D(maxX, botY, minZ), new Point3D(maxX, topY, minZ), new Point3D(minX, topY, minZ), new Vector3D(0, 0, 1), new Point(0.5, 0.5), new Point(0.5, 0.5), new Point(0.5, 0.5), new Point(0.5, 0.5));
        // Front inner wall facing backward (-Z).
        AddWallQuad(mesh, new Point3D(maxX, botY, maxZ), new Point3D(minX, botY, maxZ), new Point3D(minX, topY, maxZ), new Point3D(maxX, topY, maxZ), new Vector3D(0, 0, -1), new Point(0.5, 0.5), new Point(0.5, 0.5), new Point(0.5, 0.5), new Point(0.5, 0.5));
    }

    private static double SideUtoWorldZ(double u, bool isLeftSide) => isLeftSide ? CabinetBackZ + u * CabinetDepth : CabinetFrontZ - u * CabinetDepth;

    private static double SideVtoWorldY(double v) => OuterTopY - v * (OuterTopY - OuterBottomY);

    private static void AddWallQuad(MeshGeometry3D mesh, Point3D p0, Point3D p1, Point3D p2, Point3D p3, Vector3D normal, Point uv0, Point uv1, Point uv2, Point uv3)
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

    private static Transform3D CreateBoltTransform(double x, double y, double z, double yawDeg)
    {
        Transform3DGroup group = new();
        group.Children.Add(new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0, 1, 0), yawDeg)));
        group.Children.Add(new TranslateTransform3D(x, y, z));
        return group;
    }
}