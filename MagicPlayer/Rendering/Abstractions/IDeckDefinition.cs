using System.Collections.Generic;

namespace MagicPlayer.Rendering.Abstractions;

public interface IDeckDefinition
{
    string Id { get; }
    string DisplayName { get; }
    float BaseWidth { get; }
    float BaseHeight { get; }
    bool SupportsRotation { get; }
    IReadOnlyList<IDeckElement> Elements { get; }
}