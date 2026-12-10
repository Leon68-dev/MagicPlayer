using MagicPlayer.Elements.Models;
using MagicPlayer.Elements.Rendering.Abstractions;
using MagicPlayer.Elements.Rendering.Widgets;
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
        Add(new ChassisElement
        {
            Id = "chassis",
            Bounds = new SKRect(30.0f, 15.0f, 730.0f, 455.0f),
            CornerRadius = 8.0f,
            BodyColor = new SKColor(32, 34, 38),
            BevelColor = new SKColor(78, 82, 90),
            HasRubberFeet = true,
            ZIndex = 0
        });

        Add(new HandleElement
        {
            Id = "handle",
            Bounds = new SKRect(30.0f, 448.0f, 730.0f, 520.0f),
            IsBottomAttached = true,
            ArmWidth = 18.0f,
            BarThickness = 22.0f,
            CornerRadius = 6.0f,
            HasGripRibs = true,
            HasMetallicMounts = true,
            HandleColor = new SKColor(26, 28, 32),
            ZIndex = 1
        });

        // 2. Left brushed aluminum control plate
        Add(new PanelPlateElement
        {
            Id = "left_plate",
            Bounds = new SKRect(48.0f, 35.0f, 298.0f, 438.0f),
            PlateColor = new SKColor(204, 208, 214),
            BorderColor = new SKColor(86, 90, 98),
            InkColor = new SKColor(28, 30, 34),
            HasBrushedTexture = true,
            CornerRadius = 4.0f,
            ZIndex = 2,
            Captions = new[]
            {
                new PanelCaption(173.0f, 70.0f, "ЛЕВ   ПИК   ПРАВ", 7.5f, true, SKTextAlign.Center)
            },
            Brackets = new[]
            {
                new PanelBracket(12.0f, 88.0f, 325.0f, 4.0f, "ГРОМКОСТЬ", TickUp: true, FontSize: 7.5f),
                new PanelBracket(102.0f, 148.0f, 325.0f, 4.0f, "ТЕМБР ВЧ", TickUp: true, FontSize: 7.5f),
                new PanelBracket(162.0f, 238.0f, 325.0f, 4.0f, "УРОВ ЗАПИСИ", TickUp: true, FontSize: 7.5f)
            }
        });

        // 3. Dual horizontal edgewise VU meters and peak LEDs
        Add(new VuMeterElement
        {
            Id = "vu_left",
            Bounds = new SKRect(58.0f, 46.0f, 164.0f, 78.0f),
            Source = DeckIndicatorSource.LeftChannel,
            Style = VuMeterStyle.EdgewiseSlot,
            IsVertical = false,
            Label = "КАНАЛ 1",
            LabelPlacement = LabelPlacement.Bottom,
            LabelFontSize = 8.0f,
            LabelColor = new SKColor(40, 42, 46),
            ZIndex = 3
        });

        Add(new VuMeterElement
        {
            Id = "vu_right",
            Bounds = new SKRect(182.0f, 46.0f, 288.0f, 78.0f),
            Source = DeckIndicatorSource.RightChannel,
            Style = VuMeterStyle.EdgewiseSlot,
            IsVertical = false,
            Label = "КАНАЛ 2",
            LabelPlacement = LabelPlacement.Bottom,
            LabelFontSize = 8.0f,
            LabelColor = new SKColor(40, 42, 46),
            ZIndex = 3
        });

        Add(new PeakLedElement
        {
            Id = "peak_left",
            Bounds = new SKRect(102.0f, 96.0f, 114.0f, 108.0f),
            Source = DeckIndicatorSource.PeakLeft,
            IsRectangular = false,
            LedColor = new SKColor(235, 45, 35),
            ZIndex = 4
        });

        Add(new PeakLedElement
        {
            Id = "peak_right",
            Bounds = new SKRect(232.0f, 96.0f, 244.0f, 108.0f),
            Source = DeckIndicatorSource.PeakRight,
            IsRectangular = false,
            LedColor = new SKColor(235, 45, 35),
            ZIndex = 4
        });

        // 4. Five vertical sliders on the left plate
        Add(new SliderElement
        {
            Id = "slider_vol_left",
            Bounds = new SKRect(58.0f, 116.0f, 96.0f, 336.0f),
            Target = DeckControlTarget.VolumeLeft,
            DefaultValue = 0.75f,
            Label = "ЛЕВ",
            LabelPlacement = LabelPlacement.Bottom,
            LabelFontSize = 7.5f,
            LabelColor = new SKColor(32, 34, 38),
            ScaleColor = new SKColor(38, 40, 44),
            ZIndex = 4
        });

        Add(new SliderElement
        {
            Id = "slider_vol_right",
            Bounds = new SKRect(104.0f, 116.0f, 142.0f, 336.0f),
            Target = DeckControlTarget.VolumeRight,
            DefaultValue = 0.75f,
            Label = "ПРАВ",
            LabelPlacement = LabelPlacement.Bottom,
            LabelFontSize = 7.5f,
            LabelColor = new SKColor(32, 34, 38),
            ScaleColor = new SKColor(38, 40, 44),
            ZIndex = 4
        });

        Add(new SliderElement
        {
            Id = "slider_treble",
            Bounds = new SKRect(150.0f, 116.0f, 188.0f, 336.0f),
            Target = DeckControlTarget.Treble,
            DefaultValue = 0.5f,
            Label = "ВЧ",
            LabelPlacement = LabelPlacement.Bottom,
            LabelFontSize = 7.5f,
            LabelColor = new SKColor(32, 34, 38),
            ScaleColor = new SKColor(38, 40, 44),
            ZIndex = 4
        });

        Add(new SliderElement
        {
            Id = "slider_rec_left",
            Bounds = new SKRect(196.0f, 116.0f, 234.0f, 336.0f),
            Target = DeckControlTarget.None,
            DefaultValue = 0.6f,
            Label = "ЛЕВ",
            LabelPlacement = LabelPlacement.Bottom,
            LabelFontSize = 7.5f,
            LabelColor = new SKColor(32, 34, 38),
            ScaleColor = new SKColor(38, 40, 44),
            ZIndex = 4
        });

        Add(new SliderElement
        {
            Id = "slider_rec_right",
            Bounds = new SKRect(242.0f, 116.0f, 280.0f, 336.0f),
            Target = DeckControlTarget.None,
            DefaultValue = 0.6f,
            Label = "ПРАВ",
            LabelPlacement = LabelPlacement.Bottom,
            LabelFontSize = 7.5f,
            LabelColor = new SKColor(32, 34, 38),
            ScaleColor = new SKColor(38, 40, 44),
            ZIndex = 4
        });

        // 5. Four round push buttons below sliders
        Add(new PushButtonElement
        {
            Id = "btn_stereo",
            Bounds = new SKRect(62.0f, 388.0f, 96.0f, 422.0f),
            Shape = ButtonShape.Circle,
            Label = "СТЕРЕО",
            LabelPlacement = LabelPlacement.Bottom,
            LabelFontSize = 7.5f,
            LabelColor = new SKColor(32, 34, 38),
            ZIndex = 4
        });

        Add(new PushButtonElement
        {
            Id = "btn_mono",
            Bounds = new SKRect(114.0f, 388.0f, 148.0f, 422.0f),
            Shape = ButtonShape.Circle,
            Label = "МОНО",
            LabelPlacement = LabelPlacement.Bottom,
            LabelFontSize = 7.5f,
            LabelColor = new SKColor(32, 34, 38),
            ZIndex = 4
        });

        Add(new PushButtonElement
        {
            Id = "btn_noise_reduction",
            Bounds = new SKRect(166.0f, 388.0f, 200.0f, 422.0f),
            Shape = ButtonShape.Circle,
            Action = DeckButtonAction.ToggleNoiseReduction,
            Label = "СШП",
            LabelPlacement = LabelPlacement.Bottom,
            LabelFontSize = 7.5f,
            LabelColor = new SKColor(32, 34, 38),
            ZIndex = 4
        });

        Add(new PushButtonElement
        {
            Id = "btn_speaker",
            Bounds = new SKRect(218.0f, 388.0f, 252.0f, 422.0f),
            Shape = ButtonShape.Circle,
            Label = "ГГ",
            LabelPlacement = LabelPlacement.Bottom,
            LabelFontSize = 7.5f,
            LabelColor = new SKColor(32, 34, 38),
            ZIndex = 4
        });

        // 6. Tape counter and reset button
        Add(new MechanicalCounterElement
        {
            Id = "counter",
            Bounds = new SKRect(430.0f, 62.0f, 492.0f, 88.0f),
            Digits = 3,
            ZIndex = 3
        });

        Add(new PushButtonElement
        {
            Id = "btn_reset_counter",
            Bounds = new SKRect(498.0f, 64.0f, 518.0f, 86.0f),
            Shape = ButtonShape.Circle,
            Action = DeckButtonAction.ResetCounter,
            Symbol = "•",
            SymbolFontSize = 10.0f,
            Label = "СБРОС",
            LabelPlacement = LabelPlacement.Bottom,
            LabelFontSize = 7.0f,
            LabelColor = new SKColor(180, 185, 192),
            ZIndex = 4
        });

        // 7. Center cassette bay
        Add(new CassetteBayElement
        {
            Id = "cassette_bay",
            Bounds = new SKRect(314.0f, 104.0f, 526.0f, 304.0f),
            CornerRadius = 4.0f,
            WindowWidthRatio = 0.65f,
            WindowHeightRatio = 0.52f,
            DoorColor = new SKColor(204, 208, 214),
            EmptyText = "МК-60",
            ZIndex = 3
        });

        // 8. Six mechanical transport keys below cassette
        float keyWidth = 32.0f;
        float keyGap = 3.5f;
        float keyStartX = 315.0f;
        float keyTopY = 326.0f;
        float keyBottomY = 432.0f;

        (DeckButtonAction Action, string Symbol, string Label)[] keys =
        {
            (DeckButtonAction.None, "⏺", "ЗАПИСЬ"),
            (DeckButtonAction.Rewind, "◄◄", "НАЗАД"),
            (DeckButtonAction.Play, "▶", "ПУСК"),
            (DeckButtonAction.FastForward, "►►", "ВПЕРЕД"),
            (DeckButtonAction.Pause, "⏸", "ПАУЗА"),
            (DeckButtonAction.Stop, "⏏", "СТОП")
        };

        for (int i = 0; i < keys.Length; i++)
        {
            float x1 = keyStartX + i * (keyWidth + keyGap);
            float x2 = x1 + keyWidth;
            Add(new MechanicalKeyElement
            {
                Id = $"key_{i}",
                Bounds = new SKRect(x1, keyTopY, x2, keyBottomY),
                Action = keys[i].Action,
                Symbol = keys[i].Symbol,
                Label = keys[i].Label,
                LabelPlacement = LabelPlacement.Top,
                LabelFontSize = 6.5f,
                LabelOffset = 3.0f,
                LabelColor = new SKColor(190, 194, 200),
                Style = MechanicalKeyStyle.PianoRect,
                ZIndex = 4
            });
        }

        // 9. Top-right badge "ВЕСНА 211 СТЕРЕО"
        Add(new BadgeElement
        {
            Id = "badge",
            Bounds = new SKRect(546.0f, 44.0f, 712.0f, 84.0f),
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
            Bounds = new SKRect(546.0f, 104.0f, 712.0f, 438.0f),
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
            Bounds = new SKRect(314.0f, 44.0f, 344.0f, 72.0f),
            Action = DeckButtonAction.RotateDeck,
            Symbol = "⇅",
            SymbolFontSize = 14.0f,
            Shape = ButtonShape.Rectangle,
            CornerRadius = 3.0f,
            ZIndex = 5
        });

        Add(new PushButtonElement
        {
            Id = "btn_minimize",
            Bounds = new SKRect(676.0f, 18.0f, 698.0f, 36.0f),
            Action = DeckButtonAction.MinimizeWindow,
            Symbol = "—",
            SymbolFontSize = 9.0f,
            Shape = ButtonShape.Rectangle,
            CornerRadius = 2.0f,
            HasBezel = false,
            ZIndex = 5
        });

        Add(new PushButtonElement
        {
            Id = "btn_close",
            Bounds = new SKRect(702.0f, 18.0f, 724.0f, 36.0f),
            Action = DeckButtonAction.CloseWindow,
            Symbol = "✕",
            SymbolFontSize = 9.0f,
            Shape = ButtonShape.Rectangle,
            CornerRadius = 2.0f,
            HasBezel = false,
            ZIndex = 5
        });
    }
}