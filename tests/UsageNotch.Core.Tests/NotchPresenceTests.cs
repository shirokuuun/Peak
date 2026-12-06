using System.Text.Json;
using UsageNotch.Core;

namespace UsageNotch.Core.Tests;

public sealed class NotchPresenceTests
{
    private static readonly DateTimeOffset Now = new(2026, 10, 3, 0, 0, 0, TimeSpan.Zero);
    private static TaskActivitySummary Activity(IslandActivityKind kind, int age = 0) => new(
        new CodexTask("chat", "Test chat", "Peak", kind == IslandActivityKind.Attention ? CodexTaskState.ApprovalRequested :
            CodexTaskState.Working, "Reported activity", Now.AddSeconds(-age), true), kind, 0);
    private static NotchPresentation Show(AppSettings settings, TaskActivitySummary? activity = null,
        bool pointer = false, bool fullscreen = false, bool pinned = false, bool hidden = false, bool steppedAside = false) =>
        NotchPresence.Evaluate(settings, activity ?? TaskActivitySummary.Empty, Now, pointer, fullscreen, pinned, hidden, steppedAside);

    [Theory]
    [InlineData("Always", false, true)]
    [InlineData("Always", true, true)]
    [InlineData("Active", false, false)]
    [InlineData("Active", true, true)]
    public void IdlePresenceAllowsHoverRevealInEveryMode(string mode, bool pointer, bool visible) =>
        Assert.Equal(visible, Show(new() { PresenceMode = mode }, pointer: pointer).Visible);

    [Theory]
    [InlineData(IslandActivityKind.Working)]
    [InlineData(IslandActivityKind.Finished)]
    [InlineData(IslandActivityKind.Interrupted)]
    public void ConfirmedWorkAppearsInActiveMode(IslandActivityKind kind) =>
        Assert.True(Show(new() { PresenceMode = "Active" }, Activity(kind)).Visible);

    [Fact]
    public void AttentionReturnsInActiveModeButAnExpiredReportDoesNot()
    {
        var settings = new AppSettings { PresenceMode = "Active" };
        Assert.True(Show(settings, Activity(IslandActivityKind.Attention)).Visible);
        Assert.Equal(1, Show(settings, Activity(IslandActivityKind.Attention), pointer: true).Opacity);
        Assert.False(Show(settings, Activity(IslandActivityKind.Attention, 301)).Visible);
    }

    [Theory]
    [InlineData(29, true)]
    [InlineData(30, false)]
    [InlineData(60, false)]
    public void BriefAttentionEndsAtTheSelectedDuration(int age, bool visible) =>
        Assert.Equal(visible, Show(new() { PresenceMode = "Active", AttentionMode = "Brief", AttentionDurationSeconds = 30 },
            Activity(IslandActivityKind.Attention, age)).Visible);

    [Theory]
    [InlineData(20, true)]
    [InlineData(30, false)]
    [InlineData(60, true)]
    [InlineData(67, true)]
    [InlineData(68, false)]
    [InlineData(120, true)]
    [InlineData(301, false)]
    public void RemindersReturnBrieflyWhileTheReportIsFresh(int age, bool visible) =>
        Assert.Equal(visible, Show(new() { PresenceMode = "Active", AttentionMode = "Remind", AttentionDurationSeconds = 30 },
            Activity(IslandActivityKind.Attention, age)).Visible);

    [Fact]
    public void CoveredNotchYieldsToWindowUntilExplicitlyRevealed()
    {
        var settings = new AppSettings();
        var activity = Activity(IslandActivityKind.Attention);
        var covered = NotchPresence.Evaluate(settings, activity, Now, true, false, dailyActive: true, covered: true);
        Assert.False(covered.Visible);
        Assert.True(covered.ClickThrough);
        Assert.True(NotchPresence.Evaluate(settings, activity, Now, true, false, pinned: true, covered: true).Visible);
        Assert.True(Show(settings, activity).Visible);
    }

    [Fact]
    public void FullscreenHiddenWinsOverAttentionButManualRevealStillWorks()
    {
        var settings = new AppSettings { FullscreenMode = "Hidden" };
        Assert.False(Show(settings, Activity(IslandActivityKind.Attention), fullscreen: true).Visible);
        var revealed = Show(settings with { ClickThrough = true }, fullscreen: true, pinned: true);
        Assert.True(revealed.Visible);
        Assert.Equal(1, revealed.Opacity);
        Assert.False(revealed.ClickThrough);
        Assert.False(Show(settings, pinned: true, hidden: true).Visible);
    }

