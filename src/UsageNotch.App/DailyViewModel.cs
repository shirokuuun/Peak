using System.IO;
using System.Text.Json;
using System.Windows.Threading;
using UsageNotch.Core;
using UsageNotch.Windows;

namespace UsageNotch.App;

internal sealed record DailyAlert(string Message, DailySection Section, Guid? ReminderId = null);
internal sealed record AgendaItem(DateReminder Reminder, DateOnly Date, bool Missed)
{
    public string Title => Reminder.Title;
    public string When => Date.ToString("ddd, MMM d, yyyy") +
        (Reminder.Time is { } time ? " · " + time.ToString("t") : "") + (Missed ? " · Due" : "");
}

internal sealed class DailyViewModel : ObservableObject, IAsyncDisposable
{
    private readonly SettingsStore _store;
    private readonly IMediaSessions _media;
    private readonly TimeProvider _clock;
    private readonly DispatcherTimer _tick = new() { Interval = TimeSpan.FromSeconds(1) };
    private readonly DispatcherTimer _noteDelay = new() { Interval = TimeSpan.FromMilliseconds(450) };
    private readonly CancellationTokenSource _stop = new();
    private readonly List<DailyAlert> _pending = [];
    private readonly bool _demo;
    private DailyState _state = new();
    private Task? _save, _mediaRead, _mediaAction;
    private bool _changed, _storageReadable = true, _disposed;
    private string _storageError = "", _mediaStatus = "";
    private MediaPlayer? _preferredPlayer;
    private IReadOnlyDictionary<string, string>? _appNames;
    private DateTimeOffset _nextMediaAttempt;

    public DailyViewModel(SettingsStore store, bool demo, IQuickApps? launcher = null,
        IMediaSessions? media = null, TimeProvider? clock = null)
    {
        _store = store;
        _demo = demo;
        _clock = clock ?? TimeProvider.System;
        Launcher = launcher ?? new QuickApps();
        _media = media ?? new MediaSessions(FindAppName);
        _tick.Tick += (_, _) => Tick();
        _noteDelay.Tick += (_, _) => { _noteDelay.Stop(); RequestSave(); };
    }

    public IQuickApps Launcher { get; }
    public IReadOnlyList<QuickApp> Apps => _state.Apps;
    public DailyTimer Timer => _state.Timer;
    public TimerTemplates Templates => _state.Templates ?? new();
    public bool ShowingCurrentTimer => Templates.Selected == Templates.TimerSlot && (Timer.Active || Timer.Finished);
    public string TimerText => MainViewModel.FormatDuration(TimeSpan.FromSeconds(Math.Ceiling(Timer.Remaining(Now).TotalSeconds)));
    public string TimerStatus => Timer.Finished ? "Time’s up" : Timer.PausedRemaining.HasValue ? "Paused" : "";
    public IReadOnlyList<MediaPlayer> Players { get; private set; } = [];
    public MediaPlayer? Player { get; private set; }
    public NowPlaying? Track { get; private set; }
    public string MediaStatus { get => _mediaStatus; private set => Set(ref _mediaStatus, value); }
    public string StorageError { get => _storageError; private set => Set(ref _storageError, value); }
    public bool Notifications { get; set; }
    public bool MonitorMedia { get; set; }
    public bool Suspended { get; set; }
    public int UnreadWork => _state.WorkUpdates.Count(update => update.Unread);
    public bool LatestWorkIsTask => _state.WorkUpdates.Where(update => update.Unread).MaxBy(update => update.At)?.Tasks ?? false;
    public event EventHandler<DailyAlert>? AlertRaised;
    public event EventHandler? TimerElapsed;

    private DateTimeOffset Now => _clock.GetUtcNow();
    private TimeZoneInfo Zone => _clock.LocalTimeZone;
    private DateOnly Today => DateOnly.FromDateTime(_clock.GetLocalNow().DateTime);

    public string Notes
    {
        get => _state.Notes;
        set
        {
            if (_state.Notes == value) return;
            _state = _state with { Notes = value };
            _changed = true;
            _noteDelay.Stop();
            _noteDelay.Start();
        }
    }

