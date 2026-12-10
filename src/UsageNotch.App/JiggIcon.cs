using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace UsageNotch.App;

public sealed class JiggIcon : Border
{
    public static readonly DependencyProperty SymbolProperty = DependencyProperty.Register(
        nameof(Symbol), typeof(string), typeof(JiggIcon), new PropertyMetadata(null, UpdateMask));

    public static readonly DependencyProperty SolidProperty = DependencyProperty.Register(
        nameof(Solid), typeof(bool), typeof(JiggIcon), new PropertyMetadata(false, UpdateMask));

    public string Symbol
    {
        get => (string)GetValue(SymbolProperty);
        set => SetValue(SymbolProperty, value);
    }

    public bool Solid
    {
        get => (bool)GetValue(SolidProperty);
        set => SetValue(SolidProperty, value);
    }

    public double Rotation
    {
        get => (LayoutTransform as RotateTransform)?.Angle ?? 0;
        set => LayoutTransform = new RotateTransform(value);
    }

    public JiggIcon()
    {
        Width = Height = 18;
        HorizontalAlignment = HorizontalAlignment.Center;
        VerticalAlignment = VerticalAlignment.Center;
        RenderTransformOrigin = new Point(.5, .5);
        RenderTransform = new ScaleTransform();
        OpacityMask = Brushes.Transparent;
        SetBinding(BackgroundProperty, new Binding
        {
            RelativeSource = RelativeSource.Self,
            Path = new PropertyPath("(0)", TextElement.ForegroundProperty)
        });
    }

    private static void UpdateMask(DependencyObject sender, DependencyPropertyChangedEventArgs args)
    {
        var icon = (JiggIcon)sender;
        if (string.IsNullOrEmpty(icon.Symbol)) icon.OpacityMask = Brushes.Transparent;
        else icon.SetResourceReference(OpacityMaskProperty, $"Jigg.{icon.Symbol}.{(icon.Solid ? "solid" : "outline")}");
    }

    protected override void OnMouseEnter(MouseEventArgs e)
    {
        base.OnMouseEnter(e);
        if (!SystemParameters.ClientAreaAnimation) return;
        var pulse = new DoubleAnimation(1, 1.08, TimeSpan.FromMilliseconds(100))
        {
            AutoReverse = true,
            FillBehavior = FillBehavior.Stop
        };
        var scale = (ScaleTransform)RenderTransform;
        scale.BeginAnimation(ScaleTransform.ScaleXProperty, pulse);
        scale.BeginAnimation(ScaleTransform.ScaleYProperty, pulse);
    }
}