    [Fact]
    public void FullscreenAlertsShowAttentionAndOnlyBriefCompletion()
    {
        var settings = new AppSettings { FullscreenMode = "Alerts" };
        Assert.False(Show(settings, fullscreen: true).Visible);
        Assert.False(Show(settings, Activity(IslandActivityKind.Working), fullscreen: true).Visible);
        Assert.True(Show(settings, Activity(IslandActivityKind.Attention), fullscreen: true).Visible);
        Assert.True(Show(settings, Activity(IslandActivityKind.Finished, 7), fullscreen: true).Visible);
        Assert.False(Show(settings, Activity(IslandActivityKind.Finished, 8), fullscreen: true).Visible);
        Assert.True(Show(settings, Activity(IslandActivityKind.Interrupted, 7), fullscreen: true).Visible);
        Assert.False(Show(settings, Activity(IslandActivityKind.Interrupted, 8), fullscreen: true).Visible);
    }

    [Fact]
    public void FullscreenVisibleStillFollowsPresence()
    {
        Assert.True(Show(new() { FullscreenMode = "Visible" }, fullscreen: true).Visible);
        Assert.False(Show(new() { FullscreenMode = "Visible", PresenceMode = "Active" }, fullscreen: true).Visible);
    }

    [Fact]
    public void OnlyClickDismissalFadesAndPassesClicksThrough()
    {
        var settings = new AppSettings { PointerOpacityPercent = 25 };
        var hover = Show(settings, pointer: true);
        Assert.Equal(1, hover.Opacity);
        Assert.False(hover.ClickThrough);
        var faded = Show(settings, pointer: true, steppedAside: true);
        Assert.Equal(.25, faded.Opacity);
        Assert.True(faded.ClickThrough);
        Assert.Equal(.25, Show(settings, steppedAside: true).Opacity);
        var restored = Show(settings, pointer: true);
        Assert.Equal(1, restored.Opacity);
        Assert.False(restored.ClickThrough);
        Assert.Equal(0, Show(settings with { PointerOpacityPercent = 0 }, pointer: true, steppedAside: true).Opacity);
    }

    [Theory]
    [InlineData(CodexTaskState.ApprovalRequested, 0)]
    [InlineData(CodexTaskState.ApprovalRequested, 25)]
    [InlineData(CodexTaskState.InputRequested, 0)]
    [InlineData(CodexTaskState.InputRequested, 25)]
    public void AttentionCannotInterruptClickDismissal(CodexTaskState state, int opacity)
    {
        var settings = new AppSettings { PresenceMode = "Active", PointerOpacityPercent = opacity };
        var attention = Activity(IslandActivityKind.Attention);
        attention = attention with { Task = attention.Task! with { State = state } };
        var faded = Show(settings, attention, pointer: true, steppedAside: true);
        Assert.True(faded.Visible);
        Assert.Equal(opacity / 100d, faded.Opacity);
        Assert.True(faded.ClickThrough);
        var restored = Show(settings, attention);
        Assert.True(restored.Visible);
        Assert.Equal(1, restored.Opacity);
        Assert.False(restored.ClickThrough);
        var hovered = Show(settings, attention, pointer: true);
        Assert.Equal(1, hovered.Opacity);
        Assert.False(hovered.ClickThrough);
    }

    [Fact]
    public void RecoveryKeepsAttentionReadableButClickCanDismissIt()
    {
        var settings = new AppSettings { PresenceMode = "Active",
            PointerOpacityPercent = 0, ClickThrough = true };
        var shown = Show(settings, Activity(IslandActivityKind.Attention), pointer: true, pinned: true);
        Assert.True(shown.Visible);
        Assert.Equal(1, shown.Opacity);
        Assert.False(shown.ClickThrough);
        var dismissed = Show(settings, Activity(IslandActivityKind.Attention), pointer: true, pinned: true, steppedAside: true);
        Assert.Equal(0, dismissed.Opacity);
        Assert.True(dismissed.ClickThrough);
    }

    [Fact]
    public void HoverRevealsWithoutAKeyEvenWithLegacyClickThroughEnabled()
    {
        var settings = new AppSettings { PresenceMode = "Active", ClickThrough = true };
        var peek = Show(settings, pointer: true);
        Assert.True(peek.Visible);
        Assert.Equal(1, peek.Opacity);
        Assert.False(peek.ClickThrough);
        var hover = Show(settings with { PresenceMode = "Always", ClickThrough = false }, pointer: true);
        Assert.Equal(1, hover.Opacity);
        Assert.False(hover.ClickThrough);
    }

