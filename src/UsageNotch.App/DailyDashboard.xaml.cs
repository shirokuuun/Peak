using System.IO;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Win32;
using UsageNotch.Core;
using UsageNotch.Windows;
using MediaPlayer = UsageNotch.Windows.MediaPlayer;

namespace UsageNotch.App;

public partial class DailyDashboard : UserControl
{
    private MainViewModel _main = null!;
    private DailyViewModel Model => _main.Daily;
    private MainWindow Host => (MainWindow)Window.GetWindow(this);
    private bool _seeking;
    private IReadOnlyList<AgendaItem> _agenda = [];
    private DateTime _agendaDay;

    public DailyDashboard() => InitializeComponent();

    internal void Attach(MainViewModel viewModel)
    {
        _main = viewModel;
        DataContext = Model;
        Model.PropertyChanged += (_, e) =>
        {
            switch (e.PropertyName)
            {
                case nameof(DailyViewModel.Apps): RenderApps(); break;
                case nameof(DailyViewModel.SavedReminders): RefreshDates(); break;
                case nameof(DailyViewModel.Players):
                case nameof(DailyViewModel.Track):
                case nameof(DailyViewModel.Player):
                case nameof(DailyViewModel.MediaStatus): RenderMusic(); break;
                case nameof(DailyViewModel.TimerText):
                    RenderTimer();
                    if (_agendaDay != DateTime.Today) RefreshDates();
                    break;
            }
        };
        RenderApps();
        RefreshDates();
        RenderTimer();
    }

    internal bool EditingText => Notes.IsKeyboardFocusWithin || TimeInput.IsKeyboardFocusWithin;
    internal string CompactSummary
    {
        get
        {
            var sections = _main.Settings.DailySections;
            if (sections.Contains(DailySection.Timer) && Model.Timer.Active) return Model.TimerText;
            if (sections.Contains(DailySection.Timer) && Model.Timer is { Finished: true, Unread: true }) return "Timer finished";
            if (sections.Contains(DailySection.Music) && Model.Track?.Playing == true) return "";
            if (sections.Contains(DailySection.Dates) && _agenda.FirstOrDefault() is { } item)
                return $"{item.Date:MMM d} · {item.Title}";
            return "";
        }
    }

    internal bool HasActivity => Model.Timer.Active || Model.Timer.Unread ||
        (_main.Settings.DailySections.Contains(DailySection.Music) && Model.Track?.Playing == true) ||
        _agenda.Any(item => item.Missed) || Model.UnreadWork > 0;

    internal void ArrangeSections(DailySection[] sections, DailyLayout layout)
    {
        foreach (var row in Modules.Children.OfType<Panel>()) row.Children.Clear();
        Modules.Children.Clear();
        NoSections.Visibility = VisibilityOf(sections.Length == 0);
        DashboardScroll.VerticalScrollBarVisibility = layout.Scroll ? ScrollBarVisibility.Visible : ScrollBarVisibility.Disabled;
        var capacity = layout.ContentWidth;
        StackPanel? currentRow = null;
        var used = 0d;
        foreach (var section in sections)
        {
            var width = Math.Min(capacity, DailyLayout.SectionWidth(section));
            if (currentRow is null || used + DailyLayout.Gap + width > capacity)
            {
                currentRow = new StackPanel { Orientation = Orientation.Horizontal };
                if (Modules.Children.Count > 0) currentRow.Margin = new Thickness(0, DailyLayout.Gap, 0, 0);
                Modules.Children.Add(currentRow);
                used = 0;
            }
            var card = Card(section);
            card.Width = width;
            card.Height = layout.CardHeight;
            var gap = used == 0 ? 0 : DailyLayout.Gap;
            card.Margin = new Thickness(gap, 0, 0, 0);
            card.BorderThickness = new Thickness(gap > 0 ? 1 : 0, 0, 0, 0);
            currentRow.Children.Add(card);
            used += gap + width;
        }
        foreach (var row in Modules.Children.OfType<StackPanel>())
        {
            var cards = row.Children.OfType<Border>().ToArray();
            var extra = Math.Max(0, capacity - cards.Sum(card => card.Width + card.Margin.Left)) / cards.Length;
            foreach (var card in cards) card.Width += extra;
        }
    }

