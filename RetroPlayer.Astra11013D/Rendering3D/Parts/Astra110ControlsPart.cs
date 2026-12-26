using RetroPlayer.Astra11013D.Decks;
using RetroPlayer.Astra11013D.Rendering3D.Abstractions;
using RetroPlayer.Astra11013D.Rendering3D.Core;
using RetroPlayer.Astra11013D.Rendering3D.Textures;
using RetroPlayer.Astra11013D.Widgets;
using RetroPlayer.Base.ViewModels;
using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using SkiaSharp;
using System.Windows.Media.Media3D;

namespace RetroPlayer.Astra11013D.Rendering3D.Parts;

/// <summary>
/// Builds all animated 3D Astra-110-1 controls: polished chrome 5-position transport dial and speed lever, 6 recessed-well sliding knobs, 11 push buttons, and 3 LED domes.
/// </summary>
public sealed class Astra110ControlsPart : Deck3DPartBase
{
    private const double DialLogicalX = 1004.0;
    private const double DialLogicalY = 878.0;
    private const double DialOuterRadiusWorld = 0.88;

    private const double SpeedLogicalX = 249.0;
    private const double SpeedLogicalY = 633.0;
    private const double SpeedBossRadiusWorld = 0.165;

    private readonly Astra110DeckDefinition _deck;
    private readonly List<ButtonBinding> _buttons = [];
    private readonly List<SliderBinding> _sliders = [];

    private AxisAngleRotation3D _speedRotation = null!;
    private AxisAngleRotation3D _transportDialRotation = null!;

    private GeometryModel3D _ledPeakLeft = null!;
    private GeometryModel3D _ledPeakRight = null!;
    private GeometryModel3D _ledPower = null!;

    private Material _redLedOn = null!;
    private Material _redLedOff = null!;
    private Material _greenLedOn = null!;
    private Material _greenLedOff = null!;

    private bool _lastPeakLeft;
    private bool _lastPeakRight;
    private bool _lastPower = true;

    public Astra110ControlsPart(Astra110DeckDefinition deck)
    {
        _deck = deck;

        BuildMaterials();
        BuildSpeedSwitch();
        BuildTransportDial();
        BuildPushButtons();
        BuildSliders();
        BuildLedDomes();
    }

    /// <summary>
    /// Synchronizes all 3D control positions, button plunge depths, dial angles, and LED emissive states with the current render snapshot.
    /// </summary>
    public override void Update(DeckRenderState state)
    {
        _speedRotation.Angle = _deck.SpeedState.TapeSpeed == 9 ? 90.0 : -90.0;
        _transportDialRotation.Angle = -ResolveTransportDialAngle(state);

        foreach (ButtonBinding button in _buttons)
        {
            bool latched = button.IsLatched(_deck, state);
            double depth = button.Element.IsPressed ? 1.0 : (latched ? 0.65 : 0.0);
            button.PlungeTransform.OffsetZ = -depth * button.MaxTravel;
        }

        foreach (SliderBinding slider in _sliders)
        {
            float value = Math.Clamp(slider.GetValue(_deck, state), 0.0f, 1.0f);
            if (slider.IsHorizontal)
            {
                double x = slider.MinWorld + value * (slider.MaxWorld - slider.MinWorld);
                slider.MoveTransform.OffsetX = x - slider.OriginWorld;
            }
            else
            {
                double y = slider.MinWorld + value * (slider.MaxWorld - slider.MinWorld);
                slider.MoveTransform.OffsetY = y - slider.OriginWorld;
            }
        }

        bool peakLeft = state.IsPowered && state.PeakLeft;
        bool peakRight = state.IsPowered && state.PeakRight;
        bool powered = state.IsPowered;

        if (peakLeft != _lastPeakLeft)
        {
            _ledPeakLeft.Material = peakLeft ? _redLedOn : _redLedOff;
            _lastPeakLeft = peakLeft;
        }

        if (peakRight != _lastPeakRight)
        {
            _ledPeakRight.Material = peakRight ? _redLedOn : _redLedOff;
            _lastPeakRight = peakRight;
        }

        if (powered != _lastPower)
        {
            _ledPower.Material = powered ? _greenLedOn : _greenLedOff;
            _lastPower = powered;
        }
    }

