using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using RetroPlayer.Base.ViewModels;
using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Core;
using SkiaSharp;

namespace RetroPlayer.Base.Views;

/// <summary>
/// Reusable WPF UserControl hosting the SkiaSharp WriteableBitmap surface, pointer routing, drag-and-drop, and playlist window.
/// </summary>
public partial class DeckCanvasView : UserControl
{
    private readonly DeckHostRenderer _renderer = new();
    private Window? _hostWindow;
    private IDeckHostViewModel? _viewModel;
    private WriteableBitmap? _surfaceBitmap;
    private PlaylistWindow? _playlistWindow;
    private bool _ownsPlaylistWindow;
    private string _playlistTitle = "Playlist";
    private string _playlistHeader = "PLAYLIST";

    public event Action? RequestSwitchDeck;

    public DeckCanvasView()
    {
        InitializeComponent();
        SizeChanged += OnCanvasSizeChanged;
    }

    private void OnCanvasSizeChanged(object sender, SizeChangedEventArgs e)
    {
        if (_viewModel is null || _hostWindow is null || !_hostWindow.IsLoaded || ActualWidth < 1 || ActualHeight < 1)
        {
            return;
        }

        EnsureSurfaceBitmap();
        RenderFrame();
    }

    /// <summary>
    /// Binds this rendering surface to the host window and deck ViewModel.
    /// </summary>
    public void Attach(Window hostWindow, IDeckHostViewModel viewModel, string playlistTitle = "Playlist", string playlistHeader = "PLAYLIST", PlaylistWindow? sharedPlaylistWindow = null)
    {
        ArgumentNullException.ThrowIfNull(hostWindow);
        ArgumentNullException.ThrowIfNull(viewModel);

        if (_hostWindow is not null || _viewModel is not null)
        {
            Detach(disposeViewModel: false);
        }

        _hostWindow = hostWindow;
        _viewModel = viewModel;
        _playlistTitle = playlistTitle;
        _playlistHeader = playlistHeader;
        _playlistWindow = sharedPlaylistWindow;
        _ownsPlaylistWindow = sharedPlaylistWindow is null;

        if (_ownsPlaylistWindow)
        {
            _hostWindow.DataContext = _viewModel;
        }

        _hostWindow.AllowDrop = true;
        _hostWindow.Loaded += OnHostLoaded;
        _hostWindow.Closed += OnHostClosed;
        _hostWindow.DragOver += OnHostDragOver;
        _hostWindow.Drop += OnHostDrop;
        _hostWindow.KeyDown += OnHostKeyDown;

        if (_playlistWindow is not null)
        {
            _playlistWindow.DataContext = _viewModel;
        }

        _renderer.SetDeck(_viewModel.ActiveDeck);
        _renderer.ActionTriggered += _viewModel.HandleDeckAction;
        _renderer.ControlValueChanged += _viewModel.HandleControlValueChanged;

        _viewModel.RenderInvalidated += OnRenderInvalidated;
        _viewModel.RequestTogglePlaylist += OnTogglePlaylistRequested;
        _viewModel.RequestSwitchDeck += OnSwitchDeckRequested;
        _viewModel.RequestClose += OnCloseRequested;
        _viewModel.RequestMinimize += OnMinimizeRequested;

        if (_hostWindow.IsLoaded)
        {
            EnsureSurfaceBitmap();
            RenderFrame();
        }
    }

    /// <summary>
    /// Unsubscribes host window, renderer, and ViewModel events without closing the host window or a shared playlist window.
    /// </summary>
    public void Detach(bool disposeViewModel = false)
    {
        if (DeckDisplayImage.IsMouseCaptured)
        {
            DeckDisplayImage.ReleaseMouseCapture();
        }

        _renderer.ClearHover();

        if (_hostWindow is not null)
        {
            _hostWindow.Loaded -= OnHostLoaded;
            _hostWindow.Closed -= OnHostClosed;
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
            _viewModel.RequestSwitchDeck -= OnSwitchDeckRequested;
            _viewModel.RequestClose -= OnCloseRequested;
            _viewModel.RequestMinimize -= OnMinimizeRequested;

            if (disposeViewModel)
            {
                _viewModel.Dispose();
            }
        }

        if (_ownsPlaylistWindow)
        {
            _playlistWindow?.Close();
        }

        _playlistWindow = null;
        _ownsPlaylistWindow = false;
        _viewModel = null;
        _hostWindow = null;
    }

    private void OnHostLoaded(object sender, RoutedEventArgs e)
    {
        EnsureSurfaceBitmap();
        RenderFrame();
    }

    private void OnHostClosed(object? sender, EventArgs e) => Detach(disposeViewModel: true);

    private void OnRenderInvalidated() => RenderFrame();