    private Border Card(DailySection section) => section switch
    {
        DailySection.Music => MusicCard, DailySection.Apps => AppsCard, DailySection.Timer => TimerCard,
        DailySection.Dates => DatesCard, _ => NotesCard
    };

    internal void Reveal(DailySection section, Guid? reminderId)
    {
        if (section == DailySection.Timer) Model.AcknowledgeTimer();
        if (!_main.Settings.DailySections.Contains(section))
        {
            if (section == DailySection.Dates) ManageDates(reminderId);
            if (section == DailySection.Timer) MessageBox.Show(Host, "Your timer is finished.", "Peak");
            return;
        }
        Card(section).BringIntoView();
        if (section == DailySection.Dates && reminderId is { } id)
        {
            var focus = DateRows.Children.OfType<Button>().FirstOrDefault(button => Equals(button.Tag, id));
            focus?.BringIntoView();
            focus?.Focus();
        }
    }

    private static Visibility VisibilityOf(bool value) => value ? Visibility.Visible : Visibility.Collapsed;

    private bool _focusedMusic;

    internal void SetMusicFocus(bool focused, double width)
    {
        _focusedMusic = focused;
        var coverSize = focused ? Math.Clamp(width * .27, 84, 150) : 84;
        CoverFrame.Width = CoverFrame.Height = coverSize;
        IdleCover.Width = IdleCover.Height = coverSize;
        IdleCover.Visibility = VisibilityOf(focused);
        CoverColumn.Width = new GridLength(coverSize + (focused ? 22 : 10));
        MusicCard.Padding = focused ? new Thickness(14, 8, 18, 10) : new Thickness(10, 3, 8, 4);
        MusicHeading.Visibility = focused ? Visibility.Collapsed : Visibility.Visible;
        TrackTitle.FontSize = focused ? 28 : 18;
        TrackTitle.Margin = focused ? new Thickness(0, 3, 0, 0) : new Thickness(0);
        TrackArtist.FontSize = focused ? 18 : 14;
        Transport.Margin = focused ? new Thickness(0, 10, 0, 0) : new Thickness(0);
        Play.MinWidth = focused ? 52 : 0;
        Play.MinHeight = focused ? 40 : 0;
        Play.SetResourceReference(Control.BackgroundProperty, focused ? "TextBrush" : "TrackBrush");
        Play.SetResourceReference(Control.ForegroundProperty, focused ? "SurfaceBrush" : "TextBrush");
        RenderMusic();
    }

