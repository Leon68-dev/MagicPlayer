using System.Windows.Media;
using System.Windows.Media.Media3D;
using RetroPlayer.Elements.Models;
using RetroPlayer.Jupiter203_3D.Decks;
using RetroPlayer.Jupiter203_3D.Rendering3D.Abstractions;
using RetroPlayer.Jupiter203_3D.Rendering3D.Core;
using RetroPlayer.Jupiter203_3D.Rendering3D.Textures;
using SkiaSharp;

namespace RetroPlayer.Jupiter203_3D.Rendering3D.Parts;

/// <summary>
/// Builds and animates all 3D front-panel controls: 6 fluted knobs, mode dial, transport lever, 7 silver pin buttons, Record key, and ТФ cap.
/// </summary>
public sealed class Jupiter3DControlsPart : Deck3DPartBase
{
    private readonly List<KnobRig> _knobRigs = new();
    private readonly List<PushButtonRig> _buttonRigs = new();
    private readonly SelectorRig _modeDialRig;
    private readonly SelectorRig _transportRig;

    public Jupiter3DControlsPart(Jupiter3DFrontDeckDefinition deck)
    {
        Material darkKnobSkirtMat = SkiaTextureHelper.CreateSolidMaterial(Color.FromRgb(22, 23, 26), isGlossy: true, specularPower: 32.0, specularAlpha: 55);
        Material knobCapMat = Jupiter3DTextureFactory.CreateKnobFrontCapMaterial();
        Material chromeMat = SkiaTextureHelper.CreateSolidMaterial(Color.FromRgb(216, 220, 226), isGlossy: true, specularPower: 76.0, specularAlpha: 165);
        Material dialBodyMat = SkiaTextureHelper.CreateSolidMaterial(Color.FromRgb(28, 30, 34), isGlossy: true, specularPower: 36.0, specularAlpha: 50);
        Material leverMat = SkiaTextureHelper.CreateSolidMaterial(Color.FromRgb(34, 36, 40), isGlossy: true, specularPower: 42.0, specularAlpha: 65);
        Material whiteIndexMat = SkiaTextureHelper.CreateSolidMaterial(Color.FromRgb(238, 240, 244), isGlossy: false);
        Material plungerWhiteMat = SkiaTextureHelper.CreateSolidMaterial(Color.FromRgb(234, 236, 240), isGlossy: true, specularPower: 40.0, specularAlpha: 70);
        Material dimpleDarkMat = SkiaTextureHelper.CreateSolidMaterial(Color.FromRgb(42, 44, 48), isGlossy: false);
        Material recordSideMat = SkiaTextureHelper.CreateSolidMaterial(Color.FromRgb(28, 30, 34), isGlossy: false);
        Material recordFaceMat = Jupiter3DTextureFactory.CreateRecordKeyMaterial();
        Material rubberCapMat = SkiaTextureHelper.CreateSolidMaterial(Color.FromRgb(24, 25, 28), isGlossy: false);

        foreach (Jupiter3DKnobElement knob in deck.Knobs)
        {
            _knobRigs.Add(BuildKnobRig(knob, darkKnobSkirtMat, knobCapMat));
        }

        _modeDialRig = BuildSelectorRig(deck.ModeDial, chromeMat, dialBodyMat, leverMat, whiteIndexMat, isTransportLever: false);
        _transportRig = BuildSelectorRig(deck.TransportSwitch, chromeMat, dialBodyMat, leverMat, whiteIndexMat, isTransportLever: true);

        foreach (Jupiter3DPushButtonElement button in deck.PushButtons)
        {
            _buttonRigs.Add(BuildPushButtonRig(button, chromeMat, plungerWhiteMat, dimpleDarkMat, recordSideMat, recordFaceMat));
        }

        // Protruding black rubber cap mounted flush on the slanted lower ТФ headphone socket
        double tfX = ToWorldX(132.0);
        double tfY = ToWorldY(1044.0);
        Model3DGroup tfGroup = new() { Transform = CreatePanelMountTransform(tfX, tfY) };
        GeometryModel3D tfMesh = new(MeshBuilder3D.CreateCylinderZ(tfX, tfY, FrontFaceZ, FrontFaceZ + 0.14, 0.20, 0.19, segments: 28), rubberCapMat);
        tfGroup.Children.Add(tfMesh);
        Group.Children.Add(tfGroup);
        RegisterNestedMesh(tfMesh, Deck3DHitZone.Body);
    }