    private void OnSwitchDeckRequested() => RequestSwitchDeck?.Invoke();

    private void OnCloseRequested() => _hostWindow?.Close();

    private void OnMinimizeRequested()
    {
        if (_hostWindow is not null)
        {
            _hostWindow.WindowState = WindowState.Minimized;
        }
    }

    private void EnsureSurfaceBitmap()
    {
        int pixelWidth = Math.Max(1, (int)ActualWidth);
        int pixelHeight = Math.Max(1, (int)ActualHeight);

        if (_surfaceBitmap is not null && _surfaceBitmap.PixelWidth == pixelWidth && _surfaceBitmap.PixelHeight == pixelHeight)
        {
            return;
        }

        _surfaceBitmap = new WriteableBitmap(pixelWidth, pixelHeight, 96, 96, PixelFormats.Pbgra32, null);
        DeckDisplayImage.Source = _surfaceBitmap;
    }

    private void RenderFrame()
    {
        if (_viewModel is null)
        {
            return;
        }

        EnsureSurfaceBitmap();
        if (_surfaceBitmap is null)
        {
            return;
        }

        int width = _surfaceBitmap.PixelWidth;
        int height = _surfaceBitmap.PixelHeight;

        _surfaceBitmap.Lock();
        try
        {
            SKImageInfo info = new(width, height, SKColorType.Bgra8888, SKAlphaType.Premul);
            using (SKSurface surface = SKSurface.Create(info, _surfaceBitmap.BackBuffer, _surfaceBitmap.BackBufferStride))
            {
                if (surface is not null)
                {
                    _renderer.Render(surface.Canvas, width, height, _viewModel.RenderState);
                }
            }

            _surfaceBitmap.AddDirtyRect(new Int32Rect(0, 0, width, height));
        }
        finally
        {
            _surfaceBitmap.Unlock();
        }
    }

    private SKPoint GetCanvasPoint(MouseEventArgs e)
    {
        Point p = e.GetPosition(DeckDisplayImage);
        float scaleX = _surfaceBitmap is not null ? (float)_surfaceBitmap.PixelWidth / (float)Math.Max(1, DeckDisplayImage.ActualWidth) : 1.0f;
        float scaleY = _surfaceBitmap is not null ? (float)_surfaceBitmap.PixelHeight / (float)Math.Max(1, DeckDisplayImage.ActualHeight) : 1.0f;
        return new SKPoint((float)p.X * scaleX, (float)p.Y * scaleY);
    }

    private void OnDeckMouseDown(object sender, MouseButtonEventArgs e)
    {
        if (_surfaceBitmap is null || _viewModel is null)
        {
            return;
        }

        SKPoint point = GetCanvasPoint(e);
        bool isRight = e.ChangedButton == MouseButton.Right;

        bool handled = _renderer.OnPointerDown(point, _surfaceBitmap.PixelWidth, _surfaceBitmap.PixelHeight, _viewModel.Rotation, isRight, out bool shouldDragWindow);
        if (handled)
        {
            DeckDisplayImage.CaptureMouse();
            e.Handled = true;
            return;
        }

        if (shouldDragWindow && e.LeftButton == MouseButtonState.Pressed && _hostWindow is not null)
        {
            _hostWindow.DragMove();
            e.Handled = true;
        }
    }

    private void OnDeckMouseMove(object sender, MouseEventArgs e)
    {
        if (_surfaceBitmap is null || _viewModel is null)
        {
            return;
        }

        SKPoint point = GetCanvasPoint(e);
        if (_renderer.OnPointerMove(point, _surfaceBitmap.PixelWidth, _surfaceBitmap.PixelHeight, _viewModel.RenderState))
        {
            RenderFrame();
        }
    }

    private void OnDeckMouseUp(object sender, MouseButtonEventArgs e)
    {
        if (_surfaceBitmap is null || _viewModel is null)
        {
            return;
        }

        SKPoint point = GetCanvasPoint(e);
        bool isRight = e.ChangedButton == MouseButton.Right;

        if (DeckDisplayImage.IsMouseCaptured)
        {
            DeckDisplayImage.ReleaseMouseCapture();
        }

        if (_renderer.OnPointerUp(point, _surfaceBitmap.PixelWidth, _surfaceBitmap.PixelHeight, _viewModel.Rotation, isRight))
        {
            e.Handled = true;
        }

        RenderFrame();
    }

    private void OnDeckMouseLeave(object sender, MouseEventArgs e)
    {
        if (_renderer.ClearHover())
        {
            RenderFrame();
        }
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

        if (e.Key == Key.Tab)
        {
            _viewModel.CycleRotation();
            e.Handled = true;
        }
        else if (e.Key == Key.Space)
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
            _ownsPlaylistWindow = true;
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