    private void BuildMaterials()
    {
        _redLedOn = SkiaTextureHelper.CreateLedMaterial(238, 46, 36, isLit: true);
        _redLedOff = SkiaTextureHelper.CreateLedMaterial(180, 38, 32, isLit: false);
        _greenLedOn = CreateSoftGreenLedMaterial(isLit: true);
        _greenLedOff = CreateSoftGreenLedMaterial(isLit: false);
    }

    private static Material CreateSoftGreenLedMaterial(bool isLit)
    {
        MaterialGroup group = new();
        System.Windows.Media.SolidColorBrush diffuseBrush = new(isLit
            ? System.Windows.Media.Color.FromRgb(28, 126, 52)
            : System.Windows.Media.Color.FromRgb(16, 46, 22));
        diffuseBrush.Freeze();
        group.Children.Add(new DiffuseMaterial(diffuseBrush));

        if (isLit)
        {
            System.Windows.Media.SolidColorBrush emitBrush = new(System.Windows.Media.Color.FromRgb(18, 76, 30));
            emitBrush.Freeze();
            group.Children.Add(new EmissiveMaterial(emitBrush));
        }

        System.Windows.Media.SolidColorBrush specBrush = new(System.Windows.Media.Color.FromArgb(isLit ? (byte)210 : (byte)160, 225, 255, 230));
        specBrush.Freeze();
        group.Children.Add(new SpecularMaterial(specBrush, 110.0));
        group.Freeze();
        return group;
    }

    private void BuildSpeedSwitch()
    {
        double cx = ToWorldX(SpeedLogicalX);
        double cy = ToWorldY(SpeedLogicalY);
        Transform3D mount = CreateSurfaceMountTransform(cx, cy);

        Material polishedChrome = Astra110TextureFactory.CreatePolishedChromeMaterial();
        Material chromeSide = SkiaTextureHelper.CreateMetallicMaterial(174, 178, 184, 245, 248, 252, 96.0);
        Material chromeRim = SkiaTextureHelper.CreateMetallicMaterial(226, 230, 236, 255, 255, 255, 118.0);
        Material darkRing = SkiaTextureHelper.CreateSolidMaterial(22, 24, 26, 18.0, 32);

        Model3DGroup switchGroup = new() { Transform = mount };
        Group.Children.Add(switchGroup);

        // Dark recessed collar separating the chrome speed lever from the brushed panel.
        GeometryModel3D collar = new(MeshBuilder3D.CreateCylinderZ(cx, cy, SpeedBossRadiusWorld * 1.18, 0.0, 0.04, 28), darkRing);
        switchGroup.Children.Add(collar);
        RegisterNestedMesh(collar, Deck3DHitZone.FrontInteractive, new SKPoint((float)SpeedLogicalX, (float)SpeedLogicalY));

        // Rotating full-chrome speed lever matching the Astra-110-1 photograph.
        _speedRotation = new AxisAngleRotation3D(new Vector3D(0, 0, 1), -90.0);
        Model3DGroup rotor = new()
        {
            Transform = new RotateTransform3D(_speedRotation, cx, cy, 0.0)
        };
        switchGroup.Children.Add(rotor);

        GeometryModel3D boss = new(MeshBuilder3D.CreateCylinderZ(cx, cy, SpeedBossRadiusWorld, 0.03, 0.24, 28), chromeSide);
        // Side-mounted lever arm seated behind the front cap Z plane so no seam crosses the round face.
        GeometryModel3D paddle = new(MeshBuilder3D.CreateChamferedBarZ(cx, cy + 0.27, 0.115, 0.38, 0.088, 0.36, 0.06, 0.215), polishedChrome);
        GeometryModel3D paddleRim = new(MeshBuilder3D.CreateChamferedBarZ(cx, cy + 0.27, 0.094, 0.364, 0.074, 0.342, 0.212, 0.232), chromeRim);
        GeometryModel3D paddleInset = new(MeshBuilder3D.CreateChamferedBarZ(cx, cy + 0.27, 0.054, 0.322, 0.050, 0.318, 0.230, 0.237), polishedChrome);
        GeometryModel3D capChamfer = new(MeshBuilder3D.CreateFrustumZ(cx, cy, SpeedBossRadiusWorld, SpeedBossRadiusWorld * 0.87, 0.24, 0.285, 28, capFront: true, capBack: false), chromeRim);
        GeometryModel3D capFace = new(MeshBuilder3D.CreateCylinderZ(cx, cy, SpeedBossRadiusWorld * 0.81, 0.278, 0.290, 28), polishedChrome);

        rotor.Children.Add(boss);
        rotor.Children.Add(paddle);
        rotor.Children.Add(paddleRim);
        rotor.Children.Add(paddleInset);
        rotor.Children.Add(capChamfer);
        rotor.Children.Add(capFace);

        SKPoint speedCenter = new((float)SpeedLogicalX, (float)SpeedLogicalY);
        RegisterNestedMesh(boss, Deck3DHitZone.FrontInteractive, speedCenter);
        RegisterNestedMesh(paddle, Deck3DHitZone.FrontInteractive, speedCenter);
        RegisterNestedMesh(paddleRim, Deck3DHitZone.FrontInteractive, speedCenter);
        RegisterNestedMesh(paddleInset, Deck3DHitZone.FrontInteractive, speedCenter);
        RegisterNestedMesh(capChamfer, Deck3DHitZone.FrontInteractive, speedCenter);
        RegisterNestedMesh(capFace, Deck3DHitZone.FrontInteractive, speedCenter);
    }