    /// <summary>
    /// Updates 3D rotary angles and plunger depths for all knobs, switches, and push buttons.
    /// </summary>
    public override void Update(DeckRenderState state)
    {
        foreach (KnobRig rig in _knobRigs)
        {
            float value = rig.Element.GetDisplayValue(state);
            rig.Rotation.Angle = (0.5 - value) * 270.0;
        }

        _modeDialRig.Rotation.Angle = -_modeDialRig.Element.GetAngleDegrees(state);
        _transportRig.Rotation.Angle = -_transportRig.Element.GetAngleDegrees(state);
        _transportRig.PlungeTranslation.OffsetZ = _transportRig.Element.IsPushedIn(state) ? -0.08 : 0.0;

        foreach (PushButtonRig rig in _buttonRigs)
        {
            float depth = rig.Element.GetNormalizedDepth(state);
            rig.PlungeTranslation.OffsetZ = -depth * 0.10;
        }
    }

    private KnobRig BuildKnobRig(Jupiter3DKnobElement knob, Material skirtMat, Material capMat)
    {
        double cx = ToWorldX(knob.Bounds.MidX);
        double cy = ToWorldY(knob.Bounds.MidY);
        double outerRadius = ToWorldSize(Math.Min(knob.Bounds.Width, knob.Bounds.Height) * 0.5);
        double knobRadius = knob.ShowScale ? outerRadius * 0.52 : outerRadius * 0.82;
        SKPoint hitCenter = new(knob.Bounds.MidX, knob.Bounds.MidY);

        AxisAngleRotation3D rotation = new(new Vector3D(0.0, 0.0, 1.0), 0.0);
        Transform3DGroup knobTransform = new();
        knobTransform.Children.Add(new RotateTransform3D(rotation, cx, cy, FrontFaceZ));
        knobTransform.Children.Add(CreatePanelMountTransform(cx, cy));

        Model3DGroup knobGroup = new() { Transform = knobTransform };

        GeometryModel3D skirt = new(MeshBuilder3D.CreateFlutedKnobSkirtZ(cx, cy, FrontFaceZ, FrontFaceZ + 0.34, knobRadius * 1.02, knobRadius * 0.84, flutes: 20, fluteDepth: 0.022), skirtMat);
        GeometryModel3D cap = new(MeshBuilder3D.CreateCylinderZ(cx, cy, FrontFaceZ + 0.33, FrontFaceZ + 0.38, knobRadius * 0.84, knobRadius * 0.80, segments: 36), capMat);

        knobGroup.Children.Add(skirt);
        knobGroup.Children.Add(cap);
        Group.Children.Add(knobGroup);

        RegisterNestedMesh(skirt, Deck3DHitZone.FrontInteractive, fixedLogicalPoint: hitCenter);
        RegisterNestedMesh(cap, Deck3DHitZone.FrontInteractive, fixedLogicalPoint: hitCenter);

        return new KnobRig(knob, rotation);
    }

