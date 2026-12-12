using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using RetroPlayer.Audio.Services;
using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Core;
using RetroPlayer.Vesna207.Services;
using RetroPlayer.Vesna207.ViewModels;
using RetroPlayer.Vesna207.Views;
using SkiaSharp;

namespace RetroPlayer.Vesna207;

/// <summary>
/// Interaction logic and SkiaSharp WriteableBitmap host for MainWindow.
/// </summary>
public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;
    private readonly DeckHostRenderer _renderer;
    private CassetteWindow? _cassetteWindow;
    private WriteableBitmap? _surfaceBitmap;

    public MainWindow()
    {
        InitializeComponent();

        NAudioPlayerService audioService = new();
        WpfFilePickerService filePicker = new();
        JsonDeckSettingsService settingsService = new();

        _viewModel = new MainViewModel(audioService, filePicker, settingsService);
        DataContext = _viewModel;

        _renderer = new DeckHostRenderer();
        _renderer.SetDeck(_viewModel.ActiveDeck);

        _renderer.ActionTriggered += _viewModel.HandleDeckAction;
        _renderer.ControlValueChanged += _viewModel.HandleControlValueChanged;

        _viewModel.RenderInvalidated += OnRenderInvalidated;
        _viewModel.RequestTogglePlaylist += OnTogglePlaylistRequested;
        _viewModel.RequestClose += Close;
        _viewModel.RequestMinimize += () => WindowState = WindowState.Minimized;

        Loaded += OnWindowLoaded;
        Closed += OnWindowClosed;
    }

    private void OnWindowLoaded(object sender, RoutedEventArgs e)
    {
        EnsureSurfaceBitmap();
        RenderFrame();
    }

    private void OnWindowClosed(object? sender, EventArgs e)
    {
        _cassetteWindow?.Close();
        _viewModel.Dispose();
    }

    private void OnRenderInvalidated() => RenderFrame();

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
        if (_surfaceBitmap is null)
        {
            return;
        }

        SKPoint point = GetCanvasPoint(e);
        bool isRight = e.ChangedButton == MouseButton.Right;

        bool handled = _renderer.OnPointerDown(point, _surfaceBitmap.PixelWidth, _surfaceBitmap.PixelHeight, _viewModel.Rotation, isRight, out bool shouldDragWindow);
        if (handled)
        {
            DeckDisplayImage.CaptureMouse();
            RenderFrame();
            e.Handled = true;
            return;
        }

        if (shouldDragWindow && e.LeftButton == MouseButtonState.Pressed)
        {
            DragMove();
            e.Handled = true;
        }
    }

    private void OnDeckMouseMove(object sender, MouseEventArgs e)
    {
        if (_surfaceBitmap is null)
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
        if (_surfaceBitmap is null)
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

    private void OnWindowDragOver(object sender, DragEventArgs e)
    {
        if (e.Data.GetDataPresent(DataFormats.FileDrop))
        {
            e.Effects = DragDropEffects.Copy;
            e.Handled = true;
        }
    }

    private void OnWindowDrop(object sender, DragEventArgs e)
    {
        if (!e.Data.GetDataPresent(DataFormats.FileDrop))
        {
            return;
        }

        if (e.Data.GetData(DataFormats.FileDrop) is string[] files && files.Length > 0)
        {
            _viewModel.AddFiles(files);
            e.Handled = true;
        }
    }

    private void OnWindowKeyDown(object sender, KeyEventArgs e)
    {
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
        if (_cassetteWindow is null)
        {
            _cassetteWindow = new CassetteWindow { Owner = this, DataContext = _viewModel };
        }

        if (_viewModel.IsPlaylistOpen)
        {
            _cassetteWindow.Show();
            _cassetteWindow.Activate();
        }
        else
        {
            _cassetteWindow.Hide();
        }
    }
}