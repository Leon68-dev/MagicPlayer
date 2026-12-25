using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using RetroPlayer.Astra11013D.Decks;
using RetroPlayer.Astra11013D.Rendering3D.Abstractions;
using RetroPlayer.Astra11013D.Rendering3D.Core;
using RetroPlayer.Astra11013D.ViewModels;
using RetroPlayer.Base.Views;
using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Core;
using SkiaSharp;

namespace RetroPlayer.Astra11013D.Views;

/// <summary>
/// Interactive 3D Viewport3D host for Astra-110-1 providing 360-degree turntable rotation, top-frame window dragging, and routed 2D widget interaction.
/// </summary>
public partial class Deck3DViewportView : UserControl
{
    private const double YawDegreesPerPixel = 0.45;
    private const double ControlDragScale = 1.25;

    private readonly DeckHostRenderer _renderer = new();
    private Window? _hostWindow;
    private MainViewModel? _viewModel;
    private Astra110SceneComposer? _sceneComposer;
    private PlaylistWindow? _playlistWindow;

    private string _playlistTitle = "Reel-to-Reel Tape • Playlist";
    private string _playlistHeader = "TAPE PLAYLIST";
    private int _logicalWidth = 1240;
    private int _logicalHeight = 1070;

    private bool _isRotatingDeck;
    private bool _isDraggingControl;
    private Point _lastPointerScreenPos;
    private SKPoint _activeControlLogicalPos;

    public Deck3DViewportView()
    {
        InitializeComponent();
        SizeChanged += OnViewportSizeChanged;
    }

    /// <summary>
    /// Attaches the 3D scene host to the parent window and Astra-110-1 ViewModel.
    /// </summary>
    public void Attach(Window hostWindow, MainViewModel viewModel, string playlistTitle = "Reel-to-Reel Tape • Playlist", string playlistHeader = "TAPE PLAYLIST")
    {
        _hostWindow = hostWindow ?? throw new ArgumentNullException(nameof(hostWindow));
        _viewModel = viewModel ?? throw new ArgumentNullException(nameof(viewModel));
        _playlistTitle = playlistTitle;
        _playlistHeader = playlistHeader;

        if (_viewModel.ActiveDeck is not Astra110DeckDefinition astraDeck)
        {
            throw new InvalidOperationException("Expected Astra110DeckDefinition as the active deck.");
        }

        _logicalWidth = (int)Math.Round(astraDeck.LogicalWidth);
        _logicalHeight = (int)Math.Round(astraDeck.LogicalHeight);

        _hostWindow.DataContext = _viewModel;
        _hostWindow.AllowDrop = true;
        _hostWindow.Loaded += OnHostLoaded;
        _hostWindow.Closed += OnHostClosed;
        _hostWindow.DragOver += OnDragOver;
        _hostWindow.Drop += OnDrop;
        _hostWindow.PreviewKeyDown += OnPreviewKeyDown;

        _renderer.SetDeck(astraDeck);
        _renderer.ActionTriggered += _viewModel.HandleDeckAction;
        _renderer.ControlValueChanged += _viewModel.HandleControlValueChanged;

        _viewModel.RenderInvalidated += OnRenderInvalidated;
        _viewModel.RequestTogglePlaylist += OnTogglePlaylistRequested;
        _viewModel.RequestClose += OnCloseRequested;
        _viewModel.RequestMinimize += OnMinimizeRequested;

        _sceneComposer = new Astra110SceneComposer(astraDeck)
        {
            YawAngleDegrees = _viewModel.YawAngleDegrees
        };

        DeckViewport.Camera = _sceneComposer.Camera;
        DeckViewport.Children.Clear();
        DeckViewport.Children.Add(_sceneComposer.LightingVisual);
        DeckViewport.Children.Add(_sceneComposer.RootVisual);
    }

    private void OnHostLoaded(object sender, RoutedEventArgs e)
    {
        _sceneComposer?.UpdateCameraAspect(ActualWidth, ActualHeight);
        UpdateScene();
        Focus();
    }

    private void OnHostClosed(object? sender, EventArgs e)
    {
        SizeChanged -= OnViewportSizeChanged;

        if (_hostWindow is not null)
        {
            _hostWindow.Loaded -= OnHostLoaded;
            _hostWindow.Closed -= OnHostClosed;
            _hostWindow.DragOver -= OnDragOver;
            _hostWindow.Drop -= OnDrop;
            _hostWindow.PreviewKeyDown -= OnPreviewKeyDown;
        }

        if (_viewModel is not null)
        {
            if (_sceneComposer is not null)
            {
                _viewModel.YawAngleDegrees = _sceneComposer.YawAngleDegrees;
            }

            _renderer.ActionTriggered -= _viewModel.HandleDeckAction;
            _renderer.ControlValueChanged -= _viewModel.HandleControlValueChanged;
            _viewModel.RenderInvalidated -= OnRenderInvalidated;
            _viewModel.RequestTogglePlaylist -= OnTogglePlaylistRequested;
            _viewModel.RequestClose -= OnCloseRequested;
            _viewModel.RequestMinimize -= OnMinimizeRequested;
            _viewModel.Dispose();
        }

        _playlistWindow?.Close();
    }

