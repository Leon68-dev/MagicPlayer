namespace RetroPlayer.Devices.Devices.Cassette.Vesna207.Widgets;


/// <summary>
/// Shared runtime state for Vesna-207 auxiliary front-panel switches and VU dial backlight.
/// </summary>
public sealed class Vesna207AuxState
{
    public bool IsBacklightEnabled { get; set; }
    public bool IsChromeTape { get; set; }
    public bool IsAruzEnabled { get; set; }
}