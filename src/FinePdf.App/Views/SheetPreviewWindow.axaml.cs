using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media.Imaging;

namespace FinePdf.App.Views;

/// <summary>
/// Shows a single sheet of the composition at full size, with zoom (Ctrl+wheel, +/-, buttons).
/// Esc closes it. Zoom 1.0 = fit to window.
/// </summary>
public partial class SheetPreviewWindow : Window
{
    private const double MinZoom = 1.0;
    private const double MaxZoom = 6.0;
    private const double ViewMargin = 24;

    private Bitmap? _bitmap;
    private double _zoom = 1.0;
    private bool _actualSize;

    public SheetPreviewWindow()
        : this(string.Empty, string.Empty)
    {
    }

    public SheetPreviewWindow(string title, string caption)
    {
        InitializeComponent();
        Title = title;
        CaptionText.Text = caption;

        Scroller.SizeChanged += (_, _) => ApplyZoom();
        ZoomInButton.Click += (_, _) => Step(1.25);
        ZoomOutButton.Click += (_, _) => Step(1 / 1.25);
        ZoomFitButton.Click += (_, _) => SetFit();
        Zoom100Button.Click += (_, _) => SetActualSize();
        AddHandler(PointerWheelChangedEvent, OnWheel, Avalonia.Interactivity.RoutingStrategies.Tunnel);
        KeyDown += OnKeyDown;
    }

    public void SetImage(Bitmap bitmap)
    {
        _bitmap = bitmap;
        PreviewImage.Source = bitmap;
        ApplyZoom();
    }

    protected override void OnClosed(EventArgs e)
    {
        PreviewImage.Source = null;
        _bitmap?.Dispose();
        base.OnClosed(e);
    }

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        switch (e.Key)
        {
            case Key.Escape:
                Close();
                break;
            case Key.Add or Key.OemPlus:
                Step(1.25);
                break;
            case Key.Subtract or Key.OemMinus:
                Step(1 / 1.25);
                break;
            case Key.D0 or Key.NumPad0:
                SetFit();
                break;
            case Key.D1 or Key.NumPad1:
                SetActualSize();
                break;
            default:
                return;
        }

        e.Handled = true;
    }

    private void OnWheel(object? sender, PointerWheelEventArgs e)
    {
        if ((e.KeyModifiers & KeyModifiers.Control) == 0)
        {
            return; // plain wheel scrolls
        }

        Step(e.Delta.Y > 0 ? 1.15 : 1 / 1.15);
        e.Handled = true;
    }

    private void Step(double factor)
    {
        _actualSize = false;
        _zoom = Math.Clamp(_zoom * factor, MinZoom, MaxZoom);
        ApplyZoom();
    }

    private void SetFit()
    {
        _actualSize = false;
        _zoom = 1.0;
        ApplyZoom();
    }

    private void SetActualSize()
    {
        _actualSize = true;
        ApplyZoom();
    }

    private (double Width, double Height) FitSize()
    {
        if (_bitmap is null)
        {
            return (0, 0);
        }

        double availW = Math.Max(50, Scroller.Bounds.Width - ViewMargin);
        double availH = Math.Max(50, Scroller.Bounds.Height - ViewMargin);
        double scale = Math.Min(availW / _bitmap.Size.Width, availH / _bitmap.Size.Height);
        return (_bitmap.Size.Width * scale, _bitmap.Size.Height * scale);
    }

    private void ApplyZoom()
    {
        if (_bitmap is null)
        {
            return;
        }

        (double fitW, double fitH) = FitSize();
        if (fitW <= 0)
        {
            return;
        }

        double w, h;
        if (_actualSize)
        {
            // Full sheet at 96 dpi relative to its paper size is unknown here: use the rendered
            // bitmap's native pixels as "100%" (1 image px = 1 device-independent px).
            w = _bitmap.Size.Width;
            h = _bitmap.Size.Height;
            _zoom = Math.Clamp(w / fitW, MinZoom, MaxZoom);
            w = fitW * _zoom;
            h = fitH * _zoom;
        }
        else
        {
            w = fitW * _zoom;
            h = fitH * _zoom;
        }

        PreviewImage.Width = w;
        PreviewImage.Height = h;
        ZoomText.Text = _zoom <= 1.0001 ? "Adatta" : $"{_zoom * 100:0}%";
    }
}