    private void BuildTransportDial()
    {
        double cx = ToWorldX(DialLogicalX);
        double cy = ToWorldY(DialLogicalY);
        Transform3D mount = CreateSurfaceMountTransform(cx, cy);

        Material chromeCup = Astra110TextureFactory.CreateChromeCupMaterial();
        Material cupFloorMat = Astra110TextureFactory.CreateChromeCupFloorMaterial();
        Material handleMat = Astra110TextureFactory.CreateTransportHandleMaterial();
        Material chromeRim = SkiaTextureHelper.CreateMetallicMaterial(230, 234, 240, 255, 255, 255, 118.0);
        Material notchDark = SkiaTextureHelper.CreateSolidMaterial(44, 48, 54, 24.0, 48);

        Model3DGroup dialGroup = new() { Transform = mount };
        Group.Children.Add(dialGroup);

        // Recessed cylindrical chrome well sunk inside the front cutout so the outer lip protrudes half as far (+0.145 vs +0.29).
        (double Radius, double Z)[] cupProfile =
        [
            (0.0, -0.115),
            (0.76, -0.115),
            (0.79, -0.085),
            (0.80, 0.125),
            (0.82, 0.145),
            (0.88, 0.145),
            (0.90, 0.115),
            (0.90, -0.01)
        ];
        GeometryModel3D cup = new(MeshBuilder3D.CreateRevolvedProfileZ(cx, cy, cupProfile, 64), chromeCup);
        dialGroup.Children.Add(cup);
        RegisterNestedMesh(cup, Deck3DHitZone.FrontInteractive, localPointToLogical: p => new SKPoint(ToLogicalX(p.X), ToLogicalY(p.Y)));

        // Calm satin chrome floor disk recessed inside the cutout opening without radial stripes.
        GeometryModel3D floor = new(MeshBuilder3D.CreateCylinderZ(cx, cy, 0.775, -0.118, -0.102, 48), cupFloorMat);
        dialGroup.Children.Add(floor);
        RegisterNestedMesh(floor, Deck3DHitZone.FrontInteractive, localPointToLogical: p => new SKPoint(ToLogicalX(p.X), ToLogicalY(p.Y)));

        // Symmetric straight-edged rotating chrome handle with a 2/3-length indicator notch.
        _transportDialRotation = new AxisAngleRotation3D(new Vector3D(0, 0, 1), 32.0);
        Model3DGroup lever = new()
        {
            Transform = new RotateTransform3D(_transportDialRotation, cx, cy, 0.0)
        };
        dialGroup.Children.Add(lever);

        GeometryModel3D hub = new(MeshBuilder3D.CreateCylinderZ(cx, cy, 0.24, -0.11, 0.02, 36), handleMat);
        GeometryModel3D handle = new(MeshBuilder3D.CreateChamferedBarZ(cx, cy, 0.24, 1.54, 0.20, 1.50, -0.10, 0.282), handleMat);
        // Thin bright chrome bevel border framing the handle face and central indicator slot.
        GeometryModel3D handleRim = new(MeshBuilder3D.CreateChamferedBarZ(cx, cy, 0.206, 1.506, 0.194, 1.494, 0.278, 0.290), chromeRim);
        GeometryModel3D handleFace = new(MeshBuilder3D.CreateChamferedBarZ(cx, cy, 0.172, 1.472, 0.168, 1.468, 0.288, 0.295), handleMat);
        GeometryModel3D notchRim = new(MeshBuilder3D.CreateBox(cx - 0.018, cx + 0.018, cy - 0.248, cy + 0.718, 0.293, 0.300), chromeRim);
        GeometryModel3D centerNotch = new(MeshBuilder3D.CreateBox(cx - 0.011, cx + 0.011, cy - 0.24, cy + 0.71, 0.298, 0.306), notchDark);

        lever.Children.Add(hub);
        lever.Children.Add(handle);
        lever.Children.Add(handleRim);
        lever.Children.Add(handleFace);
        lever.Children.Add(notchRim);
        lever.Children.Add(centerNotch);

        SKPoint dialCenterLogical = new((float)DialLogicalX, (float)DialLogicalY);
        RegisterNestedMesh(hub, Deck3DHitZone.FrontInteractive, dialCenterLogical);
        RegisterNestedMesh(handle, Deck3DHitZone.FrontInteractive, dialCenterLogical);
        RegisterNestedMesh(handleRim, Deck3DHitZone.FrontInteractive, dialCenterLogical);
        RegisterNestedMesh(handleFace, Deck3DHitZone.FrontInteractive, dialCenterLogical);
        RegisterNestedMesh(notchRim, Deck3DHitZone.FrontInteractive, dialCenterLogical);
        RegisterNestedMesh(centerNotch, Deck3DHitZone.FrontInteractive, dialCenterLogical);
    }

