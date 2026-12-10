using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;

namespace UsageNotch.App;

internal sealed partial class DailyEditorWindow : Window
{
    public DailyEditorWindow(Window owner, string title, double width = 500)
    {
        InitializeComponent();
        Owner = owner;
        Title = title;
        Width = Math.Min(width, SystemParameters.WorkArea.Width);
        MaxHeight = Math.Max(220, SystemParameters.WorkArea.Height - 40);
    }

    private void OnDragHeader(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (e.LeftButton == System.Windows.Input.MouseButtonState.Pressed) DragMove();
    }

    private void OnClose(object sender, RoutedEventArgs e) => DialogResult = false;

    public void Error(string message)
    {
        ErrorMessage.Text = message;
        ErrorMessage.Visibility = message.Length == 0 ? Visibility.Collapsed : Visibility.Visible;
    }

    public Button AddActions(string label, Func<bool>? commit = null, bool destructive = false)
    {
        var cancel = new Button { Content = commit is null ? label : "Cancel", IsCancel = true, IsDefault = destructive };
        Actions.Children.Add(cancel);
        if (commit is null) return cancel;
        var save = new Button { Content = label, IsDefault = !destructive, Margin = new Thickness(8, 0, 0, 0),
            Background = Brushes.WhiteSmoke, Foreground = Brushes.Black };
        if (destructive) save.SetResourceReference(BackgroundProperty, "CriticalBrush");
        save.Click += (_, _) => { if (commit()) DialogResult = true; };
        Actions.Children.Add(save);
        return save;
    }

    public StackPanel AddCard()
    {
        var content = new StackPanel();
        Body.Children.Add(new Border { Style = (Style)FindResource("Card"), Child = content });
        return content;
    }

    public static ListBox CreateList(string label, double height)
    {
        var list = new ListBox { Height = height, Padding = new Thickness(4) };
        AutomationProperties.SetName(list, label);
        list.SetResourceReference(BackgroundProperty, "PanelBrush");
        list.SetResourceReference(ForegroundProperty, "TextBrush");
        list.SetResourceReference(BorderBrushProperty, "CardBorderBrush");
        return list;
    }

    public static Button AddAction(Panel row, string label, Action action)
    {
        var button = new Button { Content = label, Margin = new Thickness(0, 0, 6, 5) };
        button.Click += (_, _) => action();
        row.Children.Add(button);
        return button;
    }

    public WrapPanel AddActionRow()
    {
        var row = new WrapPanel { Margin = new Thickness(0, 8, 0, 0) };
        Body.Children.Add(row);
        return row;
    }
}
