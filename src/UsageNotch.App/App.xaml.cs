using CommunityToolkit.WinUI.Notifications;
using Microsoft.Win32;
using System.IO;
using System.Threading;
using System.Text.Json;
using System.Windows.Threading;
using UsageNotch.Core;
using System.Windows;
using UsageNotch.Providers;
using UsageNotch.Windows;

namespace UsageNotch.App;

public partial class App : Application
{
    public static System.Windows.Media.FontFamily TextFont
    {
        get
        {
            var resources = new Uri("pack://application:,,,/Peak;component/");
            const string families = "Myriad Pro, ./Assets/Fonts/#Inter";
            var desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            var folder = Path.Combine(desktop, "fonts");
            // Load the requested local preview face directly, so regular Disans files
            // in the same folder cannot substitute for Bold on secondary labels.
            var disans = Path.Combine(folder, "Disans Bold.ttf");
            if (desktop.Length > 0 && File.Exists(disans))
                return new(new Uri(disans).AbsoluteUri.Replace(",", ",,") + "#Disans");
            if (desktop.Length == 0 || !File.Exists(Path.Combine(folder, "MYRIADPRO-REGULAR.OTF")))
                return new(resources, families);

            var location = new Uri(folder + Path.DirectorySeparatorChar).AbsoluteUri.Replace(",", ",,");
            return new(resources, $"{location}#Myriad Pro, {families}");
        }
    }

    private Mutex? _singleInstance;
    private MainWindow? _window;
    private MainViewModel? _viewModel;
    private TrayService? _tray;
    private readonly NotificationService _notifications = new();
    private bool _exiting;
    private bool _isDemo;
    private SettingsPanel? _settings;
    private EventWaitHandle? _showEvent;
    private RegisteredWaitHandle? _showWait;
    private PublishingConfiguration _publishing = new();
    private readonly DispatcherTimer _maintenance = new() { Interval = TimeSpan.FromHours(1) };
    private bool _maintenanceRunning;
    private bool _explicitDemo;
    private bool _inspect;
    private bool _demoCycle;
    private bool _firstRun;
    private bool _resourcePreview;
    private (string Action, Guid? Id)? _pendingNotification;

    // Isolated renderers need the real resources and dispatcher without starting
    // the tray, provider clients, single-instance recovery, or user preferences.
    internal static App CreateResourcePreview()
    {
        var app = new App { _resourcePreview = true };
        app.InitializeComponent();
        return app;
    }

    protected override async void OnStartup(StartupEventArgs e)
    {
        if (_resourcePreview) return;
        base.OnStartup(e);
        _singleInstance = new Mutex(true, "Local\\UsageNotch.SingleInstance", out var first);
        _showEvent = new EventWaitHandle(false, EventResetMode.AutoReset, "Local\\UsageNotch.Show");
        if (!first) { if (e.Args.Contains("--prepare-uninstall") || e.Args.Contains("--delete-local-data")) Shutdown(2); else { _showEvent.Set(); Shutdown(); } return; }
        if (e.Args.Contains("--prepare-uninstall") || e.Args.Contains("--delete-local-data"))
        {
            RunCleanup(e.Args.Contains("--delete-local-data"), e.Args.Contains("--quiet"));
            return;
        }
        try
        {
            _explicitDemo = SessionMode.IsDemo(e.Args);
            _inspect = e.Args.Contains("--inspect");
            _demoCycle = e.Args.Contains("--demo-cycle");
            _publishing = PublishingSetup.Load();
            AttachSessionEvents();
            await StartSessionAsync();
            _maintenance.Tick += OnMaintenance;
            _maintenance.Start();
            if (e.Args.Contains("--settings") || _firstRun) ShowSettings();
        }
        catch (Exception exception)
        {
            try
            {
                var folder = new SettingsStore().DataDirectory;
                Directory.CreateDirectory(folder);
                // Keep only a fault category; exception messages/stack traces can expose machine paths or private context.
                File.WriteAllText(Path.Combine(folder, "startup-error.txt"), DateTimeOffset.UtcNow.ToString("O") + " " + exception.GetType().Name);
            }
            catch { }
            MessageBox.Show("Peak could not start. Check that its local data folder is accessible.", "Peak", MessageBoxButton.OK, MessageBoxImage.Error);
            await ExitAsync();
        }
    }

