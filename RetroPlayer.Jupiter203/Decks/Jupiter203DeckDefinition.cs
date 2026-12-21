using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using RetroPlayer.Elements.Rendering.Widgets;
using RetroPlayer.Jupiter203.Widgets;
using SkiaSharp;

namespace RetroPlayer.Jupiter203.Decks;

/// <summary>
/// Authentic procedural blueprint for the Jupiter-203 Stereo vertical reel-to-reel tape deck using Nota-sized 496px reels.
/// </summary>
public sealed class Jupiter203DeckDefinition : DeckDefinition
{
    public JupiterModeDialState ModeDialState { get; } = new();
    public JupiterTrackSwitchState TrackState { get; } = new();
    public JupiterTransportState TransportState { get; } = new();
    public JupiterDecorativeButtonsState DecorativeState { get; } = new();
    public ReelSelectionState ReelState { get; } = new() { CurrentStyle = ReelStyle.ThreeRectangularSlots };

    public Jupiter203DeckDefinition()
    {
        Id = "jupiter-203";
        DisplayName = "Юпитер-203 Стерео";
        LogicalWidth = 1120.0f;
        LogicalHeight = 1180.0f;
        DefaultRotation = DeckRotation.Deg0;
        VolumeMode = DeckVolumeMode.MasterAndBalance;

        BuildDeck();
    }