    private void RenderMusic()
    {
        var track = Model.Track;
        MusicEmpty.Visibility = VisibilityOf(track is null);
        MusicTrack.Visibility = Transport.Visibility = VisibilityOf(track is not null);
        PlayerButton.Visibility = VisibilityOf(Model.Players.Count > 1);
        MediaStatus.ToolTip = MediaStatus.Text = Model.MediaStatus;
        MediaStatus.Visibility = VisibilityOf(Model.MediaStatus.Length > 0);
        if (track is null) { Artwork.Background = null; return; }
        TrackTitle.ToolTip = TrackTitle.Text = string.IsNullOrWhiteSpace(track.Title) ? "Now playing" : track.Title;
        TrackArtist.ToolTip = TrackArtist.Text = track.Artist;
        TrackArtist.Visibility = VisibilityOf(track.Artist.Length > 0);
        var player = Model.Player?.Name ?? "";
        TrackSource.Text = _focusedMusic ? (player.Length == 0 ? "Now playing" : $"Audio from {player}") : player;
        TrackSource.Visibility = VisibilityOf(TrackSource.Text.Length > 0);
        TrackSource.ToolTip = player;
        if (!ReferenceEquals((Artwork.Background as ImageBrush)?.ImageSource, track.Artwork))
            Artwork.Background = track.Artwork is { } artwork ? new ImageBrush(artwork) { Stretch = Stretch.UniformToFill } : null;
        var elapsed = MainViewModel.FormatDuration(track.Position);
        TrackTime.Text = track.Duration <= TimeSpan.Zero ? "" : _focusedMusic ? elapsed : $"{elapsed} / {MainViewModel.FormatDuration(track.Duration)}";
        TimeLeft.Text = _focusedMusic && track.Duration > TimeSpan.Zero ? "−" + MainViewModel.FormatDuration(track.Duration - track.Position) : "";
        Seek.Visibility = VisibilityOf(track.Duration > TimeSpan.Zero);
        Seek.IsEnabled = track.CanSeek;
        if (!_seeking || Mouse.LeftButton == MouseButtonState.Released)
        {
            _seeking = false;
            Seek.Maximum = track.Duration.TotalSeconds;
            Seek.Value = track.Position.TotalSeconds;
        }
        Previous.IsEnabled = track.CanPrevious;
        Next.IsEnabled = track.CanNext;
        Play.IsEnabled = track.CanToggle;
        Play.Content = track.Playing ? "\uE769" : "\uE768";
        Play.ToolTip = track.Playing ? "Pause" : "Play";
        AutomationProperties.SetName(Play, (string)Play.ToolTip);
    }

    private void OnSelectPlayer(object sender, RoutedEventArgs e)
    {
        var dialog = new DailyEditorWindow(Host, "Media players");
        var list = DailyEditorWindow.CreateList("Available media players", 150);
        list.ItemsSource = Model.Players;
        list.SelectedItem = Model.Player;
        dialog.Body.Children.Add(list);
        dialog.AddActions("Select player", () =>
        {
            if (list.SelectedItem is not MediaPlayer player) { dialog.Error("Choose a player."); return false; }
            Model.SelectPlayer(player);
            return true;
        });
        Host.ShowDailyDialog(dialog);
    }

    private async void OnPrevious(object sender, RoutedEventArgs e) => await Model.ControlMediaAsync(PlaybackAction.Previous);
    private async void OnPlay(object sender, RoutedEventArgs e) => await Model.ControlMediaAsync(PlaybackAction.Toggle);
    private async void OnNext(object sender, RoutedEventArgs e) => await Model.ControlMediaAsync(PlaybackAction.Next);
    private void OnSeekDown(object sender, MouseButtonEventArgs e) => _seeking = true;
    private async void OnSeekUp(object sender, MouseButtonEventArgs e)
    {
        _seeking = false;
        await Model.ControlMediaAsync(PlaybackAction.Seek, TimeSpan.FromSeconds(Seek.Value));
    }
    private async void OnSeekKey(object sender, KeyEventArgs e)
    {
        if (e.Key is Key.Left or Key.Right or Key.Up or Key.Down or Key.Home or Key.End or Key.PageDown or Key.PageUp)
            await Model.ControlMediaAsync(PlaybackAction.Seek, TimeSpan.FromSeconds(Seek.Value));
    }

    private void RenderApps()
    {
        AppTiles.Children.Clear();
        AppStatus.Visibility = Visibility.Collapsed;
        foreach (var app in Model.Apps)
        {
            var icon = AppIcon(app);
            var tile = new Button
            {
                Width = 37, Height = 37, Margin = new Thickness(0, 0, 6, 6), Padding = new Thickness(4),
                Content = icon is null ? new TextBlock { Text = string.IsNullOrEmpty(app.Name) ? "?" : app.Name[..1], FontWeight = FontWeights.Bold } :
                    new Image { Source = icon, Width = 24, Height = 24 },
                ToolTip = app.Name
            };
            AutomationProperties.SetName(tile, "Open " + app.Name);
            tile.Click += (_, _) =>
            {
                try
                {
                    if (Model.Launcher.Launch(app)) { AppStatus.Visibility = Visibility.Collapsed; return; }
                }
                catch { }
                AppStatus.Text = $"Can’t open {app.Name}. Use + to replace or remove it.";
                AppStatus.Visibility = Visibility.Visible;
            };
            AppTiles.Children.Add(tile);
        }
        AppTiles.Children.Add(AddAppTile);
    }