    private SelectorRig BuildSelectorRig(Jupiter3DSelectorSwitchElement selector, Material chromeMat, Material bodyMat, Material leverMat, Material whiteIndexMat, bool isTransportLever)
    {
        SKPoint centerLogical = selector.GetDialCenter();
        double cx = ToWorldX(centerLogical.X);
        double cy = ToWorldY(centerLogical.Y);
        double radius = ToWorldSize(selector.GetDialRadius());

        // Fixed chrome bezel ring and inner dark drum
        AddMesh(MeshBuilder3D.CreateCylinderZ(cx, cy, FrontFaceZ, FrontFaceZ + 0.14, radius, radius * 0.96, segments: 44, capFront: false), chromeMat, Deck3DHitZone.FrontInteractive, localPointToLogical: p => new SKPoint(ToLogicalX(p.X), ToLogicalY(p.Y)));
        AddMesh(MeshBuilder3D.CreateAnnulusDiscZ(cx, cy, FrontFaceZ + 0.14, radius * 0.85, radius * 0.96, segments: 44), chromeMat, Deck3DHitZone.FrontInteractive, localPointToLogical: p => new SKPoint(ToLogicalX(p.X), ToLogicalY(p.Y)));
        AddMesh(MeshBuilder3D.CreateCylinderZ(cx, cy, FrontFaceZ + 0.02, FrontFaceZ + 0.22, radius * 0.86, radius * 0.84, segments: 40), bodyMat, Deck3DHitZone.FrontInteractive, localPointToLogical: p => new SKPoint(ToLogicalX(p.X), ToLogicalY(p.Y)));

        // Rotating bar / transport lever arm
        AxisAngleRotation3D rotation = new(new Vector3D(0.0, 0.0, 1.0), 0.0);
        TranslateTransform3D plunge = new(0.0, 0.0, 0.0);
        RotateTransform3D rotateTransform = new(rotation, cx, cy, FrontFaceZ + 0.22);

        Transform3DGroup leverTransform = new();
        leverTransform.Children.Add(rotateTransform);
        leverTransform.Children.Add(plunge);

        Model3DGroup leverGroup = new() { Transform = leverTransform };

        double halfBarW = radius * (isTransportLever ? 0.17 : 0.19);
        double topLen = radius * (isTransportLever ? 0.84 : 0.94);
        double botLen = radius * (isTransportLever ? 1.38 : 0.88);
        double leverFrontZ = FrontFaceZ + (isTransportLever ? 0.56 : 0.48);

        GeometryModel3D bar = new(MeshBuilder3D.CreateBeveledPlate(cx - halfBarW, cx + halfBarW, cy - botLen, cy + topLen, FrontFaceZ + 0.20, leverFrontZ, bevelInset: 0.03), leverMat);
        GeometryModel3D indexTick = new(MeshBuilder3D.CreateBox(cx - 0.018, cx + 0.018, cy + topLen - 0.18, cy + topLen - 0.04, leverFrontZ - 0.01, leverFrontZ + 0.015), whiteIndexMat);

        leverGroup.Children.Add(bar);
        leverGroup.Children.Add(indexTick);
        Group.Children.Add(leverGroup);

        SKPoint MapLeverHit(Point3D localPt)
        {
            Point3D rotated = rotateTransform.Transform(localPt);
            return new SKPoint(ToLogicalX(rotated.X), ToLogicalY(rotated.Y));
        }

        RegisterNestedMesh(bar, Deck3DHitZone.FrontInteractive, localPointToLogical: MapLeverHit);
        RegisterNestedMesh(indexTick, Deck3DHitZone.FrontInteractive, localPointToLogical: MapLeverHit);

        return new SelectorRig(selector, rotation, plunge);
    }

