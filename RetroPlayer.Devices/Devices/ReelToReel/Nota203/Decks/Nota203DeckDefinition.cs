using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using RetroPlayer.Elements.Rendering.Widgets;
using RetroPlayer.Nota203.Widgets;
using SkiaSharp;

namespace RetroPlayer.Devices.Devices.ReelToReel.Nota203.Decks;

/// <summary>
/// Authentic procedural blueprint for the Nota-203-1 Stereo reel-to-reel tape deck using Mayak-205 reel dimensions.
/// </summary>
public sealed class Nota203DeckDefinition : DeckDefinition
{
    public NotaSpeedState SpeedState { get; } = new();
    public NotaTrackSwitchState TrackState { get; } = new();
    public NotaTransportState TransportState { get; } = new();
    public NotaAuxButtonsState AuxState { get; } = new();
    public ReelSelectionState ReelState { get; } = new() { CurrentStyle = ReelStyle.TwoRectangularSlots };

    public Nota203DeckDefinition()
    {
        Id = "nota-203";
        DisplayName = "Нота-203-1 Стерео";
        LogicalWidth = 1100.0f;
        LogicalHeight = 1240.0f;
        DefaultRotation = DeckRotation.Deg0;
        VolumeMode = DeckVolumeMode.DualChannels;

        BuildDeck();
    }

