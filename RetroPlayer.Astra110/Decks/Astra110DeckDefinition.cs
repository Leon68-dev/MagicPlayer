using RetroPlayer.Astra110.Widgets;
using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Astra110.Decks;

/// <summary>
/// Authentic procedural blueprint for the Astra-110-1 stereo reel-to-reel tape deck.
/// </summary>
public sealed class Astra110DeckDefinition : DeckDefinition
{
    public Astra110SpeedState SpeedState { get; } = new();
    public Astra110TransportState TransportState { get; } = new();
    public Astra110TrackSwitchState TrackState { get; } = new();
    public Astra110DecorativeButtonsState DecorativeState { get; } = new();
    public ReelSelectionState ReelState { get; } = new() { CurrentStyle = ReelStyle.FourRectangularSlots };

    public Astra110DeckDefinition()
    {
        Id = "astra-110-1";
        DisplayName = "Астра-110-1 стерео";
        LogicalWidth = 1140.0f;
        LogicalHeight = 1070.0f;
        DefaultRotation = DeckRotation.Deg0;
        VolumeMode = DeckVolumeMode.DualChannels;

        BuildDeck();
    }

    private void BuildDeck()
    {
        // 1. Front-on orthographic charcoal cabinet with brushed aluminum tiers and rubber feet
        Add(new Astra110ChassisElement
        {
            Id = "chassis",
            Bounds = new SKRect(24.0f, 24.0f, 1116.0f, 1034.0f),
            CornerRadius = 4.0f,
            HasRubberFeet = false,
            HasDropShadow = true,
            ZIndex = 0
        });

        // 2. Silkscreen labels, fader scales, and pure vector GOST symbols
        Add(new Astra110SilkscreenElement
        {
            Id = "silkscreen",
            Bounds = new SKRect(0.0f, 0.0f, 1140.0f, 1070.0f),
            ZIndex = 1
        });

        // 3. Middle bar: 3-digit mechanical counter and black reset button
        Add(new MechanicalCounterElement
        {
            Id = "counter",
            Bounds = new SKRect(872.0f, 620.0f, 950.0f, 646.0f),
            Digits = 3,
            ZIndex = 2
        });

        Add(new Astra110PushButtonElement
        {
            Id = "btn_reset_counter",
            Bounds = new SKRect(954.0f, 621.0f, 982.0f, 645.0f),
            ButtonStyle = Astra110ButtonStyle.CounterResetBlackKey,
            Action = DeckButtonAction.ResetCounter,
            ZIndex = 2
        });

        // 4. Lower-left module: Input/Speaker/Mute column, Dual Tone sliders, Dual Volume sliders, Track/Monitor column
        Add(new Astra110PushButtonElement
        {
            Id = "btn_input_source",
            Bounds = new SKRect(67.0f, 795.0f, 101.0f, 829.0f),
            DecorativeState = DecorativeState,
            DecorativeRole = Astra110DecorativeButtonRole.InputSource,
            ZIndex = 2
        });

        Add(new Astra110PushButtonElement
        {
            Id = "btn_speaker_switch",
            Bounds = new SKRect(67.0f, 859.0f, 101.0f, 893.0f),
            DecorativeState = DecorativeState,
            DecorativeRole = Astra110DecorativeButtonRole.SpeakerSwitch,
            ZIndex = 2
        });

        Add(new Astra110PushButtonElement
        {
            Id = "btn_mute",
            Bounds = new SKRect(67.0f, 923.0f, 101.0f, 957.0f),
            Action = DeckButtonAction.ToggleMute,
            ZIndex = 2
        });

        Add(new Astra110SliderElement
        {
            Id = "slider_bass",
            Bounds = new SKRect(148.0f, 774.0f, 178.0f, 976.0f),
            Target = DeckControlTarget.Bass,
            DefaultValue = 0.50f,
            ShowScale = false,
            KnobWidth = 24.0f,
            KnobHeight = 18.0f,
            ZIndex = 2
        });

        Add(new Astra110SliderElement
        {
            Id = "slider_treble",
            Bounds = new SKRect(192.0f, 774.0f, 222.0f, 976.0f),
            Target = DeckControlTarget.Treble,
            DefaultValue = 0.50f,
            ShowScale = false,
            KnobWidth = 24.0f,
            KnobHeight = 18.0f,
            ZIndex = 2
        });

        Add(new Astra110SliderElement
        {
            Id = "slider_vol_left",
            Bounds = new SKRect(240.0f, 774.0f, 270.0f, 976.0f),
            Target = DeckControlTarget.VolumeLeft,
            DefaultValue = 0.75f,
            ShowScale = false,
            KnobWidth = 24.0f,
            KnobHeight = 18.0f,
            ZIndex = 2
        });

        Add(new Astra110SliderElement
        {
            Id = "slider_vol_right",
            Bounds = new SKRect(284.0f, 774.0f, 314.0f, 976.0f),
            Target = DeckControlTarget.VolumeRight,
            DefaultValue = 0.75f,
            ShowScale = false,
            KnobWidth = 24.0f,
            KnobHeight = 18.0f,
            ZIndex = 2
        });

        Add(new Astra110PushButtonElement
        {
            Id = "btn_track_14",
            Bounds = new SKRect(351.0f, 795.0f, 385.0f, 829.0f),
            TrackState = TrackState,
            TrackSlot = Astra110TrackSlot.Track14,
            ZIndex = 2
        });

        Add(new Astra110PushButtonElement
        {
            Id = "btn_track_32",
            Bounds = new SKRect(351.0f, 859.0f, 385.0f, 893.0f),
            TrackState = TrackState,
            TrackSlot = Astra110TrackSlot.Track32,
            ZIndex = 2
        });

        Add(new Astra110PushButtonElement
        {
            Id = "btn_tape_monitor",
            Bounds = new SKRect(351.0f, 923.0f, 385.0f, 957.0f),
            DecorativeState = DecorativeState,
            DecorativeRole = Astra110DecorativeButtonRole.TapeMonitor,
            ZIndex = 2
        });

        // 5. Lower-center module: Peak LEDs, Dual white VU meters, and decorative Record Level horizontal faders
        Add(new PeakLedElement
        {
            Id = "led_peak_left",
            Bounds = new SKRect(491.0f, 738.0f, 501.0f, 748.0f),
            Source = DeckIndicatorSource.PeakLeft,
            LedColor = new SKColor(224, 42, 34),
            OffColor = new SKColor(96, 26, 24),
            ZIndex = 2
        });

        Add(new PeakLedElement
        {
            Id = "led_peak_right",
            Bounds = new SKRect(647.0f, 738.0f, 657.0f, 748.0f),
            Source = DeckIndicatorSource.PeakRight,
            LedColor = new SKColor(224, 42, 34),
            OffColor = new SKColor(96, 26, 24),
            ZIndex = 2
        });

        Add(new Astra110VuMeterElement
        {
            Id = "vu_left",
            Bounds = new SKRect(428.0f, 778.0f, 566.0f, 906.0f),
            Source = DeckIndicatorSource.LeftChannel,
            ZIndex = 2
        });

        Add(new Astra110VuMeterElement
        {
            Id = "vu_right",
            Bounds = new SKRect(582.0f, 778.0f, 720.0f, 906.0f),
            Source = DeckIndicatorSource.RightChannel,
            ZIndex = 2
        });

        Add(new Astra110SliderElement
        {
            Id = "slider_rec_left",
            Bounds = new SKRect(430.0f, 926.0f, 564.0f, 974.0f),
            IsHorizontal = true,
            ShowScale = true,
            ScaleColor = new SKColor(28, 30, 34),
            KnobWidth = 15.0f,
            KnobHeight = 24.0f,
            Target = DeckControlTarget.None,
            DefaultValue = 0.50f,
            DecorativeState = DecorativeState,
            DecorativeRole = Astra110DecorativeSliderRole.RecordLevelLeft,
            ZIndex = 2
        });

        Add(new Astra110SliderElement
        {
            Id = "slider_rec_right",
            Bounds = new SKRect(584.0f, 926.0f, 718.0f, 974.0f),
            IsHorizontal = true,
            ShowScale = true,
            ScaleColor = new SKColor(28, 30, 34),
            KnobWidth = 15.0f,
            KnobHeight = 24.0f,
            Target = DeckControlTarget.None,
            DefaultValue = 0.50f,
            DecorativeState = DecorativeState,
            DecorativeRole = Astra110DecorativeSliderRole.RecordLevelRight,
            ZIndex = 2
        });

        // 6. Lower-right module: Play/Pause/Record column, enlarged 5-pos Transport dial, shifted Green Power LED and Power button
        Add(new Astra110PushButtonElement
        {
            Id = "btn_play_resume",
            Bounds = new SKRect(759.0f, 795.0f, 793.0f, 829.0f),
            Action = DeckButtonAction.Play,
            ZIndex = 2
        });

        Add(new Astra110PushButtonElement
        {
            Id = "btn_pause",
            Bounds = new SKRect(759.0f, 859.0f, 793.0f, 893.0f),
            Action = DeckButtonAction.Pause,
            ZIndex = 2
        });

        Add(new Astra110PushButtonElement
        {
            Id = "btn_record",
            Bounds = new SKRect(759.0f, 923.0f, 793.0f, 957.0f),
            HasRedCenterDot = true,
            DecorativeState = DecorativeState,
            DecorativeRole = Astra110DecorativeButtonRole.RecordLatch,
            ZIndex = 2
        });

        Add(new Astra110TransportDialElement
        {
            Id = "dial_transport",
            Bounds = new SKRect(816.0f, 736.0f, 1042.0f, 972.0f),
            TransportState = TransportState,
            Action = DeckButtonAction.PlayPause,
            ZIndex = 2
        });

        Add(new PeakLedElement
        {
            Id = "led_power",
            Bounds = new SKRect(1048.0f, 826.0f, 1064.0f, 842.0f),
            Source = DeckIndicatorSource.Power,
            LedColor = new SKColor(52, 224, 92),
            OffColor = new SKColor(20, 56, 28),
            ZIndex = 2
        });

        Add(new Astra110PushButtonElement
        {
            Id = "btn_power",
            Bounds = new SKRect(1039.0f, 923.0f, 1073.0f, 957.0f),
            Action = DeckButtonAction.TogglePower,
            ZIndex = 2
        });

        // 7. Two translucent 496px reels with shared style cycling on the left mounted spool
        Add(new Astra110ReelElement
        {
            Id = "reel_left",
            Bounds = new SKRect(66.0f, 46.0f, 562.0f, 542.0f),
            IsTakeUpReel = false,
            UseTensionRoller = true,
            TensionRollerPoint = new SKPoint(232.0f, 524.0f),
            TurntableRadius = 114.0f,
            TapeGuidePoint = new SKPoint(404.0f, 634.0f),
            ReelState = ReelState,
            CycleStyleOnClick = true,
            ZIndex = 3
        });

        Add(new Astra110ReelElement
        {
            Id = "reel_right",
            Bounds = new SKRect(578.0f, 46.0f, 1074.0f, 542.0f),
            IsTakeUpReel = true,
            UseTensionRoller = false,
            TurntableRadius = 114.0f,
            TapeGuidePoint = new SKPoint(736.0f, 622.0f),
            ReelState = ReelState,
            CycleStyleOnClick = false,
            ZIndex = 3
        });

        // 8. Tape speed lever switch (9 / 19) above the middle bar
        Add(new Astra110SpeedSwitchElement
        {
            Id = "switch_speed",
            Bounds = new SKRect(148.0f, 584.0f, 280.0f, 682.0f),
            SpeedState = SpeedState,
            ZIndex = 3
        });

        // 9. Central head block ("стерео / астра•110•1") and left tension guide roller
        Add(new Astra110HeadBlockElement
        {
            Id = "head_block",
            Bounds = new SKRect(402.0f, 554.0f, 738.0f, 706.0f),
            TensionRollerCenter = new SKPoint(232.0f, 524.0f),
            TensionRollerRadius = 10.5f,
            ZIndex = 4
        });

        // 10. Subtle window utility buttons (- and X) in the top-right corner
        Add(new PushButtonElement
        {
            Id = "btn_minimize",
            Bounds = new SKRect(1042.0f, 40.0f, 1064.0f, 62.0f),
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
            Bounds = new SKRect(1068.0f, 40.0f, 1090.0f, 62.0f),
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