using RetroPlayer.Base.ViewModels;
using RetroPlayer.Base.Views;
using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Core;
using RetroPlayer.Jupiter203_3D.Decks;
using RetroPlayer.Jupiter203_3D.Rendering3D.Abstractions;
using RetroPlayer.Jupiter203_3D.Rendering3D.Core;
using RetroPlayer.Jupiter203_3D.ViewModels;
using SkiaSharp;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;

namespace RetroPlayer.Jupiter203_3D.Views;

/// <summary>
/// WPF UserControl hosting the 3D Viewport3D scene, live SkiaSharp front texture, 3D raycast interaction, 360-degree Y-axis rotation, and playlist window.
/// </summary>
public partial class Deck3DViewportView : UserControl
{
    private const int FrontTextureWidth = 1012;
    private const int FrontTextureHeight = 1022;
    private const float FrontOffsetX = 54.0f;
    private const float FrontOffsetY = 82.0f;
    private const double DegreesPerPixel = 0.45;

    private readonly DeckHostRenderer _renderer = new();
    private Window? _hostWindow;
    private IDeckHostViewModel? _viewModel;
    private WriteableBitmap? _frontSurfaceBitmap;
    private Jupiter3DSceneComposer? _scene;
    private PlaylistWindow? _playlistWindow;

    private string _playlistTitle = "Reel-to-Reel Tape • Playlist";
    private string _playlistHeader = "TAPE PLAYLIST";

    private bool _isRotating3D;
    private double _rotateStartScreenX;
    private double _rotateStartYaw;

    private bool _isControlDragActive;
    private Point _controlDragStartScreen;
    private SKPoint _controlDragStartLogical;

    public Deck3DViewportView()
    {
        InitializeComponent();

        DeckViewport.MouseDown += OnViewportMouseDown;
        DeckViewport.MouseMove += OnViewportMouseMove;
        DeckViewport.MouseUp += OnViewportMouseUp;
        DeckViewport.MouseLeave += OnViewportMouseLeave;
        DeckViewport.SizeChanged += OnViewportSizeChanged;
    }

    /// <summary>
    /// Binds the 3D viewport to the host window and deck ViewModel.
    /// </summary>
    public void Attach(Window hostWindow, IDeckHostViewModel viewModel, string playlistTitle = "Reel-to-Reel Tape • Playlist", string playlistHeader = "TAPE PLAYLIST")
    {
        _hostWindow = hostWindow ?? throw new ArgumentNullException(nameof(hostWindow));
        _viewModel = viewModel ?? throw new ArgumentNullException(nameof(viewModel));
        _playlistTitle = playlistTitle;
        _playlistHeader = playlistHeader;

        _hostWindow.DataContext = _viewModel;
        _hostWindow.AllowDrop = true;
        _hostWindow.Loaded += OnHostLoaded;
        _hostWindow.Closed += OnHostClosed;
        _hostWindow.StateChanged += OnHostStateChanged;
        _hostWindow.DragOver += OnHostDragOver;
        _hostWindow.Drop += OnHostDrop;
        _hostWindow.KeyDown += OnHostKeyDown;

        _renderer.SetDeck(_viewModel.ActiveDeck);
        _renderer.ActionTriggered += _viewModel.HandleDeckAction;
        _renderer.ControlValueChanged += _viewModel.HandleControlValueChanged;

        _viewModel.RenderInvalidated += OnRenderInvalidated;
        _viewModel.RequestTogglePlaylist += OnTogglePlaylistRequested;
        _viewModel.RequestClose += OnCloseRequested;
        _viewModel.RequestMinimize += OnMinimizeRequested;

        Initialize3DScene();
    }

    private void Initialize3DScene()
    {
        if (_viewModel?.ActiveDeck is not Jupiter3DFrontDeckDefinition deck)
        {
            return;
        }

        _frontSurfaceBitmap = new WriteableBitmap(FrontTextureWidth, FrontTextureHeight, 96.0, 96.0, PixelFormats.Pbgra32, null);
        _scene = new Jupiter3DSceneComposer(deck, _frontSurfaceBitmap);
        if (_viewModel is MainViewModel mainVm)
        {
            _scene.YawAngleDegrees = mainVm.YawAngleDegrees;
        }

        DeckViewport.Camera = _scene.Camera;
        LightsVisual.Content = _scene.LightsGroup;
        DeckVisual.Content = _scene.DeckRootGroup;

        _scene.UpdateViewportAspect(DeckViewport.ActualWidth, DeckViewport.ActualHeight);
    }