    private void RunCleanup(bool deleteData, bool quiet)
    {
        try
        {
            var cleanup = new LocalDataCleanup();
            var errors = cleanup.DisconnectIntegrations();
            if (errors.Count > 0) throw new IOException(string.Join("\n", errors));
            if (deleteData) cleanup.DeleteAllLocalData();
            else cleanup.RemoveBridgeFiles();
            Shutdown(0);
        }
        catch
        {
            if (!quiet) MessageBox.Show("Cleanup could not finish. Close Peak and the provider CLI sessions, then disconnect providers in Settings before trying again. Restoration backups were preserved when a provider could not be disconnected.",
                "Peak cleanup", MessageBoxButton.OK, MessageBoxImage.Warning);
            Shutdown(2);
        }
    }

    private async Task StartSessionAsync()
    {
        var demo = _explicitDemo;
        _isDemo = demo;
        var inspect = _inspect || demo;
        var store = new SettingsStore(demo ? Path.Combine(new SettingsStore().DataDirectory, "Demo") : null);
        var settings = await store.LoadAsync();
        _firstRun = !demo && settings.ProviderConsentVersion < 1 &&
            (settings.CodexEnabled || settings.CodexTasksEnabled || settings.ClaudeEnabled);
        if (_firstRun)
        {
            var keep = MessageBox.Show("Peak can read account labels, limits, local chat names and lifecycle logs from the providers you enable. It saves sanitized observations locally and has no telemetry. Provider subscriptions are separate from your Peak purchase. No prompts or provider credentials are saved. Keep your existing provider choices? Choose No to disable monitoring and review Privacy in Settings first.",
                "Peak · provider access", MessageBoxButton.YesNo, MessageBoxImage.Information, MessageBoxResult.No) == MessageBoxResult.Yes;
            settings = settings with { ProviderConsentVersion = 1, CodexEnabled = keep && settings.CodexEnabled,
                CodexTasksEnabled = keep && settings.CodexTasksEnabled, ClaudeEnabled = keep && settings.ClaudeEnabled };
            await store.SaveAsync(settings);
        }
        if (inspect) settings = settings with { AutoHideFullscreen = false, FullscreenMode = "Visible" };
        if (demo) settings = settings with { Mode = _demoCycle || !File.Exists(store.SettingsPath) ? PeakMode.Work : settings.Mode,
            ClaudeEnabled = true, CodexEnabled = true, NotificationsEnabled = false,
            ResetNotificationsEnabled = false, TaskNotificationsEnabled = false, CodexTasksEnabled = true,
            LaunchOnStartup = false, ClickThrough = false, ExpandOnHover = true, TopOffset = AppSettings.DefaultTopOffset };
        else new LocalDataCleanup().PruneObservations();
        if (!inspect)
        {
            var startup = new StartupService();
            if (await startup.GetPackagedEnabledAsync() is { } enabled)
            {
                if (enabled != settings.LaunchOnStartup)
                {
                    settings = settings with { LaunchOnStartup = enabled };
                    await store.SaveAsync(settings);
                }
            }
            else if (settings.LaunchOnStartup) await startup.SetEnabledAsync(true);
        }
        var codex = demo ? null : new CodexUsageProvider();
        _viewModel = new MainViewModel(demo ? [new DemoProvider("codex", 90, 45), new DemoProvider("claude", 32, 68)] :
            [codex!, new ClaudeSnapshotProvider()], store, settings, await store.LoadCacheAsync(), await store.LoadAlertsAsync(),
            demo ? new DemoTaskMonitor(_demoCycle) : new CodexTaskMonitor(codex), demo);
        await _viewModel.LoadDailyAsync();
        _window = new MainWindow(_viewModel) { ShowInTaskbar = inspect };
        MainWindow = _window;
        _showWait = ThreadPool.RegisterWaitForSingleObject(_showEvent!,
            (_, _) => Dispatcher.BeginInvoke(() => _window?.Recover()), null, Timeout.Infinite, false);
        _tray = new TrayService();
        _tray.SetMode(_viewModel.IsDaily ? PeakMode.Daily : PeakMode.Work);
        _tray.ModeRequested += async (_, mode) => { if (_window is not null) await _window.OpenModeAsync(mode, reveal: true); };
        _viewModel.ModeChanged += (_, _) => _tray?.SetMode(_viewModel.IsDaily ? PeakMode.Daily : PeakMode.Work);
        _tray.ToggleRequested += (_, _) => _window?.ToggleVisibility();
        _tray.DetailsRequested += (_, _) => _window?.Recover();
        _tray.RefreshRequested += async (_, _) => { if (_viewModel is not null) await _viewModel.RefreshAsync(); };
        _tray.SettingsRequested += (_, _) => ShowSettings();
        _tray.ExitRequested += async (_, _) => await ExitAsync();
        _window.ExitRequested += async (_, _) => await ExitAsync();
        _window.DailySettingsRequested += (_, _) => ShowSettings(openDaily: true);
        _viewModel.SettingsRequested += (_, _) => ShowSettings();
        _viewModel.SettingsSaveFailed += (_, message) => MessageBox.Show(message, "Peak");
        _viewModel.AlertRaised += (_, alert) => _notifications.Show($"{alert.ProviderId} · {alert.WindowLabel}: {alert.UsedPercent:0}% used ({Math.Max(0, 100 - alert.UsedPercent):0}% remaining).", "limits");
        _viewModel.ResetRaised += (_, alert) => _notifications.Show($"{alert.ProviderId} · {alert.WindowLabel} reset confirmed.", "limits");
        _viewModel.TaskAttentionRaised += (_, text) => _notifications.Show(text, "tasks");
        _viewModel.Daily.TimerElapsed += (_, _) => _notifications.PlayTimerChime();
        _viewModel.Daily.AlertRaised += (_, alert) =>
        {
            if (alert.Section == DailySection.Dates)
            {
                _window.ShowReminder(alert.Message);
                _notifications.PlayDateChime();
            }
            _notifications.Show(alert.Message, alert.Section == DailySection.Timer ? "timer" : "dates", alert.ReminderId);
        };
        _window.Show();
        await _viewModel.StartAsync();
        if (_pendingNotification is { } pending)
        {
            _pendingNotification = null;
            await OpenNotificationAsync(pending.Action, pending.Id);
        }
    }

