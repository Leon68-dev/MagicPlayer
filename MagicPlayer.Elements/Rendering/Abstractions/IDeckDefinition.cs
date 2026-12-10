using MagicPlayer.Elements.Models;

namespace MagicPlayer.Elements.Rendering.Abstractions;

/// <summary>
/// Contract describing a complete assembled tape deck layout and its audio topology.
/// </summary>
public interface IDeckDefinition
{
    string Id { get; }
    string DisplayName { get; }
    float LogicalWidth { get; }
    float LogicalHeight { get; }
    DeckRotation DefaultRotation { get; }
    DeckVolumeMode VolumeMode { get; }
    IReadOnlyList<IDeckElement> Elements { get; }
}

/// <summary>
/// Reusable base implementation of IDeckDefinition with fluent element registration.
/// </summary>
public class DeckDefinition : IDeckDefinition
{
    private readonly List<IDeckElement> _elements = new();

    public string Id { get; init; } = string.Empty;
    public string DisplayName { get; init; } = string.Empty;
    public float LogicalWidth { get; init; } = 760.0f;
    public float LogicalHeight { get; init; } = 480.0f;
    public DeckRotation DefaultRotation { get; init; } = DeckRotation.Deg0;
    public DeckVolumeMode VolumeMode { get; init; } = DeckVolumeMode.MasterAndBalance;
    public IReadOnlyList<IDeckElement> Elements => _elements;

    /// <summary>
    /// Adds a visual component to the deck blueprint.
    /// </summary>
    public T Add<T>(T element) where T : IDeckElement
    {
        _elements.Add(element);
        return element;
    }

    /// <summary>
    /// Adds multiple visual components to the deck blueprint.
    /// </summary>
    public void AddRange(IEnumerable<IDeckElement> elements) => _elements.AddRange(elements);
}