using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using UsageNotch.Core;

namespace UsageNotch.App;

// Animate the visible shape inside a stable host. The details retain their final
// layout throughout opening, avoiding HWND resizing and text reflow on each frame.
public sealed class NotchSurface : Decorator
{
    public const double ContentWidth = NotchLayout.HostWidth;
    public const double HostWidth = ContentWidth;
    public const double HostHeight = NotchLayout.HostHeight;

    public static readonly DependencyProperty BackgroundProperty = DependencyProperty.Register(nameof(Background),
        typeof(Brush), typeof(NotchSurface), new FrameworkPropertyMetadata(Brushes.Transparent, FrameworkPropertyMetadataOptions.AffectsRender));
    public Brush Background { get => (Brush)GetValue(BackgroundProperty); set => SetValue(BackgroundProperty, value); }
    public static readonly DependencyProperty SurfaceWidthProperty = DependencyProperty.Register(nameof(SurfaceWidth),
        typeof(double), typeof(NotchSurface), new PropertyMetadata(360d, OnShapeChanged));
    public static readonly DependencyProperty SurfaceHeightProperty = DependencyProperty.Register(nameof(SurfaceHeight),
        typeof(double), typeof(NotchSurface), new PropertyMetadata(42d, OnShapeChanged));
    public static readonly DependencyProperty AttachedToTopProperty = DependencyProperty.Register(nameof(AttachedToTop),
        typeof(bool), typeof(NotchSurface), new PropertyMetadata(false, OnShapeChanged));
    public double SurfaceWidth { get => (double)GetValue(SurfaceWidthProperty); set => SetValue(SurfaceWidthProperty, value); }
    public double SurfaceHeight { get => (double)GetValue(SurfaceHeightProperty); set => SetValue(SurfaceHeightProperty, value); }
    public bool AttachedToTop { get => (bool)GetValue(AttachedToTopProperty); set => SetValue(AttachedToTopProperty, value); }
    private double LayoutWidth => double.IsNaN(Width) ? ActualWidth > 0 ? ActualWidth : HostWidth : Width;
    public Rect SurfaceBounds => new(Math.Max(0, (LayoutWidth - SurfaceWidth) / 2), 0, Math.Max(0, SurfaceWidth), Math.Max(0, SurfaceHeight));
    public event EventHandler? ShapeChanged;

    public NotchSurface() => UpdateShape();
    protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
    {
        base.OnRenderSizeChanged(sizeInfo);
        UpdateShape();
    }
    protected override void OnRender(DrawingContext drawingContext)
    {
        base.OnRender(drawingContext);
        drawingContext.DrawRectangle(Background, null, new Rect(RenderSize));
    }
    private static void OnShapeChanged(DependencyObject target, DependencyPropertyChangedEventArgs args) => ((NotchSurface)target).UpdateShape();
    private void UpdateShape()
    {
        var bounds = SurfaceBounds;
        var radius = Math.Min(AttachedToTop ? 18 : 24, Math.Min(bounds.Width, bounds.Height) / 2);
        Geometry geometry = AttachedToTop && radius > 0
            ? CreateAttachedShape(bounds, radius)
            : new RectangleGeometry(bounds, radius, radius);
        geometry.Freeze();
        Clip = geometry;
        ShapeChanged?.Invoke(this, EventArgs.Empty);
    }

    private static Geometry CreateAttachedShape(Rect bounds, double radius)
    {
        var shape = new StreamGeometry();
        using var path = shape.Open();
        var corner = new Size(radius, radius);
        path.BeginFigure(bounds.TopLeft, true, true);
        path.LineTo(bounds.TopRight, true, false);
        path.LineTo(new(bounds.Right, bounds.Bottom - radius), true, false);
        path.ArcTo(new(bounds.Right - radius, bounds.Bottom), corner, 0, false, SweepDirection.Clockwise, true, true);
        path.LineTo(new(bounds.Left + radius, bounds.Bottom), true, false);
        path.ArcTo(new(bounds.Left, bounds.Bottom - radius), corner, 0, false, SweepDirection.Clockwise, true, true);
        return shape;
    }
}
