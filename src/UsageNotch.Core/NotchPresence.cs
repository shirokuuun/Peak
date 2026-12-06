namespace UsageNotch.Core;

public readonly record struct NotchPresentation(bool Visible, double Opacity, bool ClickThrough);

public static class NotchPresence
{
    public static NotchPresentation Evaluate(AppSettings settings, TaskActivitySummary activity, DateTimeOffset now,
        bool pointerOver, bool fullscreen, bool pinned = false, bool manuallyHidden = false, bool steppedAside = false,
        bool dailyActive = false, bool dailyAlert = false, bool covered = false)
    {
        if (manuallyHidden) return new(false, 1, settings.ClickThrough);
        if (pinned && !steppedAside) return new(true, 1, false);
        if (covered) return new(false, 0, true);
        var age = Math.Max(0, (now - (activity.Task?.ObservedAt ?? now)).TotalSeconds);
        var attention = activity.Kind == IslandActivityKind.Attention && activity.Task is not null && age <= 300 &&
            (settings.AttentionMode switch
            {
                "Brief" => age < settings.AttentionDurationSeconds,
                "Remind" => age < settings.AttentionDurationSeconds || age % 60 < 8,
                _ => true
            });
        var active = activity.Task is not null && (activity.Kind is IslandActivityKind.Working or IslandActivityKind.Finished or IslandActivityKind.Interrupted);
        var hoverReveal = pointerOver && !steppedAside;
        var visible = attention || dailyAlert || hoverReveal || (settings.PresenceMode switch
        {
            "Active" => active || dailyActive,
            _ => true
        });
        if (fullscreen)
        {
            visible = settings.EffectiveFullscreenMode switch
            {
                "Hidden" => false,
                "Alerts" => attention || dailyAlert || (active && (activity.Kind is IslandActivityKind.Finished or IslandActivityKind.Interrupted) && age < 8),
                _ => visible
            };
        }
        // Hover is always readable. Only an explicit dismissal steps aside, including for alerts.
        return new(visible, steppedAside ? Math.Clamp(settings.PointerOpacityPercent, 0, 100) / 100d : 1,
            steppedAside || settings.ClickThrough && !hoverReveal);
    }
    public static string ShortcutLabel(string shortcut) => shortcut switch
    {
        "CtrlAltP" => "Ctrl + Alt + P", "CtrlShiftSpace" => "Ctrl + Shift + Space", _ => "Ctrl + Alt + U"
    };
}
