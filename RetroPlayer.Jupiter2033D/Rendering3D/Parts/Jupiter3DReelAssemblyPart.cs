using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using RetroPlayer.Elements.Models;
using RetroPlayer.Jupiter2033D.Decks;
using RetroPlayer.Jupiter2033D.Rendering3D.Abstractions;
using RetroPlayer.Jupiter2033D.Rendering3D.Core;
using RetroPlayer.Jupiter2033D.Rendering3D.Textures;
using SkiaSharp;

namespace RetroPlayer.Jupiter2033D.Rendering3D.Parts;

/// <summary>
/// Builds and animates both 3D turntable assemblies, dual translucent reel flanges across all 7 styles, dynamic tape packs, spindle locks, and 3D tape ribbons.
/// </summary>
public sealed class Jupiter3DReelAssemblyPart : Deck3DPartBase
{
    private readonly Jupiter3DFrontDeckDefinition _deck;
    private readonly Dictionary<ReelStyle, Material> _flangeMaterialCache = new();

    private readonly SpoolRig _leftRig;
    private readonly SpoolRig _rightRig;

    private readonly MeshGeometry3D _leftRibbonMesh;
    private readonly MeshGeometry3D _rightRibbonMesh;
    private readonly ScaleTransform3D _ribbonVisibilityScale = new(0.0, 0.0, 0.0);

    private ReelStyle? _appliedStyle;

    public Jupiter3DReelAssemblyPart(Jupiter3DFrontDeckDefinition deck)
    {
        _deck = deck;

        Material turntableMat = CreateTurntableMatMaterial();
        Material chromeMat = SkiaTextureHelper.CreateSolidMaterial(Color.FromRgb(212, 216, 224), isGlossy: true, specularPower: 76.0, specularAlpha: 165);
        Material collarMat = SkiaTextureHelper.CreateSolidMaterial(Color.FromRgb(30, 32, 36), isGlossy: false);
        Material tapePackMat = CreateTapePackMaterial();
        Material tapeEdgeMat = SkiaTextureHelper.CreateSolidMaterial(Color.FromRgb(54, 32, 18), isGlossy: true, specularPower: 22.0, specularAlpha: 32);
        Material tapeRibbonMat = SkiaTextureHelper.CreateSolidMaterial(Color.FromRgb(86, 50, 30), isGlossy: true, specularPower: 28.0, specularAlpha: 45);
        Material initialFlangeMat = GetOrCreateFlangeMaterial(deck.ReelState.CurrentStyle);

        _leftRig = BuildSpoolRig(deck.LeftReel, turntableMat, chromeMat, collarMat, tapePackMat, tapeEdgeMat, initialFlangeMat);
        _rightRig = BuildSpoolRig(deck.RightReel, turntableMat, chromeMat, collarMat, tapePackMat, tapeEdgeMat, initialFlangeMat);
        _appliedStyle = deck.ReelState.CurrentStyle;

        // 3D magnetic tape ribbons running from each spool tangent into the sides of the head block slit
        _leftRibbonMesh = MeshBuilder3D.CreateTapeRibbonMesh(ToWorldX(200.0), ToWorldY(450.0), ToWorldX(396.0), ToWorldY(692.0), FrontFaceZ + 0.14, FrontFaceZ + 0.28);
        _rightRibbonMesh = MeshBuilder3D.CreateTapeRibbonMesh(ToWorldX(920.0), ToWorldY(450.0), ToWorldX(724.0), ToWorldY(692.0), FrontFaceZ + 0.14, FrontFaceZ + 0.28);

        Model3DGroup ribbonGroup = new() { Transform = _ribbonVisibilityScale };
        GeometryModel3D leftRibbonModel = new(_leftRibbonMesh, tapeRibbonMat) { BackMaterial = tapeRibbonMat };
        GeometryModel3D rightRibbonModel = new(_rightRibbonMesh, tapeRibbonMat) { BackMaterial = tapeRibbonMat };
        ribbonGroup.Children.Add(leftRibbonModel);
        ribbonGroup.Children.Add(rightRibbonModel);
        Group.Children.Add(ribbonGroup);
    }

