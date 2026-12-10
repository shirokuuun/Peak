using UsageNotch.Core;
using UsageNotch.Windows;

namespace UsageNotch.Core.Tests;

public sealed class DailyTests
{
    [Fact]
    public async Task FirstLaunchAndExistingPreferencesChooseDifferentModes()
    {
        using var temp = new TemporaryDirectory();
        var store = new SettingsStore(temp.Path);
        Assert.Equal(PeakMode.Daily, (await store.LoadAsync()).Normalize().Mode);
        await File.WriteAllTextAsync(store.SettingsPath, """{"theme":"Light","codexEnabled":true}""");
        var old = await store.LoadAsync();
        Assert.Equal(PeakMode.Work, old.Mode);
        Assert.True(old.CodexEnabled);
        Assert.Equal("Light", old.Theme);
        await store.SaveAsync(old with { Mode = PeakMode.Daily, DailySections = [DailySection.Notes, DailySection.Music] });
        var saved = await store.LoadAsync();
        Assert.Equal(PeakMode.Daily, saved.Mode);
        Assert.Equal([DailySection.Notes, DailySection.Music], saved.DailySections);
    }

    [Fact]
    public async Task DailyContentSurvivesObservationCleanupAndIsRemovedWithAllData()
    {
        using var temp = new TemporaryDirectory();
        var store = new SettingsStore(temp.Path);
        var state = new DailyState { Notes = "Bring the tickets", Timer = DailyTimer.Start(10, DateTimeOffset.UtcNow) };
        await store.SaveDailyAsync(state);
        var cleanup = new LocalDataCleanup(temp.Path);
        cleanup.ClearObservations();
        var saved = await store.LoadDailyAsync();
        Assert.Equal(state.Notes, saved.Notes);
        Assert.Equal(state.Timer, saved.Timer);
        cleanup.DeleteAllLocalData();
        Assert.False(File.Exists(store.DailyPath));
    }

    [Fact]
    public async Task TimerTemplatesWrapAndRestoreCustomDurationsWithoutReplacingARunningTimer()
    {
        using var temp = new TemporaryDirectory();
        var store = new SettingsStore(temp.Path);
        var presets = new TimerTemplates();
        Assert.Equal(300, presets.Duration);
        Assert.Equal(1800, presets.Move(-1).Duration);
        Assert.Equal(900, presets.Move(1).Duration);
        Assert.Equal(presets, presets.Move(-1).Move(1));
        var edited = presets.Move(1).Edit(95);
        var active = DailyTimer.StartSeconds(300, DateTimeOffset.UtcNow);
        await store.SaveDailyAsync(new DailyState { Timer = active, Templates = edited });
        var restored = await store.LoadDailyAsync();
        Assert.Equal(edited, restored.Templates);
        Assert.Equal(active, restored.Timer);
        Assert.Equal(95, restored.Templates!.Duration);
        var legacy = TimerTemplates.Restore(new DailyState { Timer = new(10) });
        Assert.Equal(600, legacy.Duration);
        Assert.Equal(legacy.Selected, legacy.TimerSlot);
    }

    [Theory]
    [InlineData("5", 300)]
    [InlineData("0:45", 45)]
    [InlineData("01:15:30", 4530)]
    [InlineData("24:00:00", 86400)]
    [InlineData("00:00", 0)]
    [InlineData("4:60", 0)]
    [InlineData("25:00:00", 0)]
    [InlineData("x", 0)]
    public void TimerEditorAcceptsMinutesOrClockTime(string text, int expected)
    {
        Assert.Equal(expected > 0, TimerTemplates.TryParseDuration(text, out var seconds));
        if (expected > 0) Assert.Equal(expected, seconds);
    }

    [Fact]
    public void TimerRestoresPausedTimeAndTransitionsToFinishedOnlyOnce()
    {
        var now = new DateTimeOffset(2026, 11, 30, 1, 0, 0, TimeSpan.Zero);
        var paused = DailyTimer.Start(5, now).PauseOrResume(now.AddMinutes(2));
        Assert.Equal(TimeSpan.FromMinutes(3), paused.Remaining(now.AddHours(2)));
        var resumed = paused.PauseOrResume(now.AddHours(2));
        Assert.Equal(TimeSpan.FromMinutes(2), resumed.Remaining(now.AddHours(2).AddMinutes(1)));
        var completed = resumed.Tick(now.AddHours(3));
        Assert.True(completed.Finished && completed.Unread);
        Assert.False(completed.Active);
        Assert.Equal(completed, completed.Tick(now.AddHours(4)));
    }