    private PushButtonRig BuildPushButtonRig(Jupiter3DPushButtonElement button, Material chromeMat, Material plungerWhiteMat, Material dimpleDarkMat, Material recordSideMat, Material recordFaceMat)
    {
        TranslateTransform3D plunge = new(0.0, 0.0, 0.0);
        Model3DGroup movingGroup = new() { Transform = plunge };
        SKPoint hitCenter = new(button.Bounds.MidX, button.Bounds.MidY);
        double cx = ToWorldX(button.Bounds.MidX);
        double cy = ToWorldY(button.Bounds.MidY);

        Model3DGroup mountGroup = new() { Transform = CreatePanelMountTransform(cx, cy) };

        if (button.ButtonStyle == Jupiter3DButtonStyle.RecordKey)
        {
            double minX = ToWorldX(button.Bounds.Left);
            double maxX = ToWorldX(button.Bounds.Right);
            double minY = ToWorldY(button.Bounds.Bottom);
            double maxY = ToWorldY(button.Bounds.Top);
            const double keyFrontZ = FrontFaceZ + 0.22;

            GeometryModel3D sides = new(MeshBuilder3D.CreateBeveledPlate(minX, maxX, minY, maxY, FrontFaceZ, keyFrontZ, bevelInset: 0.02, includeFrontFace: false), recordSideMat);
            GeometryModel3D face = new(MeshBuilder3D.CreateTexturedQuad(new Point3D(minX + 0.02, minY + 0.02, keyFrontZ), new Point3D(maxX - 0.02, minY + 0.02, keyFrontZ), new Point3D(maxX - 0.02, maxY - 0.02, keyFrontZ), new Point3D(minX + 0.02, maxY - 0.02, keyFrontZ)), recordFaceMat);

            movingGroup.Children.Add(sides);
            movingGroup.Children.Add(face);
            mountGroup.Children.Add(movingGroup);
            Group.Children.Add(mountGroup);

            RegisterNestedMesh(sides, Deck3DHitZone.FrontInteractive, fixedLogicalPoint: hitCenter);
            RegisterNestedMesh(face, Deck3DHitZone.FrontInteractive, fixedLogicalPoint: hitCenter);
            return new PushButtonRig(button, plunge);
        }

        double r = ToWorldSize(Math.Min(button.Bounds.Width, button.Bounds.Height) * 0.5);
        double plungerRadius = r * 0.88;

        // Flush chrome rim seated at panel depth so the button body has one uniform diameter
        GeometryModel3D rim = new(MeshBuilder3D.CreateAnnulusDiscZ(cx, cy, FrontFaceZ + 0.015, plungerRadius, r + 0.016, segments: 24), chromeMat);
        mountGroup.Children.Add(rim);
        RegisterNestedMesh(rim, Deck3DHitZone.FrontInteractive, fixedLogicalPoint: hitCenter);

        // Straight uniform-diameter cylindrical button plunger with center pinhole dimple
        GeometryModel3D plunger = new(MeshBuilder3D.CreateCylinderZ(cx, cy, FrontFaceZ, FrontFaceZ + 0.21, plungerRadius, plungerRadius, segments: 28), plungerWhiteMat);
        GeometryModel3D dimple = new(MeshBuilder3D.CreateCylinderZ(cx, cy, FrontFaceZ + 0.205, FrontFaceZ + 0.215, r * 0.16, r * 0.16, segments: 14), dimpleDarkMat);

        movingGroup.Children.Add(plunger);
        movingGroup.Children.Add(dimple);
        mountGroup.Children.Add(movingGroup);
        Group.Children.Add(mountGroup);

        RegisterNestedMesh(plunger, Deck3DHitZone.FrontInteractive, fixedLogicalPoint: hitCenter);
        RegisterNestedMesh(dimple, Deck3DHitZone.FrontInteractive, fixedLogicalPoint: hitCenter);

        return new PushButtonRig(button, plunge);
    }

    private static Transform3D CreatePanelMountTransform(double cx, double cy)
    {
        if (!IsOnLowerSlantedPanel(cy))
        {
            return Transform3D.Identity;
        }

        Transform3DGroup mount = new();
        mount.Children.Add(new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(1.0, 0.0, 0.0), -GetLowerPanelSlantDegrees()), cx, cy, FrontFaceZ));
        mount.Children.Add(new TranslateTransform3D(0.0, 0.0, GetPanelSurfaceZ(cy) - FrontFaceZ));
        return mount;
    }

    private sealed record KnobRig(Jupiter3DKnobElement Element, AxisAngleRotation3D Rotation);

    private sealed record SelectorRig(Jupiter3DSelectorSwitchElement Element, AxisAngleRotation3D Rotation, TranslateTransform3D PlungeTranslation);

    private sealed record PushButtonRig(Jupiter3DPushButtonElement Element, TranslateTransform3D PlungeTranslation);
}