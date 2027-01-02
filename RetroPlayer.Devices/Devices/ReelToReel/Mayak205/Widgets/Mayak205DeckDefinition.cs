using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using RetroPlayer.Elements.Rendering.Widgets;
using RetroPlayer.Devices.Devices.ReelToReel.Mayak205.Widgets;
using SkiaSharp;

namespace RetroPlayer.Devices.Devices.ReelToReel.Mayak205.Decks;

/// <summary>
/// Authentic 2.5D blueprint for the Mayak-205 reel-to-reel tape recorder (1350 px front width).
/// </summary>
public sealed class Mayak205DeckDefinition : DeckDefinition
{
    public MayakSpeedState SpeedState { get; } = new();
    public MayakTrackSwitchState TrackState { get; } = new();
    public MayakTransportState TransportState { get; } = new();
    public ReelSelectionState ReelState { get; } = new() { CurrentStyle = ReelStyle.SixAlternatingCircles };

    public Mayak205DeckDefinition()
    {
        Id = "mayak-205";
        DisplayName = "Маяк-205";
        LogicalWidth = 1400.0f;
        LogicalHeight = 1136.0f;
        DefaultRotation = DeckRotation.Deg0;
        VolumeMode = DeckVolumeMode.MasterAndBalance;

        BuildDeck();
    }

