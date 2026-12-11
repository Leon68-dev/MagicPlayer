using MagicPlayer.Elements.Models;
using MagicPlayer.Elements.Rendering.Abstractions;
using MagicPlayer.Elements.Rendering.Widgets;
using MagicPlayer.Vesna211.Widgets;
using SkiaSharp;

namespace MagicPlayer.Vesna211.Decks;

/// <summary>
/// Authentic C# blueprint for the Vesna-211 Stereo cassette deck assembled from reusable components.
/// </summary>
public sealed class Vesna211DeckDefinition : DeckDefinition
{
    public Vesna211DeckDefinition()
    {
        Id = "vesna-211";
        DisplayName = "Весна-211 Стерео";
        LogicalWidth = 760.0f;
        LogicalHeight = 525.0f;
        DefaultRotation = DeckRotation.Deg180;
        VolumeMode = DeckVolumeMode.DualChannels;

        BuildDeck();
    }

    private void BuildDeck()
    {
        // 1. Solid chassis and carry handle
        Add(new VesnaChassisElement
        {
            Id = "chassis",
            Bounds = new SKRect(30.0f, 15.0f, 730.0f, 455.0f),
            CornerRadius = 8.0f,
            BodyColor = new SKColor(28, 30, 34),
            BevelColor = new SKColor(68, 72, 80),
            HasRubberFeet = false,
            ShowStandingFeet = true,
            StandingFootWidth = 3.0f,
            StandingFootProtrusion = 2.0f,
            StandingFootInset = 0.0f,
            ZIndex = 0
        });

        Add(new HandleElement
        {
            Id = "handle",
            Bounds = new SKRect(30.0f, 448.0f, 730.0f, 514.0f),
            IsBottomAttached = true,
            ArmWidth = 15.0f,
            BarThickness = 18.0f,
            CornerRadius = 5.0f,
            HasGripRibs = true,
            HasMetallicMounts = false,
            HandleColor = new SKColor(24, 26, 30),
            ZIndex = 1
        });

        // 2. Upper VU meter recess and left brushed aluminum control plate
        Add(new PanelPlateElement
        {
            Id = "vu_bezel",
            Bounds = new SKRect(50.0f, 74.0f, 240.0f, 124.0f),
            PlateColor = new SKColor(20, 22, 26),
            BorderColor = new SKColor(52, 56, 62),
            InkColor = new SKColor(180, 184, 190),
            HasBrushedTexture = false,
            CornerRadius = 2.0f,
            ZIndex = 2
        });

        var leftPlateLines = new List<PanelLine>
        {
            // Angled peak LED pointer lines (/ ЛЕВ  ПИК  ПРАВ \)
            new PanelLine(48.0f, 17.5f, 142.0f, 17.5f, 0.85f),
            new PanelLine(48.0f, 17.5f, 60.0f, 8.0f, 0.85f),
            new PanelLine(142.0f, 17.5f, 130.0f, 8.0f, 0.85f),

            // Vertical extensions of ТЕМБР ВЧ border lines down to ГРОМКОСТЬ and УРОВ ЗАПИСИ
            new PanelLine(83.5f, 180.5f, 83.5f, 194.5f, 1.0f),
            new PanelLine(83.5f, 204.0f, 83.5f, 221.0f, 1.0f),
            new PanelLine(106.5f, 180.5f, 106.5f, 194.5f, 1.0f),
            new PanelLine(106.5f, 204.0f, 106.5f, 221.0f, 1.0f),

            // Double horizontal framing lines for ГРОМКОСТЬ and УРОВ ЗАПИСИ
            new PanelLine(12.0f, 207.5f, 83.5f, 207.5f, 0.9f),
            new PanelLine(12.0f, 221.0f, 83.5f, 221.0f, 0.9f),
            new PanelLine(106.5f, 207.5f, 178.0f, 207.5f, 0.9f),
            new PanelLine(106.5f, 221.0f, 178.0f, 221.0f, 0.9f)
        };

        // Four individual rectangular frames around push buttons
        (float X1, float X2)[] buttonBoxes =
        {
            (12.0f, 50.5f),
            (54.5f, 93.0f),
            (97.0f, 135.5f),
            (139.5f, 178.0f)
        };

        foreach ((float bx1, float bx2) in buttonBoxes)
        {
            leftPlateLines.Add(new PanelLine(bx1, 232.0f, bx2, 232.0f, 0.85f));
            leftPlateLines.Add(new PanelLine(bx1, 288.0f, bx2, 288.0f, 0.85f));
            leftPlateLines.Add(new PanelLine(bx1, 232.0f, bx1, 288.0f, 0.85f));
            leftPlateLines.Add(new PanelLine(bx2, 232.0f, bx2, 288.0f, 0.85f));
        }

        Add(new PanelPlateElement
        {
            Id = "left_plate",
            Bounds = new SKRect(50.0f, 130.0f, 240.0f, 432.0f),
            PlateColor = new SKColor(204, 208, 214),
            BorderColor = new SKColor(86, 90, 98),
            InkColor = new SKColor(28, 30, 34),
            HasBrushedTexture = true,
            CornerRadius = 3.0f,
            ZIndex = 2,
            Lines = leftPlateLines,
            Captions = new[]
            {
                new PanelCaption(95.0f, 15.0f, "ЛЕВ  ПИК  ПРАВ", 5.8f, true, SKTextAlign.Center),
                new PanelCaption(47.75f, 216.8f, "ГРОМКОСТЬ", 5.8f, false, SKTextAlign.Center),
                new PanelCaption(142.25f, 216.8f, "УРОВ ЗАПИСИ", 5.8f, false, SKTextAlign.Center)
            }
        });

        // 3. Dual horizontal edgewise VU meters and peak LEDs
        VesnaVuMeterMode meterMode = new();

        Add(new VesnaVuMeterElement
        {
            Id = "vu_left",
            Bounds = new SKRect(62.0f, 84.0f, 138.0f, 114.0f),
            Source = DeckIndicatorSource.LeftChannel,
            Style = VuMeterStyle.EdgewiseSlot,
            IsVertical = false,
            MeterMode = meterMode,
            IsBatteryMeter = true,
            EnableDualModeOnClick = false,
            BatteryLevel = 0.60f,
            BezelColor = new SKColor(18, 20, 24),
            NeedleColor = new SKColor(26, 26, 28),
            OverloadColor = new SKColor(210, 44, 34),
            ZIndex = 3
        });

        Add(new VesnaVuMeterElement
        {
            Id = "vu_right",
            Bounds = new SKRect(152.0f, 84.0f, 228.0f, 114.0f),
            Source = DeckIndicatorSource.RightChannel,
            Style = VuMeterStyle.EdgewiseSlot,
            IsVertical = false,
            MeterMode = meterMode,
            IsBatteryMeter = false,
            EnableDualModeOnClick = true,
            BezelColor = new SKColor(18, 20, 24),
            NeedleColor = new SKColor(26, 26, 28),
            OverloadColor = new SKColor(210, 44, 34),
            ZIndex = 3
        });

        Add(new PeakLedElement
        {
            Id = "peak_left",
            Bounds = new SKRect(76.0f, 138.0f, 86.0f, 148.0f),
            Source = DeckIndicatorSource.PeakLeft,
            IsRectangular = false,
            LedColor = new SKColor(235, 45, 35),
            ZIndex = 4
        });

        Add(new PeakLedElement
        {
            Id = "peak_right",
            Bounds = new SKRect(204.0f, 138.0f, 214.0f, 148.0f),
            Source = DeckIndicatorSource.PeakRight,
            IsRectangular = false,
            LedColor = new SKColor(235, 45, 35),
            ZIndex = 4
        });

        // 4. Five vertical sliders on the left plate
        Add(new VesnaSliderElement
        {
            Id = "slider_vol_left",
            Bounds = new SKRect(62.0f, 152.0f, 92.0f, 322.0f),
            Target = DeckControlTarget.VolumeLeft,
            DefaultValue = 0.75f,
            KnobWidth = 19.0f,
            KnobHeight = 15.0f,
            ShowLeftTicks = false,
            ShowRightTicks = true,
            ShowScaleNumbers = true,
            ScaleNumbersOffsetX = 18.25f,
            ScaleFontSize = 6.0f,
            Label = "ЛЕВ",
            LabelPlacement = LabelPlacement.Bottom,
            LabelOffset = 4.0f,
            LabelFontSize = 5.8f,
            LabelBold = false,
            LabelColor = new SKColor(32, 34, 38),
            ScaleColor = new SKColor(38, 40, 44),
            ZIndex = 4
        });

        Add(new VesnaSliderElement
        {
            Id = "slider_vol_right",
            Bounds = new SKRect(98.5f, 152.0f, 128.5f, 322.0f),
            Target = DeckControlTarget.VolumeRight,
            DefaultValue = 0.75f,
            KnobWidth = 19.0f,
            KnobHeight = 15.0f,
            ShowLeftTicks = true,
            ShowRightTicks = false,
            ShowScaleNumbers = false,
            Label = "ПРАВ",
            LabelPlacement = LabelPlacement.Bottom,
            LabelOffset = 4.0f,
            LabelFontSize = 5.8f,
            LabelBold = false,
            LabelColor = new SKColor(32, 34, 38),
            ScaleColor = new SKColor(38, 40, 44),
            ZIndex = 4
        });

        Add(new VesnaSliderElement
        {
            Id = "slider_treble",
            Bounds = new SKRect(130.0f, 152.0f, 160.0f, 322.0f),
            Target = DeckControlTarget.Treble,
            DefaultValue = 0.5f,
            KnobWidth = 19.0f,
            KnobHeight = 15.0f,
            ShowLeftTicks = true,
            ShowRightTicks = true,
            ShowOuterTickBorders = true,
            ShowScaleNumbers = false,
            Label = "ТЕМБР ВЧ",
            LabelPlacement = LabelPlacement.Bottom,
            LabelOffset = 4.0f,
            LabelFontSize = 5.5f,
            LabelBold = false,
            LabelColor = new SKColor(32, 34, 38),
            ScaleColor = new SKColor(38, 40, 44),
            ZIndex = 4
        });

        Add(new VesnaSliderElement
        {
            Id = "slider_rec_left",
            Bounds = new SKRect(161.5f, 152.0f, 191.5f, 322.0f),
            Target = DeckControlTarget.None,
            DefaultValue = 0.6f,
            KnobWidth = 19.0f,
            KnobHeight = 15.0f,
            ShowLeftTicks = false,
            ShowRightTicks = true,
            ShowScaleNumbers = true,
            ScaleNumbersOffsetX = 18.25f,
            ScaleFontSize = 6.0f,
            Label = "ЛЕВ",
            LabelPlacement = LabelPlacement.Bottom,
            LabelOffset = 4.0f,
            LabelFontSize = 5.8f,
            LabelBold = false,
            LabelColor = new SKColor(32, 34, 38),
            ScaleColor = new SKColor(38, 40, 44),
            ZIndex = 4
        });

        Add(new VesnaSliderElement
        {
            Id = "slider_rec_right",
            Bounds = new SKRect(198.0f, 152.0f, 228.0f, 322.0f),
            Target = DeckControlTarget.None,
            DefaultValue = 0.6f,
            KnobWidth = 19.0f,
            KnobHeight = 15.0f,
            ShowLeftTicks = true,
            ShowRightTicks = false,
            ShowScaleNumbers = false,
            Label = "ПРАВ",
            LabelPlacement = LabelPlacement.Bottom,
            LabelOffset = 4.0f,
            LabelFontSize = 5.8f,
            LabelBold = false,
            LabelColor = new SKColor(32, 34, 38),
            ScaleColor = new SKColor(38, 40, 44),
            ZIndex = 4
        });

        // 5. Four round push buttons inside individual frames
        Add(new PushButtonElement
        {
            Id = "btn_stereo",
            Bounds = new SKRect(68.25f, 370.0f, 94.25f, 396.0f),
            Shape = ButtonShape.Circle,
            Action = DeckButtonAction.SetStereo,
            Label = "СТЕРЕО",
            LabelPlacement = LabelPlacement.Bottom,
            LabelOffset = 5.0f,
            LabelFontSize = 5.6f,
            LabelBold = false,
            LabelColor = new SKColor(32, 34, 38),
            ZIndex = 4
        });

        Add(new PushButtonElement
        {
            Id = "btn_mono",
            Bounds = new SKRect(110.75f, 370.0f, 136.75f, 396.0f),
            Shape = ButtonShape.Circle,
            Action = DeckButtonAction.SetMono,
            Label = "МОНО",
            LabelPlacement = LabelPlacement.Bottom,
            LabelOffset = 5.0f,
            LabelFontSize = 5.6f,
            LabelBold = false,
            LabelColor = new SKColor(32, 34, 38),
            ZIndex = 4
        });

        Add(new PushButtonElement
        {
            Id = "btn_noise_reduction",
            Bounds = new SKRect(153.25f, 370.0f, 179.25f, 396.0f),
            Shape = ButtonShape.Circle,
            Action = DeckButtonAction.ToggleNoiseReduction,
            Label = "СШП",
            LabelPlacement = LabelPlacement.Bottom,
            LabelOffset = 5.0f,
            LabelFontSize = 5.6f,
            LabelBold = false,
            LabelColor = new SKColor(32, 34, 38),
            ZIndex = 4
        });

        Add(new PushButtonElement
        {
            Id = "btn_speaker",
            Bounds = new SKRect(195.75f, 370.0f, 221.75f, 396.0f),
            Shape = ButtonShape.Circle,
            Action = DeckButtonAction.ToggleMute,
            Label = "ГГ",
            LabelPlacement = LabelPlacement.Bottom,
            LabelOffset = 5.0f,
            LabelFontSize = 5.6f,
            LabelBold = false,
            LabelColor = new SKColor(32, 34, 38),
            ZIndex = 4
        });

        // 6. Tape counter and reset button in top-right pocket above cassette bay
        Add(new PanelPlateElement
        {
            Id = "counter_bezel",
            Bounds = new SKRect(412.0f, 96.0f, 518.0f, 130.0f),
            PlateColor = new SKColor(18, 20, 24),
            BorderColor = new SKColor(52, 56, 62),
            HasBrushedTexture = false,
            CornerRadius = 2.0f,
            ZIndex = 2
        });

        Add(new MechanicalCounterElement
        {
            Id = "counter",
            Bounds = new SKRect(420.0f, 102.0f, 480.0f, 124.0f),
            Digits = 3,
            ZIndex = 3
        });

        Add(new PushButtonElement
        {
            Id = "btn_reset_counter",
            Bounds = new SKRect(488.0f, 103.0f, 508.0f, 123.0f),
            Shape = ButtonShape.Rectangle,
            CornerRadius = 2.0f,
            Action = DeckButtonAction.ResetCounter,
            Symbol = "•",
            SymbolFontSize = 9.0f,
            ZIndex = 4
        });

        // 7. Center cassette bay and vector transport legend strip
        Add(new VesnaCassetteBayElement
        {
            Id = "cassette_bay",
            Bounds = new SKRect(256.0f, 136.0f, 518.0f, 294.0f),
            CornerRadius = 3.0f,
            WindowWidthRatio = 0.56f,
            WindowHeightRatio = 0.56f,
            DoorColor = new SKColor(204, 208, 214),
            WindowBezelColor = new SKColor(18, 20, 24),
            EmptyText = "МК-60",
            ZIndex = 3
        });

        Add(new TransportLegendPlateElement
        {
            Id = "transport_legend",
            Bounds = new SKRect(256.0f, 298.0f, 518.0f, 320.0f),
            PlateColor = new SKColor(204, 208, 214),
            BorderColor = new SKColor(86, 90, 98),
            InkColor = new SKColor(22, 24, 28),
            HasBrushedTexture = true,
            CornerRadius = 2.0f,
            IconSize = 11.5f,
            IconStrokeWidth = 1.25f,
            EdgeInset = 16.5f,
            Icons = new[]
            {
                TransportIconKind.MusicalNote,
                TransportIconKind.DownTriangleOverBar,
                TransportIconKind.DoubleLeftArrows,
                TransportIconKind.CircleDownTriangle,
                TransportIconKind.Eject,
                TransportIconKind.DoubleRightArrows,
                TransportIconKind.CircleTapeHead
            },
            ZIndex = 2
        });

        // 8. Recessed pocket and seven mechanical transport keys below legend strip
        Add(new PanelPlateElement
        {
            Id = "keys_bezel",
            Bounds = new SKRect(254.0f, 324.0f, 520.0f, 425.0f),
            PlateColor = new SKColor(14, 16, 19),
            BorderColor = new SKColor(42, 46, 52),
            HasBrushedTexture = false,
            CornerRadius = 2.0f,
            ZIndex = 3
        });

        float keyWidth = 33.0f;
        float keyGap = 5.1667f;
        float keyStartX = 256.0f;
        float keyTopY = 327.0f;
        float keyBottomY = 421.0f;

        DeckButtonAction[] keyActions =
        {
            DeckButtonAction.OpenPlaylist,
            DeckButtonAction.None,
            DeckButtonAction.Rewind,
            DeckButtonAction.Stop,
            DeckButtonAction.Play,
            DeckButtonAction.FastForward,
            DeckButtonAction.Pause
        };

        for (int i = 0; i < keyActions.Length; i++)
        {
            float x1 = keyStartX + i * (keyWidth + keyGap);
            float x2 = x1 + keyWidth;
            Add(new VesnaKeyElement
            {
                Id = $"key_{i}",
                Bounds = new SKRect(x1, keyTopY, x2, keyBottomY),
                Action = keyActions[i],
                Symbol = string.Empty,
                BodyColor = new SKColor(22, 24, 28),
                KeyWellColor = new SKColor(10, 12, 14),
                ZIndex = 4
            });
        }

        // 9. Top-right badge "ВЕСНА 211 СТЕРЕО"
        Add(new BadgeElement
        {
            Id = "badge",
            Bounds = new SKRect(534.0f, 76.0f, 710.0f, 122.0f),
            BrandText = "ВЕСНА",
            ModelTag = "211",
            SubtitleText = "С Т Е Р Е О",
            HasPlateBackground = true,
            HasEmblemMark = true,
            ZIndex = 3
        });

        // 10. Speaker grille (3 columns of oval slots)
        Add(new SpeakerGrilleElement
        {
            Id = "speaker_grille",
            Bounds = new SKRect(534.0f, 130.0f, 710.0f, 432.0f),
            Style = SpeakerGrilleStyle.RoundedSlots,
            Columns = 3,
            Rows = 15,
            PlateColor = new SKColor(204, 208, 214),
            SlotColor = new SKColor(22, 24, 28),
            ZIndex = 2
        });

        // 11. Subtle utility buttons on the upper chassis
        Add(new PushButtonElement
        {
            Id = "btn_rotate",
            Bounds = new SKRect(48.0f, 24.0f, 74.0f, 44.0f),
            Action = DeckButtonAction.RotateDeck,
            Symbol = "R",
            SymbolFontSize = 10.0f,
            Shape = ButtonShape.Rectangle,
            CornerRadius = 2.0f,
            HasBezel = false,
            ZIndex = 5
        });

        Add(new PushButtonElement
        {
            Id = "btn_minimize",
            Bounds = new SKRect(666.0f, 24.0f, 688.0f, 44.0f),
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
            Bounds = new SKRect(692.0f, 24.0f, 714.0f, 44.0f),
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