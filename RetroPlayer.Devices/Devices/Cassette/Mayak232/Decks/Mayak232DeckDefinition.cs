using RetroPlayer.Devices.Devices.Cassette.Mayak232.Widgets;
using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Devices.Devices.Cassette.Mayak232.Decks;

/// <summary>
/// Authentic master blueprint for the Mayak-232 Stereo cassette deck on a 1350x390px front fascia layout.
/// </summary>
public sealed class Mayak232DeckDefinition : DeckDefinition
{
    public Mayak232AuxState AuxState { get; } = new();

    public Mayak232DeckDefinition()
    {
        Id = "mayak-232";
        DisplayName = "Маяк-232 Стерео";
        LogicalWidth = 1380.0f;
        LogicalHeight = 430.0f;
        DefaultRotation = DeckRotation.Deg0;
        VolumeMode = DeckVolumeMode.DualChannels;

        BuildDeck();
    }

    private void BuildDeck()
    {
        BuildChassis();
        BuildVfdAndLeftKnobs();
        BuildSelectorButtons();
        BuildToneKnobsAndDinJacks();
        BuildCassetteBayAndBadge();
        BuildRightControlSection();
        BuildWindowControls();
    }

    private void BuildChassis()
    {
        Add(new Mayak232ChassisElement
        {
            Id = "chassis",
            Bounds = new SKRect(15.0f, 15.0f, 1365.0f, 405.0f),
            CornerRadius = 8.0f,
            EndCapWidth = 28.0f,
            EndCapColor = new SKColor(20, 21, 24),
            FaceplateColor = new SKColor(34, 36, 40),
            BevelColor = new SKColor(62, 66, 74),
            HasRubberFeet = true,
            ZIndex = 0
        });
    }

    private void BuildVfdAndLeftKnobs()
    {
        // Vacuum fluorescent indicator positioned on the upper-left fascia
        Add(new Mayak232VfdElement
        {
            Id = "vfd_display",
            Bounds = new SKRect(74.0f, 68.0f, 440.0f, 168.0f),
            AuxState = AuxState,
            BezelColor = new SKColor(20, 22, 26),
            ZIndex = 2
        });

        // Captions above the 4 knobs directly underneath the VFD window
        Add(new PanelPlateElement
        {
            Id = "left_knobs_legend",
            Bounds = new SKRect(74.0f, 194.0f, 440.0f, 214.0f),
            HasBackground = false,
            HasBorder = false,
            InkColor = new SKColor(220, 224, 232),
            Captions = new[]
            {
                new PanelCaption(76.0f, 14.0f, "1к.     ЗАПИСЬ     2к.", 8.4f, true, SKTextAlign.Center),
                new PanelCaption(254.0f, 14.0f, "1к.   ГРОМКОСТЬ   2к.", 8.4f, true, SKTextAlign.Center)
            },
            ZIndex = 2
        });

        float knobSize = 54.0f;
        float knobY = 216.0f;

        // 1 & 2. Left and Right Record Level knobs
        Add(new Mayak232KnobElement
        {
            Id = "knob_rec_left",
            Bounds = new SKRect(84.0f, knobY, 84.0f + knobSize, knobY + knobSize),
            Target = DeckControlTarget.None,
            DefaultValue = 0.5f,
            ZIndex = 3
        });

        Add(new Mayak232KnobElement
        {
            Id = "knob_rec_right",
            Bounds = new SKRect(162.0f, knobY, 162.0f + knobSize, knobY + knobSize),
            Target = DeckControlTarget.None,
            DefaultValue = 0.5f,
            ZIndex = 3
        });

        // 3 & 4. Left and Right Channel Volume knobs
        Add(new Mayak232KnobElement
        {
            Id = "knob_vol_left",
            Bounds = new SKRect(262.0f, knobY, 262.0f + knobSize, knobY + knobSize),
            Target = DeckControlTarget.VolumeLeft,
            DefaultValue = 0.65f,
            ZIndex = 3
        });

        Add(new Mayak232KnobElement
        {
            Id = "knob_vol_right",
            Bounds = new SKRect(340.0f, knobY, 340.0f + knobSize, knobY + knobSize),
            Target = DeckControlTarget.VolumeRight,
            DefaultValue = 0.65f,
            ZIndex = 3
        });
    }