    [Fact]
    public void MonthlyRecurrenceClampsShortMonthsAndReturnsToOriginalDay()
    {
        var reminder = new DateReminder(Guid.NewGuid(), "Report", new DateOnly(2026, 1, 31), null, DateRepeat.Monthly, true);
        Assert.Equal(new DateOnly(2026, 2, 28), reminder.NextOnOrAfter(new DateOnly(2026, 2, 1)));
        Assert.Equal(new DateOnly(2026, 3, 31), reminder.NextOnOrAfter(new DateOnly(2026, 3, 1)));
        var april = new DateTimeOffset(2026, 4, 30, 10, 0, 0, TimeSpan.Zero);
        Assert.Equal(new DateOnly(2026, 4, 30), reminder.LatestDue(april, TimeZoneInfo.Utc));
        Assert.Null((reminder with { LastDelivered = new DateOnly(2026, 4, 30) }).LatestDue(april, TimeZoneInfo.Utc));
    }

    [Fact]
    public void AnnualRecurrenceKeepsLeapDayAnchor()
    {
        var reminder = new DateReminder(Guid.NewGuid(), "Anniversary", new DateOnly(2024, 2, 29), null, DateRepeat.Yearly, true);
        Assert.Equal(new DateOnly(2025, 2, 28), reminder.NextOnOrAfter(new DateOnly(2025, 1, 1)));
        Assert.Equal(new DateOnly(2028, 2, 29), reminder.NextOnOrAfter(new DateOnly(2028, 1, 1)));
    }

    [Fact]
    public void SkippedAndRepeatedClockTimesResolveToOneLocalOccurrence()
    {
        var zone = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
        var reminder = new DateReminder(Guid.NewGuid(), "Call", new DateOnly(2026, 3, 8), new TimeOnly(2, 30), DateRepeat.Daily, true);
        Assert.Equal(new DateTimeOffset(2026, 3, 8, 3, 0, 0, TimeSpan.FromHours(-4)), reminder.DueAt(reminder.Date, zone));
        var fall = reminder with { Time = new TimeOnly(1, 30) };
        Assert.Equal(new DateTimeOffset(2026, 11, 1, 1, 30, 0, TimeSpan.FromHours(-4)), fall.DueAt(new DateOnly(2026, 11, 1), zone));
    }

    [Fact]
    public void DashboardUsesOnlyVisibleSectionsAndWrapsAtAvailableWidth()
    {
        var two = DailyLayout.Calculate([DailySection.Music, DailySection.Notes], 1500, 700);
        Assert.Equal(564, two.Width);
        Assert.Equal(1, two.Rows);
        Assert.Equal(1, DailyLayout.Calculate([DailySection.Music], 1500, 700).Rows);
        var narrow = DailyLayout.Calculate([DailySection.Music, DailySection.Apps, DailySection.Notes], 416, 390);
        Assert.Equal(416, narrow.Width);
        Assert.Equal(3, narrow.Rows);
        Assert.Equal(390, narrow.Height);
        Assert.True(narrow.Scroll);
    }

    [Fact]
    public void WorkAcknowledgmentPreventsRepeatedPollsFromRegeneratingTheBadge()
    {
        var now = DateTimeOffset.UtcNow;
        var request = new WorkUpdate("request-1", true, now, true);
        var unread = WorkInbox.Observe([], [request, request], now);
        Assert.Single(unread);
        Assert.True(unread[0].Unread);
        var read = WorkInbox.Acknowledge(unread);
        var repeatAndAlert = WorkInbox.Observe(read, [request, new("usage-1", false, now, true)], now);
        Assert.Equal("usage-1", Assert.Single(repeatAndAlert, update => update.Unread).Key);
    }

    [Fact]
    public async Task UnreadableDailyDataIsNotOverwrittenOnLoad()
    {
        using var temp = new TemporaryDirectory();
        var store = new SettingsStore(temp.Path);
        const string contents = """{"notes":null}""";
        await File.WriteAllTextAsync(store.DailyPath, contents);
        await Assert.ThrowsAsync<System.Text.Json.JsonException>(store.LoadDailyAsync);
        Assert.Equal(contents, await File.ReadAllTextAsync(store.DailyPath));
    }

    [Fact]
    public async Task OlderLayoutsGainBasketballAndUsersCanHideIt()
    {
        using var temp = new TemporaryDirectory();
        var store = new SettingsStore(temp.Path);
        await File.WriteAllTextAsync(store.SettingsPath, """{"dailySectionOrder":"Notes,Music"}""");
        var migrated = await store.LoadAsync();
        Assert.Equal([DailySection.Notes, DailySection.Music, DailySection.Basketball], migrated.DailySections);
        await store.SaveAsync(migrated with { DailySections = [DailySection.Notes, DailySection.Music] });
        Assert.Equal([DailySection.Notes, DailySection.Music], (await store.LoadAsync()).DailySections);
    }

    private sealed class TemporaryDirectory : IDisposable
    {
        public string Path { get; } = Directory.CreateTempSubdirectory("peak-daily-tests-").FullName;
        public void Dispose() { if (Directory.Exists(Path)) Directory.Delete(Path, recursive: true); }
    }
}