    private void BuildDeck()
    {
        // 1. Polished dark mahogany/walnut cabinet with top carry handle, rubber feet, and nearly-black front panel
        Add(new JupiterChassisElement
        {
            Id = "chassis",
            Bounds = new SKRect(20.0f, 52.0f, 1100.0f, 1136.0f),
            CornerRadius = 4.0f,
            WoodColor = new SKColor(102, 40, 22),
            BodyColor = new SKColor(22, 23, 25),
            BevelColor = new SKColor(68, 72, 78),
            HasRubberFeet = false,
            HasDropShadow = true,
            ZIndex = 0
        });

        // 2. Two 3-window translucent reels sized identically to Nota-203 (496x496)
        Add(new JupiterReelElement
        {
            Id = "reel_left",
            Bounds = new SKRect(56.0f, 102.0f, 552.0f, 598.0f),
            IsTakeUpReel = false,
            TurntableRadius = 118.0f,
            TapeGuidePoint = new SKPoint(396.0f, 692.0f),
            ReelState = ReelState,
            CycleStyleOnClick = true,
            FlangeColor = new SKColor(152, 158, 166, 118),
            FlangeRimColor = new SKColor(226, 230, 236, 185),
            ZIndex = 1
        });

        Add(new JupiterReelElement
        {
            Id = "reel_right",
            Bounds = new SKRect(568.0f, 102.0f, 1064.0f, 598.0f),
            IsTakeUpReel = true,
            TurntableRadius = 118.0f,
            TapeGuidePoint = new SKPoint(724.0f, 692.0f),
            ReelState = ReelState,
            CycleStyleOnClick = false,
            FlangeColor = new SKColor(152, 158, 166, 118),
            FlangeRimColor = new SKColor(226, 230, 236, 185),
            ZIndex = 1
        });

        // 3. Mechanical 3-digit counter and reset button centered at the top between the reels
        Add(new MechanicalCounterElement
        {
            Id = "counter",
            Bounds = new SKRect(492.0f, 109.0f, 584.0f, 137.0f),
            Digits = 3,
            ZIndex = 2
        });

        Add(new JupiterPushButtonElement
        {
            Id = "btn_reset_counter",
            Bounds = new SKRect(600.0f, 111.0f, 624.0f, 135.0f),
            Action = DeckButtonAction.ResetCounter,
            ZIndex = 2
        });

        // 4. Central raised magnetic head block (ЮПИТЕР + bird emblem / СТЕРЕО 203)
        Add(new JupiterHeadBlockElement
        {
            Id = "head_block",
            Bounds = new SKRect(396.0f, 594.0f, 724.0f, 816.0f),
            ZIndex = 3
        });

        // 5. Pure vector icons, dividing lines, headphone jack cap, and silkscreen captions
        Add(new JupiterSilkscreenElement
        {
            Id = "silkscreen",
            Bounds = new SKRect(0.0f, 0.0f, 1120.0f, 1180.0f),
            ZIndex = 3
        });

        // 6. Middle-left decorative mode dial (ВЫКЛ / 19 / 9 / У) and middle-right active transport lever + Pause pin
        Add(new JupiterSelectorSwitchElement
        {
            Id = "selector_mode",
            Bounds = new SKRect(118.0f, 622.0f, 336.0f, 790.0f),
            Role = JupiterSelectorRole.ModeDial,
            ModeDialState = ModeDialState,
            ZIndex = 4
        });

        Add(new JupiterSelectorSwitchElement
        {
            Id = "selector_transport",
            Bounds = new SKRect(754.0f, 622.0f, 974.0f, 790.0f),
            Role = JupiterSelectorRole.TransportControl,
            TransportState = TransportState,
            Action = DeckButtonAction.PlayPause,
            ZIndex = 4
        });

        Add(new JupiterPushButtonElement
        {
            Id = "btn_pause",
            Bounds = new SKRect(992.0f, 712.0f, 1016.0f, 736.0f),
            Action = DeckButtonAction.Pause,
            ZIndex = 4
        });

        // 7. Lower-left panel: MasterVolume, Treble (ВЧ), Bass (НЧ), decorative Balance, Speaker Mute, and decorative Autostop
        Add(new JupiterKnobElement
        {
            Id = "knob_volume",
            Bounds = new SKRect(88.0f, 860.0f, 200.0f, 972.0f),
            Target = DeckControlTarget.MasterVolume,
            DefaultValue = 0.70f,
            ScaleKind = JupiterKnobScaleKind.ZeroToEight,
            ScaleColor = new SKColor(230, 232, 236),
            ZIndex = 4
        });

        Add(new JupiterKnobElement
        {
            Id = "knob_treble",
            Bounds = new SKRect(216.0f, 860.0f, 328.0f, 972.0f),
            Target = DeckControlTarget.Treble,
            DefaultValue = 0.50f,
            ScaleKind = JupiterKnobScaleKind.SymmetricFourZeroFour,
            ScaleColor = new SKColor(230, 232, 236),
            ZIndex = 4
        });

        Add(new JupiterKnobElement
        {
            Id = "knob_bass",
            Bounds = new SKRect(344.0f, 860.0f, 456.0f, 972.0f),
            Target = DeckControlTarget.Bass,
            DefaultValue = 0.50f,
            ScaleKind = JupiterKnobScaleKind.SymmetricFourZeroFour,
            ScaleColor = new SKColor(230, 232, 236),
            ZIndex = 4
        });

        Add(new JupiterKnobElement
        {
            Id = "knob_balance",
            Bounds = new SKRect(472.0f, 860.0f, 584.0f, 972.0f),
            Target = DeckControlTarget.Balance,
            DefaultValue = 0.50f,
            ScaleKind = JupiterKnobScaleKind.SymmetricFourZeroFour,
            ScaleColor = new SKColor(230, 232, 236),
            ZIndex = 4
        });

        Add(new JupiterPushButtonElement
        {
            Id = "btn_mute",
            Bounds = new SKRect(216.0f, 1032.0f, 240.0f, 1056.0f),
            Action = DeckButtonAction.ToggleMute,
            ZIndex = 4
        });

        Add(new JupiterPushButtonElement
        {
            Id = "btn_autostop",
            Bounds = new SKRect(514.0f, 1032.0f, 538.0f, 1056.0f),
            DecorativeState = DecorativeState,
            IsAutostopButton = true,
            Action = DeckButtonAction.None,
            ZIndex = 4
        });

        // 8. Lower-middle panel: Mutually exclusive 1-4 / 3-2 / Stereo radio group and decorative Record key
        Add(new JupiterPushButtonElement
        {
            Id = "btn_track_14",
            Bounds = new SKRect(624.0f, 836.0f, 648.0f, 860.0f),
            TrackState = TrackState,
            TrackMode = JupiterTrackButtonMode.Track14,
            ZIndex = 4
        });

        Add(new JupiterPushButtonElement
        {
            Id = "btn_track_32",
            Bounds = new SKRect(624.0f, 878.0f, 648.0f, 902.0f),
            TrackState = TrackState,
            TrackMode = JupiterTrackButtonMode.Track32,
            ZIndex = 4
        });

        Add(new JupiterPushButtonElement
        {
            Id = "btn_stereo",
            Bounds = new SKRect(624.0f, 920.0f, 648.0f, 944.0f),
            TrackState = TrackState,
            TrackMode = JupiterTrackButtonMode.Stereo,
            ZIndex = 4
        });

        Add(new JupiterPushButtonElement
        {
            Id = "btn_record",
            Bounds = new SKRect(634.0f, 1018.0f, 688.0f, 1064.0f),
            ButtonStyle = JupiterButtonStyle.RecordKey,
            DecorativeState = DecorativeState,
            IsRecordButton = true,
            Action = DeckButtonAction.None,
            ZIndex = 4
        });

        // 9. Lower-right panel: Twin illuminated VU meters and decorative Record Level knobs (I and II)
        Add(new JupiterVuMeterElement
        {
            Id = "vu_1",
            Bounds = new SKRect(756.0f, 832.0f, 878.0f, 910.0f),
            Source = DeckIndicatorSource.LeftChannel,
            ZIndex = 4
        });

        Add(new JupiterVuMeterElement
        {
            Id = "vu_2",
            Bounds = new SKRect(906.0f, 832.0f, 1028.0f, 910.0f),
            Source = DeckIndicatorSource.RightChannel,
            ZIndex = 4
        });

        Add(new JupiterKnobElement
        {
            Id = "knob_rec_1",
            Bounds = new SKRect(761.0f, 966.0f, 873.0f, 1078.0f),
            Target = DeckControlTarget.None,
            DefaultValue = 0.50f,
            ScaleKind = JupiterKnobScaleKind.ZeroToEight,
            ScaleColor = new SKColor(230, 232, 236),
            ZIndex = 4
        });

        Add(new JupiterKnobElement
        {
            Id = "knob_rec_2",
            Bounds = new SKRect(911.0f, 966.0f, 1023.0f, 1078.0f),
            Target = DeckControlTarget.None,
            DefaultValue = 0.50f,
            ScaleKind = JupiterKnobScaleKind.ZeroToEight,
            ScaleColor = new SKColor(230, 232, 236),
            ZIndex = 4
        });

        // 10. Subtle window utility buttons (- and X) in the top-right corner
        Add(new PushButtonElement
        {
            Id = "btn_minimize",
            Bounds = new SKRect(1044.0f, 14.0f, 1068.0f, 36.0f),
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
            Bounds = new SKRect(1074.0f, 14.0f, 1098.0f, 36.0f),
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