    private void BuildDeck()
    {
        // 1. Vertical textured chassis with arched carry handle, feet, counter bridge, and 5-section lower panel
        Add(new NotaChassisElement
        {
            Id = "chassis",
            Bounds = new SKRect(48.0f, 130.0f, 1052.0f, 1188.0f),
            CornerRadius = 18.0f,
            PanelSeamY = 812.0f,
            BodyColor = new SKColor(37, 39, 42),
            BevelColor = new SKColor(76, 80, 88),
            HasRubberFeet = false,
            HasDropShadow = true,
            ZIndex = 0
        });

        // 2. Two 3-window translucent reels sized identically to Mayak-205 (496x496)
        Add(new NotaReelElement
        {
            Id = "reel_left",
            Bounds = new SKRect(34.0f, 82.0f, 530.0f, 578.0f),
            IsTakeUpReel = false,
            TurntableRadius = 118.0f,
            TapeGuidePoint = new SKPoint(374.0f, 675.0f),
            ReelState = ReelState,
            CycleStyleOnClick = true,
            FlangeColor = new SKColor(148, 154, 162, 118),
            FlangeRimColor = new SKColor(224, 228, 234, 185),
            ZIndex = 1
        });

        Add(new NotaReelElement
        {
            Id = "reel_right",
            Bounds = new SKRect(570.0f, 82.0f, 1066.0f, 578.0f),
            IsTakeUpReel = true,
            TurntableRadius = 118.0f,
            TapeGuidePoint = new SKPoint(726.0f, 675.0f),
            ReelState = ReelState,
            CycleStyleOnClick = false,
            FlangeColor = new SKColor(148, 154, 162, 118),
            FlangeRimColor = new SKColor(224, 228, 234, 185),
            ZIndex = 1
        });

        // 3. Mechanical 3-digit counter and reset button centered between the reels
        Add(new MechanicalCounterElement
        {
            Id = "counter",
            Bounds = new SKRect(486.0f, 538.0f, 576.0f, 566.0f),
            Digits = 3,
            ZIndex = 2
        });

        Add(new NotaPushButtonElement
        {
            Id = "btn_reset_counter",
            Bounds = new SKRect(590.0f, 540.0f, 614.0f, 564.0f),
            Action = DeckButtonAction.ResetCounter,
            ZIndex = 2
        });

        // 4. Central raised head block with МОДЕЛЬ 203-1 СТЕРЕО and outlined НОТА badge
        Add(new NotaHeadBlockElement
        {
            Id = "head_block",
            Bounds = new SKRect(374.0f, 594.0f, 726.0f, 770.0f),
            ZIndex = 3
        });

        // 5. Pure vector silkscreen labels, icons, and DIN-5 headphone socket
        Add(new NotaSilkscreenElement
        {
            Id = "silkscreen",
            Bounds = new SKRect(0.0f, 0.0f, 1100.0f, 1240.0f),
            ZIndex = 3
        });

        // 6. Left horizontal stop bar and 4 transport keys (pure vector icons)
        Add(new NotaKeyElement
        {
            Id = "key_stop",
            Bounds = new SKRect(148.0f, 624.0f, 252.0f, 652.0f),
            IsHorizontalBar = true,
            IconKind = NotaKeyIconKind.HorizontalThreeSpoke,
            Action = DeckButtonAction.Stop,
            SupportsLatchVisual = true,
            BodyColor = new SKColor(34, 36, 40),
            ZIndex = 4
        });

        Add(new NotaKeyElement
        {
            Id = "key_rec",
            Bounds = new SKRect(110.0f, 676.0f, 158.0f, 776.0f),
            IconKind = NotaKeyIconKind.PlayDownBar,
            Action = DeckButtonAction.None,
            SupportsLatchVisual = false,
            BodyColor = new SKColor(34, 36, 40),
            ZIndex = 4
        });

        Add(new NotaKeyElement
        {
            Id = "key_rewind",
            Bounds = new SKRect(172.0f, 676.0f, 220.0f, 776.0f),
            IconKind = NotaKeyIconKind.RewindArrows,
            Action = DeckButtonAction.Rewind,
            TransportState = TransportState,
            BodyColor = new SKColor(34, 36, 40),
            ZIndex = 4
        });

        Add(new NotaKeyElement
        {
            Id = "key_play",
            Bounds = new SKRect(234.0f, 676.0f, 282.0f, 776.0f),
            IconKind = NotaKeyIconKind.StopUpBar,
            Action = DeckButtonAction.Play,
            TransportState = TransportState,
            BodyColor = new SKColor(34, 36, 40),
            ZIndex = 4
        });

        Add(new NotaKeyElement
        {
            Id = "key_ff",
            Bounds = new SKRect(296.0f, 676.0f, 344.0f, 776.0f),
            IconKind = NotaKeyIconKind.FastForwardArrows,
            Action = DeckButtonAction.FastForward,
            TransportState = TransportState,
            BodyColor = new SKColor(34, 36, 40),
            ZIndex = 4
        });

        // 7. Right 3 keys (Pause, Speed 9, Speed 19) and Power LED + СЕТЬ button
        Add(new NotaKeyElement
        {
            Id = "key_pause",
            Bounds = new SKRect(746.0f, 676.0f, 794.0f, 776.0f),
            IconKind = NotaKeyIconKind.PauseTarget,
            Action = DeckButtonAction.Pause,
            TransportState = TransportState,
            BodyColor = new SKColor(34, 36, 40),
            ZIndex = 4
        });

        Add(new NotaKeyElement
        {
            Id = "key_speed_9",
            Bounds = new SKRect(810.0f, 676.0f, 858.0f, 776.0f),
            IconKind = NotaKeyIconKind.Speed9,
            SpeedValue = 9,
            SpeedState = SpeedState,
            BodyColor = new SKColor(34, 36, 40),
            ZIndex = 4
        });

        Add(new NotaKeyElement
        {
            Id = "key_speed_19",
            Bounds = new SKRect(874.0f, 676.0f, 922.0f, 776.0f),
            IconKind = NotaKeyIconKind.Speed19,
            SpeedValue = 19,
            SpeedState = SpeedState,
            BodyColor = new SKColor(34, 36, 40),
            ZIndex = 4
        });

        Add(new PeakLedElement
        {
            Id = "led_power",
            Bounds = new SKRect(968.0f, 684.0f, 992.0f, 708.0f),
            Source = DeckIndicatorSource.Power,
            LedColor = new SKColor(72, 232, 112),
            OffColor = new SKColor(22, 48, 30),
            BezelColor = new SKColor(18, 20, 23),
            ZIndex = 4
        });

        Add(new NotaPushButtonElement
        {
            Id = "btn_power",
            Bounds = new SKRect(967.0f, 744.0f, 993.0f, 770.0f),
            Action = DeckButtonAction.TogglePower,
            ZIndex = 4
        });

        // 8. Lower Section 1: Mutually exclusive 1-4 / 3-2 / Stereo push buttons
        Add(new NotaPushButtonElement
        {
            Id = "btn_track_14",
            Bounds = new SKRect(123.0f, 904.0f, 149.0f, 930.0f),
            TrackState = TrackState,
            TrackMode = NotaTrackButtonMode.Track14,
            ZIndex = 4
        });

        Add(new NotaPushButtonElement
        {
            Id = "btn_track_32",
            Bounds = new SKRect(123.0f, 980.0f, 149.0f, 1006.0f),
            TrackState = TrackState,
            TrackMode = NotaTrackButtonMode.Track32,
            ZIndex = 4
        });

        Add(new NotaPushButtonElement
        {
            Id = "btn_stereo",
            Bounds = new SKRect(123.0f, 1056.0f, 149.0f, 1082.0f),
            TrackState = TrackState,
            TrackMode = NotaTrackButtonMode.Stereo,
            ZIndex = 4
        });

        // 9. Lower Section 2: Recording level knobs (ЗАПИСЬ — passive visual-only)
        Add(new NotaKnobElement
        {
            Id = "knob_rec_1",
            Bounds = new SKRect(243.0f, 862.0f, 343.0f, 962.0f),
            Target = DeckControlTarget.None,
            DefaultValue = 0.50f,
            ScaleColor = new SKColor(226, 228, 232),
            ZIndex = 4
        });

        Add(new NotaKnobElement
        {
            Id = "knob_rec_2",
            Bounds = new SKRect(243.0f, 1030.0f, 343.0f, 1130.0f),
            Target = DeckControlTarget.None,
            DefaultValue = 0.50f,
            ScaleColor = new SKColor(226, 228, 232),
            ZIndex = 4
        });

        // 10. Lower Section 3: Twin analog VU meters and 4 decorative auxiliary buttons
        Add(new NotaVuMeterElement
        {
            Id = "vu_1",
            Bounds = new SKRect(404.0f, 842.0f, 542.0f, 980.0f),
            Source = DeckIndicatorSource.LeftChannel,
            ChannelCaption = "I КАНАЛ",
            ZIndex = 4
        });

        Add(new NotaVuMeterElement
        {
            Id = "vu_2",
            Bounds = new SKRect(558.0f, 842.0f, 696.0f, 980.0f),
            Source = DeckIndicatorSource.RightChannel,
            ChannelCaption = "II КАНАЛ",
            ZIndex = 4
        });

        for (int i = 0; i < 4; i++)
        {
            float cx = 514.0f + i * 54.0f;
            Add(new NotaPushButtonElement
            {
                Id = $"btn_aux_{i}",
                Bounds = new SKRect(cx - 12.0f, 1086.0f, cx + 12.0f, 1110.0f),
                AuxState = AuxState,
                AuxIndex = i,
                Action = DeckButtonAction.None,
                ZIndex = 4
            });
        }

        // 11. Lower Section 4: Playback channel volume knobs (ВОСПРОИЗВЕДЕНИЕ — VolumeLeft & VolumeRight)
        Add(new NotaKnobElement
        {
            Id = "knob_play_1",
            Bounds = new SKRect(757.0f, 862.0f, 857.0f, 962.0f),
            Target = DeckControlTarget.VolumeLeft,
            DefaultValue = 0.75f,
            ScaleColor = new SKColor(226, 228, 232),
            ZIndex = 4
        });

        Add(new NotaKnobElement
        {
            Id = "knob_play_2",
            Bounds = new SKRect(757.0f, 1030.0f, 857.0f, 1130.0f),
            Target = DeckControlTarget.VolumeRight,
            DefaultValue = 0.75f,
            ScaleColor = new SKColor(226, 228, 232),
            ZIndex = 4
        });

        // 12. Lower Section 5: СШП МАЯК toggle button and noise reduction amount knob
        Add(new NotaPushButtonElement
        {
            Id = "btn_nr",
            Bounds = new SKRect(951.0f, 904.0f, 977.0f, 930.0f),
            Action = DeckButtonAction.ToggleNoiseReduction,
            ZIndex = 4
        });

        Add(new NotaKnobElement
        {
            Id = "knob_nr",
            Bounds = new SKRect(914.0f, 1030.0f, 1014.0f, 1130.0f),
            Target = DeckControlTarget.NoiseReduction,
            DefaultValue = 0.60f,
            ScaleColor = new SKColor(226, 228, 232),
            ZIndex = 4
        });

        // 13. Subtle window utility buttons (- and X) in the top-right corner
        Add(new PushButtonElement
        {
            Id = "btn_minimize",
            Bounds = new SKRect(1024.0f, 18.0f, 1048.0f, 40.0f),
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
            Bounds = new SKRect(1054.0f, 18.0f, 1078.0f, 40.0f),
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