    private ImageSource? AppIcon(QuickApp app)
    {
        try { return Model.Launcher.Icon(app); }
        catch { return null; }
    }

    private void OnApps(object sender, RoutedEventArgs e)
    {
        var dialog = new DailyEditorWindow(Host, "Quick apps", 540);
        var editor = new QuickAppsEditor(Model.Apps, () => PickApp(dialog), AppIcon, dialog.Error);
        dialog.Body.Children.Add(editor);
        dialog.AddActions("Save apps", () => { Model.SaveApps(editor.Pinned); return true; });
        Host.ShowDailyDialog(dialog);
    }

    private QuickApp? PickApp(Window owner)
    {
        var dialog = new DailyEditorWindow(owner, "Choose an application");
        var search = new TextBox();
        var card = dialog.AddCard();
        card.Children.Add(new TextBlock { Text = "Search installed apps", Style = (Style)dialog.FindResource("CardTitle") });
        search.Margin = new Thickness(0, 8, 0, 0);
        AutomationProperties.SetName(search, "Search installed apps");
        card.Children.Add(search);
        dialog.Loaded += (_, _) => search.Focus();
        var list = DailyEditorWindow.CreateList("Installed applications", 218);
        list.DisplayMemberPath = nameof(QuickApp.Name);
        list.Margin = new Thickness(0, 8, 0, 0);
        card.Children.Add(list);
        IReadOnlyList<QuickApp> apps;
        try { apps = Model.Launcher.Installed(); }
        catch
        {
            apps = [];
            dialog.Error("The installed app list is unavailable. You can still browse for an app.");
        }
        list.ItemsSource = apps;
        search.TextChanged += (_, _) => list.ItemsSource = apps.Where(app =>
            app.Name.Contains(search.Text, StringComparison.CurrentCultureIgnoreCase)).ToArray();
        QuickApp? result = null;
        DailyEditorWindow.AddAction(dialog.AddActionRow(), "Browse…", () =>
        {
            var browse = new OpenFileDialog { Filter = "Applications and shortcuts|*.exe;*.lnk", CheckFileExists = true,
                DereferenceLinks = false };
            if (browse.ShowDialog(dialog) != true) return;
            if (Path.GetExtension(browse.FileName).ToLowerInvariant() is not (".exe" or ".lnk"))
            { dialog.Error("Choose an executable (.exe) or shortcut (.lnk)."); return; }
            result = new(Path.GetFileNameWithoutExtension(browse.FileName), AppTargetKind.File, browse.FileName);
            dialog.DialogResult = true;
        });
        dialog.AddActions("Add app", () =>
        {
            result = list.SelectedItem as QuickApp;
            if (result is null) dialog.Error("Select an installed app or choose Browse.");
            return result is not null;
        });
        return dialog.ShowDialog() == true ? result : null;
    }

    private void RenderTimer()
    {
        var showingTimer = Model.ShowingCurrentTimer;
        Countdown.Text = showingTimer ? Model.TimerText : MainViewModel.FormatDuration(TimeSpan.FromSeconds(Model.Templates.Duration));
        AutomationProperties.SetName(TimeButton, $"Edit timer template {Model.Templates.Selected + 1}, {Countdown.Text}");
        if (TimeInput.Visibility == Visibility.Visible) return;
        TimerHint.Text = showingTimer ? Model.TimerStatus : "";
        TimerHint.Visibility = VisibilityOf(TimerHint.Text.Length > 0);
        TimerAction.Content = showingTimer && Model.Timer.Active
            ? Model.Timer.PausedRemaining.HasValue ? "Resume" : "Pause"
            : "Start";
        ResetTimerButton.Visibility = VisibilityOf(showingTimer);
    }

