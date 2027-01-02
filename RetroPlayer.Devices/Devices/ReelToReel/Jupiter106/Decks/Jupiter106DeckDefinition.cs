using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using RetroPlayer.Elements.Rendering.Widgets;
using RetroPlayer.Devices.Devices.ReelToReel.Jupiter106.Widgets;
using SkiaSharp;

namespace RetroPlayer.Devices.Devices.ReelToReel.Jupiter106.Decks;

/// <summary>
/// Authentic procedural blueprint for the Jupiter MK-106S vertical reel-to-reel stereo tape deck.
/// </summary>
public sealed class Jupiter106DeckDefinition : DeckDefinition
{
    public Jupiter106ModeDialState ModeDialState { get; } = new();
    public Jupiter106TransportState TransportState { get; } = new();
    public Jupiter106MonoSwitchState MonoState { get; } = new();
    public Jupiter106DecorativeButtonsState DecorativeState { get; } = new();
    public Jupiter106EqualizerState EqualizerState { get; } = new();
    public ReelSelectionState ReelState { get; } = new() { CurrentStyle = ReelStyle.ThreeRectangularSlots };

    public Jupiter106DeckDefinition()
    {
        Id = "jupiter-mk106s";
        DisplayName = "Юпитер МК-106С";
        LogicalWidth = 1120.0f;
        LogicalHeight = 1150.0f;
        DefaultRotation = DeckRotation.Deg0;
        VolumeMode = DeckVolumeMode.MasterAndBalance;

        BuildDeck();
    }

