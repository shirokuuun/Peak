using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;

namespace UsageNotch.App;

// The texture coordinates stay fixed to the tile while its leading edge wraps toward the bin.
public sealed class AppDragPreview : Viewport3D
{
    private const int Divisions = 16;
    private const double TileSize = 37;
    private const double PullRadius = 104;
    private static readonly TimeSpan SwallowDuration = TimeSpan.FromMilliseconds(185);
    private readonly MeshGeometry3D _mesh = new();
    private readonly GeometryModel3D _model = new();
    private readonly Point3DCollection _flat = new();
    private readonly Stopwatch _finish = new();
    private Point _drop, _target;
    private Vector _direction = new(1, 0);

    public AppDragPreview()
    {
        Width = Height = 2 * (PullRadius + TileSize);
        Camera = new OrthographicCamera(new Point3D(0, 0, 2), new Vector3D(0, 0, -1), new Vector3D(0, 1, 0), Width);
        for (var row = 0; row <= Divisions; row++)
        for (var col = 0; col <= Divisions; col++)
        {
            var u = (double)col / Divisions;
            var v = (double)row / Divisions;
            _mesh.TextureCoordinates.Add(new Point(u, v));
            _flat.Add(new Point3D((u - .5) * TileSize, (.5 - v) * TileSize, 0));
            if (row == Divisions || col == Divisions) continue;
            var a = row * (Divisions + 1) + col;
            var b = a + Divisions + 1;
            foreach (var index in new[] { a, b, a + 1, a + 1, b, b + 1 }) _mesh.TriangleIndices.Add(index);
        }
        _flat.Freeze();
        _mesh.Positions = _flat;
        _model.Geometry = _mesh;
        var scene = new Model3DGroup();
        scene.Children.Add(new AmbientLight(Colors.White));
        scene.Children.Add(_model);
        Children.Add(new ModelVisual3D { Content = scene });
        Unloaded += (_, _) => Clear();
    }

    internal void Start(Button tile)
    {
        Clear();
        // Snapshot before dimming the source. This also captures letter tiles and the current theme.
        var visual = new DrawingVisual();
        var bounds = new Rect(tile.RenderSize);
        using (var drawing = visual.RenderOpen())
        {
            drawing.DrawRoundedRectangle(tile.Background, null, bounds, 8, 8);
            var icon = (FrameworkElement)tile.Content;
            var iconBrush = new VisualBrush(icon) { Stretch = Stretch.Uniform };
            drawing.DrawRectangle(iconBrush, null, new Rect(5, 5, bounds.Width - 10, bounds.Height - 10));
        }
        var dpi = VisualTreeHelper.GetDpi(tile);
        var bitmap = new RenderTargetBitmap((int)Math.Ceiling(bounds.Width * dpi.DpiScaleX),
            (int)Math.Ceiling(bounds.Height * dpi.DpiScaleY), dpi.PixelsPerInchX, dpi.PixelsPerInchY, PixelFormats.Pbgra32);
        bitmap.Render(visual);
        bitmap.Freeze();
        var material = new DiffuseMaterial(new ImageBrush(bitmap));
        material.Freeze();
        _model.Material = material;
        Visibility = Visibility.Visible;
    }

    internal double Follow(Point pointer, Point target)
    {
        Canvas.SetLeft(this, pointer.X - Width / 2);
        Canvas.SetTop(this, pointer.Y - Height / 2);
        var pull = target - pointer;
        var distance = pull.Length;
        var strength = SystemParameters.ClientAreaAnimation ? Smooth((PullRadius - distance) / 55) : 0;
        if (strength <= 0) { _mesh.Positions = _flat; return 0; }
        if (distance > .01) _direction = pull / distance;
        var side = new Vector(-_direction.Y, _direction.X);
        var extent = TileSize / 2 * (Math.Abs(_direction.X) + Math.Abs(_direction.Y));
        var size = .12 + .88 * Smooth(distance / 35);
        var points = new Point3DCollection(_flat.Count);
        foreach (var vertex in _flat)
        {
            var offset = new Vector(vertex.X, -vertex.Y);
            var along = offset * _direction;
            var across = offset * side;
            var edge = .5 + .5 * along / extent;
            var grip = strength * (.04 + .94 * edge * edge);
            // Pull the near edge farther, squeeze its width, and bend the taper into an arc.
            along = along * size * (1 - grip) + distance * grip;
            across = across * size * (1 - grip) * (1 - grip) + distance * .46 * Math.Sin(Math.PI * grip);
            var warped = along * _direction + across * side;
            points.Add(new Point3D(warped.X, -warped.Y, 0));
        }
        points.Freeze();
        _mesh.Positions = points;
        return strength;
    }

    private static double Smooth(double value)
    {
        var t = Math.Clamp(value, 0, 1);
        return t * t * (3 - 2 * t);
    }

    internal void Swallow(Point pointer, Point target)
    {
        if (!SystemParameters.ClientAreaAnimation) { Clear(); return; }
        _drop = pointer;
        _target = target;
        _finish.Restart();
        CompositionTarget.Rendering += OnFinishFrame;
    }

    private void OnFinishFrame(object? sender, EventArgs args)
    {
        var t = Math.Min(1, _finish.Elapsed / SwallowDuration);
        if (t >= 1) { Clear(); return; }
        var offset = _drop - _target;
        var tangent = new Vector(offset.Y, -offset.X);
        Follow(_target + (1 - Smooth(t)) * (offset + tangent * (.6 * t)), _target);
        Opacity = 1 - Smooth(t);
    }

    internal void Clear()
    {
        if (_finish.IsRunning)
        {
            CompositionTarget.Rendering -= OnFinishFrame;
            _finish.Reset();
        }
        Visibility = Visibility.Collapsed;
        _model.Material = null;
        _mesh.Positions = _flat;
        Opacity = 1;
    }
}