    private void BuildPushButtons()
    {
        Material chromeSide = SkiaTextureHelper.CreateMetallicMaterial(184, 188, 194, 255, 255, 255, 118.0);
        Material brushedFace = SkiaTextureHelper.CreateMetallicMaterial(218, 222, 226, 255, 255, 255, 96.0);
        Material darkWell = SkiaTextureHelper.CreateSolidMaterial(18, 20, 22, 10.0, 16);
        Material redDot = SkiaTextureHelper.CreateSolidMaterial(218, 38, 32, 64.0, 150);
        Material blackKey = SkiaTextureHelper.CreateSolidMaterial(26, 28, 32, 28.0, 58);

        AddCylinderButton("btn_input_source", false, (d, _) => d.DecorativeState.IsInputButtonLatched, darkWell, chromeSide, brushedFace, redDot);
        AddCylinderButton("btn_speaker_switch", false, (d, _) => d.DecorativeState.IsSwitchButtonLatched, darkWell, chromeSide, brushedFace, redDot);
        AddCylinderButton("btn_mute", false, (_, s) => s.IsMuted, darkWell, chromeSide, brushedFace, redDot);

        AddCylinderButton("btn_track_14", false, (d, _) => d.TrackState.IsTrack14Pressed, darkWell, chromeSide, brushedFace, redDot);
        AddCylinderButton("btn_track_32", false, (d, _) => d.TrackState.IsTrack32Pressed, darkWell, chromeSide, brushedFace, redDot);
        AddCylinderButton("btn_tape_monitor", false, (d, _) => d.DecorativeState.IsMonitorButtonLatched, darkWell, chromeSide, brushedFace, redDot);

        AddCylinderButton("btn_play_resume", false, (_, s) => s.Status == PlaybackStatus.Playing, darkWell, chromeSide, brushedFace, redDot);
        AddCylinderButton("btn_pause", false, (_, s) => s.Status == PlaybackStatus.Paused, darkWell, chromeSide, brushedFace, redDot);
        AddCylinderButton("btn_record", true, (d, _) => d.DecorativeState.IsRecordButtonLatched, darkWell, chromeSide, brushedFace, redDot);

        AddCylinderButton("btn_power", false, (_, s) => s.IsPowered, darkWell, chromeSide, brushedFace, redDot);

        // Black rectangular counter reset key on the middle bar.
        if (FindElement("btn_reset_counter") is { } resetElem)
        {
            double cx = ToWorldX(resetElem.Bounds.MidX);
            double cy = ToWorldY(resetElem.Bounds.MidY);
            double w = ToWorldSize(resetElem.Bounds.Width);
            double h = ToWorldSize(resetElem.Bounds.Height);
            Transform3D mount = CreateSurfaceMountTransform(cx, cy);

            Model3DGroup btnGroup = new() { Transform = mount };
            Group.Children.Add(btnGroup);

            GeometryModel3D bezel = new(MeshBuilder3D.CreateBox(cx - w * 0.54, cx + w * 0.54, cy - h * 0.54, cy + h * 0.54, 0.0, 0.03), darkWell);
            btnGroup.Children.Add(bezel);
            RegisterNestedMesh(bezel, Deck3DHitZone.FrontInteractive, new SKPoint(resetElem.Bounds.MidX, resetElem.Bounds.MidY));

            TranslateTransform3D plunge = new();
            Model3DGroup moving = new() { Transform = plunge };
            GeometryModel3D key = new(MeshBuilder3D.CreateChamferedBarZ(cx, cy, w * 0.90, h * 0.88, w * 0.78, h * 0.74, 0.01, 0.22), blackKey);
            moving.Children.Add(key);
            btnGroup.Children.Add(moving);
            RegisterNestedMesh(key, Deck3DHitZone.FrontInteractive, new SKPoint(resetElem.Bounds.MidX, resetElem.Bounds.MidY));

            _buttons.Add(new ButtonBinding(resetElem, plunge, 0.11, (_, _) => false));
        }
    }

