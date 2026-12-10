using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using UsageNotch.Core;

namespace UsageNotch.App;

internal partial class DateEditorFields : UserControl
{
    private readonly bool _twelveHour;
    private readonly DateReminder? _original;

    internal DateEditorFields(DateReminder? original)
    {
        InitializeComponent();
        _original = original;
        var culture = CultureInfo.CurrentCulture;
        Language = System.Windows.Markup.XmlLanguage.GetLanguage(culture.IetfLanguageTag);
        _twelveHour = culture.DateTimeFormat.ShortTimePattern.Contains('h');
        var time = original?.Time ?? new TimeOnly(9, 0);
        Hour.ItemsSource = Enumerable.Range(_twelveHour ? 1 : 0, _twelveHour ? 12 : 24);
        Hour.SelectedItem = _twelveHour ? (time.Hour + 11) % 12 + 1 : time.Hour;
        Minute.ItemsSource = Enumerable.Range(0, 60).Select(minute => minute.ToString("00")).ToArray();
        Minute.SelectedIndex = time.Minute;
        Period.ItemsSource = new[] { culture.DateTimeFormat.AMDesignator, culture.DateTimeFormat.PMDesignator };
        Period.SelectedIndex = time.Hour / 12;
        Period.Visibility = _twelveHour ? Visibility.Visible : Visibility.Collapsed;
        DateTitle.Text = original?.Title ?? "";
        var today = DateTime.Today;
        Day.DisplayDateStart = today;
        Day.BlackoutDates.AddDatesInPast();
        var savedDate = original?.Date.ToDateTime(TimeOnly.MinValue) ?? today;
        Day.SelectedDate = savedDate >= today ? savedDate : null;
        Repeat.ItemsSource = Enum.GetValues<DateRepeat>();
        Repeat.SelectedItem = original?.Repeat ?? DateRepeat.None;
        WithTime.IsChecked = original?.Time.HasValue == true;
        Notify.IsChecked = original?.Notify ?? true;
        UpdateTime();
    }

    private void OnTimeChanged(object sender, RoutedEventArgs e) => UpdateTime();

    private void UpdateTime()
    {
        Clock.Visibility = WithTime.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        ReminderHint.Text = WithTime.IsChecked == true ? "Notify at the selected time." :
            $"Notify at {new TimeOnly(9, 0):t} when no time is set.";
    }

    internal DateReminder? ReadReminder()
    {
        if (string.IsNullOrWhiteSpace(DateTitle.Text) || Day.SelectedDate is not { } day || day.Date < DateTime.Today) return null;
        TimeOnly? time = null;
        if (WithTime.IsChecked == true)
        {
            var hour = (int)Hour.SelectedItem;
            if (_twelveHour) hour = hour % 12 + Period.SelectedIndex * 12;
            time = _original?.Time is { } prior && prior.Hour == hour && prior.Minute == Minute.SelectedIndex
                ? prior : new TimeOnly(hour, Minute.SelectedIndex);
        }
        return new(_original?.Id ?? Guid.NewGuid(), DateTitle.Text.Trim(), DateOnly.FromDateTime(day), time,
            (DateRepeat)Repeat.SelectedItem, Notify.IsChecked == true);
    }
}
