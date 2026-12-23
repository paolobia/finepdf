using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media.Imaging;

namespace FinePdf.App.Views;

/// <summary>Shows a single sheet of the composition at full size (Esc or click to close).</summary>
public partial class SheetPreviewWindow : Window
{
    public SheetPreviewWindow()
        : this(string.Empty, string.Empty)
    {
    }

    public SheetPreviewWindow(string title, string caption)
    {
        InitializeComponent();
        Title = title;
        CaptionText.Text = caption;
        KeyDown += (_, e) =>
        {
            if (e.Key == Key.Escape)
            {
                Close();
            }
        };
    }

    public void SetImage(Bitmap bitmap) => PreviewImage.Source = bitmap;

    protected override void OnClosed(EventArgs e)
    {
        (PreviewImage.Source as IDisposable)?.Dispose();
        base.OnClosed(e);
    }
}