    private void OnPreviousTemplate(object sender, RoutedEventArgs e) => MoveTemplate(-1);
    private void OnNextTemplate(object sender, RoutedEventArgs e) => MoveTemplate(1);
    private void MoveTemplate(int direction)
    {
        EndTimeEdit();
        Model.MoveTemplate(direction);
    }

    private void OnEditTime(object sender, RoutedEventArgs e)
    {
        Host.ActivateForDailyInput();
        TimeButton.Visibility = ResetTimerButton.Visibility = Visibility.Collapsed;
        TimeInput.Visibility = TimerHint.Visibility = Visibility.Visible;
        TimeInput.Text = MainViewModel.FormatDuration(TimeSpan.FromSeconds(Model.Templates.Duration));
        TimerHint.Text = "Minutes or mm:ss";
        TimerAction.Content = "Save";
        TimeInput.Focus();
        TimeInput.SelectAll();
    }

    private void EndTimeEdit()
    {
        TimeInput.Visibility = Visibility.Collapsed;
        TimeButton.Visibility = Visibility.Visible;
        RenderTimer();
    }

    private void SaveTimeEdit()
    {
        if (!TimerTemplates.TryParseDuration(TimeInput.Text, out var seconds))
        {
            TimerHint.Text = "Enter 0:01 to 24:00:00";
            TimeInput.Focus();
            return;
        }
        Model.EditTemplate(seconds);
        EndTimeEdit();
        TimeButton.Focus();
    }

