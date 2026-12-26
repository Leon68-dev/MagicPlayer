using System.Windows;
using System.Windows.Media.Media3D;
using RetroPlayer.Astra11013D.Decks;
using RetroPlayer.Astra11013D.Rendering3D.Abstractions;
using RetroPlayer.Astra11013D.Rendering3D.Core;
using RetroPlayer.Astra11013D.Rendering3D.Textures;
using RetroPlayer.Elements.Models;
using SkiaSharp;

namespace RetroPlayer.Astra11013D.Rendering3D.Parts;

/// <summary>
/// Builds the left and right turntables, spindle locks, dual-flange transparent reels (7 shared styles), dynamic tape pancakes, and 3D tape ribbon routing around the left tension roller.
/// </summary>
public sealed class Astra110ReelAssemblyPart : Deck3DPartBase
{
    private const double LeftReelLogicalX = 364.0;
    private const double RightReelLogicalX = 876.0;
    private const double ReelLogicalY = 294.0;
    private const double ReelRadiusWorld = 2.48;
    private const double TurntableRadiusWorld = 1.14;
    private const double TapeMinRadiusWorld = 0.80;
    private const double TapeMaxRadiusWorld = 2.26;

    private const double TurntableBaseZ = UpperPlateZ + 0.01;
    private const double TurntableTopZ = UpperPlateZ + 0.35;
    private const double BackFlangeZ = UpperPlateZ + 0.38;
    private const double TapeMinZ = UpperPlateZ + 0.39;
    private const double TapeMaxZ = UpperPlateZ + 0.61;
    private const double FrontFlangeZ = UpperPlateZ + 0.63;
    private const double SpindleTopZ = UpperPlateZ + 0.80;    

    private const double LeftGuideLogicalX = 448.0;
    private const double LeftGuideLogicalY = 634.0;
    private const double RightGuideLogicalX = 792.0;
    private const double RightGuideLogicalY = 622.0;

    private readonly Astra110DeckDefinition _deck;
    private readonly Dictionary<ReelStyle, Material> _flangeMaterials = new();

    private Model3DGroup _leftReelGroup = null!;
    private Model3DGroup _rightReelGroup = null!;
    private Model3DGroup _tapeGroup = null!;

    private AxisAngleRotation3D _leftTurntableRotation = null!;
    private AxisAngleRotation3D _rightTurntableRotation = null!;
    private AxisAngleRotation3D _leftReelRotation = null!;
    private AxisAngleRotation3D _rightReelRotation = null!;

    private ScaleTransform3D _leftTapeScale = null!;
    private ScaleTransform3D _rightTapeScale = null!;

    private GeometryModel3D _leftBackFlange = null!;
    private GeometryModel3D _leftFrontFlange = null!;
    private GeometryModel3D _rightBackFlange = null!;
    private GeometryModel3D _rightFrontFlange = null!;

    private GeometryModel3D _leftTapeRibbon = null!;
    private GeometryModel3D _rightTapeRibbon = null!;

    private bool _reelsAttached;
    private ReelStyle _lastStyle;
    private float _lastProgress = -1.0f;

    public Astra110ReelAssemblyPart(Astra110DeckDefinition deck)
    {
        _deck = deck;
        _lastStyle = deck.ReelState.CurrentStyle;

        BuildTurntable(LeftReelLogicalX, ReelLogicalY, out _leftTurntableRotation);
        BuildTurntable(RightReelLogicalX, ReelLogicalY, out _rightTurntableRotation);
        BuildReels();
        BuildTapeRibbons();
    }

    /// <summary>
    /// Updates reel visibility, flange style, pancake radii, rotation angles, and 3D tape path tangent geometry.
    /// </summary>
    public override void Update(DeckRenderState state)
    {
        double leftAngle = -state.ReelAngle;
        // Constant phase offset eliminates wraparound stutter at 360 -> 0 degrees.
        double rightAngle = -(state.ReelAngle + 55.0f);

        _leftTurntableRotation.Angle = leftAngle;
        _rightTurntableRotation.Angle = rightAngle;
        _leftReelRotation.Angle = leftAngle;
        _rightReelRotation.Angle = rightAngle;

        SetReelsVisible(state.HasTrack);
        if (!state.HasTrack)
        {
            return;
        }

        ReelStyle style = _deck.ReelState.CurrentStyle;
        if (style != _lastStyle)
        {
            Material mat = GetOrCreateFlangeMaterial(style);
            _leftBackFlange.Material = mat;
            _leftBackFlange.BackMaterial = mat;
            _leftFrontFlange.Material = mat;
            _leftFrontFlange.BackMaterial = mat;
            _rightBackFlange.Material = mat;
            _rightBackFlange.BackMaterial = mat;
            _rightFrontFlange.Material = mat;
            _rightFrontFlange.BackMaterial = mat;
            _lastStyle = style;
        }

        float progress = Math.Clamp(state.TapeProgress, 0.0f, 1.0f);
        if (Math.Abs(progress - _lastProgress) > 0.002f)
        {
            double leftRadius = ComputeTapeRadius(1.0 - progress);
            double rightRadius = ComputeTapeRadius(progress);

            double leftScale = leftRadius / TapeMaxRadiusWorld;
            double rightScale = rightRadius / TapeMaxRadiusWorld;

            _leftTapeScale.ScaleX = leftScale;
            _leftTapeScale.ScaleY = leftScale;
            _rightTapeScale.ScaleX = rightScale;
            _rightTapeScale.ScaleY = rightScale;

            RebuildTapeRibbonGeometry(leftRadius, rightRadius);
            _lastProgress = progress;
        }
    }

