using System.IO;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using UsageNotch.Core;
using UsageNotch.Windows;

namespace UsageNotch.App;

public partial class SettingsPanel : UserControl
{
    private readonly AppSettings _original;
    private readonly DailySectionPicker _dailyPicker;
    private string _customColor;
    private bool _initializing = true;
    private readonly bool _demo;
    private bool _providerSetupOpen;
    private readonly ClaudeBridgeSetup _bridge = new();
    private readonly CodexTaskBridgeSetup _taskBridge = new();
    private readonly Dictionary<string, (FrameworkElement Page, string Title, string Description)> _sections = new();
    public event EventHandler? SaveRequested;
    public event EventHandler? CloseRequested;
    private Action? _detailBack;
    public bool HasDetail => DetailPage.Visibility == Visibility.Visible;
    public bool HasOpenPopup => HasPopup(this);
    private static bool HasPopup(DependencyObject node)
    {
        if (node is ComboBox { IsDropDownOpen: true }) return true;
        for (var i = 0; i < System.Windows.Media.VisualTreeHelper.GetChildrenCount(node); i++)
            if (HasPopup(System.Windows.Media.VisualTreeHelper.GetChild(node, i))) return true;
        return false;
    }
    public bool Busy { get; private set; }
    public void SetBusy(bool busy) { Busy = busy; IsEnabled = !busy; }
    public void ShowMessage(string message) { ValidationMessage.Text = message; }
    public void CancelPreview() { CloseDetail(); ThemeService.Apply(_original); }
    private void ShowDetail(UIElement content, Action? back = null)
    {
        _detailBack = back; DetailHost.Content = content;
        SettingsPages.Visibility = SettingsFooter.Visibility = Visibility.Collapsed;
        DetailPage.Visibility = Visibility.Visible;
    }
    public void CloseDetail()
    {
        var back = _detailBack; _detailBack = null;
        DetailHost.Content = null; DetailPage.Visibility = Visibility.Collapsed;
        SettingsPages.Visibility = SettingsFooter.Visibility = Visibility.Visible;
        back?.Invoke();
    }
    private void OnDetailBack(object sender, RoutedEventArgs e) => CloseDetail();
    private void Confirm(string text, Action accept)
    {
        var content = new StackPanel { Margin = new Thickness(16) };
        content.Children.Add(new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap, FontSize = 15 });
        var actions = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0,20,0,0) };
        var cancel = new Button { Content = "Cancel", Margin = new Thickness(0,0,8,0) };
        var confirm = new Button { Content = "Continue" };
        cancel.Click += (_,_) => CloseDetail(); confirm.Click += (_,_) => { CloseDetail(); accept(); };
        actions.Children.Add(cancel); actions.Children.Add(confirm); content.Children.Add(actions);
        ShowDetail(content); cancel.Focus();
    }
    public AppSettings Result { get; private set; }
    private readonly PublishingConfiguration _publishing;
    public bool ClearDataRequested { get; private set; }
    public bool DisconnectRequested { get; private set; }
    public bool RestartRequested { get; private set; }
    public bool DemoRequested { get; private set; }
    public SettingsPanel(AppSettings settings, bool demo = false, MainViewModel? liveViewModel = null, bool shortcutAvailable = true,
        PublishingConfiguration? publishing = null, bool firstRun = false)
    {
        _original = Result = settings.Normalize();
        _demo = demo;
        _customColor = _original.CustomColor;
        InitializeComponent();
        DailyPickerHost.Content = _dailyPicker = new DailySectionPicker(_original.DailySections);
        IconSounds.IsChecked = _original.IconSoundsEnabled;
        DailyNotifications.IsChecked = _original.DailyNotificationsEnabled;
        StoreInstallNotes.Visibility = PeakDataPaths.IsStoreBuild ? Visibility.Visible : Visibility.Collapsed;
        DataContext = liveViewModel;
        _publishing = publishing ?? new();
        _sections.Add("Presence", (PresencePage, "Presence", "Choose when the notch appears while you use Daily tools or follow Work activity."));
        _sections.Add("OutOfWay", (OutOfWayPage, "Out of the way", "Hover to open Peak. Click its header when you need the space underneath."));
        _sections.Add("Appearance", (AppearancePage, "Appearance", "Choose how Daily and Work look and sound on your desktop."));
        _sections.Add("Daily", (DailyPage, "Daily", "Your everyday tools, in your order."));
        _sections.Add("Providers", (ProvidersPage, "Work connections", "Connect Claude and Codex for usage limits and Codex chat activity in Work."));
        _sections.Add("Alerts", (AlertsPage, "Work alerts", "Choose which usage limits, resets and chat requests send a notification. Timer and date notifications are in Daily."));
        _sections.Add("Shortcuts", (ShortcutsPage, "Shortcuts", "Bring Peak back whenever you need it."));
        _sections.Add("System", (SystemPage, "System", "Manage startup, refresh timing, and local data."));
        _sections.Add("Privacy", (PrivacyPage, "Privacy", "Choose what Peak can read, and manage the data it keeps."));
        _sections.Add("About", (AboutPage, "About & Support", "Find app details, policies and help."));
        AppVersion.Text = "Version " + (typeof(SettingsPanel).Assembly.GetName().Version?.ToString(3) ?? "1.0.0");
        PublisherDetails.Text = string.IsNullOrWhiteSpace(_publishing.PublisherName) ? "Development build" :
            "Published by " + _publishing.PublisherName + "\n" + _publishing.SupportEmail;
        ContactSupport.IsEnabled = PublishingConfiguration.IsSupportEmail(_publishing.SupportEmail);
        OpenWebsite.IsEnabled = PublishingConfiguration.IsHttpsUrl(_publishing.WebsiteUrl);
        OpenDownloads.IsEnabled = PublishingConfiguration.IsHttpsUrl(_publishing.ReleasesUrl);
        if (PeakDataPaths.IsStoreBuild)
        {
            AppVersion.Text += " · Microsoft Store";
            UpdateDescription.Text = "Purchase and updates are managed by Microsoft Store. No separate Peak account or activation code is required. Provider subscriptions are separate.";
            OpenDownloads.Content = "Setup guide";
        }
        EnterDemo.Visibility = demo ? Visibility.Collapsed : Visibility.Visible;
        LeaveDemo.Visibility = demo ? Visibility.Visible : Visibility.Collapsed;
        CodexEnabled.IsChecked = settings.CodexEnabled; ClaudeEnabled.IsChecked = settings.ClaudeEnabled;
        CodexTasksEnabled.IsChecked = settings.CodexTasksEnabled; TaskNotificationsEnabled.IsChecked = settings.TaskNotificationsEnabled;
        TaskBridgeStatus.Text = _taskBridge.IsInstalled() ? "Installed. Review and trust Peak hooks in Codex /hooks; reconnect existing chats. Hook observations start after trust." :
            "Connect installs local observation hooks. Review and trust them in Codex /hooks, then reconnect existing chats. No approval decisions are made by the notch.";
        RefreshInterval.Text = settings.RefreshIntervalSeconds.ToString();
        WarningThreshold.Text = settings.WarningThreshold.ToString(); CriticalThreshold.Text = settings.CriticalThreshold.ToString();
        NotificationsEnabled.IsChecked = settings.NotificationsEnabled; ResetNotificationsEnabled.IsChecked = settings.ResetNotificationsEnabled;
        LaunchOnStartup.IsChecked = settings.LaunchOnStartup; ExpandOnHover.IsChecked = settings.ExpandOnHover;
        PointerOpacity.Value = settings.PointerOpacityPercent;
        HideFromCapture.IsChecked = settings.HideFromCapture;
        AttentionDuration.Value = settings.AttentionDurationSeconds;
        SelectChoice(PresenceChoices, _original.PresenceMode);
        SelectChoice(AttentionChoices, _original.AttentionMode);
        SelectChoice(FullscreenChoices, _original.EffectiveFullscreenMode);
        SelectChoice(FadeChoices, _original.FadeSpeed);
        SelectChoice(NotchStyleChoices, _original.NotchStyle);
        RecoveryShortcut.ItemsSource = new[] { "Ctrl + Alt + U", "Ctrl + Alt + P", "Ctrl + Shift + Space" };
        RecoveryShortcut.SelectedItem = NotchPresence.ShortcutLabel(_original.RecoveryShortcut);
        ShortcutStatus.Text = shortcutAvailable ? "Works while another app is in front. Also available from Peak's tray menu." :
            "The current shortcut is used by another app. Choose a different shortcut, or reveal Peak from its tray menu.";
        Monitor.ItemsSource = WindowPlatformService.MonitorNames;
        Monitor.SelectedItem = WindowPlatformService.MonitorNames.Contains(settings.MonitorDeviceName) ? settings.MonitorDeviceName : "Primary";
        Theme.ItemsSource = new[] { "System", "Dark", "Light", "Custom" }; Theme.SelectedItem = _original.Theme;
        TopOffset.Value = settings.TopOffset;
        CodexConnectionStatus.Text = "Enabling usage checks your existing login and offers installation or sign-in if needed.";
        BridgeStatus.Text = _bridge.IsInstalled() ? "Bridge installed. Enable usage to check the connection, then save changes. Claude Code supplies usage after its first response." :
            "Enabling usage installs the bridge and guides you through connecting Claude Code. Your existing status line is preserved.";
        if (demo)
        {
            ClearObservations.IsEnabled = DisconnectProviders.IsEnabled = false;
            ConnectCodex.IsEnabled = ConnectClaude.IsEnabled = DisconnectClaude.IsEnabled = LaunchOnStartup.IsEnabled = false;
            ConnectTasks.IsEnabled = DisconnectTasks.IsEnabled = false;
            TaskNotificationsEnabled.IsEnabled = false;
            TaskBridgeStatus.Text = "Demo preview · sample tasks. Task setup is disabled.";
            BridgeStatus.Text = "Demo preview · sample data. Provider setup and startup changes are disabled.";
        }
        _initializing = false;
        UpdateColorDescription();
        UpdateBehaviorHints();
        if (firstRun) NavPrivacy.IsChecked = true;
        else if (demo) NavAbout.IsChecked = true;
        else if (settings.Mode == PeakMode.Daily) NavDaily.IsChecked = true;
        else NavPresence.IsChecked = true;

    }
    private static void SelectChoice(Panel group, string value)
    {
        foreach (var choice in group.Children.OfType<RadioButton>()) choice.IsChecked = choice.Tag?.ToString() == value;
    }
    private static string Choice(Panel group, string fallback) => group.Children.OfType<RadioButton>()
        .FirstOrDefault(choice => choice.IsChecked == true)?.Tag?.ToString() ?? fallback;
    private void OnSectionChanged(object sender, RoutedEventArgs e)
    {
        if (!_initializing && sender is RadioButton navigation) ShowSection(navigation.Tag?.ToString() ?? "Presence");
    }
    internal void OpenDailyPage() => NavDaily.IsChecked = true;
    private void ShowSection(string name)
    {
        if (!_sections.TryGetValue(name, out var selected)) return;
        foreach (var section in _sections.Values) section.Page.Visibility = section.Page == selected.Page ? Visibility.Visible : Visibility.Collapsed;
        SectionTitle.Text = selected.Title;
        SectionDescription.Text = selected.Description;
        SectionScroll.ScrollToTop();
        ValidationMessage.Text = "";
    }
    private void OnBehaviorChoice(object sender, RoutedEventArgs e)
    {
        if (!_initializing) UpdateBehaviorHints();
    }
    private void UpdateBehaviorHints()
    {
        var attention = Choice(AttentionChoices, "UntilCleared");
        AttentionTiming.Visibility = attention == "UntilCleared" ? Visibility.Collapsed : Visibility.Visible;
        AttentionHint.Text = attention switch
        {
            "Brief" => "Show reported requests for the time below, then follow your presence setting.",
            "Remind" => "Show for the time below, then return for 8 seconds each minute while the request is still reported.",
            _ => "Keep reported requests visible until the task updates. Reports expire after five minutes without an update."
        };
        var fixedNotch = Choice(NotchStyleChoices, "DynamicIsland") == "FixedNotch";
        TopOffset.IsEnabled = !fixedNotch;
        TopOffsetHint.Text = fixedNotch ? "Fixed Notch sits flush with the top edge. Your saved gap returns when you choose Dynamic Island." :
            "Leave room for tabs or a top taskbar. The gap stays fixed as Peak expands downward.";
        NotchStyleHint.Text = fixedNotch ? "Attached to the screen edge, with a steady compact size until you open it." :
            "A floating pill that opens to your current Daily or Work section.";
    }
    private void UpdateColorDescription()
    {
        RgbColor.TryParse(_customColor, out var color);
        ColorSwatch.Background = ThemeService.Brush(color);
        ColorDescription.Text = Theme.SelectedItem?.ToString() == "Custom" ?
            _customColor + " · Text and status colors adjust for readability." : "Choose any color, or follow a light, dark, or system theme.";
    }
    public void RefreshPreview()
    {
        ThemeService.Apply(_original with { Theme = Theme.SelectedItem?.ToString() ?? "System", CustomColor = _customColor });
    }
    private void OnThemeChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (_initializing) return;
        UpdateColorDescription(); RefreshPreview();
    }
    private void OnChooseColor(object sender, RoutedEventArgs e)
    {
        var picker = new ColorPickerPanel(_customColor);
        picker.ColorChanged += color => ThemeService.Apply(_original with { Theme = "Custom", CustomColor = color.Hex });
        picker.Completed += accepted =>
        {
            if (accepted) { _customColor = picker.SelectedColor.Hex; Theme.SelectedItem = "Custom"; }
            CloseDetail();
        };
        ShowDetail(picker, () => { UpdateColorDescription(); RefreshPreview(); });
    }
    private void OnConnectTasks(object sender, RoutedEventArgs e)
    {
        try
        {
            _taskBridge.Install(Path.Combine(AppContext.BaseDirectory, "bridge"));
            CodexTasksEnabled.IsChecked = true;
            TaskBridgeStatus.Text = "Installed now. In Codex, use /hooks to review and trust Peak hooks, then reconnect existing chats. Cancel keeps this connection.";
        }
        catch { TaskBridgeStatus.Text = "Could not connect. Check that the published bridge and Codex hooks.json are available and writable."; }
    }
    private void OnDisconnectTasks(object sender, RoutedEventArgs e)
    {
        try
        {
            _taskBridge.Uninstall();
            TaskBridgeStatus.Text = "Peak hooks removed; other hooks preserved. Reconnect existing chats to stop their loaded hooks.";
        }
        catch { TaskBridgeStatus.Text = "Could not disconnect. Check Codex hooks.json permissions."; }
    }
    private void OnConnectClaude(object sender, RoutedEventArgs e)
        => ConnectProvider("claude");

    private void OnConnectCodex(object sender, RoutedEventArgs e)
        => ConnectProvider("codex");

    private void OnUsageEnabled(object sender, RoutedEventArgs e)
    {
        if (_initializing || _demo || _providerSetupOpen) return;
        ConnectProvider(ReferenceEquals(sender, CodexEnabled) ? "codex" : "claude");
    }

    private void ConnectProvider(string provider)
    {
        if (_demo || _providerSetupOpen) return;
        _providerSetupOpen = true;
        try
        {
            if (provider == "claude")
            {
                var folder = Path.Combine(AppContext.BaseDirectory, "bridge");
                if (!Directory.Exists(folder)) folder = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,
                    "../../../../UsageNotch.ClaudeBridge/bin/Debug/net10.0"));
                _bridge.Install(folder);
                ClaudeEnabled.IsChecked = true;
            }
            else CodexEnabled.IsChecked = true;
            var setup = new ProviderSetupPanel(provider);
            setup.Completed += () => CloseDetail();
            ShowDetail(setup, () =>
            {
                setup.Stop(); _providerSetupOpen = false;
                var message = setup.Connected ? "Connected. Save changes to enable usage in Peak." :
                    setup.Status?.Message ?? "Setup canceled. Choose Connect to try again.";
                if (provider == "claude") BridgeStatus.Text = message;
                else CodexConnectionStatus.Text = message;
            });
        }
        catch
        {
            _providerSetupOpen = false;
            if (provider == "claude") BridgeStatus.Text = "Could not prepare the Claude bridge. Check that the complete Peak package and Claude settings are writable, then reconnect.";
            else CodexConnectionStatus.Text = "Could not open provider setup. Use the setup guide, then reconnect.";
        }

    }
    private void OnDisconnectClaude(object sender, RoutedEventArgs e)
    {
        try
        {
            var restored = _bridge.Uninstall();
            BridgeStatus.Text = restored ? "Disconnected; your previous status line was restored." : "Disconnected. Your current status line was preserved.";
            ClaudeEnabled.IsChecked = false;
        }
        catch { BridgeStatus.Text = "Could not disconnect. Check that the Claude settings file is writable."; }
    }
    private void OnSave(object sender, RoutedEventArgs e)
    {
        if (!int.TryParse(RefreshInterval.Text, out var refresh) || refresh is < 30 or > 600)
        {
            NavSystem.IsChecked = true;
            ValidationMessage.Text = "Refresh interval must be between 30 and 600 seconds.";
            RefreshInterval.Focus(); return;
        }
        if (!int.TryParse(WarningThreshold.Text, out var warning) || warning is < 1 or > 98 ||
            !int.TryParse(CriticalThreshold.Text, out var critical) || critical <= warning || critical > 100)
        {
            NavAlerts.IsChecked = true;
            ValidationMessage.Text = "Critical must be above warning, up to 100%.";
            WarningThreshold.Focus(); return;
        }
        Result = (_original with
        {
            CodexEnabled = CodexEnabled.IsChecked == true, ClaudeEnabled = ClaudeEnabled.IsChecked == true,
            ProviderConsentVersion = 1,
            CodexTasksEnabled = CodexTasksEnabled.IsChecked == true, TaskNotificationsEnabled = TaskNotificationsEnabled.IsChecked == true,
            RefreshIntervalSeconds = refresh, WarningThreshold = warning, CriticalThreshold = critical,
            NotificationsEnabled = NotificationsEnabled.IsChecked == true,
            ResetNotificationsEnabled = ResetNotificationsEnabled.IsChecked == true,
            LaunchOnStartup = LaunchOnStartup.IsChecked == true, ExpandOnHover = ExpandOnHover.IsChecked == true,
            PresenceMode = Choice(PresenceChoices, "Always"),
            DailySections = _dailyPicker.VisibleSections,
            IconSoundsEnabled = IconSounds.IsChecked == true,
            DailyNotificationsEnabled = DailyNotifications.IsChecked == true,
            NotchStyle = Choice(NotchStyleChoices, "DynamicIsland"),
            FullscreenMode = Choice(FullscreenChoices, "Hidden"),
            AttentionMode = Choice(AttentionChoices, "UntilCleared"),
            AttentionDurationSeconds = (int)Math.Round(AttentionDuration.Value),
            PointerOpacityPercent = (int)Math.Round(PointerOpacity.Value),
            FadeSpeed = Choice(FadeChoices, "Quick"),
            RecoveryShortcut = RecoveryShortcut.SelectedIndex switch { 1 => "CtrlAltP", 2 => "CtrlShiftSpace", _ => "CtrlAltU" },
            HideFromCapture = HideFromCapture.IsChecked == true,
            Theme = Theme.SelectedItem?.ToString() ?? "System", MonitorDeviceName = Monitor.SelectedItem?.ToString() ?? "Primary",
            CustomColor = _customColor,
            TopOffset = (int)Math.Round(TopOffset.Value)
        }).Normalize();
        SaveRequested?.Invoke(this, EventArgs.Empty);
    }
    private void OnCancel(object sender, RoutedEventArgs e) => CloseRequested?.Invoke(this, EventArgs.Empty);

    private void OnPolicy(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: string file }) return;
        string text;
        try
        {
            var resource = Application.GetResourceStream(new Uri("pack://application:,,,/Peak;component/Policies/" + file));
            using var reader = new StreamReader(resource!.Stream); text = reader.ReadToEnd();
        }
        catch { text = "This document is unavailable. Visit the website for policies and support."; }
        ShowDetail(new TextBox { Text = text, IsReadOnly = true, TextWrapping = TextWrapping.Wrap,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto, FontSize = 14 });
    }
    private void OnOpenData(object sender, RoutedEventArgs e)
    {
        try { Process.Start(new ProcessStartInfo(new SettingsStore().DataDirectory) { UseShellExecute = true }); }
        catch { ValidationMessage.Text = "Could not open Peak's data folder."; }
    }
    private void OnClearData(object sender, RoutedEventArgs e)
    {
        if (_demo) return;
        Confirm("Close or restart Codex and Claude sessions first. Remove provider connections and local observations, including demo data? Appearance preferences and restoration backups stay. Unsaved changes will be discarded.",
            () => { ClearDataRequested = true; CloseRequested?.Invoke(this, EventArgs.Empty); });
    }
    private void OnDisconnectAll(object sender, RoutedEventArgs e)
    {
        if (_demo) return;
        Confirm("Remove Codex hooks and restore Claude's previous status line when unchanged? Unrelated settings stay. Restart existing CLI sessions afterward. Unsaved changes will be discarded.",
            () => { DisconnectRequested = true; CloseRequested?.Invoke(this, EventArgs.Empty); });
    }
    private void OnWebsite(object sender, RoutedEventArgs e) => OpenLink(_publishing.WebsiteUrl);
    private void OnDownloads(object sender, RoutedEventArgs e) => OpenLink(PeakDataPaths.IsStoreBuild
        ? _publishing.WebsiteUrl.TrimEnd('/') + "/download/#setup" : _publishing.ReleasesUrl);
    private void OnProviderSetup(object sender, RoutedEventArgs e) => OpenLink(_publishing.WebsiteUrl.TrimEnd('/') + "/download/#setup");
    private void OpenLink(string url)
    {
        if (!PublishingConfiguration.IsHttpsUrl(url)) return;
        try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); }
        catch { ValidationMessage.Text = "Could not open your browser. Visit " + url; }
    }
    private void OnSupport(object sender, RoutedEventArgs e)
    {
        if (!PublishingConfiguration.IsSupportEmail(_publishing.SupportEmail)) return;
        try { Process.Start(new ProcessStartInfo("mailto:" + _publishing.SupportEmail) { UseShellExecute = true }); }
        catch { ValidationMessage.Text = "Contact " + _publishing.SupportEmail + " for support."; }
    }
    private void OnLeaveDemo(object sender, RoutedEventArgs e)
    { RestartRequested = true; CloseRequested?.Invoke(this, EventArgs.Empty); }
    private void OnEnterDemo(object sender, RoutedEventArgs e)
    { DemoRequested = true; CloseRequested?.Invoke(this, EventArgs.Empty); }
}
