using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using UsageNotch.Core;

namespace UsageNotch.App;

public partial class DailySectionPicker : UserControl
{
    private readonly ObservableCollection<Entry> _entries;
    internal DailySection[] VisibleSections => _entries.Where(entry => entry.Enabled).Select(entry => entry.Section).ToArray();

    internal DailySectionPicker(DailySection[] enabled)
    {
        InitializeComponent();
        _entries = new(enabled.Concat(Enum.GetValues<DailySection>().Except(enabled))
            .Select(section => new Entry(section, enabled.Contains(section))));
        foreach (var entry in _entries)
            entry.PropertyChanged += (_, args) => { if (args.PropertyName == nameof(Entry.Enabled)) UpdateEmptyPreview(); };
        Rows.ItemsSource = Preview.ItemsSource = _entries;
        UpdatePositions();
        UpdateEmptyPreview();
    }

    private void UpdateEmptyPreview() =>
        EmptyPreview.Visibility = _entries.Any(entry => entry.Enabled) ? Visibility.Collapsed : Visibility.Visible;

    private void UpdatePositions()
    {
        for (var i = 0; i < _entries.Count; i++)
        {
            _entries[i].CanMoveUp = i > 0;
            _entries[i].CanMoveDown = i + 1 < _entries.Count;
        }
    }

    private void Move(Entry entry, int index)
    {
        var old = _entries.IndexOf(entry);
        if (old == index || index < 0 || index >= _entries.Count) return;
        _entries.Move(old, index);
        UpdatePositions();
    }

    private void OnMoveUp(object sender, RoutedEventArgs e)
    {
        var entry = (Entry)((Button)sender).DataContext;
        Move(entry, _entries.IndexOf(entry) - 1);
    }

    private void OnMoveDown(object sender, RoutedEventArgs e)
    {
        var entry = (Entry)((Button)sender).DataContext;
        Move(entry, _entries.IndexOf(entry) + 1);
    }

    private Entry? RowUnderPointer()
    {
        if (Rows.InputHitTest(Mouse.GetPosition(Rows)) is not DependencyObject hit) return null;
        return (ItemsControl.ContainerFromElement(Rows, hit) as FrameworkElement)?.DataContext as Entry;
    }

    private void OnDrag(object sender, DragDeltaEventArgs e)
    {
        var target = RowUnderPointer();
        foreach (var entry in _entries) entry.DropTarget = entry == target;
    }

    private void OnDrop(object sender, DragCompletedEventArgs e)
    {
        foreach (var entry in _entries) entry.DropTarget = false;
        if (!e.Canceled && RowUnderPointer() is { } target)
            Move((Entry)((Thumb)sender).DataContext, _entries.IndexOf(target));
    }

    private sealed class Entry(DailySection section, bool enabled) : ObservableObject
    {
        private bool _enabled = enabled, _up, _down, _dropTarget;
        public DailySection Section => section;
        public bool Enabled { get => _enabled; set => Set(ref _enabled, value); }
        public bool CanMoveUp { get => _up; set => Set(ref _up, value); }
        public bool CanMoveDown { get => _down; set => Set(ref _down, value); }
        public bool DropTarget { get => _dropTarget; set => Set(ref _dropTarget, value); }
        public string IconName => SectionIcon(Section);
    }

    internal static string SectionIcon(DailySection section) => section switch
        {
            DailySection.Music => "music-library",
            DailySection.Apps => "dashboard",
            DailySection.Dates => "calendar-date",
            DailySection.Timer => "timer",
            DailySection.Basketball => "basketball",
            _ => "edit"
        };
}