    private void AddCylinderButton(string id, bool hasRedDot, Func<Astra110DeckDefinition, DeckRenderState, bool> isLatched, Material wellMat, Material sideMat, Material faceMat, Material redDotMat)
    {
        if (FindElement(id) is not { } elem)
        {
            return;
        }

        double cx = ToWorldX(elem.Bounds.MidX);
        double cy = ToWorldY(elem.Bounds.MidY);
        double r = ToWorldSize(elem.Bounds.Width * 0.5);
        SKPoint logicalCenter = new(elem.Bounds.MidX, elem.Bounds.MidY);

        Model3DGroup btnGroup = new() { Transform = CreateSurfaceMountTransform(cx, cy) };
        Group.Children.Add(btnGroup);

        // Dark socket collar flush against the aluminum panel.
        GeometryModel3D socket = new(MeshBuilder3D.CreateCylinderZ(cx, cy, r * 1.12, 0.0, 0.035, 28), wellMat);
        btnGroup.Children.Add(socket);
        RegisterNestedMesh(socket, Deck3DHitZone.FrontInteractive, logicalCenter);

        // Moving cylindrical button cap.
        TranslateTransform3D plunge = new();
        Model3DGroup capGroup = new() { Transform = plunge };
        btnGroup.Children.Add(capGroup);

        GeometryModel3D barrel = new(MeshBuilder3D.CreateCylinderZ(cx, cy, r * 0.92, -0.02, 0.27, 28, capFront: false, capBack: false), sideMat);
        GeometryModel3D bevel = new(MeshBuilder3D.CreateFrustumZ(cx, cy, r * 0.92, r * 0.80, 0.27, 0.30, 28, capFront: true, capBack: false), faceMat);
        capGroup.Children.Add(barrel);
        capGroup.Children.Add(bevel);

        RegisterNestedMesh(barrel, Deck3DHitZone.FrontInteractive, logicalCenter);
        RegisterNestedMesh(bevel, Deck3DHitZone.FrontInteractive, logicalCenter);

        if (hasRedDot)
        {
            GeometryModel3D dot = new(MeshBuilder3D.CreateCylinderZ(cx, cy, r * 0.24, 0.295, 0.312, 18), redDotMat);
            capGroup.Children.Add(dot);
            RegisterNestedMesh(dot, Deck3DHitZone.FrontInteractive, logicalCenter);
        }

        _buttons.Add(new ButtonBinding(elem, plunge, 0.14, isLatched));
    }

