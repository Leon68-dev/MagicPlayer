using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Jupiter203_3D.Decks;

/// <summary>
/// Blueprint for the 3D Jupiter-203 Stereo deck coordinating flat front-panel SkiaSharp rendering and interactive 3D control state.
/// </summary>
public sealed class Jupiter3DFrontDeckDefinition : DeckDefinition
{
    private readonly List<Jupiter3DKnobElement> _knobs = new();
    private readonly List<Jupiter3DPushButtonElement> _pushButtons = new();

    public Jupiter3DModeDialState ModeDialState { get; } = new();
    public Jupiter3DTrackSwitchState TrackState { get; } = new();
    public Jupiter3DTransportState TransportState { get; } = new();
    public Jupiter3DDecorativeButtonsState DecorativeState { get; } = new();
    public ReelSelectionState ReelState { get; } = new() { CurrentStyle = ReelStyle.ThreeRectangularSlots };

    public SKRect FrontFaceLogicalRect => new(54.0f, 82.0f, 1066.0f, 1104.0f);

    public Jupiter3DReelSlotElement LeftReel { get; private set; } = null!;
    public Jupiter3DReelSlotElement RightReel { get; private set; } = null!;
    public Jupiter3DSelectorSwitchElement ModeDial { get; private set; } = null!;
    public Jupiter3DSelectorSwitchElement TransportSwitch { get; private set; } = null!;

    public IReadOnlyList<Jupiter3DKnobElement> Knobs => _knobs;
    public IReadOnlyList<Jupiter3DPushButtonElement> PushButtons => _pushButtons;

    public Jupiter3DFrontDeckDefinition()
    {
        Id = "jupiter-203-3d";
        DisplayName = "Юпитер-203 Стерео 3D";
        LogicalWidth = 1120.0f;
        LogicalHeight = 1180.0f;
        DefaultRotation = DeckRotation.Deg0;
        VolumeMode = DeckVolumeMode.MasterAndBalance;

        BuildDeck();
    }

