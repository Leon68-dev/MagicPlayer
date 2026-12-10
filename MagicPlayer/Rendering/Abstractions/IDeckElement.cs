using SkiaSharp;
using MagicPlayer.Models;

namespace MagicPlayer.Rendering.Abstractions;

public enum DeckHitKind
{
    None,
    Button,
    Adjustable,
    Counter,
    Cassette,
    DragArea
}

public interface IDeckElement
{
    string Id { get; }
    SKRect Bounds { get; }
    DeckHitKind HitKind { get; }
    void Render(SKCanvas canvas, DeckRenderState state);
    bool HitTest(SKPoint localPoint);
}

public interface IAdjustableDeckElement : IDeckElement
{
    float ComputeNormalizedValue(SKPoint localPoint);
}