    private void BuildSliders()
    {
        Material chromeKnob = SkiaTextureHelper.CreateMetallicMaterial(206, 210, 216, 255, 255, 255, 132.0);
        Material knobSide = SkiaTextureHelper.CreateMetallicMaterial(148, 152, 158, 240, 244, 248, 86.0);
        Material grooveDark = SkiaTextureHelper.CreateSolidMaterial(26, 28, 32, 12.0, 22);

        AddVerticalSlider("slider_bass", (_, s) => s.Bass, 24.0, 18.0, chromeKnob, knobSide, grooveDark);
        AddVerticalSlider("slider_treble", (_, s) => s.Treble, 24.0, 18.0, chromeKnob, knobSide, grooveDark);
        AddVerticalSlider("slider_vol_left", (_, s) => s.VolumeLeft, 24.0, 18.0, chromeKnob, knobSide, grooveDark);
        AddVerticalSlider("slider_vol_right", (_, s) => s.VolumeRight, 24.0, 18.0, chromeKnob, knobSide, grooveDark);

        AddHorizontalSlider("slider_rec_left", (d, _) => d.DecorativeState.RecordLevelLeft, 15.0, 24.0, chromeKnob, knobSide, grooveDark);
        AddHorizontalSlider("slider_rec_right", (d, _) => d.DecorativeState.RecordLevelRight, 15.0, 24.0, chromeKnob, knobSide, grooveDark);
    }