    /// <summary>
    /// Updates spool rotation angles, mounted visibility, active reel flange style, tape pack radii, and 3D tape ribbon endpoints.
    /// </summary>
    public override void Update(DeckRenderState state)
    {
        ReelStyle activeStyle = _deck.ReelState.CurrentStyle;
        if (_appliedStyle != activeStyle)
        {
            Material nextFlangeMat = GetOrCreateFlangeMaterial(activeStyle);
            _leftRig.ApplyFlangeMaterial(nextFlangeMat);
            _rightRig.ApplyFlangeMaterial(nextFlangeMat);
            _appliedStyle = activeStyle;
        }

        double spoolVisibility = state.HasTrack ? 1.0 : 0.0;
        double idleLockVisibility = state.HasTrack ? 0.0 : 1.0;

        _leftRig.MountedScale.ScaleX = spoolVisibility;
        _leftRig.MountedScale.ScaleY = spoolVisibility;
        _leftRig.MountedScale.ScaleZ = spoolVisibility;
        _leftRig.IdleLockScale.ScaleX = idleLockVisibility;
        _leftRig.IdleLockScale.ScaleY = idleLockVisibility;
        _leftRig.IdleLockScale.ScaleZ = idleLockVisibility;

        _rightRig.MountedScale.ScaleX = spoolVisibility;
        _rightRig.MountedScale.ScaleY = spoolVisibility;
        _rightRig.MountedScale.ScaleZ = spoolVisibility;
        _rightRig.IdleLockScale.ScaleX = idleLockVisibility;
        _rightRig.IdleLockScale.ScaleY = idleLockVisibility;
        _rightRig.IdleLockScale.ScaleZ = idleLockVisibility;

        _ribbonVisibilityScale.ScaleX = spoolVisibility;
        _ribbonVisibilityScale.ScaleY = spoolVisibility;
        _ribbonVisibilityScale.ScaleZ = spoolVisibility;

        float leftAngle = state.ReelAngle;
        float rightAngle = state.ReelAngle + 55.0f;
        _leftRig.SpinRotation.Angle = -leftAngle;
        _rightRig.SpinRotation.Angle = -rightAngle;

        if (!state.HasTrack)
        {
            return;
        }

        float progress = Math.Clamp(state.TapeProgress, 0.0f, 1.0f);
        UpdateTapePackAndRibbon(_leftRig, _leftRibbonMesh, isTakeUp: false, progress);
        UpdateTapePackAndRibbon(_rightRig, _rightRibbonMesh, isTakeUp: true, progress);
    }

    private void UpdateTapePackAndRibbon(SpoolRig rig, MeshGeometry3D ribbonMesh, bool isTakeUp, float progress)
    {
        float fillRatio = isTakeUp ? (0.36f + progress * 0.52f) : (0.88f - progress * 0.52f);
        double tapeRadiusWorld = rig.ReelRadiusWorld * fillRatio;

        rig.TapePackScale.ScaleX = tapeRadiusWorld;
        rig.TapePackScale.ScaleY = tapeRadiusWorld;

        double sideSign = isTakeUp ? 1.0 : -1.0;
        double exitWorldX = rig.CenterX + sideSign * tapeRadiusWorld * 0.72;
        double exitWorldY = rig.CenterY - tapeRadiusWorld * 0.69;

        MeshBuilder3D.UpdateTapeRibbonMesh(ribbonMesh, exitWorldX, exitWorldY, rig.GuideX, rig.GuideY, FrontFaceZ + 0.14, FrontFaceZ + 0.28);
    }