    private void AttachSessionEvents()
    {
        ToastNotificationManagerCompat.OnActivated += args =>
        {
            var arguments = ToastArguments.Parse(args.Argument);
            var action = arguments.TryGetValue("action", out var target) ? target : "show";
            Guid? id = arguments.TryGetValue("reminder", out var value) && Guid.TryParse(value, out var reminder) ? reminder : null;
            Dispatcher.BeginInvoke(async () => await OpenNotificationAsync(action, id));
        };
        SystemEvents.SessionSwitch += OnSessionSwitch;
        SystemEvents.PowerModeChanged += OnPowerChanged;
        SystemEvents.UserPreferenceChanged += OnPreferencesChanged;
    }

    private async Task OpenNotificationAsync(string action, Guid? id)
    {
        if (_window is null) { _pendingNotification = (action, id); return; }
        switch (action)
        {
            case "limits": await _window.OpenModeAsync(PeakMode.Work, reveal: true, tasks: false); break;
            case "tasks": await _window.OpenModeAsync(PeakMode.Work, reveal: true, tasks: true); break;
            case "timer": await _window.OpenModeAsync(PeakMode.Daily, reveal: true, section: DailySection.Timer); break;
            case "dates": await _window.OpenModeAsync(PeakMode.Daily, reveal: true, section: DailySection.Dates, id: id); break;
            default: _window.Recover(); break;
        }
    }

    private void OnMaintenance(object? sender, EventArgs e)
    {
        if (_maintenanceRunning || _exiting || _isDemo) return;
        _maintenanceRunning = true;
        try { new LocalDataCleanup().PruneObservations(); }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        { /* Retry during the next maintenance cycle; provider access stays independent. */ }
        finally { _maintenanceRunning = false; }
    }

    private void ShowSettings(bool openDaily = false)
    {
        if (_viewModel is null || _window is null || _exiting) return;
        if (_settings is null)
        {
            _settings = new SettingsPanel(_viewModel.Settings, _isDemo, _viewModel,
                _window.RecoveryShortcutAvailable, _publishing, _firstRun);
            _firstRun = false;
            _settings.SaveRequested += async (sender, _) => await FinishSettingsAsync((SettingsPanel)sender!, save: true);
            _settings.CloseRequested += async (sender, _) => await FinishSettingsAsync((SettingsPanel)sender!, save: false);
        }
        if (openDaily) _settings.OpenDailyPage();
        _window.ShowSettings(_settings);
    }