    private void BuildSelectorButtons()
    {
        // All 6 round selector buttons placed cleanly underneath the 4 left knobs
        float startX = 94.0f;
        float stepX = 52.0f;
        float btnY = 330.0f;
        float btnSize = 24.0f;

        Add(new Mayak232ButtonElement
        {
            Id = "btn_monitor",
            Bounds = new SKRect(startX, btnY, startX + btnSize, btnY + btnSize),
            Action = DeckButtonAction.ToggleMute,
            TopIcon = Mayak232ButtonIcon.SpeakerMonitor,
            TopIconSize = 11.0f,
            TopIconOffset = 10.0f,
            ZIndex = 3
        });

        Add(new Mayak232ButtonElement
        {
            Id = "btn_noise_reduction",
            Bounds = new SKRect(startX + stepX, btnY, startX + stepX + btnSize, btnY + btnSize),
            Action = DeckButtonAction.ToggleNoiseReduction,
            Label = "ПШ",
            LabelPlacement = LabelPlacement.Top,
            LabelOffset = 6.0f,
            LabelFontSize = 8.2f,
            LabelBold = true,
            LabelColor = new SKColor(220, 224, 232),
            ZIndex = 3
        });

        Add(new Mayak232ButtonElement
        {
            Id = "btn_tape_cr",
            Bounds = new SKRect(startX + stepX * 2, btnY, startX + stepX * 2 + btnSize, btnY + btnSize),
            BoundTapeType = Mayak232TapeType.Cr,
            AuxState = AuxState,
            Label = "Cr",
            LabelPlacement = LabelPlacement.Top,
            LabelOffset = 6.0f,
            LabelFontSize = 8.4f,
            LabelBold = true,
            LabelColor = new SKColor(220, 224, 232),
            ZIndex = 3
        });

        Add(new Mayak232ButtonElement
        {
            Id = "btn_tape_fe",
            Bounds = new SKRect(startX + stepX * 3, btnY, startX + stepX * 3 + btnSize, btnY + btnSize),
            BoundTapeType = Mayak232TapeType.Fe,
            AuxState = AuxState,
            Label = "Fe",
            LabelPlacement = LabelPlacement.Top,
            LabelOffset = 6.0f,
            LabelFontSize = 8.4f,
            LabelBold = true,
            LabelColor = new SKColor(220, 224, 232),
            ZIndex = 3
        });

        Add(new Mayak232ButtonElement
        {
            Id = "btn_tape_fecr",
            Bounds = new SKRect(startX + stepX * 4, btnY, startX + stepX * 4 + btnSize, btnY + btnSize),
            BoundTapeType = Mayak232TapeType.FeCr,
            AuxState = AuxState,
            Label = "FeCr",
            LabelPlacement = LabelPlacement.Top,
            LabelOffset = 6.0f,
            LabelFontSize = 8.2f,
            LabelBold = true,
            LabelColor = new SKColor(220, 224, 232),
            ZIndex = 3
        });

        Add(new Mayak232ButtonElement
        {
            Id = "btn_input_selector",
            Bounds = new SKRect(startX + stepX * 5, btnY, startX + stepX * 5 + btnSize, btnY + btnSize),
            IsExternalInputSwitch = true,
            AuxState = AuxState,
            TopIcon = Mayak232ButtonIcon.InputSource,
            TopIconSize = 11.5f,
            TopIconOffset = 10.0f,
            ZIndex = 3
        });
    }