    private void OnViewportSizeChanged(object sender, SizeChangedEventArgs e)
    {
        _sceneComposer?.UpdateCameraAspect(e.NewSize.Width, e.NewSize.Height);
    }

    private void OnRenderInvalidated() => UpdateScene();

    private void UpdateScene()
    {
        if (_viewModel is null || _sceneComposer is null)
        {
            return;
        }

        _sceneComposer.Update(_viewModel.RenderState);
    }

    private void OnViewportMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        HandlePointerDown(e, isRightButton: false);
    }

    private void OnViewportMouseRightButtonDown(object sender, MouseButtonEventArgs e)
    {
        HandlePointerDown(e, isRightButton: true);
    }

    private void HandlePointerDown(MouseButtonEventArgs e, bool isRightButton)
    {
        if (_viewModel is null || _sceneComposer is null || _hostWindow is null)
        {
            return;
        }

        Point viewportPoint = e.GetPosition(DeckViewport);
        if (!TryHitScene(viewportPoint, out Deck3DHitTarget? target, out SKPoint? logicalPoint) || target is null)
        {
            return;
        }

        // Top frame allows native frameless window dragging.
        if (target.Zone == Deck3DHitZone.TopFrame && !isRightButton && e.LeftButton == MouseButtonState.Pressed)
        {
            _hostWindow.DragMove();
            e.Handled = true;
            return;
        }

        if (target.Zone == Deck3DHitZone.FrontInteractive && logicalPoint.HasValue)
        {
            bool handled = _renderer.OnPointerDown(logicalPoint.Value, _logicalWidth, _logicalHeight, DeckRotation.Deg0, isRightButton, out bool shouldDragWindow);
            if (handled)
            {
                _isDraggingControl = true;
                _lastPointerScreenPos = viewportPoint;
                _activeControlLogicalPos = logicalPoint.Value;
                DeckViewport.CaptureMouse();
                UpdateScene();
                e.Handled = true;
                return;
            }

            if (shouldDragWindow && !isRightButton)
            {
                StartDeckRotation(viewportPoint);
                e.Handled = true;
                return;
            }
        }

        if (!isRightButton)
        {
            StartDeckRotation(viewportPoint);
            e.Handled = true;
        }
    }

    private void StartDeckRotation(Point startPoint)
    {
        _isRotatingDeck = true;
        _lastPointerScreenPos = startPoint;
        DeckViewport.CaptureMouse();
        Cursor = Cursors.SizeWE;
    }

    private void OnViewportMouseMove(object sender, MouseEventArgs e)
    {
        if (_viewModel is null || _sceneComposer is null)
        {
            return;
        }

        Point currentPoint = e.GetPosition(DeckViewport);

        if (_isRotatingDeck)
        {
            double deltaX = currentPoint.X - _lastPointerScreenPos.X;
            _lastPointerScreenPos = currentPoint;
            _sceneComposer.YawAngleDegrees += deltaX * YawDegreesPerPixel;
            _viewModel.YawAngleDegrees = _sceneComposer.YawAngleDegrees;
            e.Handled = true;
            return;
        }

        if (_isDraggingControl)
        {
            double dx = currentPoint.X - _lastPointerScreenPos.X;
            double dy = currentPoint.Y - _lastPointerScreenPos.Y;
            _lastPointerScreenPos = currentPoint;

            _activeControlLogicalPos = new SKPoint(
                _activeControlLogicalPos.X + (float)(dx * ControlDragScale),
                _activeControlLogicalPos.Y + (float)(dy * ControlDragScale));

            if (_renderer.OnPointerMove(_activeControlLogicalPos, _logicalWidth, _logicalHeight, _viewModel.RenderState))
            {
                UpdateScene();
            }

            e.Handled = true;
            return;
        }

        if (TryHitScene(currentPoint, out Deck3DHitTarget? target, out SKPoint? logicalPoint) && target is not null)
        {
            Cursor = target.Zone switch
            {
                Deck3DHitZone.TopFrame => Cursors.SizeAll,
                Deck3DHitZone.FrontInteractive => Cursors.Hand,
                _ => Cursors.SizeWE
            };

            if (target.Zone == Deck3DHitZone.FrontInteractive && logicalPoint.HasValue)
            {
                if (_renderer.OnPointerMove(logicalPoint.Value, _logicalWidth, _logicalHeight, _viewModel.RenderState))
                {
                    UpdateScene();
                }
            }
        }
        else
        {
            Cursor = Cursors.Arrow;
            if (_renderer.ClearHover())
            {
                UpdateScene();
            }
        }
    }

    private void OnViewportMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        HandlePointerUp(e, isRightButton: false);
    }

    private void OnViewportMouseRightButtonUp(object sender, MouseButtonEventArgs e)
    {
        HandlePointerUp(e, isRightButton: true);
    }

    private void HandlePointerUp(MouseButtonEventArgs e, bool isRightButton)
    {
        if (_viewModel is null)
        {
            return;
        }

        if (_isRotatingDeck)
        {
            _isRotatingDeck = false;
            if (DeckViewport.IsMouseCaptured)
            {
                DeckViewport.ReleaseMouseCapture();
            }

            Cursor = Cursors.Arrow;
            e.Handled = true;
            return;
        }

        if (_isDraggingControl)
        {
            _isDraggingControl = false;
            if (DeckViewport.IsMouseCaptured)
            {
                DeckViewport.ReleaseMouseCapture();
            }

            Point viewportPoint = e.GetPosition(DeckViewport);
            SKPoint releasePoint = TryHitScene(viewportPoint, out _, out SKPoint? hitLogical) && hitLogical.HasValue
                ? hitLogical.Value
                : _activeControlLogicalPos;

            if (_renderer.OnPointerUp(releasePoint, _logicalWidth, _logicalHeight, DeckRotation.Deg0, isRightButton))
            {
                e.Handled = true;
            }

            UpdateScene();
        }
    }

    private bool TryHitScene(Point viewportPoint, out Deck3DHitTarget? target, out SKPoint? logicalPoint)
    {
        target = null;
        logicalPoint = null;

        if (_sceneComposer is null)
        {
            return false;
        }

        Deck3DHitTarget? resolvedTarget = null;
        SKPoint? resolvedPoint = null;

        VisualTreeHelper.HitTest(
            DeckViewport,
            null,
            result =>
            {
                if (result is RayMeshGeometry3DHitTestResult meshHit && _sceneComposer.TryResolveHit(meshHit, out Deck3DHitTarget? hitTarget, out SKPoint? hitLogical))
                {
                    resolvedTarget = hitTarget;
                    resolvedPoint = hitLogical;
                    return HitTestResultBehavior.Stop;
                }

                return HitTestResultBehavior.Continue;
            },
            new PointHitTestParameters(viewportPoint));

        target = resolvedTarget;
        logicalPoint = resolvedPoint;
        return resolvedTarget is not null;
    }

    private void OnMinimizeClick(object sender, RoutedEventArgs e)
    {
        OnMinimizeRequested();
    }

    private void OnCloseClick(object sender, RoutedEventArgs e)
    {
        OnCloseRequested();
    }

    private void OnMinimizeRequested()
    {
        if (_hostWindow is not null)
        {
            _hostWindow.WindowState = WindowState.Minimized;
        }
    }

    private void OnCloseRequested()
    {
        _hostWindow?.Close();
    }

    private void OnDragOver(object sender, DragEventArgs e)
    {
        if (e.Data.GetDataPresent(DataFormats.FileDrop))
        {
            e.Effects = DragDropEffects.Copy;
            e.Handled = true;
        }
    }

    private void OnDrop(object sender, DragEventArgs e)
    {
        if (_viewModel is null || !e.Data.GetDataPresent(DataFormats.FileDrop))
        {
            return;
        }

        if (e.Data.GetData(DataFormats.FileDrop) is string[] files && files.Length > 0)
        {
            _viewModel.AddFiles(files);
            e.Handled = true;
        }
    }

    private void OnPreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (_viewModel is null)
        {
            return;
        }

        if (e.Key == Key.Space)
        {
            if (_viewModel.RenderState.Status == PlaybackStatus.Playing)
            {
                _viewModel.Pause();
            }
            else
            {
                _viewModel.Play();
            }

            e.Handled = true;
        }
    }

    private void OnTogglePlaylistRequested()
    {
        if (_viewModel is null || _hostWindow is null)
        {
            return;
        }

        if (_playlistWindow is null)
        {
            _playlistWindow = new PlaylistWindow(_playlistTitle, _playlistHeader)
            {
                Owner = _hostWindow,
                DataContext = _viewModel
            };
        }

        if (_viewModel.IsPlaylistOpen)
        {
            _playlistWindow.Show();
            _playlistWindow.Activate();
        }
        else
        {
            _playlistWindow.Hide();
        }
    }
}