    private void BuildDeck()
    {
        // 1. Dark graphite metallic three-tier cabinet with side trim, top bezel, and bottom rubber feet
        Add(new Jupiter106ChassisElement
        {
            Id = "chassis",
            Bounds = new SKRect(22.0f, 24.0f, 1098.0f, 1114.0f),
            CornerRadius = 3.0f,
            BodyColor = new SKColor(82, 83, 81),
            BevelColor = new SKColor(125, 127, 128),
            HasRubberFeet = false,
            HasDropShadow = true,
            ZIndex = 0
        });

        // 2. Silkscreen labels, equalizer dB grid, headphone jack, blue insert, and pure vector icons
        Add(new Jupiter106SilkscreenElement
        {
            Id = "silkscreen",
            Bounds = new SKRect(0.0f, 0.0f, 1120.0f, 1150.0f),
            ZIndex = 1
        });

        // 3. Top 3-digit mechanical tape counter and reset key centered between the reels
        Add(new MechanicalCounterElement
        {
            Id = "counter",
            Bounds = new SKRect(491.0f, 49.0f, 581.0f, 76.0f),
            Digits = 3,
            ZIndex = 2
        });

        Add(new Jupiter106PushButtonElement
        {
            Id = "btn_reset_counter",
            Bounds = new SKRect(593.0f, 51.0f, 619.0f, 74.0f),
            ButtonStyle = Jupiter106ButtonStyle.BlackCapKey,
            Action = DeckButtonAction.ResetCounter,
            ZIndex = 2
        });

        // 4. Middle tier: blue СЕТЬ power button, 9.5/19/УСИЛИТЕЛЬ selector, decorative red record tab, transport lever, and ПАУЗА
        Add(new Jupiter106PushButtonElement
        {
            Id = "btn_power",
            Bounds = new SKRect(80.0f, 666.0f, 112.0f, 698.0f),
            ButtonStyle = Jupiter106ButtonStyle.PowerBlueSquare,
            Action = DeckButtonAction.TogglePower,
            ZIndex = 2
        });

        Add(new Jupiter106SelectorSwitchElement
        {
            Id = "selector_mode",
            Bounds = new SKRect(142.0f, 594.0f, 314.0f, 762.0f),
            Role = Jupiter106SelectorRole.ModeDial,
            ModeDialState = ModeDialState,
            ZIndex = 2
        });

        Add(new Jupiter106PushButtonElement
        {
            Id = "btn_record_safety",
            Bounds = new SKRect(762.0f, 674.0f, 778.0f, 706.0f),
            ButtonStyle = Jupiter106ButtonStyle.RecordRedSlim,
            DecorativeState = DecorativeState,
            DecorativeRole = Jupiter106DecorativeButtonRole.RecordSafety,
            Action = DeckButtonAction.None,
            ZIndex = 2
        });

        Add(new Jupiter106SelectorSwitchElement
        {
            Id = "selector_transport",
            Bounds = new SKRect(796.0f, 594.0f, 968.0f, 762.0f),
            Role = Jupiter106SelectorRole.TransportControl,
            TransportState = TransportState,
            Action = DeckButtonAction.PlayPause,
            ZIndex = 2
        });

        Add(new Jupiter106PushButtonElement
        {
            Id = "btn_pause",
            Bounds = new SKRect(1002.0f, 668.0f, 1036.0f, 694.0f),
            ButtonStyle = Jupiter106ButtonStyle.BlackCapKey,
            Action = DeckButtonAction.Pause,
            ZIndex = 2
        });

        // 5. Lower-left 5-band graphic equalizer (40 Hz, 125 Hz, 630 Hz, 4 kHz, 14 kHz)
        Add(new Jupiter106EqualizerSliderElement
        {
            Id = "eq_40",
            Bounds = new SKRect(122.0f, 879.0f, 154.0f, 1081.0f),
            EqualizerState = EqualizerState,
            Band = Jupiter106EqBand.Hz40,
            ZIndex = 2
        });

        Add(new Jupiter106EqualizerSliderElement
        {
            Id = "eq_125",
            Bounds = new SKRect(192.0f, 879.0f, 224.0f, 1081.0f),
            EqualizerState = EqualizerState,
            Band = Jupiter106EqBand.Hz125,
            ZIndex = 2
        });

        Add(new Jupiter106EqualizerSliderElement
        {
            Id = "eq_630",
            Bounds = new SKRect(262.0f, 879.0f, 294.0f, 1081.0f),
            EqualizerState = EqualizerState,
            Band = Jupiter106EqBand.Hz630,
            ZIndex = 2
        });

        Add(new Jupiter106EqualizerSliderElement
        {
            Id = "eq_4k",
            Bounds = new SKRect(332.0f, 879.0f, 364.0f, 1081.0f),
            EqualizerState = EqualizerState,
            Band = Jupiter106EqBand.Khz4,
            ZIndex = 2
        });

        Add(new Jupiter106EqualizerSliderElement
        {
            Id = "eq_14k",
            Bounds = new SKRect(402.0f, 879.0f, 434.0f, 1081.0f),
            EqualizerState = EqualizerState,
            Band = Jupiter106EqBand.Khz14,
            ZIndex = 2
        });

        // 6. Center rotary controls: Master Volume (0..10) and Balance (5..0..5 ЛК/ПК)
        Add(new Jupiter106KnobElement
        {
            Id = "knob_volume",
            Bounds = new SKRect(468.0f, 822.0f, 600.0f, 954.0f),
            Target = DeckControlTarget.MasterVolume,
            DefaultValue = 0.70f,
            ScaleKind = Jupiter106KnobScaleKind.ZeroToTen,
            ScaleColor = new SKColor(235, 236, 238),
            ZIndex = 2
        });

        Add(new Jupiter106KnobElement
        {
            Id = "knob_balance",
            Bounds = new SKRect(474.0f, 978.0f, 594.0f, 1098.0f),
            Target = DeckControlTarget.Balance,
            DefaultValue = 0.50f,
            ScaleKind = Jupiter106KnobScaleKind.BalanceFiveZeroFive,
            ScaleColor = new SKColor(235, 236, 238),
            ZIndex = 2
        });

        // 7. Button column: active MONO I / MONO II / СТЕРЕО radio latches + decorative КОНТРОЛЬ key
        Add(new Jupiter106PushButtonElement
        {
            Id = "btn_mono_1",
            Bounds = new SKRect(620.0f, 840.0f, 650.0f, 864.0f),
            ButtonStyle = Jupiter106ButtonStyle.BlackCapKey,
            MonoState = MonoState,
            MonoSlot = Jupiter106MonoSelection.Mono1,
            ZIndex = 2
        });

        Add(new Jupiter106PushButtonElement
        {
            Id = "btn_mono_2",
            Bounds = new SKRect(620.0f, 892.0f, 650.0f, 916.0f),
            ButtonStyle = Jupiter106ButtonStyle.BlackCapKey,
            MonoState = MonoState,
            MonoSlot = Jupiter106MonoSelection.Mono2,
            ZIndex = 2
        });

        Add(new Jupiter106PushButtonElement
        {
            Id = "btn_stereo",
            Bounds = new SKRect(620.0f, 968.0f, 650.0f, 992.0f),
            ButtonStyle = Jupiter106ButtonStyle.BlackCapKey,
            MonoState = MonoState,
            MonoSlot = Jupiter106MonoSelection.Stereo,
            ZIndex = 2
        });

        Add(new Jupiter106PushButtonElement
        {
            Id = "btn_control",
            Bounds = new SKRect(620.0f, 1024.0f, 650.0f, 1048.0f),
            ButtonStyle = Jupiter106ButtonStyle.BlackCapKey,
            DecorativeState = DecorativeState,
            DecorativeRole = Jupiter106DecorativeButtonRole.ControlMonitor,
            Action = DeckButtonAction.None,
            ZIndex = 2
        });

        // 8. Lower-right panel: Dual-channel VFD level meter and decorative Record Level knobs (ЛК / ПК)
        Add(new Jupiter106VfdMeterElement
        {
            Id = "vfd_meter",
            Bounds = new SKRect(756.0f, 836.0f, 1056.0f, 934.0f),
            ZIndex = 2
        });

        Add(new Jupiter106KnobElement
        {
            Id = "knob_rec_left",
            Bounds = new SKRect(758.0f, 980.0f, 882.0f, 1104.0f),
            Target = DeckControlTarget.None,
            DefaultValue = 0.50f,
            ScaleKind = Jupiter106KnobScaleKind.ZeroToTen,
            ScaleColor = new SKColor(235, 236, 238),
            ZIndex = 2
        });

        Add(new Jupiter106KnobElement
        {
            Id = "knob_rec_right",
            Bounds = new SKRect(930.0f, 980.0f, 1054.0f, 1104.0f),
            Target = DeckControlTarget.None,
            DefaultValue = 0.50f,
            ScaleKind = Jupiter106KnobScaleKind.ZeroToTen,
            ScaleColor = new SKColor(235, 236, 238),
            ZIndex = 2
        });

        // 9. Two translucent 496px reels with shared library style cycling on the left mounted spool
        Add(new Jupiter106ReelElement
        {
            Id = "reel_left",
            Bounds = new SKRect(52.0f, 56.0f, 548.0f, 552.0f),
            IsTakeUpReel = false,
            UseTensionRoller = true,
            TensionRollerPoint = new SKPoint(333.0f, 633.0f),
            TurntableRadius = 118.0f,
            TapeGuidePoint = new SKPoint(378.0f, 674.0f),
            ReelState = ReelState,
            CycleStyleOnClick = true,
            ZIndex = 3
        });

        Add(new Jupiter106ReelElement
        {
            Id = "reel_right",
            Bounds = new SKRect(572.0f, 56.0f, 1068.0f, 552.0f),
            IsTakeUpReel = true,
            UseTensionRoller = false,
            TurntableRadius = 118.0f,
            TapeGuidePoint = new SKPoint(742.0f, 674.0f),
            ReelState = ReelState,
            CycleStyleOnClick = false,
            ZIndex = 3
        });

        // 10. Central raised head block (Юпитер / ЭКВАЛАЙЗЕР СКВОЗНОЙ КАНАЛ / МК-106С) + left tension roller above the tape endpoints
        Add(new Jupiter106HeadBlockElement
        {
            Id = "head_block",
            Bounds = new SKRect(374.0f, 562.0f, 746.0f, 792.0f),
            TensionRollerCenter = new SKPoint(344.0f, 624.0f),
            TensionRollerRadius = 16.0f,
            ZIndex = 4
        });

        // 11. Subtle window utility buttons (- and X) in the top-right corner
        Add(new PushButtonElement
        {
            Id = "btn_minimize",
            Bounds = new SKRect(1034.0f, 34.0f, 1058.0f, 56.0f),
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
            Bounds = new SKRect(1062.0f, 34.0f, 1086.0f, 56.0f),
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