    private void AddVerticalSlider(string id, Func<Astra110DeckDefinition, DeckRenderState, float> getValue, double knobLogicalW, double knobLogicalH, Material topMat, Material sideMat, Material grooveMat)
    {
        if (FindElement(id) is not { } elem)
        {
            return;
        }

        double pad = knobLogicalH * 0.5 + 4.0;
        double topLogicalY = elem.Bounds.Top + pad;
        double bottomLogicalY = elem.Bounds.Bottom - pad;

        double cx = ToWorldX(elem.Bounds.MidX);
        double minWorldY = ToWorldY(bottomLogicalY);
        double maxWorldY = ToWorldY(topLogicalY);
        double originWorldY = (minWorldY + maxWorldY) * 0.5;
        double kw = ToWorldSize(knobLogicalW);
        double kh = ToWorldSize(knobLogicalH);

        Model3DGroup mountGroup = new() { Transform = CreateSurfaceMountTransform(cx, originWorldY) };
        Group.Children.Add(mountGroup);

        TranslateTransform3D move = new();
        Model3DGroup knobGroup = new() { Transform = move };
        mountGroup.Children.Add(knobGroup);

        GeometryModel3D stem = new(MeshBuilder3D.CreateBox(cx - kw * 0.24, cx + kw * 0.24, originWorldY - kh * 0.28, originWorldY + kh * 0.28, -0.13, 0.08), grooveMat);
        GeometryModel3D body = new(MeshBuilder3D.CreateChamferedBarZ(cx, originWorldY, kw, kh, kw * 0.88, kh * 0.72, 0.04, 0.28), sideMat);
        GeometryModel3D cap = new(MeshBuilder3D.CreateChamferedBarZ(cx, originWorldY, kw * 0.88, kh * 0.68, kw * 0.80, kh * 0.44, 0.28, 0.31), topMat);
        GeometryModel3D groove = new(MeshBuilder3D.CreateBox(cx - kw * 0.38, cx + kw * 0.38, originWorldY - 0.016, originWorldY + 0.016, 0.305, 0.322), grooveMat);

        knobGroup.Children.Add(stem);
        knobGroup.Children.Add(body);
        knobGroup.Children.Add(cap);
        knobGroup.Children.Add(groove);

        Func<Point3D, SKPoint> mapper = p => new SKPoint(ToLogicalX(p.X), ToLogicalY(p.Y + move.OffsetY));
        RegisterNestedMesh(stem, Deck3DHitZone.FrontInteractive, localPointToLogical: mapper);
        RegisterNestedMesh(body, Deck3DHitZone.FrontInteractive, localPointToLogical: mapper);
        RegisterNestedMesh(cap, Deck3DHitZone.FrontInteractive, localPointToLogical: mapper);
        RegisterNestedMesh(groove, Deck3DHitZone.FrontInteractive, localPointToLogical: mapper);

        _sliders.Add(new SliderBinding(false, minWorldY, maxWorldY, originWorldY, move, getValue));
    }

    private void AddHorizontalSlider(string id, Func<Astra110DeckDefinition, DeckRenderState, float> getValue, double knobLogicalW, double knobLogicalH, Material topMat, Material sideMat, Material grooveMat)
    {
        if (FindElement(id) is not { } elem)
        {
            return;
        }

        double pad = knobLogicalW * 0.5 + 9.0;
        double leftLogicalX = elem.Bounds.Left + pad;
        double rightLogicalX = elem.Bounds.Right - pad;
        double slotLogicalY = elem.Bounds.MidY + 5.0;

        double cy = ToWorldY(slotLogicalY);
        double minWorldX = ToWorldX(leftLogicalX);
        double maxWorldX = ToWorldX(rightLogicalX);
        double originWorldX = (minWorldX + maxWorldX) * 0.5;
        double kw = ToWorldSize(knobLogicalW);
        double kh = ToWorldSize(knobLogicalH);

        Model3DGroup mountGroup = new() { Transform = CreateSurfaceMountTransform(originWorldX, cy) };
        Group.Children.Add(mountGroup);

        TranslateTransform3D move = new();
        Model3DGroup knobGroup = new() { Transform = move };
        mountGroup.Children.Add(knobGroup);

        GeometryModel3D stem = new(MeshBuilder3D.CreateBox(originWorldX - kw * 0.28, originWorldX + kw * 0.28, cy - kh * 0.24, cy + kh * 0.24, -0.13, 0.08), grooveMat);
        GeometryModel3D body = new(MeshBuilder3D.CreateChamferedBarZ(originWorldX, cy, kw, kh, kw * 0.72, kh * 0.88, 0.04, 0.28), sideMat);
        GeometryModel3D cap = new(MeshBuilder3D.CreateChamferedBarZ(originWorldX, cy, kw * 0.68, kh * 0.88, kw * 0.44, kh * 0.80, 0.28, 0.31), topMat);
        GeometryModel3D groove = new(MeshBuilder3D.CreateBox(originWorldX - 0.016, originWorldX + 0.016, cy - kh * 0.38, cy + kh * 0.38, 0.305, 0.322), grooveMat);

        knobGroup.Children.Add(stem);
        knobGroup.Children.Add(body);
        knobGroup.Children.Add(cap);
        knobGroup.Children.Add(groove);

        Func<Point3D, SKPoint> mapper = p => new SKPoint(ToLogicalX(p.X + move.OffsetX), ToLogicalY(p.Y));
        RegisterNestedMesh(stem, Deck3DHitZone.FrontInteractive, localPointToLogical: mapper);
        RegisterNestedMesh(body, Deck3DHitZone.FrontInteractive, localPointToLogical: mapper);
        RegisterNestedMesh(cap, Deck3DHitZone.FrontInteractive, localPointToLogical: mapper);
        RegisterNestedMesh(groove, Deck3DHitZone.FrontInteractive, localPointToLogical: mapper);

        _sliders.Add(new SliderBinding(true, minWorldX, maxWorldX, originWorldX, move, getValue));
    }