    private async Task FinishSettingsAsync(SettingsPanel panel, bool save)
    {
        if (panel.Busy || _viewModel is null || _exiting) return;
        panel.SetBusy(true);
        try
        {
            var notices = new List<string>();
            if (save)
            {
                // Section navigation can change mode while an unfinished draft is retained.
                await _viewModel.ApplySettingsAsync(panel.Result with { Mode = _viewModel.Settings.Mode });
                if (panel.Result.LaunchOnStartup && !_viewModel.Settings.LaunchOnStartup)
                    notices.Add("Windows disabled startup. Enable this app in Windows Settings → Apps → Startup.");
                if (_viewModel.Settings.HideFromCapture && _window is { CaptureExclusionApplied: false })
                    notices.Add("Saved, but Windows could not exclude the notch from capture. Check your recording preview.");
                if (_window is { RecoveryShortcutAvailable: false })
                    notices.Add("Saved, but another app uses the reveal shortcut. Choose another in Shortcuts.");
            }
            else panel.CancelPreview();
            if (panel.ClearDataRequested || panel.DisconnectRequested)
            {
                await StopSessionAsync();
                var cleanup = new LocalDataCleanup();
                var errors = cleanup.DisconnectIntegrations(removeStartup: false);
                if (errors.Count == 0 && panel.ClearDataRequested) cleanup.ClearObservations();
                var store = new SettingsStore();
                var settings = await store.LoadAsync();
                await store.SaveAsync(settings with { CodexEnabled = false, CodexTasksEnabled = false, ClaudeEnabled = false });
                await StartSessionAsync();
                notices.Add(errors.Count == 0 ? "Providers disconnected. Restart existing CLI sessions to unload their connections." : string.Join("\n", errors));
            }
            if (panel.RestartRequested || panel.DemoRequested)
            {
                _explicitDemo = panel.DemoRequested;
                await StopSessionAsync(); await StartSessionAsync();
            }
            _window?.HideSettings(discard: true);
            if (ReferenceEquals(_settings, panel)) _settings = null;
            if (notices.Count > 0 || _firstRun)
            {
                ShowSettings();
                _settings?.ShowMessage(string.Join("\n", notices));
            }
        }
        catch
        {
            if (_viewModel is null && !_exiting)
            {
                try { await StartSessionAsync(); }
                catch { await ExitAsync(); }
            }
            if (!_exiting)
            {
                ShowSettings();
                _settings?.ShowMessage("The action could not finish. Check local data and provider permissions, then retry.");
            }
        }
        finally
        {
            panel.SetBusy(false);
            if (_viewModel is not null) ThemeService.Apply(_viewModel.Settings);
        }
    }

    private void OnSessionSwitch(object sender, SessionSwitchEventArgs e) => Dispatcher.BeginInvoke(async () =>
    {
        if (_viewModel is null) return;
        if (e.Reason == SessionSwitchReason.SessionLock) _viewModel.Daily.Suspended = _viewModel.IsSuspended = true;
        if (e.Reason == SessionSwitchReason.SessionUnlock) await ResumeSessionAsync(_viewModel);
    });
    private void OnPowerChanged(object sender, PowerModeChangedEventArgs e) => Dispatcher.BeginInvoke(async () =>
    {
        if (_viewModel is null) return;
        if (e.Mode == PowerModes.Suspend) _viewModel.Daily.Suspended = _viewModel.IsSuspended = true;
        if (e.Mode == PowerModes.Resume) await ResumeSessionAsync(_viewModel);
    });
    private static async Task ResumeSessionAsync(MainViewModel viewModel)
    {
        viewModel.Daily.Suspended = viewModel.IsSuspended = false;
        viewModel.Daily.Tick();
        await viewModel.RefreshAsync();
    }
    private void OnPreferencesChanged(object sender, UserPreferenceChangedEventArgs e) =>
        Dispatcher.BeginInvoke(() => { if (_settings is not null) _settings.RefreshPreview(); else if (_viewModel is not null) ThemeService.Apply(_viewModel.Settings); });

    private async Task ExitAsync()
    {
        if (_exiting) return;
        _exiting = true;
        _maintenance.Stop();
        await StopSessionAsync();
        SystemEvents.SessionSwitch -= OnSessionSwitch;
        SystemEvents.PowerModeChanged -= OnPowerChanged;
        SystemEvents.UserPreferenceChanged -= OnPreferencesChanged;
        Shutdown();
    }
    private async Task StopSessionAsync()
    {
        _settings?.CancelPreview(); _settings = null;
        _showWait?.Unregister(null); _showWait = null;
        _window?.Stop(); _tray?.Dispose(); _tray = null;
        if (_viewModel is not null) await _viewModel.DisposeAsync();
        _window?.Close(); _window = null; _viewModel = null;
    }
    protected override void OnExit(ExitEventArgs e)
    {
        _tray?.Dispose(); _showEvent?.Dispose(); _singleInstance?.Dispose();
        base.OnExit(e);
    }
}