    [Theory]
    [InlineData("Always")]
    [InlineData("Active")]
    public void DismissalStaysClickThroughAcrossPresenceModes(string mode)
    {
        var settings = new AppSettings { PresenceMode = mode, PointerOpacityPercent = 100 };
        Assert.True(Show(settings, pointer: true, steppedAside: true).ClickThrough);
        Assert.True(Show(settings, steppedAside: true).ClickThrough);
        Assert.False(Show(settings, pointer: true).ClickThrough);
    }

    [Fact]
    public void LegacyPointerFadeSettingDoesNotPreventHoverReveal()
    {
        var settings = JsonSerializer.Deserialize<AppSettings>("{\"FadeUnderPointer\":true,\"ClickThrough\":true}")!.Normalize();
        Assert.True(settings.FadeUnderPointer);
        var shown = Show(settings, pointer: true);
        Assert.Equal(1, shown.Opacity);
        Assert.False(shown.ClickThrough);
    }

    [Fact]
    public void SavedHoverOnlyPresenceMigratesToAlways()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        var settings = JsonSerializer.Deserialize<AppSettings>(
            "{\"presenceMode\":\"Hover\",\"pointerOpacityPercent\":25,\"fadeSpeed\":\"Soft\"}", options)!.Normalize();
        Assert.Equal("Always", settings.PresenceMode);
        Assert.True(Show(settings).Visible);
        Assert.Equal(25, settings.PointerOpacityPercent);
        Assert.Equal("Soft", settings.FadeSpeed);
        Assert.Equal(settings, JsonSerializer.Deserialize<AppSettings>(JsonSerializer.Serialize(settings, options), options)!.Normalize());
    }

    [Theory]
    [InlineData(true, "Hidden")]
    [InlineData(false, "Visible")]
    public void LegacyFullscreenPreferencesMigrateWithoutChangingBehavior(bool hide, string mode)
    {
        var legacy = JsonSerializer.Deserialize<AppSettings>("{\"AutoHideFullscreen\":" + hide.ToString().ToLowerInvariant() + "}")!.Normalize();
        Assert.Equal(mode, legacy.FullscreenMode);
        Assert.Equal(hide, legacy.AutoHideFullscreen);
    }

    [Fact]
    public void ExplicitFullscreenPreferenceOverridesLegacyValue()
    {
        Assert.Equal("Visible", new AppSettings { FullscreenMode = "Visible", AutoHideFullscreen = true }.Normalize().EffectiveFullscreenMode);
        Assert.True(new AppSettings { FullscreenMode = "Alerts", AutoHideFullscreen = false }.Normalize().AutoHideFullscreen);
    }

    [Fact]
    public void InvalidSettingsCannotMakeTheNotchUnrecoverable()
    {
        var settings = new AppSettings { PresenceMode = "bad", FullscreenMode = "bad", AttentionMode = "bad",
            FadeSpeed = "bad", RecoveryShortcut = "bad", PointerOpacityPercent = -10, AttentionDurationSeconds = 999 }.Normalize();
        Assert.Equal("Always", settings.PresenceMode);
        Assert.Equal("Hidden", settings.FullscreenMode);
        Assert.Equal("UntilCleared", settings.AttentionMode);
        Assert.Equal("Quick", settings.FadeSpeed);
        Assert.Equal("CtrlAltU", settings.RecoveryShortcut);
        Assert.Equal(0, settings.PointerOpacityPercent);
        Assert.Equal(300, settings.AttentionDurationSeconds);
    }

    [Fact]
    public void NewPreferencesRoundTripWithoutSavingDerivedProperties()
    {
        var settings = new AppSettings { PresenceMode = "Active", FullscreenMode = "Alerts", AttentionMode = "Remind",
            AttentionDurationSeconds = 60, PointerOpacityPercent = 15, FadeSpeed = "Soft",
            RecoveryShortcut = "CtrlAltP", HideFromCapture = true, Theme = "Custom", CustomColor = "#FFF0AA" }.Normalize();
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        var json = JsonSerializer.Serialize(settings, options);
        Assert.DoesNotContain("effectiveFullscreenMode", json);
        Assert.Equal(settings, JsonSerializer.Deserialize<AppSettings>(json, options)!.Normalize());
    }
}
