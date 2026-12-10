using System.Text.Json.Serialization;

namespace UsageNotch.Core;

public enum PeakMode { Work, Daily }
public enum DailySection { Music, Apps, Timer, Dates, Notes, Basketball }
public enum AppTargetKind { Installed, File }
public enum DateRepeat { None, Daily, Weekly, Monthly, Yearly }

public sealed record QuickApp(string Name, AppTargetKind Kind, string Target);
public sealed record WorkUpdate(string Key, bool Tasks, DateTimeOffset At, bool Unread);

public static class WorkInbox
{
    public static WorkUpdate[] Observe(WorkUpdate[] history, IEnumerable<WorkUpdate> received, DateTimeOffset now)
    {
        var retained = history.Where(update => update.Unread || update.At >= now.AddDays(-7)).ToList();
        var known = retained.Select(update => update.Key).ToHashSet(StringComparer.Ordinal);
        foreach (var update in received)
            if (known.Add(update.Key)) retained.Add(update);
        return retained.SequenceEqual(history) ? history : retained.ToArray();
    }

    public static WorkUpdate[] Acknowledge(WorkUpdate[] history) => history.Select(update => update with { Unread = false }).ToArray();
}

public sealed record DailyState
{
    public QuickApp[] Apps { get; init; } = [];
    public DailyTimer Timer { get; init; } = new();
    public int CustomMinutes { get; init; } = 15;
    public TimerTemplates? Templates { get; init; }
    public DateReminder[] Reminders { get; init; } = [];
    public string Notes { get; init; } = "";
    public WorkUpdate[] WorkUpdates { get; init; } = [];
}

public sealed record TimerTemplates(int First = 300, int Second = 900, int Third = 1800, int Selected = 0, int TimerSlot = 0)
{
    private const int MaxSeconds = 24 * 60 * 60;
    [JsonIgnore]
    public int Duration => Selected switch { 0 => First, 1 => Second, _ => Third };
    public TimerTemplates Move(int direction) => this with { Selected = (Selected + direction + 3) % 3 };
    public TimerTemplates Edit(int seconds) => Selected switch
    {
        0 => this with { First = seconds }, 1 => this with { Second = seconds }, _ => this with { Third = seconds }
    };

    public static TimerTemplates Restore(DailyState state)
    {
        if (state.Templates is { First: > 0 and <= MaxSeconds, Second: > 0 and <= MaxSeconds, Third: > 0 and <= MaxSeconds,
                Selected: >= 0 and <= 2, TimerSlot: >= 0 and <= 2 } saved) return saved;
        var minutes = Math.Clamp(state.Timer.Minutes, 1, 1440);
        var slot = minutes switch { 5 => 0, 30 => 2, _ => 1 };
        var middle = slot == 1 ? minutes : Math.Clamp(state.CustomMinutes, 1, 1440);
        return new(Second: middle * 60, Selected: slot, TimerSlot: slot);
    }

    public static bool TryParseDuration(string input, out int seconds)
    {
        seconds = 0;
        var parts = input.Trim().Split(':');
        if (parts.Length is < 1 or > 3) return false;
        for (var i = 0; i < parts.Length; i++)
        {
            var part = parts[i];
            if (part.Length == 0 || !part.All(char.IsAsciiDigit) || !int.TryParse(part, out var value)) return false;
            if (i > 0 && (part.Length != 2 || value > 59)) return false;
            if (seconds > MaxSeconds / 60 || value > MaxSeconds) return false;
            seconds = seconds * 60 + value;
        }
        if (parts.Length == 1)
        {
            if (seconds > 1440) return false;
            seconds *= 60;
        }
        return seconds is > 0 and <= MaxSeconds;
    }
}

public sealed record DailyTimer(int Minutes = 5, DateTimeOffset? EndsAt = null, TimeSpan? PausedRemaining = null,
    bool Finished = false, bool Unread = false, int Seconds = 0)
{
    [JsonIgnore]
    public bool Active => EndsAt.HasValue || PausedRemaining.HasValue;

    public TimeSpan Remaining(DateTimeOffset now)
    {
        var remaining = EndsAt is { } deadline ? deadline - now : PausedRemaining ??
            (Finished ? TimeSpan.Zero : TimeSpan.FromMinutes(Minutes) + TimeSpan.FromSeconds(Seconds));
        return remaining > TimeSpan.Zero ? remaining : TimeSpan.Zero;
    }

    public static DailyTimer Start(int minutes, DateTimeOffset now) => new(minutes, now.AddMinutes(minutes));
    public static DailyTimer StartSeconds(int seconds, DateTimeOffset now) =>
        new(seconds / 60, now.AddSeconds(seconds), Seconds: seconds % 60);

    public DailyTimer PauseOrResume(DateTimeOffset now)
    {
        if (EndsAt is { } deadline && deadline > now) return this with { EndsAt = null, PausedRemaining = Remaining(now) };
        if (PausedRemaining is { } remaining) return this with { EndsAt = now + remaining, PausedRemaining = null };
        return this;
    }

    public DailyTimer Tick(DateTimeOffset now) => EndsAt is { } deadline && deadline <= now
        ? this with { EndsAt = null, Finished = true, Unread = true } : this;
}