    private void BuildDeck()
    {
        // 1. 2.5D chassis with wooden side cheeks and recessed front speaker grille (front width = 1350 px)
        Add(new MayakChassisElement
        {
            Id = "chassis",
            Bounds = new SKRect(25.0f, 44.0f, 1375.0f, 1108.0f),
            TopInset = 20.0f,
            FoldY = 534.0f,
            ControlBottomY = 1011.0f,
            TopWoodWidth = 26.0f,
            BottomWoodWidth = 34.0f,
            WoodColor = new SKColor(124, 70, 38),
            HasRubberFeet = false,
            HasDropShadow = true,
            ZIndex = 0
        });

        // 2. Two identical 3-window translucent reels sized to match Photo 2 above the head block
        Add(new MayakReelElement
        {
            Id = "reel_left",
            Bounds = new SKRect(187.0f, 18.0f, 683.0f, 514.0f),
            ReelStyle = MayakReelStyle.ThreeSectorWindows,
            IsTakeUpReel = false,
            TurntableRadius = 116.0f,
            TapeGuidePoint = new SKPoint(496.0f, 621.0f),
            ReelState = ReelState,
            CycleStyleOnClick = true,
            FlangeColor = new SKColor(152, 158, 166, 118),
            FlangeRimColor = new SKColor(228, 232, 238, 185),
            ZIndex = 1
        });

        Add(new MayakReelElement
        {
            Id = "reel_right",
            Bounds = new SKRect(717.0f, 18.0f, 1213.0f, 514.0f),
            ReelStyle = MayakReelStyle.ThreeSectorWindows,
            IsTakeUpReel = true,
            TurntableRadius = 116.0f,
            TapeGuidePoint = new SKPoint(904.0f, 621.0f),
            ReelState = ReelState,
            CycleStyleOnClick = false,
            FlangeColor = new SKColor(152, 158, 166, 118),
            FlangeRimColor = new SKColor(228, 232, 238, 185),
            ZIndex = 1
        });

        // 3. Mechanical 3-digit counter and reset button on upper right deck
        Add(new PanelPlateElement
        {
            Id = "counter_bezel",
            Bounds = new SKRect(1134.0f, 478.0f, 1252.0f, 518.0f),
            PlateColor = new SKColor(16, 18, 20),
            BorderColor = new SKColor(68, 72, 78),
            CornerRadius = 2.0f,
            ZIndex = 2
        });

        Add(new MechanicalCounterElement
        {
            Id = "counter",
            Bounds = new SKRect(1140.0f, 484.0f, 1218.0f, 512.0f),
            Digits = 3,
            ZIndex = 3
        });

        Add(new PushButtonElement
        {
            Id = "btn_reset_counter",
            Bounds = new SKRect(1224.0f, 486.0f, 1246.0f, 510.0f),
            Shape = ButtonShape.Rectangle,
            CornerRadius = 2.0f,
            Action = DeckButtonAction.ResetCounter,
            Symbol = string.Empty,
            BodyColor = new SKColor(38, 40, 44),
            ZIndex = 3
        });

        // 4. Central raised head block aligned with FoldY at top and УСИЛИТЕЛЬ caption at bottom
        Add(new MayakHeadBlockElement
        {
            Id = "head_block",
            Bounds = new SKRect(492.0f, 536.0f, 908.0f, 776.0f),
            ZIndex = 3
        });

        // 5. Pure vector silkscreen icons, grouping brackets, labels, and DIN-5 socket
        Add(new MayakSilkscreenElement
        {
            Id = "silkscreen",
            Bounds = new SKRect(0.0f, 0.0f, 1400.0f, 1136.0f),
            ZIndex = 3
        });

        // 6. Left 3 small square buttons (Pause, Speaker Mute, Stereo 1-4/3-2 engage)
        Add(new PushButtonElement
        {
            Id = "btn_pause",
            Bounds = new SKRect(142.0f, 588.0f, 168.0f, 614.0f),
            Shape = ButtonShape.Rectangle,
            CornerRadius = 2.0f,
            Action = DeckButtonAction.Pause,
            Symbol = string.Empty,
            BodyColor = new SKColor(30, 32, 36),
            ZIndex = 4
        });

        Add(new PushButtonElement
        {
            Id = "btn_mute",
            Bounds = new SKRect(142.0f, 632.0f, 168.0f, 658.0f),
            Shape = ButtonShape.Rectangle,
            CornerRadius = 2.0f,
            Action = DeckButtonAction.ToggleMute,
            Symbol = string.Empty,
            BodyColor = new SKColor(30, 32, 36),
            ZIndex = 4
        });

        Add(new PushButtonElement
        {
            Id = "btn_stereo",
            Bounds = new SKRect(142.0f, 676.0f, 168.0f, 702.0f),
            Shape = ButtonShape.Rectangle,
            CornerRadius = 2.0f,
            Action = DeckButtonAction.SetStereo,
            Symbol = string.Empty,
            BodyColor = new SKColor(30, 32, 36),
            ZIndex = 4
        });

        // 7. Left speed selector lever (УСИЛИТЕЛЬ 4 / 9 / 19)
        Add(new MayakLeverSwitchElement
        {
            Id = "lever_speed",
            Bounds = new SKRect(226.0f, 570.0f, 448.0f, 798.0f),
            Role = MayakLeverRole.SpeedSelector,
            SpeedState = SpeedState,
            ZIndex = 4
        });

        // 8. Red record/playlist button and right transport lever switch
        Add(new PushButtonElement
        {
            Id = "btn_record",
            Bounds = new SKRect(946.0f, 642.0f, 978.0f, 674.0f),
            Shape = ButtonShape.Rectangle,
            CornerRadius = 2.0f,
            Action = DeckButtonAction.OpenPlaylist,
            Symbol = string.Empty,
            BodyColor = new SKColor(186, 38, 34),
            ZIndex = 4
        });

        Add(new MayakLeverSwitchElement
        {
            Id = "lever_transport",
            Bounds = new SKRect(984.0f, 570.0f, 1172.0f, 792.0f),
            Role = MayakLeverRole.TransportControl,
            TransportState = TransportState,
            Action = DeckButtonAction.PlayPause,
            ZIndex = 4
        });

        // 9. Stacked horizontal edgewise VU meters 1 and 2 (КАНАЛЫ)
        Add(new MayakVuMeterElement
        {
            Id = "vu_1",
            Bounds = new SKRect(1178.0f, 594.0f, 1266.0f, 646.0f),
            Source = DeckIndicatorSource.LeftChannel,
            Style = VuMeterStyle.EdgewiseSlot,
            BezelColor = new SKColor(18, 20, 24),
            NeedleColor = new SKColor(24, 24, 28),
            NormalZoneColor = new SKColor(56, 94, 150),
            OverloadColor = new SKColor(204, 44, 36),
            ZIndex = 4
        });

        Add(new MayakVuMeterElement
        {
            Id = "vu_2",
            Bounds = new SKRect(1178.0f, 664.0f, 1266.0f, 716.0f),
            Source = DeckIndicatorSource.RightChannel,
            Style = VuMeterStyle.EdgewiseSlot,
            BezelColor = new SKColor(18, 20, 24),
            NeedleColor = new SKColor(24, 24, 28),
            NormalZoneColor = new SKColor(56, 94, 150),
            OverloadColor = new SKColor(204, 44, 36),
            ZIndex = 4
        });

        // 10. Five bottom rotary knobs (Bass, MasterVolume, Treble, Channel 1, Channel 2)
        Add(new MayakKnobElement
        {
            Id = "knob_bass",
            Bounds = new SKRect(126.0f, 834.0f, 234.0f, 942.0f),
            Target = DeckControlTarget.Bass,
            DefaultValue = 0.50f,
            ScaleColor = new SKColor(228, 230, 234),
            ZIndex = 4
        });

        Add(new MayakKnobElement
        {
            Id = "knob_volume",
            Bounds = new SKRect(260.0f, 834.0f, 368.0f, 942.0f),
            Target = DeckControlTarget.MasterVolume,
            DefaultValue = 0.70f,
            ScaleColor = new SKColor(228, 230, 234),
            ZIndex = 4
        });

        Add(new MayakKnobElement
        {
            Id = "knob_treble",
            Bounds = new SKRect(387.0f, 834.0f, 495.0f, 942.0f),
            Target = DeckControlTarget.Treble,
            DefaultValue = 0.50f,
            ScaleColor = new SKColor(228, 230, 234),
            ZIndex = 4
        });

        Add(new MayakKnobElement
        {
            Id = "knob_channel_1",
            Bounds = new SKRect(898.0f, 834.0f, 1006.0f, 942.0f),
            Target = DeckControlTarget.VolumeLeft,
            DefaultValue = 0.75f,
            ScaleColor = new SKColor(228, 230, 234),
            ZIndex = 4
        });

        Add(new MayakKnobElement
        {
            Id = "knob_channel_2",
            Bounds = new SKRect(1146.0f, 834.0f, 1254.0f, 942.0f),
            Target = DeckControlTarget.VolumeRight,
            DefaultValue = 0.75f,
            ScaleColor = new SKColor(228, 230, 234),
            ZIndex = 4
        });

        // 11. Track selector buttons (1-4 and 3-2: Stereo drop-out / Mono switch)
        Add(new MayakTrackButtonElement
        {
            Id = "btn_track_14",
            Bounds = new SKRect(664.0f, 862.0f, 694.0f, 892.0f),
            TrackState = TrackState,
            IsTrack14 = true,
            ZIndex = 4
        });

        Add(new MayakTrackButtonElement
        {
            Id = "btn_track_32",
            Bounds = new SKRect(706.0f, 862.0f, 736.0f, 892.0f),
            TrackState = TrackState,
            IsTrack14 = false,
            ZIndex = 4
        });

        // 12. Subtle window utility buttons (top-right corner of upper deck)
        Add(new PushButtonElement
        {
            Id = "btn_minimize",
            Bounds = new SKRect(1204.0f, 54.0f, 1228.0f, 76.0f),
            Action = DeckButtonAction.MinimizeWindow,
            Symbol = "-",
            SymbolFontSize = 11.0f,
            Shape = ButtonShape.Rectangle,
            CornerRadius = 2.0f,
            HasBezel = false,
            ZIndex = 5
        });

        Add(new PushButtonElement
        {
            Id = "btn_close",
            Bounds = new SKRect(1232.0f, 54.0f, 1256.0f, 76.0f),
            Action = DeckButtonAction.CloseWindow,
            Symbol = "X",
            SymbolFontSize = 10.0f,
            Shape = ButtonShape.Rectangle,
            CornerRadius = 2.0f,
            HasBezel = false,
            ZIndex = 5
        });
    }

}