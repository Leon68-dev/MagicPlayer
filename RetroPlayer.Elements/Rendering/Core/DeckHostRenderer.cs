using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Abstractions;
using SkiaSharp;

namespace RetroPlayer.Elements.Rendering.Core;

/// <summary>
/// Universal SkiaSharp deck renderer and pointer interaction dispatcher.
/// </summary>
public sealed class DeckHostRenderer
{
    private readonly List<IDeckElement> _elementsAsc = new();
    private readonly List<IDeckElement> _elementsDesc = new();

    private IDeckElement? _hoveredElement;
    private IDeckElement? _capturedElement;

    public IDeckDefinition? CurrentDeck { get; private set; }

    public event Action<DeckButtonAction, bool>? ActionTriggered;
    public event Action<DeckControlTarget, float>? ControlValueChanged;

    /// <summary>
    /// Loads a deck definition, sorts its elements by ZIndex, and binds interactive events.
    /// </summary>
    public void SetDeck(IDeckDefinition? deck)
    {
        DetachCurrentDeck();
        CurrentDeck = deck;

        if (deck is null)
        {
            return;
        }

        _elementsAsc.AddRange(deck.Elements.OrderBy(e => e.ZIndex));
        _elementsDesc.AddRange(_elementsAsc.AsEnumerable().Reverse());

        foreach (IDeckElement element in _elementsAsc)
        {
            if (element is IActionDeckElement actionElement)
            {
                actionElement.ActionTriggered += OnElementActionTriggered;
            }

            if (element is IAdjustableDeckElement adjustableElement)
            {
                adjustableElement.ValueChanged += OnElementValueChanged;
            }
        }
    }

    /// <summary>
    /// Clears and renders the active deck onto the SkiaSharp canvas.
    /// </summary>
    public void Render(SKCanvas canvas, int canvasWidth, int canvasHeight, DeckRenderState state)
    {
        canvas.Clear(SKColors.Transparent);

        if (CurrentDeck is null || canvasWidth <= 0 || canvasHeight <= 0)
        {
            return;
        }

        SKMatrix matrix = DeckTransformHelper.BuildDeckToCanvasMatrix(CurrentDeck.LogicalWidth, CurrentDeck.LogicalHeight, canvasWidth, canvasHeight, state.Rotation);

        canvas.Save();
        canvas.Concat(in matrix);

        foreach (IDeckElement element in _elementsAsc)
        {
            element.Render(canvas, state);
        }

        canvas.Restore();
    }

    /// <summary>
    /// Dispatches pointer-down events to topmost interactive controls or detects solid body drag regions.
    /// </summary>
    public bool OnPointerDown(SKPoint canvasPoint, int canvasWidth, int canvasHeight, DeckRotation rotation, bool isRightButton, out bool shouldDragWindow)
    {
        shouldDragWindow = false;
        if (CurrentDeck is null)
        {
            return false;
        }

        if (!DeckTransformHelper.TryMapCanvasToDeck(canvasPoint, CurrentDeck.LogicalWidth, CurrentDeck.LogicalHeight, canvasWidth, canvasHeight, rotation, out SKPoint deckPoint))
        {
            return false;
        }

        foreach (IDeckElement element in _elementsDesc)
        {
            if (element.IsInteractive && element.HitTest(deckPoint) && element.OnPointerDown(deckPoint, isRightButton))
            {
                _capturedElement = element;
                return true;
            }
        }

        if (!isRightButton)
        {
            foreach (IDeckElement element in _elementsDesc)
            {
                if (!element.IsInteractive && element.HitTest(deckPoint))
                {
                    shouldDragWindow = true;
                    return false;
                }
            }
        }

        return false;
    }

    /// <summary>
    /// Updates active dragging or hover state as the pointer moves across the canvas.
    /// </summary>
    public bool OnPointerMove(SKPoint canvasPoint, int canvasWidth, int canvasHeight, DeckRenderState state)
    {
        if (CurrentDeck is null)
        {
            return false;
        }

        if (!DeckTransformHelper.TryMapCanvasToDeck(canvasPoint, CurrentDeck.LogicalWidth, CurrentDeck.LogicalHeight, canvasWidth, canvasHeight, state.Rotation, out SKPoint deckPoint))
        {
            return ClearHover();
        }

        if (_capturedElement is not null)
        {
            return _capturedElement.OnPointerMove(deckPoint, state);
        }

        IDeckElement? topInteractive = null;
        foreach (IDeckElement element in _elementsDesc)
        {
            if (element.IsInteractive && element.HitTest(deckPoint))
            {
                topInteractive = element;
                break;
            }
        }

        if (ReferenceEquals(topInteractive, _hoveredElement))
        {
            return false;
        }

        if (_hoveredElement is not null)
        {
            _hoveredElement.IsHovered = false;
        }

        _hoveredElement = topInteractive;
        if (_hoveredElement is not null)
        {
            _hoveredElement.IsHovered = true;
        }

        return true;
    }

    /// <summary>
    /// Completes pointer interaction when the mouse button is released.
    /// </summary>
    public bool OnPointerUp(SKPoint canvasPoint, int canvasWidth, int canvasHeight, DeckRotation rotation, bool isRightButton)
    {
        if (_capturedElement is null || CurrentDeck is null)
        {
            _capturedElement = null;
            return false;
        }

        DeckTransformHelper.TryMapCanvasToDeck(canvasPoint, CurrentDeck.LogicalWidth, CurrentDeck.LogicalHeight, canvasWidth, canvasHeight, rotation, out SKPoint deckPoint);
        bool handled = _capturedElement.OnPointerUp(deckPoint, isRightButton);
        _capturedElement = null;
        return handled;
    }

    /// <summary>
    /// Clears hover highlighting when the pointer leaves the host surface.
    /// </summary>
    public bool ClearHover()
    {
        if (_hoveredElement is null)
        {
            return false;
        }

        _hoveredElement.IsHovered = false;
        _hoveredElement = null;
        return true;
    }

    private void DetachCurrentDeck()
    {
        foreach (IDeckElement element in _elementsAsc)
        {
            if (element is IActionDeckElement actionElement)
            {
                actionElement.ActionTriggered -= OnElementActionTriggered;
            }

            if (element is IAdjustableDeckElement adjustableElement)
            {
                adjustableElement.ValueChanged -= OnElementValueChanged;
            }
        }

        _elementsAsc.Clear();
        _elementsDesc.Clear();
        _hoveredElement = null;
        _capturedElement = null;
    }

    private void OnElementActionTriggered(DeckButtonAction action, bool isRightButton) => ActionTriggered?.Invoke(action, isRightButton);

    private void OnElementValueChanged(DeckControlTarget target, float value) => ControlValueChanged?.Invoke(target, value);
}