    private void OnTimeInputKey(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter) SaveTimeEdit();
        else if (e.Key == Key.Escape) { EndTimeEdit(); TimeButton.Focus(); }
        else return;
        e.Handled = true;
    }

    private void OnTimerFocusChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (e.NewValue is false && TimeInput.Visibility == Visibility.Visible) EndTimeEdit();
    }

    private void OnTimerAction(object sender, RoutedEventArgs e)
    {
        if (TimeInput.Visibility == Visibility.Visible) { SaveTimeEdit(); return; }
        if (Model.ShowingCurrentTimer && Model.Timer.Active) { Model.PauseTimer(); return; }
        if (Model.Timer.Active && MessageBox.Show(Host, "Start this template and replace the current timer?", "Timer",
            MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes) return;
        Model.StartSelectedTimer();
    }

    private void OnResetTimer(object sender, RoutedEventArgs e) => Model.ResetTimer();

    private void RefreshDates()
    {
        _agendaDay = DateTime.Today;
        var agenda = Model.Agenda();
        if (_agenda.SequenceEqual(agenda)) return;
        _agenda = agenda;
        DateRows.Children.Clear();
        DatesEmpty.Visibility = VisibilityOf(agenda.Count == 0);
        DatesScroll.Visibility = VisibilityOf(agenda.Count > 0);
        foreach (var item in agenda)
        {
            var text = new StackPanel();
            var title = new TextBlock { Text = item.Title, TextTrimming = TextTrimming.CharacterEllipsis, FontWeight = FontWeights.SemiBold };
            title.SetResourceReference(TextBlock.ForegroundProperty, item.Missed ? "WarningBrush" : "TextBrush");
            var when = new TextBlock { Text = item.When, FontSize = 13, TextTrimming = TextTrimming.CharacterEllipsis };
            when.SetResourceReference(TextBlock.ForegroundProperty, "MutedBrush");
            text.Children.Add(title);
            text.Children.Add(when);
            var marker = new Border { Child = text, BorderThickness = new Thickness(2, 0, 0, 0), Padding = new Thickness(7, 0, 0, 0) };
            marker.SetResourceReference(Border.BorderBrushProperty, item.Missed ? "WarningBrush" : "AccentBrush");
            var button = new Button { Content = marker, ToolTip = item.Title + " · " + item.When,
                HorizontalContentAlignment = HorizontalAlignment.Stretch, Background = Brushes.Transparent,
                Tag = item.Reminder.Id, Margin = new Thickness(0, 0, 0, 5), Padding = new Thickness(1) };
            button.SetResourceReference(StyleProperty, "AgendaButton");
            AutomationProperties.SetName(button, item.Title + " · " + item.When);
            button.Click += (_, _) => ManageDates(item.Reminder.Id);
            DateRows.Children.Add(button);
        }
    }

    private void OnAddDate(object sender, RoutedEventArgs e) => EditDate(Host, null);
    private void OnManageDates(object sender, RoutedEventArgs e) => ManageDates(null);

    private void ManageDates(Guid? selected)
    {
        var dialog = new DailyEditorWindow(Host, "Manage dates");
        var list = DailyEditorWindow.CreateList("All saved dates", 215);
        var card = dialog.AddCard();
        card.Children.Add(list);
        Refresh(selected);
        var actions = dialog.AddActionRow();
        DailyEditorWindow.AddAction(actions, "Add", () => { EditDate(dialog, null); Refresh(); });
        DailyEditorWindow.AddAction(actions, "Edit", () =>
        {
            if (list.SelectedItem is not ListBoxItem { Tag: Guid id }) return;
            EditDate(dialog, Model.FindReminder(id));
            Refresh(id);
        });
        DailyEditorWindow.AddAction(actions, "Dismiss", () =>
        {
            if (list.SelectedItem is not ListBoxItem { Tag: Guid id }) return;
            var item = Model.Agenda().FirstOrDefault(entry => entry.Reminder.Id == id);
            if (item is null || !item.CanDismiss) { dialog.Error("Choose a due entry to dismiss."); return; }
            Model.DismissReminder(item);
            dialog.Error("");
            Refresh(id);
        });
        DailyEditorWindow.AddAction(actions, "Delete", () =>
        {
            if (list.SelectedItem is not ListBoxItem { Tag: Guid id } ||
                MessageBox.Show(dialog, "Delete this date and its reminders?", "Peak", MessageBoxButton.YesNo,
                    MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes) return;
            Model.DeleteReminder(id);
            Refresh();
        });
        dialog.AddActions("Close");
        Host.ShowDailyDialog(dialog);

        void Refresh(Guid? id = null)
        {
            list.Items.Clear();
            var agenda = Model.Agenda().ToDictionary(item => item.Reminder.Id);
            foreach (var saved in Model.SavedReminders.OrderBy(item => agenda.GetValueOrDefault(item.Id)?.Date ?? item.Date))
            {
                var when = agenda.GetValueOrDefault(saved.Id)?.When ?? (saved.Date.ToString("d") + " · Dismissed");
                var item = new ListBoxItem { Tag = saved.Id, Content = $"{saved.Title} · {when}" };
                list.Items.Add(item);
                if (saved.Id == id) list.SelectedItem = item;
            }
        }
    }

    private void EditDate(Window owner, DateReminder? original)
    {
        var dialog = new DailyEditorWindow(owner, original is null ? "Add a date" : "Edit date");
        var fields = new DateEditorFields(original);
        dialog.Body.Children.Add(fields);
        dialog.Loaded += (_, _) => fields.DateTitle.Focus();
        dialog.AddActions("Save date", () =>
        {
            if (fields.ReadReminder() is not { } reminder)
            {
                dialog.Error("Enter a title and choose a date.");
                fields.DateTitle.Focus();
                return false;
            }
            Model.SaveReminder(reminder);
            return true;
        });
        if (owner == Host) Host.ShowDailyDialog(dialog);
        else dialog.ShowDialog();
    }

    private void OnNotesClick(object sender, MouseButtonEventArgs e) => Host.ActivateForDailyInput();

}