    private void OnHostLoaded(object sender, RoutedEventArgs e)
    {
        _scene?.UpdateViewportAspect(DeckViewport.ActualWidth, DeckViewport.ActualHeight);
        RenderFrame();
    }

    private void OnHostClosed(object? sender, EventArgs e)
    {
        if (_hostWindow is not null)
        {
            _hostWindow.Loaded -= OnHostLoaded;
            _hostWindow.Closed -= OnHostClosed;
            _hostWindow.StateChanged -= OnHostStateChanged;
            _hostWindow.DragOver -= OnHostDragOver;
            _hostWindow.Drop -= OnHostDrop;
            _hostWindow.KeyDown -= OnHostKeyDown;
        }

        if (_viewModel is not null)
        {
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

    private void OnHostStateChanged(object? sender, EventArgs e)
    {
        if (_hostWindow is null)
        {
            return;
        }

        if (_hostWindow.WindowState == WindowState.Maximized)
        {
            double bottomPad = _hostWindow.ActualHeight > SystemParameters.WorkArea.Height + 4.0 ? 56.0 : 12.0;
            Padding = new Thickness(12.0, 12.0, 12.0, bottomPad);
        }
        else
        {
            Padding = new Thickness(0.0);
        }
    }

    private void OnViewportSizeChanged(object sender, SizeChangedEventArgs e)
    {
        _scene?.UpdateViewportAspect(e.NewSize.Width, e.NewSize.Height);
    }

    private void OnRenderInvalidated() => RenderFrame();

    private void OnMinimizeClick(object sender, RoutedEventArgs e) => OnMinimizeRequested();

    private void OnCloseClick(object sender, RoutedEventArgs e) => OnCloseRequested();

    private void OnCloseRequested() => _hostWindow?.Close();

    private void OnMinimizeRequested()
    {
        if (_hostWindow is not null)
        {
            _hostWindow.WindowState = WindowState.Minimized;
        }
    }

    private void RenderFrame()
    {
        if (_viewModel is null || _frontSurfaceBitmap is null || _scene is null || _viewModel.ActiveDeck is null)
        {
            return;
        }

        DeckRenderState state = _viewModel.RenderState;
        int logicalW = (int)_viewModel.ActiveDeck.LogicalWidth;
        int logicalH = (int)_viewModel.ActiveDeck.LogicalHeight;

        SkiaTextureHelper.RenderIntoBitmap(_frontSurfaceBitmap, (canvas, _, _) =>
        {
            canvas.Save();
            canvas.Translate(-FrontOffsetX, -FrontOffsetY);
            _renderer.Render(canvas, logicalW, logicalH, state);
            canvas.Restore();
        });

        _scene.Update(state);
    }

    private void OnViewportMouseDown(object sender, MouseButtonEventArgs e)
    {
        if (_viewModel is null || _scene is null || _viewModel.ActiveDeck is null)
        {
            return;
        }

        Point screenPos = e.GetPosition(DeckViewport);
        (Deck3DHitZone zone, SKPoint? logicalPoint) = HitTest3D(screenPos);
        if (zone == Deck3DHitZone.None)
        {
            return;
        }

        // Dragging by the top handle moves the window on screen
        if (zone == Deck3DHitZone.TopHandle && e.LeftButton == MouseButtonState.Pressed && _hostWindow is not null)
        {
            _hostWindow.DragMove();
            e.Handled = true;
            return;
        }

        bool isRight = e.ChangedButton == MouseButton.Right;
        if (zone == Deck3DHitZone.FrontInteractive && logicalPoint is SKPoint lp)
        {
            int logicalW = (int)_viewModel.ActiveDeck.LogicalWidth;
            int logicalH = (int)_viewModel.ActiveDeck.LogicalHeight;

            bool handled = _renderer.OnPointerDown(lp, logicalW, logicalH, DeckRotation.Deg0, isRight, out _);
            if (handled)
            {
                _isControlDragActive = true;
                _controlDragStartScreen = screenPos;
                _controlDragStartLogical = lp;
                DeckViewport.CaptureMouse();
                RenderFrame();
                e.Handled = true;
                return;
            }
        }

        // Horizontal drag along any non-interactive body area rotates the 3D machine around the Y axis
        if (e.LeftButton == MouseButtonState.Pressed)
        {
            _isRotating3D = true;
            _rotateStartScreenX = screenPos.X;
            _rotateStartYaw = _scene.YawAngleDegrees;
            DeckViewport.CaptureMouse();
            Cursor = Cursors.SizeWE;
            e.Handled = true;
        }
    }

    private void OnViewportMouseMove(object sender, MouseEventArgs e)
    {
        if (_viewModel is null || _scene is null || _viewModel.ActiveDeck is null)
        {
            return;
        }

        Point screenPos = e.GetPosition(DeckViewport);

        if (_isRotating3D)
        {
            double deltaX = screenPos.X - _rotateStartScreenX;
            _scene.YawAngleDegrees = _rotateStartYaw + deltaX * DegreesPerPixel;
            if (_viewModel is MainViewModel mainVm)
            {
                mainVm.YawAngleDegrees = _scene.YawAngleDegrees;
            }
            e.Handled = true;
            return;
        }

        int logicalW = (int)_viewModel.ActiveDeck.LogicalWidth;
        int logicalH = (int)_viewModel.ActiveDeck.LogicalHeight;

        if (_isControlDragActive)
        {
            double scaleY = logicalH / Math.Max(1.0, DeckViewport.ActualHeight);
            SKPoint dragPoint = new(_controlDragStartLogical.X, _controlDragStartLogical.Y + (float)((screenPos.Y - _controlDragStartScreen.Y) * scaleY));
            if (_renderer.OnPointerMove(dragPoint, logicalW, logicalH, _viewModel.RenderState))
            {
                RenderFrame();
            }

            e.Handled = true;
            return;
        }

        (Deck3DHitZone zone, SKPoint? logicalPoint) = HitTest3D(screenPos);
        if (zone == Deck3DHitZone.TopHandle)
        {
            Cursor = Cursors.SizeAll;
            if (_renderer.ClearHover())
            {
                RenderFrame();
            }
            return;
        }

        Cursor = Cursors.Arrow;
        if (zone == Deck3DHitZone.FrontInteractive && logicalPoint is SKPoint lp)
        {
            if (_renderer.OnPointerMove(lp, logicalW, logicalH, _viewModel.RenderState))
            {
                RenderFrame();
            }
        }
        else if (_renderer.ClearHover())
        {
            RenderFrame();
        }
    }

    private void OnViewportMouseUp(object sender, MouseButtonEventArgs e)
    {
        if (_viewModel is null || _scene is null || _viewModel.ActiveDeck is null)
        {
            return;
        }

        if (DeckViewport.IsMouseCaptured)
        {
            DeckViewport.ReleaseMouseCapture();
        }

        if (_isRotating3D)
        {
            _isRotating3D = false;
            Cursor = Cursors.Arrow;
            e.Handled = true;
            return;
        }

        if (_isControlDragActive)
        {
            _isControlDragActive = false;
            Point screenPos = e.GetPosition(DeckViewport);
            (_, SKPoint? rayPoint) = HitTest3D(screenPos);
            SKPoint releasePoint = rayPoint ?? _controlDragStartLogical;
            bool isRight = e.ChangedButton == MouseButton.Right;

            int logicalW = (int)_viewModel.ActiveDeck.LogicalWidth;
            int logicalH = (int)_viewModel.ActiveDeck.LogicalHeight;
            if (_renderer.OnPointerUp(releasePoint, logicalW, logicalH, DeckRotation.Deg0, isRight))
            {
                e.Handled = true;
            }

            RenderFrame();
        }
    }

    private void OnViewportMouseLeave(object sender, MouseEventArgs e)
    {
        if (!_isRotating3D && !_isControlDragActive)
        {
            Cursor = Cursors.Arrow;
            if (_renderer.ClearHover())
            {
                RenderFrame();
            }
        }
    }

    private (Deck3DHitZone Zone, SKPoint? LogicalPoint) HitTest3D(Point viewportPoint)
    {
        if (_scene is null)
        {
            return (Deck3DHitZone.None, null);
        }

        (Deck3DHitZone Zone, SKPoint? LogicalPoint) hitResultData = (Deck3DHitZone.None, null);
        VisualTreeHelper.HitTest(DeckViewport, null, hit =>
        {
            if (hit is RayMeshGeometry3DHitTestResult meshHit)
            {
                (Deck3DHitZone zone, SKPoint? pt) = _scene.ResolveHit(meshHit);
                if (zone != Deck3DHitZone.None)
                {
                    hitResultData = (zone, pt);
                    return HitTestResultBehavior.Stop;
                }
            }

            return HitTestResultBehavior.Continue;
        }, new PointHitTestParameters(viewportPoint));

        return hitResultData;
    }

    private void OnHostDragOver(object sender, DragEventArgs e)
    {
        if (e.Data.GetDataPresent(DataFormats.FileDrop))
        {
            e.Effects = DragDropEffects.Copy;
            e.Handled = true;
        }
    }

    private void OnHostDrop(object sender, DragEventArgs e)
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

    private void OnHostKeyDown(object sender, KeyEventArgs e)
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