    private void BuildToneKnobsAndDinJacks()
    {
        // Two tone knobs (НЧ, ВЧ) located to the right of the VFD and aligned horizontally with the left knobs
        Add(new PanelPlateElement
        {
            Id = "tone_knobs_legend",
            Bounds = new SKRect(475.0f, 194.0f, 645.0f, 214.0f),
            HasBackground = false,
            HasBorder = false,
            InkColor = new SKColor(220, 224, 232),
            Captions = new[] { new PanelCaption(85.0f, 14.0f, "НЧ     ТЕМБР     ВЧ", 8.4f, true, SKTextAlign.Center) },
            ZIndex = 2
        });

        float knobSize = 54.0f;
        float toneY = 216.0f;

        Add(new Mayak232KnobElement
        {
            Id = "knob_bass",
            Bounds = new SKRect(492.0f, toneY, 492.0f + knobSize, toneY + knobSize),
            Target = DeckControlTarget.Bass,
            DefaultValue = 0.5f,
            ZIndex = 3
        });

        Add(new Mayak232KnobElement
        {
            Id = "knob_treble",
            Bounds = new SKRect(574.0f, toneY, 574.0f + knobSize, toneY + knobSize),
            Target = DeckControlTarget.Treble,
            DefaultValue = 0.5f,
            ZIndex = 3
        });

        // Three DIN-5 sockets arranged horizontally beneath the Bass & Treble knobs
        float jackY = 325.0f;
        float jackSize = 36.0f;

        Add(new Mayak232JackElement
        {
            Id = "jack_mic",
            Bounds = new SKRect(468.0f, jackY, 468.0f + jackSize, jackY + jackSize),
            TopIcon = Mayak232JackIcon.None,
            ZIndex = 3
        });

        Add(new Mayak232JackElement
        {
            Id = "jack_headphones",
            Bounds = new SKRect(536.0f, jackY, 536.0f + jackSize, jackY + jackSize),
            TopIcon = Mayak232JackIcon.Headphones,
            TopIconOffset = 10.0f,
            ZIndex = 3
        });

        Add(new Mayak232JackElement
        {
            Id = "jack_remote",
            Bounds = new SKRect(604.0f, jackY, 604.0f + jackSize, jackY + jackSize),
            TopIcon = Mayak232JackIcon.RemoteControl,
            TopIconOffset = 10.0f,
            ZIndex = 3
        });
    }

    private void BuildCassetteBayAndBadge()
    {
        // Open contoured cassette bay located in the middle-right section of the faceplate
        Add(new Mayak232CassetteBayElement
        {
            Id = "cassette_bay",
            Bounds = new SKRect(688.0f, 64.0f, 1096.0f, 284.0f),
            EmptyText = "МК-60",
            ZIndex = 3
        });

        // Factory nameplate with the Kyiv Mayak plant emblem directly underneath the cassette pocket (NO festival emblem)
        Add(new Mayak232BadgeElement
        {
            Id = "badge_mayak",
            Bounds = new SKRect(782.0f, 314.0f, 1002.0f, 360.0f),
            BrandText = "МАЯК-232",
            SubtitleText = "С Т Е Р Е О",
            BrandFontSize = 16.5f,
            SubtitleFontSize = 9.0f,
            HasEmblemMark = true,
            TextColor = new SKColor(225, 228, 234),
            ZIndex = 3
        });
    }