    private void BuildDeck()
    {
        Add(new Jupiter3DFrontFaceElement
        {
            Id = "chassis_front",
            Bounds = new SKRect(20.0f, 52.0f, 1100.0f, 1136.0f),
            CornerRadius = 4.0f,
            BodyColor = new SKColor(22, 23, 25),
            BevelColor = new SKColor(68, 72, 78),
            HasDropShadow = false,
            ZIndex = 0
        });

        LeftReel = new Jupiter3DReelSlotElement
        {
            Id = "reel_left",
            Bounds = new SKRect(56.0f, 102.0f, 552.0f, 598.0f),
            IsTakeUpReel = false,
            TurntableRadius = 118.0f,
            TapeGuidePoint = new SKPoint(396.0f, 692.0f),
            ReelState = ReelState,
            CycleStyleOnClick = true,
            ZIndex = 1
        };
        Add(LeftReel);

        RightReel = new Jupiter3DReelSlotElement
        {
            Id = "reel_right",
            Bounds = new SKRect(568.0f, 102.0f, 1064.0f, 598.0f),
            IsTakeUpReel = true,
            TurntableRadius = 118.0f,
            TapeGuidePoint = new SKPoint(724.0f, 692.0f),
            ReelState = ReelState,
            CycleStyleOnClick = false,
            ZIndex = 1
        };
        Add(RightReel);

        Add(new MechanicalCounterElement
        {
            Id = "counter",
            Bounds = new SKRect(492.0f, 109.0f, 584.0f, 137.0f),
            Digits = 3,
            ZIndex = 2
        });

        AddPushButton(new Jupiter3DPushButtonElement
        {
            Id = "btn_reset_counter",
            Bounds = new SKRect(600.0f, 111.0f, 624.0f, 135.0f),
            Action = DeckButtonAction.ResetCounter,
            ZIndex = 2
        });

        Add(new Jupiter3DHeadBlockBlockerElement
        {
            Id = "head_block",
            Bounds = new SKRect(396.0f, 594.0f, 724.0f, 816.0f),
            ZIndex = 3
        });

        Add(new Jupiter3DSilkscreenElement
        {
            Id = "silkscreen",
            Bounds = new SKRect(0.0f, 0.0f, 1120.0f, 1180.0f),
            ZIndex = 3
        });

        ModeDial = new Jupiter3DSelectorSwitchElement
        {
            Id = "selector_mode",
            Bounds = new SKRect(118.0f, 622.0f, 336.0f, 790.0f),
            Role = Jupiter3DSelectorRole.ModeDial,
            ModeDialState = ModeDialState,
            ZIndex = 4
        };
        Add(ModeDial);

        TransportSwitch = new Jupiter3DSelectorSwitchElement
        {
            Id = "selector_transport",
            Bounds = new SKRect(754.0f, 622.0f, 974.0f, 790.0f),
            Role = Jupiter3DSelectorRole.TransportControl,
            TransportState = TransportState,
            Action = DeckButtonAction.PlayPause,
            ZIndex = 4
        };
        Add(TransportSwitch);

        AddPushButton(new Jupiter3DPushButtonElement
        {
            Id = "btn_pause",
            Bounds = new SKRect(992.0f, 712.0f, 1016.0f, 736.0f),
            Action = DeckButtonAction.Pause,
            ZIndex = 4
        });

        AddKnob(new Jupiter3DKnobElement
        {
            Id = "knob_volume",
            Bounds = new SKRect(88.0f, 860.0f, 200.0f, 972.0f),
            Target = DeckControlTarget.MasterVolume,
            DefaultValue = 0.70f,
            ScaleKind = Jupiter3DKnobScaleKind.ZeroToEight,
            ScaleColor = new SKColor(230, 232, 236),
            ZIndex = 4
        });

        AddKnob(new Jupiter3DKnobElement
        {
            Id = "knob_treble",
            Bounds = new SKRect(216.0f, 860.0f, 328.0f, 972.0f),
            Target = DeckControlTarget.Treble,
            DefaultValue = 0.50f,
            ScaleKind = Jupiter3DKnobScaleKind.SymmetricFourZeroFour,
            ScaleColor = new SKColor(230, 232, 236),
            ZIndex = 4
        });

        AddKnob(new Jupiter3DKnobElement
        {
            Id = "knob_bass",
            Bounds = new SKRect(344.0f, 860.0f, 456.0f, 972.0f),
            Target = DeckControlTarget.Bass,
            DefaultValue = 0.50f,
            ScaleKind = Jupiter3DKnobScaleKind.SymmetricFourZeroFour,
            ScaleColor = new SKColor(230, 232, 236),
            ZIndex = 4
        });

        AddKnob(new Jupiter3DKnobElement
        {
            Id = "knob_balance",
            Bounds = new SKRect(472.0f, 860.0f, 584.0f, 972.0f),
            Target = DeckControlTarget.Balance,
            DefaultValue = 0.50f,
            ScaleKind = Jupiter3DKnobScaleKind.SymmetricFourZeroFour,
            ScaleColor = new SKColor(230, 232, 236),
            ZIndex = 4
        });

        AddPushButton(new Jupiter3DPushButtonElement
        {
            Id = "btn_mute",
            Bounds = new SKRect(216.0f, 1032.0f, 240.0f, 1056.0f),
            Action = DeckButtonAction.ToggleMute,
            ZIndex = 4
        });

        AddPushButton(new Jupiter3DPushButtonElement
        {
            Id = "btn_autostop",
            Bounds = new SKRect(514.0f, 1032.0f, 538.0f, 1056.0f),
            DecorativeState = DecorativeState,
            IsAutostopButton = true,
            Action = DeckButtonAction.None,
            ZIndex = 4
        });

        AddPushButton(new Jupiter3DPushButtonElement
        {
            Id = "btn_track_14",
            Bounds = new SKRect(624.0f, 836.0f, 648.0f, 860.0f),
            TrackState = TrackState,
            TrackMode = Jupiter3DTrackButtonMode.Track14,
            ZIndex = 4
        });

        AddPushButton(new Jupiter3DPushButtonElement
        {
            Id = "btn_track_32",
            Bounds = new SKRect(624.0f, 878.0f, 648.0f, 902.0f),
            TrackState = TrackState,
            TrackMode = Jupiter3DTrackButtonMode.Track32,
            ZIndex = 4
        });

        AddPushButton(new Jupiter3DPushButtonElement
        {
            Id = "btn_stereo",
            Bounds = new SKRect(624.0f, 920.0f, 648.0f, 944.0f),
            TrackState = TrackState,
            TrackMode = Jupiter3DTrackButtonMode.Stereo,
            ZIndex = 4
        });

        AddPushButton(new Jupiter3DPushButtonElement
        {
            Id = "btn_record",
            Bounds = new SKRect(634.0f, 1018.0f, 688.0f, 1064.0f),
            ButtonStyle = Jupiter3DButtonStyle.RecordKey,
            DecorativeState = DecorativeState,
            IsRecordButton = true,
            Action = DeckButtonAction.None,
            ZIndex = 4
        });

        Add(new Jupiter3DVuMeterElement
        {
            Id = "vu_1",
            Bounds = new SKRect(756.0f, 832.0f, 878.0f, 910.0f),
            Source = DeckIndicatorSource.LeftChannel,
            ZIndex = 4
        });

        Add(new Jupiter3DVuMeterElement
        {
            Id = "vu_2",
            Bounds = new SKRect(906.0f, 832.0f, 1028.0f, 910.0f),
            Source = DeckIndicatorSource.RightChannel,
            ZIndex = 4
        });

        AddKnob(new Jupiter3DKnobElement
        {
            Id = "knob_rec_1",
            Bounds = new SKRect(761.0f, 966.0f, 873.0f, 1078.0f),
            Target = DeckControlTarget.None,
            DefaultValue = 0.50f,
            ScaleKind = Jupiter3DKnobScaleKind.ZeroToEight,
            ScaleColor = new SKColor(230, 232, 236),
            ZIndex = 4
        });

        AddKnob(new Jupiter3DKnobElement
        {
            Id = "knob_rec_2",
            Bounds = new SKRect(911.0f, 966.0f, 1023.0f, 1078.0f),
            Target = DeckControlTarget.None,
            DefaultValue = 0.50f,
            ScaleKind = Jupiter3DKnobScaleKind.ZeroToEight,
            ScaleColor = new SKColor(230, 232, 236),
            ZIndex = 4
        });
    }

    private void AddKnob(Jupiter3DKnobElement knob)
    {
        _knobs.Add(knob);
        Add(knob);
    }

    private void AddPushButton(Jupiter3DPushButtonElement button)
    {
        _pushButtons.Add(button);
        Add(button);
    }
}