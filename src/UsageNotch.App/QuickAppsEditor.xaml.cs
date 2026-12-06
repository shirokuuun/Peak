using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using UsageNotch.Core;

namespace UsageNotch.App;

internal partial class QuickAppsEditor : UserControl
{
    private readonly ObservableCollection<Row> _rows = [];
    private readonly Func<QuickApp?> _choose;
    private readonly Func<QuickApp, ImageSource?> _icon;
    private readonly Action<string> _error;
    internal QuickApp[] Pinned => _rows.Select(row => row.App).ToArray();

    internal QuickAppsEditor(IEnumerable<QuickApp> apps, Func<QuickApp?> choose, Func<QuickApp, ImageSource?> icon, Action<string> error)
    {
        InitializeComponent();
        _choose = choose;
        _icon = icon;
        _error = error;
        foreach (var app in apps) _rows.Add(new(app, icon(app)));
        Rows.ItemsSource = _rows;
        RefreshRows();
    }

    private void RefreshRows()
    {
        _error("");
        Empty.Visibility = _rows.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        for (var i = 0; i < _rows.Count; i++)
        {
            _rows[i].CanMoveUp = i > 0;
            _rows[i].CanMoveDown = i + 1 < _rows.Count;
        }
    }

    private void Choose(Row? previous)
    {
        if (_choose() is not { } app) return;
        if (_rows.Any(row => row != previous && row.App.Kind == app.Kind &&
                string.Equals(row.App.Target, app.Target, StringComparison.OrdinalIgnoreCase)))
        {
            _error("That app is already pinned.");
            return;
        }
        var row = new Row(app, _icon(app));
        if (previous is null) _rows.Add(row);
        else _rows[_rows.IndexOf(previous)] = row;
        RefreshRows();
    }

    private static Row ButtonRow(object sender) => (Row)((Button)sender).DataContext;
    private void OnAdd(object sender, RoutedEventArgs e) => Choose(null);
    private void OnReplace(object sender, RoutedEventArgs e) => Choose(ButtonRow(sender));
    private void OnRemove(object sender, RoutedEventArgs e) { _rows.Remove(ButtonRow(sender)); RefreshRows(); }
    private void OnMoveUp(object sender, RoutedEventArgs e) => Move(ButtonRow(sender), -1);
    private void OnMoveDown(object sender, RoutedEventArgs e) => Move(ButtonRow(sender), 1);
    private void Move(Row row, int direction)
    {
        var index = _rows.IndexOf(row);
        _rows.Move(index, index + direction);
        RefreshRows();
    }

    private sealed class Row(QuickApp app, ImageSource? icon) : ObservableObject
    {
        private bool _up, _down;
        public QuickApp App => app;
        public ImageSource? Icon => icon;
        public bool CanMoveUp { get => _up; set => Set(ref _up, value); }
        public bool CanMoveDown { get => _down; set => Set(ref _down, value); }
    }
}