    private void BuildRightControlSection()
    {
        // 1. Power switch and label ("СЕТЬ") at upper right
        Add(new PanelPlateElement
        {
            Id = "power_legend",
            Bounds = new SKRect(1160.0f, 70.0f, 1236.0f, 92.0f),
            HasBackground = false,
            HasBorder = false,
            InkColor = new SKColor(220, 224, 232),
            Captions = new[] { new PanelCaption(38.0f, 14.0f, "СЕТЬ", 8.6f, true, SKTextAlign.Center) },
            ZIndex = 2
        });

        Add(new Mayak232ButtonElement
        {
            Id = "btn_power",
            Bounds = new SKRect(1258.0f, 70.0f, 1282.0f, 94.0f),
            Action = DeckButtonAction.TogglePower,
            AuxState = AuxState,
            ZIndex = 3
        });

        // 2. 3-Digit tape counter, Memory switch ("ПАМЯТЬ"), and Reset button
        Add(new PanelPlateElement
        {
            Id = "counter_legend",
            Bounds = new SKRect(1162.0f, 114.0f, 1236.0f, 130.0f),
            HasBackground = false,
            HasBorder = false,
            InkColor = new SKColor(220, 224, 232),
            Captions = new[] { new PanelCaption(37.0f, 11.0f, "ПАМЯТЬ", 8.0f, true, SKTextAlign.Center) },
            ZIndex = 2
        });

        Add(new MechanicalCounterElement
        {
            Id = "counter",
            Bounds = new SKRect(1174.0f, 136.0f, 1226.0f, 158.0f),
            Digits = 3,
            ZIndex = 3
        });

        Add(new Mayak232ButtonElement
        {
            Id = "btn_memory",
            Bounds = new SKRect(1260.0f, 138.0f, 1278.0f, 156.0f),
            IsMemorySwitch = true,
            AuxState = AuxState,
            TopIcon = Mayak232ButtonIcon.MemoryMark,
            TopIconSize = 8.0f,
            TopIconOffset = 9.0f,
            ZIndex = 3
        });

        Add(new PushButtonElement
        {
            Id = "btn_reset_counter",
            Bounds = new SKRect(1288.0f, 140.0f, 1302.0f, 154.0f),
            Action = DeckButtonAction.ResetCounter,
            Shape = ButtonShape.Circle,
            BodyColor = new SKColor(42, 45, 52),
            ZIndex = 3
        });

        // 3. Six transport keys arranged in 2 vertical columns of 3 with authentic Soviet GOST vector icons
        float btnSize = 24.0f;
        float col1X = 1184.0f;
        float col2X = 1258.0f;
        float row1Y = 216.0f;
        float row2Y = 276.0f;
        float row3Y = 336.0f;

        // Column 1: Stop (◎ with ▽), Rewind (◄◄), Record (▽/— decorative)
        Add(new Mayak232ButtonElement
        {
            Id = "btn_stop",
            Bounds = new SKRect(col1X, row1Y, col1X + btnSize, row1Y + btnSize),
            Action = DeckButtonAction.Stop,
            TopIcon = Mayak232ButtonIcon.CircleDownTriangle,
            TopIconSize = 11.5f,
            TopIconOffset = 10.0f,
            ZIndex = 3
        });

        Add(new Mayak232ButtonElement
        {
            Id = "btn_rewind",
            Bounds = new SKRect(col1X, row2Y, col1X + btnSize, row2Y + btnSize),
            Action = DeckButtonAction.Rewind,
            TopIcon = Mayak232ButtonIcon.DoubleLeftArrows,
            TopIconSize = 11.5f,
            TopIconOffset = 10.0f,
            ZIndex = 3
        });

        Add(new Mayak232ButtonElement
        {
            Id = "btn_record",
            Bounds = new SKRect(col1X, row3Y, col1X + btnSize, row3Y + btnSize),
            Action = DeckButtonAction.None,
            TopIcon = Mayak232ButtonIcon.DownTriangleOverBar,
            TopIconSize = 11.5f,
            TopIconOffset = 10.0f,
            ZIndex = 3
        });

        // Column 2: Play (⏏), FastForward (►►), Pause (○ with arcs)
        Add(new Mayak232ButtonElement
        {
            Id = "btn_play",
            Bounds = new SKRect(col2X, row1Y, col2X + btnSize, row1Y + btnSize),
            Action = DeckButtonAction.Play,
            TopIcon = Mayak232ButtonIcon.UpTriangleOverBar,
            TopIconSize = 11.5f,
            TopIconOffset = 10.0f,
            ZIndex = 3
        });

        Add(new Mayak232ButtonElement
        {
            Id = "btn_fast_forward",
            Bounds = new SKRect(col2X, row2Y, col2X + btnSize, row2Y + btnSize),
            Action = DeckButtonAction.FastForward,
            TopIcon = Mayak232ButtonIcon.DoubleRightArrows,
            TopIconSize = 11.5f,
            TopIconOffset = 10.0f,
            ZIndex = 3
        });

        Add(new Mayak232ButtonElement
        {
            Id = "btn_pause",
            Bounds = new SKRect(col2X, row3Y, col2X + btnSize, row3Y + btnSize),
            Action = DeckButtonAction.Pause,
            TopIcon = Mayak232ButtonIcon.CircleTapeHead,
            TopIconSize = 11.5f,
            TopIconOffset = 10.0f,
            ZIndex = 3
        });
    }

    private void BuildWindowControls()
    {
        Add(new PushButtonElement
        {
            Id = "btn_minimize",
            Bounds = new SKRect(1282.0f, 24.0f, 1302.0f, 40.0f),
            Action = DeckButtonAction.MinimizeWindow,
            Symbol = "-",
            SymbolFontSize = 11.0f,
            Shape = ButtonShape.Rectangle,
            CornerRadius = 2.0f,
            HasBezel = false,
            BodyColor = new SKColor(40, 42, 48),
            ZIndex = 5
        });

        Add(new PushButtonElement
        {
            Id = "btn_close",
            Bounds = new SKRect(1306.0f, 24.0f, 1326.0f, 40.0f),
            Action = DeckButtonAction.CloseWindow,
            Symbol = "X",
            SymbolFontSize = 9.5f,
            Shape = ButtonShape.Rectangle,
            CornerRadius = 2.0f,
            HasBezel = false,
            BodyColor = new SKColor(40, 42, 48),
            ZIndex = 5
        });
    }

}