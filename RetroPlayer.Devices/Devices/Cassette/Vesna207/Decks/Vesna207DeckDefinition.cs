using RetroPlayer.Devices.Devices.Cassette.Vesna207.Widgets;
using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Devices.Devices.Cassette.Vesna207.Decks;

/// <summary>
/// Authentic C# blueprint for the vertical Vesna-207 Stereo cassette deck assembled from reusable and model-specific widgets.
/// </summary>
public sealed class Vesna207DeckDefinition : DeckDefinition
{
    public Vesna207AuxState AuxState { get; } = new();

    public Vesna207DeckDefinition()
    {
        Id = "vesna-207";
        DisplayName = "Весна-207 Стерео";
        LogicalWidth = 760.0f;
        LogicalHeight = 540.0f;
        DefaultRotation = DeckRotation.Deg0;
        VolumeMode = DeckVolumeMode.MasterAndBalance;

        BuildDeck();
    }

    private void BuildDeck()
    {
        // 1. Carry handle and two-tone vertical chassis
        Add(new HandleElement
        {
            Id = "handle",
            Bounds = new SKRect(34.0f, 14.0f, 726.0f, 104.0f),
            IsBottomAttached = false,
            ArmWidth = 14.0f,
            BarThickness = 17.0f,
            CornerRadius = 5.0f,
            HasGripRibs = true,
            HasMetallicMounts = false,
            HandleColor = new SKColor(26, 28, 32),
            ZIndex = 0
        });

        Add(new Vesna207ChassisElement
        {
            Id = "chassis",
            Bounds = new SKRect(42.0f, 62.0f, 718.0f, 526.0f),
            CornerRadius = 6.0f,
            TopDeckHeight = 52.0f,
            TopDeckInset = 8.0f,
            TopDeckColor = new SKColor(26, 28, 32),
            BodyColor = new SKColor(206, 202, 194),
            BevelColor = new SKColor(142, 138, 130),
            HasRubberFeet = true,
            FootWidth = 28.0f,
            FootHeight = 4.0f,
            ZIndex = 1
        });

        // 2. Five top-mounted cylindrical rotary knobs on the dark upper deck
        Add(new Vesna207TopKnobElement
        {
            Id = "knob_rec_left",
            Bounds = new SKRect(126.0f, 42.0f, 158.0f, 70.0f),
            Target = DeckControlTarget.None,
            DefaultValue = 0.5f,
            ZIndex = 3
        });

        Add(new Vesna207TopKnobElement
        {
            Id = "knob_rec_right",
            Bounds = new SKRect(212.0f, 42.0f, 244.0f, 70.0f),
            Target = DeckControlTarget.None,
            DefaultValue = 0.5f,
            ZIndex = 3
        });

        Add(new Vesna207TopKnobElement
        {
            Id = "knob_bass",
            Bounds = new SKRect(376.0f, 42.0f, 408.0f, 70.0f),
            Target = DeckControlTarget.Bass,
            DefaultValue = 0.5f,
            Label = "ТЕМБР НЧ",
            LabelPlacement = LabelPlacement.Bottom,
            LabelOffset = 2.0f,
            LabelFontSize = 6.8f,
            LabelBold = false,
            LabelColor = new SKColor(206, 210, 216),
            ZIndex = 3
        });

        Add(new Vesna207TopKnobElement
        {
            Id = "knob_treble",
            Bounds = new SKRect(486.0f, 42.0f, 518.0f, 70.0f),
            Target = DeckControlTarget.Treble,
            DefaultValue = 0.65f,
            Label = "ТЕМБР ВЧ",
            LabelPlacement = LabelPlacement.Bottom,
            LabelOffset = 2.0f,
            LabelFontSize = 6.8f,
            LabelBold = false,
            LabelColor = new SKColor(206, 210, 216),
            ZIndex = 3
        });

        Add(new Vesna207TopKnobElement
        {
            Id = "knob_volume",
            Bounds = new SKRect(596.0f, 42.0f, 628.0f, 70.0f),
            Target = DeckControlTarget.MasterVolume,
            DefaultValue = 0.65f,
            Label = "ГРОМКОСТЬ",
            LabelPlacement = LabelPlacement.Bottom,
            LabelOffset = 2.0f,
            LabelFontSize = 6.8f,
            LabelBold = false,
            LabelColor = new SKColor(206, 210, 216),
            ZIndex = 3
        });

        // 3. Six mechanical transport keys and legend strip above the cassette door
        float keyWidth = 39.0f;
        float keyGap = 4.4f;
        float keyStartX = 70.0f;
        float keyTopY = 72.0f;
        float keyBottomY = 102.0f;

        DeckButtonAction[] keyActions =
        {
            DeckButtonAction.Pause,
            DeckButtonAction.Rewind,
            DeckButtonAction.Play,
            DeckButtonAction.FastForward,
            DeckButtonAction.None,
            DeckButtonAction.OpenPlaylist
        };

        for (int i = 0; i < keyActions.Length; i++)
        {
            float x1 = keyStartX + i * (keyWidth + keyGap);
            float x2 = x1 + keyWidth;
            Add(new Vesna207KeyElement
            {
                Id = $"key_{i}",
                Bounds = new SKRect(x1, keyTopY, x2, keyBottomY),
                Action = keyActions[i],
                Symbol = string.Empty,
                BodyColor = new SKColor(28, 30, 34),
                KeyWellColor = new SKColor(12, 13, 16),
                ZIndex = 4
            });
        }

        Add(new TransportLegendPlateElement
        {
            Id = "transport_legend",
            Bounds = new SKRect(70.0f, 102.0f, 326.0f, 114.0f),
            PlateColor = new SKColor(22, 24, 28),
            BorderColor = new SKColor(54, 58, 64),
            InkColor = new SKColor(232, 234, 238),
            HasBrushedTexture = false,
            CornerRadius = 1.5f,
            IconSize = 8.5f,
            IconStrokeWidth = 1.15f,
            EdgeInset = 19.5f,
            Icons = new[]
            {
                TransportIconKind.Pause,
                TransportIconKind.DoubleLeftArrows,
                TransportIconKind.Play,
                TransportIconKind.DoubleRightArrows,
                TransportIconKind.Record,
                TransportIconKind.Eject
            },
            ZIndex = 3
        });

        // 4. Protruding right-upper VU meter bridge, 4 auxiliary switches, and dual dB meters
        Add(new Vesna207VuBridgeHoodElement
        {
            Id = "vu_bridge_hood",
            Bounds = new SKRect(344.0f, 92.0f, 678.0f, 226.0f),
            PlateColor = new SKColor(214, 210, 202),
            BorderColor = new SKColor(122, 118, 110),
            HasBrushedTexture = false,
            CornerRadius = 4.0f,
            ZIndex = 2
        });

        Add(new Vesna207PushToggleElement
        {
            Id = "btn_ssp",
            Bounds = new SKRect(424.0f, 81.0f, 436.0f, 93.0f),
            SwitchKind = Vesna207SwitchKind.NoiseReduction,
            IsTopCylinder = true,
            IsMetallicCap = false,
            CapColor = new SKColor(28, 30, 34),
            Label = "СШП/МК",
            LabelPlacement = LabelPlacement.Bottom,
            LabelOffset = 5.0f,
            LabelFontSize = 5.8f,
            LabelBold = false,
            LabelColor = new SKColor(32, 34, 38),
            ZIndex = 4
        });

        Add(new Vesna207PushToggleElement
        {
            Id = "btn_stereo_mono",
            Bounds = new SKRect(472.0f, 81.0f, 484.0f, 93.0f),
            SwitchKind = Vesna207SwitchKind.StereoMono,
            IsTopCylinder = true,
            IsMetallicCap = false,
            CapColor = new SKColor(28, 30, 34),
            Label = "СТЕРЕО/МОНО",
            LabelPlacement = LabelPlacement.Bottom,
            LabelOffset = 5.0f,
            LabelFontSize = 5.8f,
            LabelBold = false,
            LabelColor = new SKColor(32, 34, 38),
            ZIndex = 4
        });

        Add(new Vesna207PushToggleElement
        {
            Id = "btn_tape_type",
            Bounds = new SKRect(520.0f, 81.0f, 532.0f, 93.0f),
            SwitchKind = Vesna207SwitchKind.ChromeTape,
            AuxState = AuxState,
            IsTopCylinder = true,
            IsMetallicCap = false,
            CapColor = new SKColor(28, 30, 34),
            Label = "Fe2O3/CrO2",
            LabelPlacement = LabelPlacement.Bottom,
            LabelOffset = 5.0f,
            LabelFontSize = 5.8f,
            LabelBold = false,
            LabelColor = new SKColor(32, 34, 38),
            ZIndex = 4
        });

        Add(new Vesna207PushToggleElement
        {
            Id = "btn_aruz",
            Bounds = new SKRect(568.0f, 81.0f, 580.0f, 93.0f),
            SwitchKind = Vesna207SwitchKind.Aruz,
            AuxState = AuxState,
            IsTopCylinder = true,
            IsMetallicCap = false,
            CapColor = new SKColor(28, 30, 34),
            Label = "АРУЗ",
            LabelPlacement = LabelPlacement.Bottom,
            LabelOffset = 5.0f,
            LabelFontSize = 5.8f,
            LabelBold = false,
            LabelColor = new SKColor(32, 34, 38),
            ZIndex = 4
        });

        Add(new PanelPlateElement
        {
            Id = "vu_bezel",
            Bounds = new SKRect(356.0f, 120.0f, 666.0f, 216.0f),
            PlateColor = new SKColor(22, 24, 28),
            BorderColor = new SKColor(78, 82, 88),
            InkColor = new SKColor(220, 222, 226),
            HasBrushedTexture = false,
            CornerRadius = 3.0f,
            Lines = new[]
            {
                new PanelLine(12.0f, 75.0f, 138.0f, 75.0f, 1.0f),
                new PanelLine(172.0f, 75.0f, 298.0f, 75.0f, 1.0f)
            },
            Captions = new[]
            {
                new PanelCaption(126.5f, 44.0f, "ПИК", 5.8f, false, SKTextAlign.Center),
                new PanelCaption(183.5f, 44.0f, "ПИК", 5.8f, false, SKTextAlign.Center),
                new PanelCaption(136.0f, 88.5f, "ЛЕВЫЙ", 6.4f, false, SKTextAlign.Right),
                new PanelCaption(174.0f, 88.5f, "ПРАВЫЙ", 6.4f, false, SKTextAlign.Left)
            },
            ZIndex = 3
        });

        Add(new Vesna207VuMeterElement
        {
            Id = "vu_left",
            Bounds = new SKRect(368.0f, 130.0f, 464.0f, 188.0f),
            Source = DeckIndicatorSource.LeftChannel,
            Style = VuMeterStyle.WideDial,
            AuxState = AuxState,
            BezelColor = new SKColor(18, 20, 24),
            NeedleColor = new SKColor(242, 244, 248),
            OverloadColor = new SKColor(218, 52, 42),
            ZIndex = 4
        });

        Add(new Vesna207VuMeterElement
        {
            Id = "vu_right",
            Bounds = new SKRect(558.0f, 130.0f, 654.0f, 188.0f),
            Source = DeckIndicatorSource.RightChannel,
            Style = VuMeterStyle.WideDial,
            AuxState = AuxState,
            BezelColor = new SKColor(18, 20, 24),
            NeedleColor = new SKColor(242, 244, 248),
            OverloadColor = new SKColor(218, 52, 42),
            ZIndex = 4
        });

        Add(new PeakLedElement
        {
            Id = "peak_left",
            Bounds = new SKRect(478.0f, 141.0f, 487.0f, 150.0f),
            Source = DeckIndicatorSource.PeakLeft,
            IsRectangular = false,
            LedColor = new SKColor(235, 45, 35),
            ZIndex = 4
        });

        Add(new PeakLedElement
        {
            Id = "peak_right",
            Bounds = new SKRect(535.0f, 141.0f, 544.0f, 150.0f),
            Source = DeckIndicatorSource.PeakRight,
            IsRectangular = false,
            LedColor = new SKColor(235, 45, 35),
            ZIndex = 4
        });

        // 5. Left front column: cassette bay and lower counter/badge/power/jack sub-panel
        Add(new Vesna207CassetteBayElement
        {
            Id = "cassette_bay",
            Bounds = new SKRect(70.0f, 130.0f, 326.0f, 314.0f),
            CornerRadius = 3.0f,
            DoorColor = new SKColor(198, 202, 208),
            DoorBorderColor = new SKColor(92, 96, 102),
            WindowBezelColor = new SKColor(24, 26, 30),
            EmptyText = "МК-60",
            ZIndex = 3
        });

        Add(new PanelPlateElement
        {
            Id = "lower_left_plate",
            Bounds = new SKRect(70.0f, 324.0f, 326.0f, 504.0f),
            PlateColor = new SKColor(202, 198, 190),
            BorderColor = new SKColor(126, 122, 114),
            InkColor = new SKColor(32, 34, 38),
            HasBrushedTexture = false,
            CornerRadius = 4.0f,
            Captions = new[] { new PanelCaption(40.0f, 158.0f, "СЕТЬ", 7.4f, false, SKTextAlign.Left) },
            ZIndex = 2
        });

        Add(new MechanicalCounterElement
        {
            Id = "counter",
            Bounds = new SKRect(90.0f, 338.0f, 148.0f, 356.0f),
            Digits = 3,
            ZIndex = 4
        });

        Add(new Vesna207PushToggleElement
        {
            Id = "btn_reset_counter",
            Bounds = new SKRect(162.0f, 342.0f, 171.0f, 351.0f),
            SwitchKind = Vesna207SwitchKind.ResetCounter,
            IsMetallicCap = false,
            CapColor = new SKColor(48, 50, 56),
            Label = "СБРОС",
            LabelPlacement = LabelPlacement.Bottom,
            LabelOffset = 3.0f,
            LabelFontSize = 6.8f,
            LabelBold = false,
            LabelColor = new SKColor(32, 34, 38),
            ZIndex = 4
        });

        Add(new SpeakerGrilleElement
        {
            Id = "lower_left_vents",
            Bounds = new SKRect(230.0f, 332.0f, 308.0f, 366.0f),
            Style = SpeakerGrilleStyle.DotMatrix,
            Columns = 7,
            Rows = 3,
            HasPlate = false,
            HasAcousticBacking = false,
            SlotColor = new SKColor(42, 44, 48),
            ZIndex = 3
        });

        Add(new Vesna207BadgeElement
        {
            Id = "badge",
            Bounds = new SKRect(90.0f, 376.0f, 306.0f, 460.0f),
            BrandText = "ВЕСНА-207",
            SubtitleText = "С Т Е Р Е О",
            FeaturesText = "ШУМОПОНИЖЕНИЕ   АВТОСТОП",
            BrandFontSize = 14.5f,
            SubtitleFontSize = 11.5f,
            FeaturesFontSize = 6.2f,
            HasPlateBackground = true,
            HasEmblemMark = true,
            BackgroundColor = new SKColor(216, 214, 208),
            BorderColor = new SKColor(72, 74, 78),
            TextColor = new SKColor(28, 30, 34),
            ZIndex = 3
        });

        Add(new PeakLedElement
        {
            Id = "power_led",
            Bounds = new SKRect(94.0f, 474.0f, 103.0f, 483.0f),
            Source = DeckIndicatorSource.Power,
            IsRectangular = false,
            LedColor = new SKColor(225, 42, 34),
            ZIndex = 4
        });

        Add(new Vesna207JackElement
        {
            Id = "headphone_jack",
            Bounds = new SKRect(248.0f, 470.0f, 292.0f, 486.0f),
            ZIndex = 4
        });

        // 6. Right front column: backlight switch, built-in microphone, and main speaker grille
        Add(new PanelPlateElement
        {
            Id = "backlight_plate",
            Bounds = new SKRect(352.0f, 238.0f, 482.0f, 268.0f),
            PlateColor = new SKColor(202, 198, 190),
            BorderColor = new SKColor(126, 122, 114),
            HasBrushedTexture = false,
            CornerRadius = 5.0f,
            ZIndex = 2
        });

        Add(new Vesna207PushToggleElement
        {
            Id = "btn_backlight",
            Bounds = new SKRect(376.0f, 248.0f, 386.0f, 258.0f),
            SwitchKind = Vesna207SwitchKind.Backlight,
            AuxState = AuxState,
            IsMetallicCap = false,
            CapColor = new SKColor(72, 74, 80),
            Label = "ПОДСВЕТКА",
            LabelPlacement = LabelPlacement.Right,
            LabelOffset = 6.0f,
            LabelFontSize = 6.5f,
            LabelBold = false,
            LabelColor = new SKColor(32, 34, 38),
            ZIndex = 4
        });

        Add(new PanelPlateElement
        {
            Id = "mic_plate",
            Bounds = new SKRect(540.0f, 238.0f, 670.0f, 268.0f),
            PlateColor = new SKColor(202, 198, 190),
            BorderColor = new SKColor(126, 122, 114),
            InkColor = new SKColor(32, 34, 38),
            HasBrushedTexture = false,
            CornerRadius = 5.0f,
            Captions = new[] { new PanelCaption(10.0f, 17.5f, "МИКРОФОН", 6.5f, false, SKTextAlign.Left) },
            ZIndex = 2
        });

        Add(new SpeakerGrilleElement
        {
            Id = "mic_grille",
            Bounds = new SKRect(606.0f, 240.0f, 666.0f, 266.0f),
            Style = SpeakerGrilleStyle.DotMatrix,
            Columns = 5,
            Rows = 3,
            HasPlate = false,
            HasAcousticBacking = false,
            SlotColor = new SKColor(36, 38, 42),
            ZIndex = 3
        });

        Add(new SpeakerGrilleElement
        {
            Id = "speaker_grille",
            Bounds = new SKRect(344.0f, 282.0f, 678.0f, 504.0f),
            Style = SpeakerGrilleStyle.RoundedSlots,
            Columns = 4,
            Rows = 16,
            PlateColor = new SKColor(204, 200, 192),
            BorderColor = new SKColor(126, 122, 114),
            SlotColor = new SKColor(26, 28, 32),
            HasAcousticBacking = true,
            ZIndex = 2
        });

        // 7. Subtle utility window controls on the upper-right dark deck
        Add(new PushButtonElement
        {
            Id = "btn_minimize",
            Bounds = new SKRect(668.0f, 68.0f, 688.0f, 86.0f),
            Action = DeckButtonAction.MinimizeWindow,
            Symbol = "-",
            SymbolFontSize = 11.0f,
            Shape = ButtonShape.Rectangle,
            CornerRadius = 2.0f,
            HasBezel = false,
            BodyColor = new SKColor(42, 44, 48),
            ZIndex = 5
        });

        Add(new PushButtonElement
        {
            Id = "btn_close",
            Bounds = new SKRect(692.0f, 68.0f, 712.0f, 86.0f),
            Action = DeckButtonAction.CloseWindow,
            Symbol = "X",
            SymbolFontSize = 10.0f,
            Shape = ButtonShape.Rectangle,
            CornerRadius = 2.0f,
            HasBezel = false,
            BodyColor = new SKColor(42, 44, 48),
            ZIndex = 5
        });
    }

}