    public async Task LoadAsync()
    {
        try { _state = await _store.LoadDailyAsync(); }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException)
        {
            _storageReadable = false;
            StorageError = "Peak couldn’t open your saved data. Your file was preserved. Restart Peak after restoring access.";
        }
        Raise(nameof(Apps)); Raise(nameof(Notes)); Raise(nameof(SavedReminders)); Raise(nameof(TimerStatus)); Raise(nameof(TimerText));
    }

    public void Start() { Tick(); _tick.Start(); }

    public IReadOnlyList<AgendaItem> Agenda()
    {
        var today = Today;
        return _state.Reminders.Select(reminder =>
        {
            if (PendingDueDay(reminder) is { } delivered)
                return new AgendaItem(reminder, delivered, true);
            var next = reminder.Repeat == DateRepeat.None && reminder.DismissedThrough is null
                ? reminder.Date : reminder.NextOnOrAfter(today);
            return next is { } date ? new AgendaItem(reminder, date, false) : null;
        }).OfType<AgendaItem>().OrderBy(item => item.Date)
            .ThenBy(item => item.Reminder.Time ?? new TimeOnly(9, 0)).ToArray();
    }

    public DateReminder? FindReminder(Guid id) => _state.Reminders.FirstOrDefault(reminder => reminder.Id == id);
    public IReadOnlyList<DateReminder> SavedReminders => _state.Reminders;

    public DateOnly? PendingDueDay(DateReminder reminder) =>
        reminder.Unread ? reminder.LastDelivered : reminder.LatestDue(Now, Zone);

    public bool IsDateLocked(DateReminder reminder) => PendingDueDay(reminder).HasValue ||
        reminder.Repeat == DateRepeat.None && reminder.DueAt(reminder.Date, Zone) <= Now;

    public bool SaveReminder(DateReminder reminder)
    {
        var current = FindReminder(reminder.Id);
        if (current is not null && IsDateLocked(current)) return false;
        if (current is not null && current.Date == reminder.Date && current.Time == reminder.Time && current.Repeat == reminder.Repeat)
            reminder = reminder with { LastDelivered = current.LastDelivered, DismissedThrough = current.DismissedThrough, Unread = current.Unread };
        PutReminder(reminder);
        return true;
    }

    private void PutReminder(DateReminder reminder) => Change(_state with
    {
        Reminders = [.. _state.Reminders.Where(item => item.Id != reminder.Id), reminder]
    }, nameof(SavedReminders));

    public void DeleteReminder(Guid id) => Change(_state with
    {
        Reminders = _state.Reminders.Where(reminder => reminder.Id != id).ToArray()
    }, nameof(SavedReminders));

    public void DismissReminder(AgendaItem item) => PutReminder(item.Reminder with { DismissedThrough = item.Date, Unread = false });

    public void SaveApps(IEnumerable<QuickApp> apps) => Change(_state with { Apps = apps.ToArray() }, nameof(Apps));

    public void MoveTemplate(int direction) => Change(_state with { Templates = Templates.Move(direction) }, nameof(Templates));
    public void EditTemplate(int seconds)
    {
        var timer = Timer;
        if (ShowingCurrentTimer && seconds != Templates.Duration)
        {
            var duration = TimeSpan.FromSeconds(seconds);
            timer = Timer.EndsAt.HasValue ? DailyTimer.StartSeconds(seconds, Now)
                : new(seconds / 60, PausedRemaining: Timer.PausedRemaining.HasValue ? duration : null, Seconds: seconds % 60);
        }
        Change(_state with { Templates = Templates.Edit(seconds), Timer = timer }, nameof(Templates));
    }
    public void StartSelectedTimer() => Change(_state with
    {
        Timer = DailyTimer.StartSeconds(Templates.Duration, Now),
        Templates = Templates with { TimerSlot = Templates.Selected }
    }, nameof(Timer));

    public void PauseTimer() => Change(_state with { Timer = Timer.PauseOrResume(Now) }, nameof(Timer));
    public void ResetTimer() => Change(_state with { Timer = new(Templates.Duration / 60, Seconds: Templates.Duration % 60) }, nameof(Timer));
    public void AcknowledgeTimer()
    {
        if (Timer.Unread || Timer.Finished && !ShowingCurrentTimer)
            Change(_state with { Timer = Timer with { Unread = false }, Templates = Templates with { Selected = Templates.TimerSlot } }, nameof(Timer));
    }

    public void ObserveWork(IEnumerable<WorkUpdate> events)
    {
        var retained = WorkInbox.Observe(_state.WorkUpdates, events, Now);
        if (!ReferenceEquals(retained, _state.WorkUpdates)) UpdateWork(retained);
    }

    public void AcknowledgeWork()
    {
        if (UnreadWork == 0) return;
        UpdateWork(WorkInbox.Acknowledge(_state.WorkUpdates));
    }

    private void UpdateWork(WorkUpdate[] updates)
    {
        var state = _state with { WorkUpdates = updates };
        if (_demo) { _state = state; Raise(nameof(UnreadWork)); }
        else Change(state, nameof(UnreadWork));
    }

    public void Tick()
    {
        if (_disposed || Suspended) return;
        var now = Now;
        var previous = Timer;
        var timer = previous.Tick(now);
        var due = new List<(DateReminder Reminder, DateOnly Day)>();
        var reminders = _state.Reminders.Select(reminder =>
        {
            if (!reminder.Notify || reminder.LatestDue(now, Zone) is not { } day) return reminder;
            due.Add((reminder, day));
            return reminder with { LastDelivered = day, Unread = true };
        }).ToArray();
        if (Notifications && !_demo)
        {
            if (timer != previous) _pending.Add(new("Your timer is finished.", DailySection.Timer));
            if (due.Count > 1)
                _pending.Add(new($"You have {due.Count} due reminders.", DailySection.Dates));
            else if (due.Count == 1) _pending.Add(new(due[0].Reminder.Title, DailySection.Dates, due[0].Reminder.Id));
        }
        if (timer != previous || due.Count > 0)
        {
            Change(_state with { Timer = timer, Reminders = reminders }, due.Count > 0 ? nameof(SavedReminders) : nameof(Timer));
            if (timer != previous && Notifications) TimerElapsed?.Invoke(this, EventArgs.Empty);
        }
        else
        {
            Raise(nameof(TimerText));
            if (_changed && !_noteDelay.IsEnabled) RequestSave();
        }
        if (MonitorMedia && now >= _nextMediaAttempt) RefreshMedia();
    }

    public void SelectPlayer(MediaPlayer player)
    {
        _preferredPlayer = player;
        RefreshMedia();
    }

    public void RefreshMedia()
    {
        if (_disposed || _demo || _mediaRead is { IsCompleted: false }) return;
        _mediaRead = ReadMediaAsync();
    }

    private async Task ReadMediaAsync()
    {
        try
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(_stop.Token);
            timeout.CancelAfter(TimeSpan.FromSeconds(4));
            var (players, player, track) = await _media.ReadAsync(_preferredPlayer, timeout.Token);
            if (_disposed) return;
            if (!players.SequenceEqual(Players)) { Players = players; Raise(nameof(Players)); }
            if (player != Player) { Player = player; Raise(nameof(Player)); }
            if (track != Track) { Track = track; Raise(nameof(Track)); }
            if (MediaStatus == MediaUnavailable) MediaStatus = "";
            _nextMediaAttempt = DateTimeOffset.MinValue;
        }
        catch (Exception)
        {
            if (_disposed) return;
            Players = []; Player = null; Track = null;
            Raise(nameof(Players)); Raise(nameof(Player)); Raise(nameof(Track));
            MediaStatus = MediaUnavailable;
            _nextMediaAttempt = Now.AddSeconds(15);
        }
    }

    private const string MediaUnavailable = "Windows media controls are unavailable.";

    public Task ControlMediaAsync(PlaybackAction action, TimeSpan position = default)
    {
        if (_disposed || Player is not { } player || _mediaAction is { IsCompleted: false }) return Task.CompletedTask;
        return _mediaAction = PerformMediaActionAsync(player, action, position);
    }

    private async Task PerformMediaActionAsync(MediaPlayer player, PlaybackAction action, TimeSpan position)
    {
        try
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(_stop.Token);
            timeout.CancelAfter(TimeSpan.FromSeconds(4));
            MediaStatus = await _media.ControlAsync(player, action, position, timeout.Token) ? "" : "This player didn’t accept the command.";
        }
        catch (Exception) { if (!_disposed) MediaStatus = "This player is no longer available."; }
        RefreshMedia();
    }

    private string? FindAppName(string id)
    {
        if (_appNames is null)
        {
            try { _appNames = Launcher.Installed().ToDictionary(app => app.Target, app => app.Name, StringComparer.OrdinalIgnoreCase); }
            catch { _appNames = new Dictionary<string, string>(); }
        }
        return _appNames.GetValueOrDefault(id);
    }

    private void Change(DailyState state, string property)
    {
        _state = state;
        _changed = true;
        Raise(property);
        Raise(nameof(TimerText)); Raise(nameof(TimerStatus));
        RequestSave();
    }

    private void RequestSave()
    {
        if (!_storageReadable)
        {
            DeliverAlerts();
            return;
        }
        if (_save is not { IsCompleted: false }) _save = SaveAsync();
    }

    private async Task SaveAsync()
    {
        while (_changed)
        {
            _changed = false;
            var alertCount = _pending.Count;
            try
            {
                await _store.SaveDailyAsync(_demo ? _state with { WorkUpdates = [] } : _state);
                StorageError = "";
                DeliverAlerts(alertCount);
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            {
                _changed = true;
                StorageError = "Peak couldn’t save your changes. Your edits are still open and Peak will retry.";
                DeliverAlerts(alertCount);
                break;
            }
        }
    }

    private void DeliverAlerts(int count = int.MaxValue)
    {
        count = Math.Min(count, _pending.Count);
        var alerts = _pending.GetRange(0, count);
        _pending.RemoveRange(0, count);
        foreach (var alert in alerts) AlertRaised?.Invoke(this, alert);
    }

    public async ValueTask DisposeAsync()
    {
        _disposed = true;
        _tick.Stop(); _noteDelay.Stop(); _stop.Cancel();
        if (_mediaRead is not null) await _mediaRead;
        if (_mediaAction is not null) await _mediaAction;
        _media.Dispose();
        _stop.Dispose();
        if (_save is not null) await _save;
        if (_changed && _storageReadable) await SaveAsync();
    }
}