    private void BuildTurntable(double logicalX, double logicalY, out AxisAngleRotation3D rotation)
    {
        double cx = ToWorldX(logicalX);
        double cy = ToWorldY(logicalY);
        SKPoint logicalCenter = new((float)logicalX, (float)logicalY);

        Material padMat = Astra110TextureFactory.CreateTurntableMaterial();
        // Darker anodized metal for the protruding turntable sleeve to contrast against the aluminum front plate.
        Material sleeveMetal = SkiaTextureHelper.CreateMetallicMaterial(122, 126, 132, 205, 210, 216, 72.0);
        Material rimChrome = SkiaTextureHelper.CreateMetallicMaterial(202, 206, 212, 255, 255, 255, 110.0);
        Material darkPlastic = SkiaTextureHelper.CreateSolidMaterial(26, 28, 30, 20.0, 42);

        rotation = new AxisAngleRotation3D(new Vector3D(0, 0, 1), 0.0);
        Model3DGroup tableGroup = new()
        {
            Transform = new RotateTransform3D(rotation, cx, cy, 0.0)
        };
        Group.Children.Add(tableGroup);

        GeometryModel3D rim = new(MeshBuilder3D.CreateCylinderZ(cx, cy, TurntableRadiusWorld, TurntableBaseZ, TurntableTopZ, 48), sleeveMetal);
        GeometryModel3D pad = new(MeshBuilder3D.CreateAnnulusDiskZ(cx, cy, 0.0, TurntableRadiusWorld * 0.985, TurntableTopZ + 0.004, 48), padMat);
        GeometryModel3D hubBase = new(MeshBuilder3D.CreateCylinderZ(cx, cy, 0.34, TurntableTopZ, TurntableTopZ + 0.14, 32), darkPlastic);

        tableGroup.Children.Add(rim);
        tableGroup.Children.Add(pad);
        tableGroup.Children.Add(hubBase);

        RegisterNestedMesh(rim, Deck3DHitZone.FrontInteractive, logicalCenter);
        RegisterNestedMesh(pad, Deck3DHitZone.FrontInteractive, logicalCenter);
        RegisterNestedMesh(hubBase, Deck3DHitZone.FrontInteractive, logicalCenter);

        // 3-prong spindle lock visible in empty mode and protruding through the reel hub.
        AddSpindleLock(tableGroup, cx, cy, logicalCenter, darkPlastic, rimChrome);
    }