    private void BuildLedDomes()
    {
        Material bezelDark = SkiaTextureHelper.CreateSolidMaterial(26, 28, 30, 18.0, 32);

        _ledPeakLeft = CreateLedAssembly(543.0, 743.0, 0.055, _redLedOff, bezelDark);
        _ledPeakRight = CreateLedAssembly(697.0, 743.0, 0.055, _redLedOff, bezelDark);
        _ledPower = CreateLedAssembly(1142.0, 834.0, 0.082, _greenLedOn, bezelDark);
    }

    private GeometryModel3D CreateLedAssembly(double logicalX, double logicalY, double radiusWorld, Material initialMat, Material bezelMat)
    {
        double cx = ToWorldX(logicalX);
        double cy = ToWorldY(logicalY);
        Model3DGroup mountGroup = new() { Transform = CreateSurfaceMountTransform(cx, cy) };
        Group.Children.Add(mountGroup);

        GeometryModel3D bezel = new(MeshBuilder3D.CreateCylinderZ(cx, cy, radiusWorld * 1.32, 0.0, 0.032, 22), bezelMat);
        GeometryModel3D dome = new(MeshBuilder3D.CreateDomeZ(cx, cy, radiusWorld, radiusWorld * 0.90, 0.028, 22, 8), initialMat);

        mountGroup.Children.Add(bezel);
        mountGroup.Children.Add(dome);
        RegisterNestedMesh(bezel, Deck3DHitZone.Body);
        RegisterNestedMesh(dome, Deck3DHitZone.Body);
        return dome;
    }

    private double ResolveTransportDialAngle(DeckRenderState state)
    {
        if (_deck.TransportState.SeekMode == DeckSeekMode.Rewind)
        {
            return -90.0;
        }

        if (_deck.TransportState.SeekMode == DeckSeekMode.FastForward)
        {
            return 90.0;
        }

        if (state.Status is PlaybackStatus.Playing or PlaybackStatus.Paused)
        {
            return 0.0;
        }

        return _deck.TransportState.LastStopSide < 0 ? -32.0 : 32.0;
    }

    private IDeckElement? FindElement(string id)
    {
        foreach (IDeckElement element in _deck.Elements)
        {
            if (string.Equals(element.Id, id, StringComparison.Ordinal))
            {
                return element;
            }
        }

        return null;
    }

    private sealed record ButtonBinding(IDeckElement Element, TranslateTransform3D PlungeTransform, double MaxTravel, Func<Astra110DeckDefinition, DeckRenderState, bool> IsLatched);

    private sealed record SliderBinding(bool IsHorizontal, double MinWorld, double MaxWorld, double OriginWorld, TranslateTransform3D MoveTransform, Func<Astra110DeckDefinition, DeckRenderState, float> GetValue);
}