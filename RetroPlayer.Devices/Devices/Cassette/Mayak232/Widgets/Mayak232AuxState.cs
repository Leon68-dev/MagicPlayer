namespace RetroPlayer.Devices.Devices.Cassette.Mayak232.Widgets;

/// <summary>
/// Tape formulation selection supported by Mayak-232 front panel switches.
/// </summary>
public enum Mayak232TapeType
{
    Fe,
    Cr,
    FeCr
}

/// <summary>
/// Shared runtime state for Mayak-232 auxiliary switches, tape formulation selectors, and counter memory mode.
/// </summary>
public sealed class Mayak232AuxState
{
    public Mayak232TapeType SelectedTapeType { get; set; } = Mayak232TapeType.Fe;
    public bool IsMemoryEnabled { get; set; }
    public bool IsExternalInputSelected { get; set; }
    public bool IsPowerOn { get; set; } = true;

    public void SetTapeType(Mayak232TapeType tapeType) => SelectedTapeType = tapeType;

    public void ToggleMemory() => IsMemoryEnabled = !IsMemoryEnabled;
}