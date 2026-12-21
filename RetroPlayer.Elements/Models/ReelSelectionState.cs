namespace RetroPlayer.Elements.Models;

/// <summary>
/// Supported translucent reel-to-reel flange styles in the shared reel library.
/// </summary>
public enum ReelStyle
{
    TwoRectangularSlots,
    ThreeRectangularSlots,
    FourRectangularSlots,
    ThreeSectorWindows,
    ThreeTrapezoidWindows,
    ThreeNarrowSpokes,
    SixAlternatingCircles
}

/// <summary>
/// Shared reel style state synchronized across both left and right spools of a tape deck.
/// </summary>
public sealed class ReelSelectionState
{
    private static readonly ReelStyle[] AllStyles = Enum.GetValues<ReelStyle>();

    public ReelStyle CurrentStyle { get; set; } = ReelStyle.ThreeSectorWindows;

    public event Action<ReelStyle>? StyleChanged;

    /// <summary>
    /// Advances to the next reel flange style in the library and notifies listeners.
    /// </summary>
    public void CycleNext()
    {
        int currentIndex = Array.IndexOf(AllStyles, CurrentStyle);
        int nextIndex = (currentIndex + 1) % AllStyles.Length;
        CurrentStyle = AllStyles[nextIndex];
        StyleChanged?.Invoke(CurrentStyle);
    }
}