    private SpoolRig BuildSpoolRig(Jupiter3DReelSlotElement reelElement, Material turntableMat, Material chromeMat, Material collarMat, Material tapePackMat, Material tapeEdgeMat, Material flangeMat)
    {
        double cx = ToWorldX(reelElement.Bounds.MidX);
        double cy = ToWorldY(reelElement.Bounds.MidY);
        double reelRadius = ToWorldSize(Math.Min(reelElement.Bounds.Width, reelElement.Bounds.Height) * 0.5);
        double turntableRadius = ToWorldSize(Math.Min(reelElement.TurntableRadius, reelElement.Bounds.Width * 0.5 * reelElement.TurntableScaleRatio));
        double hubRadius = reelRadius * 0.26;
        double guideX = ToWorldX(reelElement.TapeGuidePoint.X);
        double guideY = ToWorldY(reelElement.TapeGuidePoint.Y);
        SKPoint hitCenter = new(reelElement.Bounds.MidX, reelElement.Bounds.MidY);

        // 1. Protruding ribbed turntable platter
        GeometryModel3D turntableModel = AddMesh(MeshBuilder3D.CreateCylinderZ(cx, cy, FrontFaceZ, FrontFaceZ + 0.09, turntableRadius, turntableRadius, segments: 48), turntableMat, Deck3DHitZone.FrontInteractive, fixedLogicalPoint: hitCenter);

        // 2. Idle 3-prong spindle lock (visible when no track is loaded)
        ScaleTransform3D idleLockScale = new(1.0, 1.0, 1.0, cx, cy, FrontFaceZ + 0.09);
        Model3DGroup idleGroup = new() { Transform = idleLockScale };
        BuildSpindleLockGeometry(idleGroup, cx, cy, FrontFaceZ + 0.09, turntableRadius * 0.28, chromeMat, collarMat, hitCenter);
        Group.Children.Add(idleGroup);

        // 3. Mounted reel assembly (scales 0->1 when track is loaded, spins around Z)
        ScaleTransform3D mountedScale = new(0.0, 0.0, 0.0, cx, cy, FrontFaceZ + 0.20);
        AxisAngleRotation3D spinRotation = new(new Vector3D(0.0, 0.0, 1.0), 0.0);
        Transform3DGroup mountedTransform = new();
        mountedTransform.Children.Add(new RotateTransform3D(spinRotation, cx, cy, FrontFaceZ + 0.20));
        mountedTransform.Children.Add(mountedScale);

        Model3DGroup mountedGroup = new() { Transform = mountedTransform };

        // Wound magnetic tape pack cylinder (solid side wall + front/back textured discs scaled dynamically by TapeProgress)
        ScaleTransform3D tapePackScale = new(reelRadius * 0.6, reelRadius * 0.6, 1.0, cx, cy, FrontFaceZ + 0.21);
        Model3DGroup tapePackGroup = new() { Transform = tapePackScale };
        GeometryModel3D tapeSide = new(MeshBuilder3D.CreateCylinderZ(cx, cy, FrontFaceZ + 0.13, FrontFaceZ + 0.29, 1.0, 1.0, segments: 48, capBack: false, capFront: false), tapeEdgeMat);
        GeometryModel3D tapeFront = new(MeshBuilder3D.CreateAnnulusDiscZ(cx, cy, FrontFaceZ + 0.29, 0.24, 1.0, segments: 48), tapePackMat);
        GeometryModel3D tapeBack = new(MeshBuilder3D.CreateAnnulusDiscZ(cx, cy, FrontFaceZ + 0.13, 0.24, 1.0, segments: 48), tapePackMat) { BackMaterial = tapePackMat };
        tapePackGroup.Children.Add(tapeSide);
        tapePackGroup.Children.Add(tapeFront);
        tapePackGroup.Children.Add(tapeBack);
        RegisterNestedMesh(tapeSide, Deck3DHitZone.FrontInteractive, fixedLogicalPoint: hitCenter);
        RegisterNestedMesh(tapeFront, Deck3DHitZone.FrontInteractive, fixedLogicalPoint: hitCenter);
        RegisterNestedMesh(tapeBack, Deck3DHitZone.FrontInteractive, fixedLogicalPoint: hitCenter);
        mountedGroup.Children.Add(tapePackGroup);

        // Dual translucent reel flanges (back disc at Z+0.12, front disc at Z+0.31) rendered before spindle lock
        GeometryModel3D backFlange = new(MeshBuilder3D.CreateFlatDiscZ(cx, cy, FrontFaceZ + 0.12, reelRadius, segments: 64), flangeMat) { BackMaterial = flangeMat };
        GeometryModel3D frontFlange = new(MeshBuilder3D.CreateFlatDiscZ(cx, cy, FrontFaceZ + 0.31, reelRadius, segments: 64), flangeMat) { BackMaterial = flangeMat };
        RegisterNestedMesh(backFlange, Deck3DHitZone.FrontInteractive, fixedLogicalPoint: hitCenter);
        RegisterNestedMesh(frontFlange, Deck3DHitZone.FrontInteractive, fixedLogicalPoint: hitCenter);
        mountedGroup.Children.Add(backFlange);
        mountedGroup.Children.Add(frontFlange);

        // Protruding 3-prong chrome spindle lock on top of the front flange
        BuildSpindleLockGeometry(mountedGroup, cx, cy, FrontFaceZ + 0.31, hubRadius * 0.48, chromeMat, collarMat, hitCenter);

        Group.Children.Add(mountedGroup);

        return new SpoolRig(cx, cy, guideX, guideY, reelRadius, turntableModel, idleLockScale, mountedScale, spinRotation, tapePackScale, backFlange, frontFlange);
    }

