namespace RetroPlayer.Devices.Models;

/// <summary>
/// Tape format category used to group and filter devices in the catalog.
/// </summary>
public enum DeviceCategory
{
    Cassette,
    ReelToReel
}

/// <summary>
/// Rendering pipeline mode used to select the active viewport host for a device.
/// </summary>
public enum DeviceRenderMode
{
    Mode2D,
    Mode3D
}