    private void AddSpindleLock(Model3DGroup parent, double cx, double cy, SKPoint logicalCenter, Material darkPlastic, Material chrome)
    {
        GeometryModel3D shaft = new(MeshBuilder3D.CreateCylinderZ(cx, cy, 0.13, TurntableTopZ + 0.05, SpindleTopZ, 24), chrome);
        GeometryModel3D cap = new(MeshBuilder3D.CreateCylinderZ(cx, cy, 0.17, SpindleTopZ - 0.05, SpindleTopZ + 0.02, 24), darkPlastic);
        parent.Children.Add(shaft);
        parent.Children.Add(cap);
        RegisterNestedMesh(shaft, Deck3DHitZone.FrontInteractive, logicalCenter);
        RegisterNestedMesh(cap, Deck3DHitZone.FrontInteractive, logicalCenter);

        for (int i = 0; i < 3; i++)
        {
            double angleDeg = i * 120.0;
            GeometryModel3D prong = new(MeshBuilder3D.CreateBox(cx - 0.04, cx + 0.04, cy + 0.10, cy + 0.30, TurntableTopZ + 0.08, SpindleTopZ - 0.04), darkPlastic)
            {
                Transform = new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0, 0, 1), angleDeg), cx, cy, 0.0)
            };
            parent.Children.Add(prong);
            RegisterNestedMesh(prong, Deck3DHitZone.FrontInteractive, logicalCenter);
        }
    }

    private void BuildReels()
    {
        Material flangeMat = GetOrCreateFlangeMaterial(_lastStyle);
        Material tapeRollMat = Astra110TextureFactory.CreateTapeRollMaterial();
        Material tapeEdgeMat = SkiaTextureHelper.CreateSolidMaterial(46, 26, 16, 18.0, 32);

        _leftReelGroup = BuildSingleReel(LeftReelLogicalX, ReelLogicalY, flangeMat, tapeRollMat, tapeEdgeMat, out _leftReelRotation, out _leftTapeScale, out _leftBackFlange, out _leftFrontFlange);
        _rightReelGroup = BuildSingleReel(RightReelLogicalX, ReelLogicalY, flangeMat, tapeRollMat, tapeEdgeMat, out _rightReelRotation, out _rightTapeScale, out _rightBackFlange, out _rightFrontFlange);
    }

    private Model3DGroup BuildSingleReel(double logicalX, double logicalY, Material flangeMat, Material tapeRollMat, Material tapeEdgeMat, out AxisAngleRotation3D rotation, out ScaleTransform3D tapeScale, out GeometryModel3D backFlange, out GeometryModel3D frontFlange)
    {
        double cx = ToWorldX(logicalX);
        double cy = ToWorldY(logicalY);
        SKPoint logicalCenter = new((float)logicalX, (float)logicalY);

        rotation = new AxisAngleRotation3D(new Vector3D(0, 0, 1), 0.0);
        Model3DGroup reelGroup = new()
        {
            Transform = new RotateTransform3D(rotation, cx, cy, 0.0)
        };

        // Tape pancake between the two transparent flanges, scaled dynamically by progress.
        tapeScale = new ScaleTransform3D(1.0, 1.0, 1.0, cx, cy, 0.0);
        Model3DGroup tapePancakeGroup = new() { Transform = tapeScale };
        GeometryModel3D tapeSide = new(MeshBuilder3D.CreateCylinderZ(cx, cy, TapeMaxRadiusWorld, TapeMinZ, TapeMaxZ, 56, capFront: false, capBack: false), tapeEdgeMat);
        GeometryModel3D tapeFront = new(MeshBuilder3D.CreateAnnulusDiskZ(cx, cy, 0.56, TapeMaxRadiusWorld, TapeMaxZ, 56, faceFront: true), tapeRollMat);
        GeometryModel3D tapeBack = new(MeshBuilder3D.CreateAnnulusDiskZ(cx, cy, 0.56, TapeMaxRadiusWorld, TapeMinZ, 56, faceFront: false), tapeRollMat);
        tapePancakeGroup.Children.Add(tapeSide);
        tapePancakeGroup.Children.Add(tapeFront);
        tapePancakeGroup.Children.Add(tapeBack);
        reelGroup.Children.Add(tapePancakeGroup);

        // Transparent rear and front flanges rendered via shared ReelFlangeLibrary.
        MeshGeometry3D flangeDisk = MeshBuilder3D.CreateAnnulusDiskZ(cx, cy, 0.14, ReelRadiusWorld, BackFlangeZ, 64, faceFront: true);
        backFlange = new GeometryModel3D(flangeDisk, flangeMat) { BackMaterial = flangeMat };

        MeshGeometry3D frontDisk = MeshBuilder3D.CreateAnnulusDiskZ(cx, cy, 0.14, ReelRadiusWorld, FrontFlangeZ, 64, faceFront: true);
        frontFlange = new GeometryModel3D(frontDisk, flangeMat) { BackMaterial = flangeMat };

        reelGroup.Children.Add(backFlange);
        reelGroup.Children.Add(frontFlange);

        RegisterNestedMesh(tapeSide, Deck3DHitZone.FrontInteractive, logicalCenter);
        RegisterNestedMesh(tapeFront, Deck3DHitZone.FrontInteractive, logicalCenter);
        RegisterNestedMesh(backFlange, Deck3DHitZone.FrontInteractive, logicalCenter);
        RegisterNestedMesh(frontFlange, Deck3DHitZone.FrontInteractive, logicalCenter);

        return reelGroup;
    }

    private void BuildTapeRibbons()
    {
        Material tapeMat = SkiaTextureHelper.CreateSolidMaterial(48, 28, 16, 26.0, 48);
        _tapeGroup = new Model3DGroup();
        _leftTapeRibbon = new GeometryModel3D(new MeshGeometry3D(), tapeMat) { BackMaterial = tapeMat };
        _rightTapeRibbon = new GeometryModel3D(new MeshGeometry3D(), tapeMat) { BackMaterial = tapeMat };
        _tapeGroup.Children.Add(_leftTapeRibbon);
        _tapeGroup.Children.Add(_rightTapeRibbon);
    }

    private void RebuildTapeRibbonGeometry(double leftRadius, double rightRadius)
    {
        double leftCx = ToWorldX(LeftReelLogicalX);
        double rightCx = ToWorldX(RightReelLogicalX);
        double reelCy = ToWorldY(ReelLogicalY);

        double rollerCx = ToWorldX(Astra110HeadBlockPart.TensionRollerLogicalX);
        double rollerCy = ToWorldY(Astra110HeadBlockPart.TensionRollerLogicalY);
        double rollerR = ToWorldSize(Astra110HeadBlockPart.TensionRollerLogicalRadius);

        double leftGuideX = ToWorldX(LeftGuideLogicalX);
        double leftGuideY = ToWorldY(LeftGuideLogicalY);
        double rightGuideX = ToWorldX(RightGuideLogicalX);
        double rightGuideY = ToWorldY(RightGuideLogicalY);

        // Left branch: reel left tangent -> under left tension roller -> head-block left entry slot.
        Point leftTangent = ComputeLowerLeftTangent(leftCx, reelCy, leftRadius, rollerCx - rollerR, rollerCy);
        Point rollerBottom = new(rollerCx - rollerR * 0.25, rollerCy - rollerR);
        Point leftEntry = new(leftGuideX, leftGuideY);

        _leftTapeRibbon.Geometry = MeshBuilder3D.CreateTapeRibbon([leftTangent, new Point(rollerCx - rollerR, rollerCy), rollerBottom, leftEntry], TapeMinZ, TapeMaxZ);

        // Right branch: head-block right exit slot -> right take-up reel lower-right tangent.
        Point rightExit = new(rightGuideX, rightGuideY);
        Point rightTangent = ComputeLowerRightTangent(rightCx, reelCy, rightRadius, rightGuideX, rightGuideY);

        _rightTapeRibbon.Geometry = MeshBuilder3D.CreateTapeRibbon([rightExit, rightTangent], TapeMinZ, TapeMaxZ);
    }

    private void SetReelsVisible(bool visible)
    {
        if (visible == _reelsAttached)
        {
            return;
        }

        if (visible)
        {
            Group.Children.Add(_tapeGroup);
            Group.Children.Add(_leftReelGroup);
            Group.Children.Add(_rightReelGroup);
        }
        else
        {
            Group.Children.Remove(_leftReelGroup);
            Group.Children.Remove(_rightReelGroup);
            Group.Children.Remove(_tapeGroup);
        }

        _reelsAttached = visible;
    }

    private Material GetOrCreateFlangeMaterial(ReelStyle style)
    {
        if (!_flangeMaterials.TryGetValue(style, out Material? material))
        {
            material = Astra110TextureFactory.CreateReelFlangeMaterial(style);
            _flangeMaterials[style] = material;
        }

        return material;
    }

    private static double ComputeTapeRadius(double fillFraction)
    {
        double clamped = Math.Clamp(fillFraction, 0.0, 1.0);
        double minSq = TapeMinRadiusWorld * TapeMinRadiusWorld;
        double maxSq = TapeMaxRadiusWorld * TapeMaxRadiusWorld;
        return Math.Sqrt(minSq + clamped * (maxSq - minSq));
    }

    private static Point ComputeLowerLeftTangent(double cx, double cy, double r, double targetX, double targetY)
    {
        double dx = targetX - cx;
        double dy = targetY - cy;
        double dist = Math.Sqrt(dx * dx + dy * dy);
        if (dist <= r + 1e-4)
        {
            return new Point(cx - r, cy);
        }

        double baseAngle = Math.Atan2(dy, dx);
        double offset = Math.Acos(r / dist);
        double angle = baseAngle - offset;
        return new Point(cx + Math.Cos(angle) * r, cy + Math.Sin(angle) * r);
    }

    private static Point ComputeLowerRightTangent(double cx, double cy, double r, double targetX, double targetY)
    {
        double dx = targetX - cx;
        double dy = targetY - cy;
        double dist = Math.Sqrt(dx * dx + dy * dy);
        if (dist <= r + 1e-4)
        {
            return new Point(cx + r, cy);
        }

        double baseAngle = Math.Atan2(dy, dx);
        double offset = Math.Acos(r / dist);
        double angle = baseAngle + offset;
        return new Point(cx + Math.Cos(angle) * r, cy + Math.Sin(angle) * r);
    }
}