    private void BuildSpindleLockGeometry(Model3DGroup parent, double cx, double cy, double zBase, double lockRadius, Material chromeMat, Material collarMat, SKPoint hitCenter)
    {
        GeometryModel3D collar = new(MeshBuilder3D.CreateCylinderZ(cx, cy, zBase, zBase + 0.10, lockRadius * 0.85, lockRadius * 0.78, segments: 24), collarMat);
        RegisterNestedMesh(collar, Deck3DHitZone.FrontInteractive, fixedLogicalPoint: hitCenter);
        parent.Children.Add(collar);

        for (int i = 0; i < 3; i++)
        {
            double angle = i * (2.0 * Math.PI / 3.0);
            Model3DGroup prongGroup = new() { Transform = new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0.0, 0.0, 1.0), angle * (180.0 / Math.PI)), cx, cy, zBase) };
            GeometryModel3D prong = new(MeshBuilder3D.CreateBox(cx, cx + lockRadius * 0.96, cy - 0.028, cy + 0.028, zBase + 0.02, zBase + 0.13), chromeMat);
            RegisterNestedMesh(prong, Deck3DHitZone.FrontInteractive, fixedLogicalPoint: hitCenter);
            prongGroup.Children.Add(prong);
            parent.Children.Add(prongGroup);
        }

        GeometryModel3D centerPin = new(MeshBuilder3D.CreateCylinderZ(cx, cy, zBase + 0.08, zBase + 0.17, lockRadius * 0.28, lockRadius * 0.24, segments: 18), collarMat);
        RegisterNestedMesh(centerPin, Deck3DHitZone.FrontInteractive, fixedLogicalPoint: hitCenter);
        parent.Children.Add(centerPin);
    }

    private Material GetOrCreateFlangeMaterial(ReelStyle style)
    {
        if (_flangeMaterialCache.TryGetValue(style, out Material? cached))
        {
            return cached;
        }

        BitmapSource bitmap = Jupiter3DTextureFactory.CreateReelFlangeBitmap(style);
        Material material = SkiaTextureHelper.CreateMaterialFromBitmap(bitmap, isGlossy: true, specularPower: 70.0, specularAlpha: 85);
        _flangeMaterialCache[style] = material;
        return material;
    }

    private static Material CreateTurntableMatMaterial()
    {
        return SkiaTextureHelper.CreateTexturedMaterial(256, 256, (canvas, w, h) =>
        {
            float cx = w * 0.5f;
            float cy = h * 0.5f;
            float r = w * 0.49f;

            using (SKShader matShader = SKShader.CreateRadialGradient(new SKPoint(cx - r * 0.22f, cy - r * 0.22f), r * 1.15f, new[] { new SKColor(68, 72, 78), new SKColor(28, 30, 34), new SKColor(16, 17, 20) }, new[] { 0.0f, 0.55f, 1.0f }, SKShaderTileMode.Clamp))
            using (SKPaint matPaint = new() { Shader = matShader, IsAntialias = true })
            {
                canvas.DrawCircle(cx, cy, r, matPaint);
            }

            using (SKPaint groovePaint = new() { Color = new SKColor(12, 13, 16, 160), Style = SKPaintStyle.Stroke, StrokeWidth = 2.0f, IsAntialias = true })
            {
                for (float gr = r * 0.46f; gr <= r * 0.92f; gr += 10.0f)
                {
                    canvas.DrawCircle(cx, cy, gr, groovePaint);
                }
            }

            float chromeR = r * 0.36f;
            using (SKPaint bossPaint = new() { Color = new SKColor(32, 34, 38), IsAntialias = true })
            {
                canvas.DrawCircle(cx, cy, chromeR, bossPaint);
            }

            using SKPaint chromeRing = new() { Color = new SKColor(216, 220, 226), Style = SKPaintStyle.Stroke, StrokeWidth = 5.0f, IsAntialias = true };
            canvas.DrawCircle(cx, cy, chromeR, chromeRing);
        }, isGlossy: true, specularPower: 42.0, specularAlpha: 65);
    }

    private static Material CreateTapePackMaterial()
    {
        return SkiaTextureHelper.CreateTexturedMaterial(256, 256, (canvas, w, h) =>
        {
            float cx = w * 0.5f;
            float cy = h * 0.5f;
            float r = w * 0.50f;

            using (SKPaint basePaint = new() { Color = new SKColor(64, 40, 24), IsAntialias = true })
            {
                canvas.DrawCircle(cx, cy, r, basePaint);
            }

            using SKPaint ringPaint = new() { Color = new SKColor(92, 62, 38, 95), Style = SKPaintStyle.Stroke, StrokeWidth = 2.0f, IsAntialias = true };
            for (float rr = r * 0.28f; rr < r - 4.0f; rr += 10.0f)
            {
                canvas.DrawCircle(cx, cy, rr, ringPaint);
            }
        }, isGlossy: true, specularPower: 36.0, specularAlpha: 45);
    }

    private sealed class SpoolRig
    {
        public double CenterX { get; }
        public double CenterY { get; }
        public double GuideX { get; }
        public double GuideY { get; }
        public double ReelRadiusWorld { get; }
        public GeometryModel3D TurntableModel { get; }
        public ScaleTransform3D IdleLockScale { get; }
        public ScaleTransform3D MountedScale { get; }
        public AxisAngleRotation3D SpinRotation { get; }
        public ScaleTransform3D TapePackScale { get; }
        public GeometryModel3D BackFlange { get; }
        public GeometryModel3D FrontFlange { get; }

        public SpoolRig(double cx, double cy, double guideX, double guideY, double reelRadiusWorld, GeometryModel3D turntableModel, ScaleTransform3D idleLockScale, ScaleTransform3D mountedScale, AxisAngleRotation3D spinRotation, ScaleTransform3D tapePackScale, GeometryModel3D backFlange, GeometryModel3D frontFlange)
        {
            CenterX = cx;
            CenterY = cy;
            GuideX = guideX;
            GuideY = guideY;
            ReelRadiusWorld = reelRadiusWorld;
            TurntableModel = turntableModel;
            IdleLockScale = idleLockScale;
            MountedScale = mountedScale;
            SpinRotation = spinRotation;
            TapePackScale = tapePackScale;
            BackFlange = backFlange;
            FrontFlange = frontFlange;
        }

        public void ApplyFlangeMaterial(Material material)
        {
            BackFlange.Material = material;
            BackFlange.BackMaterial = material;
            FrontFlange.Material = material;
            FrontFlange.BackMaterial = material;
        }
    }
}