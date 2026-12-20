namespace RetroPlayer.Audio.Abstractions;

/// <summary>
/// Optional 5-band graphic equalizer contract for decks equipped with multi-band tone sliders.
/// </summary>
public interface IGraphicEqualizerService
{
    float Eq40Hz { get; set; }
    float Eq125Hz { get; set; }
    float Eq630Hz { get; set; }
    float Eq4kHz { get; set; }
    float Eq14kHz { get; set; }
}