public sealed record DateReminder(Guid Id, string Title, DateOnly Date, TimeOnly? Time, DateRepeat Repeat,
    bool Notify, DateOnly? LastDelivered = null, DateOnly? DismissedThrough = null, bool Unread = false)
{
    // Recalculate from the original calendar date so a clamped February occurrence does not shift March.
    private DateOnly? Occurrence(int index)
    {
        if (index < 0) return null;
        try
        {
            return Repeat switch
            {
                DateRepeat.Daily => Date.AddDays(index),
                DateRepeat.Weekly => Date.AddDays(index * 7),
                DateRepeat.Monthly => Date.AddMonths(index),
                DateRepeat.Yearly => Date.AddYears(index),
                _ => index == 0 ? Date : null
            };
        }
        catch (ArgumentOutOfRangeException) { return null; }
    }

    private int IndexAt(DateOnly day) => Repeat switch
    {
        DateRepeat.Daily => day.DayNumber - Date.DayNumber,
        DateRepeat.Weekly => (day.DayNumber - Date.DayNumber) / 7,
        DateRepeat.Monthly => (day.Year - Date.Year) * 12 + day.Month - Date.Month,
        DateRepeat.Yearly => day.Year - Date.Year,
        _ => 0
    };

    public DateTimeOffset DueAt(DateOnly day, TimeZoneInfo zone)
    {
        var local = day.ToDateTime(Time ?? new TimeOnly(9, 0));
        while (zone.IsInvalidTime(local)) local = local.AddMinutes(1);
        var offset = zone.IsAmbiguousTime(local) ? zone.GetAmbiguousTimeOffsets(local).Max() : zone.GetUtcOffset(local);
        return new(local, offset);
    }

    public DateOnly? LatestDue(DateTimeOffset now, TimeZoneInfo zone)
    {
        var day = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(now, zone).DateTime);
        if (day < Date) return null;
        var index = IndexAt(day);
        var occurrence = Occurrence(index);
        if (occurrence is { } date && DueAt(date, zone) > now) occurrence = Occurrence(index - 1);
        if (occurrence is null || occurrence <= LastDelivered || occurrence <= DismissedThrough) return null;
        return occurrence;
    }

    public DateOnly? NextOnOrAfter(DateOnly day)
    {
        if (day < Date) day = Date;
        if (DismissedThrough is { } dismissed && day <= dismissed)
        {
            if (dismissed == DateOnly.MaxValue) return null;
            day = dismissed.AddDays(1);
        }
        var index = IndexAt(day);
        var occurrence = Occurrence(index);
        return occurrence < day ? Occurrence(index + 1) : occurrence;
    }
}

public readonly record struct DailyLayout(double Width, int Rows, double CardHeight, double Height, bool Scroll)
{
    public const double Inset = 8;
    public const double Gap = 8;
    public const double ModuleHeight = 182;
    public const double HeaderHeight = 42;
    public const double ScrollbarWidth = 4;
    public double ContentWidth => Math.Max(1, Width - 2 * Inset - (Scroll ? ScrollbarWidth : 0));

    public static DailySection[] DefaultSections() => [DailySection.Music, DailySection.Apps, DailySection.Dates, DailySection.Timer, DailySection.Basketball];

    public static double SectionWidth(DailySection section) => section switch
    {
        DailySection.Music => 300,
        DailySection.Apps => 160,
        DailySection.Timer => 260,
        _ => 240
    };

    public static DailyLayout Calculate(IReadOnlyList<DailySection> sections, double availableWidth, double availableHeight)
    {
        var idealWidth = sections.Sum(SectionWidth) + 2 * Inset + Math.Max(0, sections.Count - 1) * Gap;
        var width = Math.Min(availableWidth, Math.Max(360, idealWidth));
        var rows = CountRows(sections, Math.Max(1, width - 2 * Inset));
        var scroll = HeightFor(rows) > availableHeight && sections.Count > 0;
        if (scroll) rows = CountRows(sections, Math.Max(1, width - 2 * Inset - ScrollbarWidth));
        return new(width, rows, ModuleHeight, Math.Min(HeightFor(rows), availableHeight), scroll);
    }

    private static double HeightFor(int rows) => HeaderHeight + 2 * Inset + rows * ModuleHeight + (rows - 1) * Gap;

    private static int CountRows(IReadOnlyList<DailySection> sections, double capacity)
    {
        var rows = 1;
        var used = 0d;
        foreach (var section in sections)
        {
            var card = Math.Min(capacity, SectionWidth(section));
            if (used > 0 && used + Gap + card > capacity) { rows++; used = 0; }
            used += (used > 0 ? Gap : 0) + card;
        }
        return rows;
    }
}
