using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using UsageNotch.Windows;
using UsageNotch.Core;

namespace UsageNotch.App;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;
    private readonly SectionSounds _sectionSounds = new();
    private readonly WindowPlatformService _platform = new();
    private readonly NotchPointerState _pointerState = new();
    private Rect _steppedAsideBounds;
    private readonly DispatcherTimer _collapse = new() { Interval = TimeSpan.FromMilliseconds(350) };
    private readonly DispatcherTimer _hover = new() { Interval = TimeSpan.FromMilliseconds(650) };
    private readonly DispatcherTimer _presence = new() { Interval = TimeSpan.FromMilliseconds(150) };
    private bool _expanded, _pinned, _manualHidden, _recovery, _foregroundFullscreen, _pointerWasOver;
    private DateTimeOffset _lastPointerAt = DateTimeOffset.MinValue;
    private double _targetOpacity = 1;
    private bool _presentationVisible = true;
    private int _detailsTransition;
    public bool CaptureExclusionApplied { get; private set; }
    public bool RecoveryShortcutAvailable => _platform.HotkeyAvailable;
    private double _targetHeight = 42;
    private double _targetWidth = 360;
    private double _dailyBodyWidth;
    private double _dailyViewportHeight;
    private DailySection[] _arrangedSections = [];
    private DailySection? _selectedSection;

    private DailySection[] _navigationSections = [];
    private int _dailyDialogs;
    private DateTimeOffset _revealUntil;
    private DateTimeOffset _reminderUntil;
    private bool _stopping;
    public event EventHandler? ExitRequested;
    public event EventHandler? DailySettingsRequested;

    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = _viewModel = viewModel;
        DailyDashboard.Attach(viewModel);
        UpdateDailyStorageStatus(viewModel.Daily.StorageError);
        RefreshModeHeader();
        Surface.ShapeChanged += (_, _) => UpdateSurfaceBounds();
        ResizeIsland(false);
        ThemeService.Changed += OnThemeChanged;
        _collapse.Tick += (_, _) =>
        {
            _collapse.Stop();
            if (!KeepExpanded && !_platform.IsPointerOver()) SetExpanded(false);
        };
        _hover.Tick += (_, _) =>
        {
            _hover.Stop();
            CheckForeground();
            var pointer = _platform.IsPointerOver();
            var presentation = EvaluatePresentation(DateTimeOffset.UtcNow, pointer);
            if (_viewModel.Settings.ExpandOnHover && pointer && presentation.Visible && !presentation.ClickThrough) SetExpanded(true);
        };
        _presence.Tick += (_, _) => CheckPresentation();
        viewModel.SettingsChanged += (_, _) => ApplySettings();
        viewModel.ContentChanged += (_, _) => ResizeIsland();
        viewModel.ModeChanged += (_, _) => RefreshModeHeader();
        viewModel.Daily.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(DailyViewModel.StorageError)) UpdateDailyStorageStatus(viewModel.Daily.StorageError);
            RefreshDailyHeader();
        };
        SizeChanged += (_, _) => Reposition();
        Deactivated += (_, _) =>
        {
            _pinned = false;
            if (!KeepExpanded && !_platform.IsPointerOver()) _collapse.Start();
        };
        Closing += (_, e) =>
        {
            if (_stopping) return;
            e.Cancel = true;
            ExitRequested?.Invoke(this, EventArgs.Empty);
        };
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        _platform.Attach(this);
        _platform.HotkeyPressed += (_, _) => Recover();
        _platform.DisplayChanged += (_, _) => { ResizeIsland(false); Reposition(); };
        ApplySettings();
        _presence.Start();
    }

    public void ToggleVisibility()
    {
        if (_manualHidden || !IsVisible) Recover();
        else { _manualHidden = true; Hide(); }
    }

    public void Recover()
    {
        _pointerState.Reset();
        _manualHidden = false;
        _presentationVisible = true;
        _recovery = _pinned = true;
        _revealUntil = DateTimeOffset.UtcNow.AddSeconds(3);
        BeginAnimation(OpacityProperty, null); Opacity = _targetOpacity = 1;
        Show();
        _platform.SetClickThrough(false);
        SetExpanded(true);
        Activate();
    }

    public void ApplySettings()
    {
        ThemeService.Apply(_viewModel.Settings);
        _sectionSounds.SetEnabled(_viewModel.Settings.IconSoundsEnabled);
        _recovery = false;
        _platform.SetRecoveryShortcut(_viewModel.Settings.RecoveryShortcut);
        CaptureExclusionApplied = _platform.SetCaptureExclusion(_viewModel.Settings.HideFromCapture);
        // Tray recovery remains available even when another app owns Ctrl+Alt+U.
        _platform.SetClickThrough(_viewModel.Settings.ClickThrough);
        RefreshDailyHeader();
        ResizeIsland();
        Reposition();
        CheckPresentation();
    }
    private void Reposition() => _platform.PositionAtTopCenter(_viewModel.Settings.TopOffset,
        _viewModel.Settings.MonitorDeviceName, _viewModel.Settings.NotchStyle == "FixedNotch");
    private void OnThemeChanged(object? sender, EventArgs e)
    {
        _viewModel.RefreshPresentation();
        _viewModel.RefreshThemeIndicators();
    }
    private void CheckForeground()
    {
        _foregroundFullscreen = _platform.IsForegroundFullscreenOnSelectedMonitor(_viewModel.Settings.MonitorDeviceName);
        if (_foregroundFullscreen && !IsActive && _viewModel.Settings.EffectiveFullscreenMode != "Visible")
            _pinned = _recovery = false;
    }
    private void CheckPresentation()
    {
        if (!IsLoaded || _viewModel.IsSuspended) return;
        CheckForeground();
        var now = DateTimeOffset.UtcNow;
        var pointer = _platform.IsPointerOver();
        if (_pinned && (pointer || now >= _revealUntil)) _pinned = false;
        ReminderBanner.Visibility = !_expanded && now < _reminderUntil ? Visibility.Visible : Visibility.Collapsed;
        if (_pointerState.IsSteppedAside)
        {
            // Keep sensing the entire dismissed panel, even after its shape collapses.
            var nearby = _steppedAsideBounds;
            nearby.Union(Surface.SurfaceBounds);
            nearby.Inflate(12, 12);
            _pointerState.Update(_platform.IsPointerOver(nearby), now);
        }
        if (pointer) _lastPointerAt = now;
        var settings = _viewModel.Settings;
        var presentation = EvaluatePresentation(now, pointer);
        // Keep hover details long enough to move out cleanly; fading itself never waits for this grace period.
        if (!presentation.Visible && _expanded && !_manualHidden &&
            (!_foregroundFullscreen || settings.EffectiveFullscreenMode == "Visible") && now - _lastPointerAt < TimeSpan.FromMilliseconds(350))
            presentation = presentation with { Visible = true };
        _presentationVisible = presentation.Visible;
        if (!presentation.Visible)
        {
            _hover.Stop();
            if (_expanded && !_pinned) SetExpanded(false);
        }
        else if (!IsVisible)
        {
            BeginAnimation(OpacityProperty, null); Opacity = _targetOpacity = 0;
            Show(); Reposition();
        }
        _platform.SetClickThrough(!presentation.Visible || presentation.ClickThrough);
        var targetOpacity = presentation.Visible ? presentation.Opacity : 0;
        if (Math.Abs(_targetOpacity - targetOpacity) > .001)
        {
            _targetOpacity = targetOpacity;
            var milliseconds = !SystemParameters.ClientAreaAnimation ? 0 : !presentation.Visible ? 140 :
                settings.FadeSpeed switch { "Instant" => 0, "Soft" => 300, _ => 160 };
            var fade = new DoubleAnimation(Opacity, targetOpacity, TimeSpan.FromMilliseconds(milliseconds))
                { EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut } };
            fade.Completed += (_, _) => { if (!_presentationVisible && _targetOpacity == 0 && IsVisible) Hide(); };
            BeginAnimation(OpacityProperty, fade, HandoffBehavior.SnapshotAndReplace);
        }
        else if (!presentation.Visible && Opacity < .001 && IsVisible) Hide();
        if (pointer && presentation.Visible && !presentation.ClickThrough && settings.ExpandOnHover &&
            !_pointerWasOver && !_expanded && !_pinned && !_hover.IsEnabled) _hover.Start();
        if (pointer && !presentation.ClickThrough) _collapse.Stop();
        if (!pointer)
        {
            _hover.Stop();
            if (_expanded && !KeepExpanded && !_collapse.IsEnabled) _collapse.Start();
        }
        _pointerWasOver = pointer && presentation.Visible && !presentation.ClickThrough;
    }
    private void OnMouseEnter(object sender, MouseEventArgs e)
    {
        _collapse.Stop();
        var presentation = EvaluatePresentation(DateTimeOffset.UtcNow, true);
        if (!_expanded && _viewModel.Settings.ExpandOnHover && presentation.Visible && !presentation.ClickThrough) _hover.Start();
    }
    private void OnMouseLeave(object sender, MouseEventArgs e)
    { _hover.Stop(); if (!KeepExpanded) _collapse.Start(); }
    private void OnHeaderClick(object sender, MouseButtonEventArgs e)
    {
        _steppedAsideBounds = Surface.SurfaceBounds;
        _pointerState.StepAside();
        _pinned = _recovery = false;
        SetExpanded(false);
        CheckPresentation();
        e.Handled = true;
    }
    private void OnCollapse(object sender, RoutedEventArgs e) { _pinned = false; SetExpanded(false); }
    private void OnKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Escape) return;
        if (SettingsVisible && SettingsHost.Content is SettingsPanel { HasDetail: true } panel) panel.CloseDetail();
        else { _pinned = false; SetExpanded(false); }
        e.Handled = true;
    }

    private void SetExpanded(bool expanded)
    {
        _hover.Stop(); _collapse.Stop();
        if (_expanded == expanded) return;
        _expanded = expanded;
        if (expanded) ReminderBanner.Visibility = Visibility.Collapsed;
        _viewModel.SetExpanded(expanded);
        RefreshModeHeader();
        var transition = ++_detailsTransition;
        ExpandedContent.IsHitTestVisible = false;
        if (expanded) { ExpandedContent.Visibility = Visibility.Visible; UsageScroll.ScrollToTop(); }
        ResizeIsland();
        if (!SystemParameters.ClientAreaAnimation)
        {
            ExpandedContent.BeginAnimation(OpacityProperty, null); ExpandedContent.Opacity = expanded ? 1 : 0;
            ExpandedContent.Visibility = expanded ? Visibility.Visible : Visibility.Collapsed;
            ExpandedContent.IsHitTestVisible = expanded;
        }
        else
        {
            var opacity = new DoubleAnimationUsingKeyFrames();
            opacity.KeyFrames.Add(new LinearDoubleKeyFrame(ExpandedContent.Opacity, KeyTime.FromTimeSpan(TimeSpan.Zero)));
            if (expanded) opacity.KeyFrames.Add(new LinearDoubleKeyFrame(ExpandedContent.Opacity, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(80))));
            opacity.KeyFrames.Add(new LinearDoubleKeyFrame(expanded ? 1 : 0,
                KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(expanded ? 340 : 140))));
            opacity.Completed += (_, _) =>
            {
                if (transition != _detailsTransition) return;
                ExpandedContent.IsHitTestVisible = _expanded;
                if (!_expanded) ExpandedContent.Visibility = Visibility.Collapsed;
            };
            ExpandedContent.BeginAnimation(OpacityProperty, opacity, HandoffBehavior.SnapshotAndReplace);
        }
        if (!expanded && _recovery) { _recovery = false; _platform.SetClickThrough(_viewModel.Settings.ClickThrough); }
    }

    private double ExpandedHeight() => _viewModel.IsTaskView ?
        Math.Clamp(140 + _viewModel.Tasks.Count * 140, 300, 520) :
        Math.Clamp(92 + _viewModel.Providers.Sum(p => 86 + p.Windows.Count * 70 +
            (p.NoticeText.Length > 0 ? 22 + Math.Max(0, (int)Math.Ceiling(p.NoticeText.Length / 68.0) - 1) * 14 : 0)), 260, 520);

    private void ResizeIsland(bool animate = true)
    {
        var settings = _viewModel.Settings;
        var attached = settings.NotchStyle == "FixedNotch";
        var viewport = _platform.AvailableSize(settings.MonitorDeviceName, attached, settings.TopOffset);
        var available = Math.Clamp(viewport.Width, 1, NotchSurface.ContentWidth);
        var enabled = settings.DailySections;
        if (_selectedSection is null || !enabled.Contains(_selectedSection.Value))
            _selectedSection = enabled.Length > 0 ? enabled[0] : null;
        UpdateSectionButtons(enabled);
        DailySection[] visible = _selectedSection is { } selected ? [selected] : [];
        var cardHeight = _selectedSection == DailySection.Basketball
            ? Math.Max(218, (available - 36) * BasketballGame.Height / BasketballGame.Width + 57)
            : 218;
        var needed = DailyLayout.HeaderHeight + 2 * DailyLayout.Inset + cardHeight;
        var dailyLayout = new DailyLayout(available, 1, cardHeight, Math.Min(viewport.Height, needed), needed > viewport.Height);
        var settingsWidth = Math.Min(viewport.Width, 720);
        Width = SettingsVisible ? settingsWidth : available;
        Height = Math.Min(viewport.Height, Math.Max(NotchSurface.HostHeight, dailyLayout.Height));
        var width = _viewModel.IsDaily ? (_expanded ? dailyLayout.Width : Math.Min(360, available)) :
            Math.Min(_viewModel.IslandWidth, available);
        var fullHeight = _viewModel.IsDaily ? dailyLayout.Height :
            Math.Min(Height, ExpandedHeight() + _viewModel.IslandHeaderHeight - 42);
        SurfaceLayout.Width = _viewModel.IsDaily ? dailyLayout.Width : Math.Min(NotchSurface.ContentWidth, available);
        if (SettingsVisible)
        {
            if (_expanded) width = settingsWidth;
            fullHeight = Math.Min(Height, 480);
            SurfaceLayout.Width = settingsWidth;
        }
        SurfaceLayout.Height = fullHeight;
        if (dailyLayout.Width != _dailyBodyWidth || dailyLayout.Height != _dailyViewportHeight ||
            !_arrangedSections.SequenceEqual(visible))
        {
            DailyDashboard.SetMusicFocus(_selectedSection == DailySection.Music, dailyLayout.Width);
            DailyDashboard.ArrangeSections(visible, dailyLayout);
            _dailyBodyWidth = dailyLayout.Width;
            _dailyViewportHeight = dailyLayout.Height;
            _arrangedSections = visible;
        }
        Surface.AttachedToTop = attached;
        var height = _expanded ? fullHeight : _viewModel.IslandHeaderHeight;
        var duration = SystemParameters.ClientAreaAnimation && animate ? 360 : 0;
        if (Math.Abs(_targetWidth - width) >= 1)
        {
            _targetWidth = width;
            AnimateSurface(NotchSurface.SurfaceWidthProperty, width, duration);
        }
        if (Math.Abs(_targetHeight - height) >= 1)
        {
            _targetHeight = height;
            AnimateSurface(NotchSurface.SurfaceHeightProperty, height, duration);
        }
        UpdateSurfaceBounds();
    }

    private void UpdateSurfaceBounds()
    {
        if (CompactHeader is null || ActivityHeader is null || DailyHeader is null || ModeHeader is null) return;
        CompactHeader.Width = DailyHeader.Width = ModeHeader.Width = Math.Max(0, Surface.SurfaceWidth - 36);
        ActivityHeader.Width = Math.Max(0, Surface.SurfaceWidth - 48);
        _platform.SetInteractionBounds(Surface.SurfaceBounds, Surface.Clip);
    }

    private bool SettingsVisible => SettingsHost.Visibility == Visibility.Visible;
    private bool KeepExpanded => _pinned || _dailyDialogs > 0 ||
        (SettingsVisible && SettingsHost.Content is SettingsPanel { HasOpenPopup: true });

    internal void ShowSettings(SettingsPanel panel)
    {
        SettingsHost.Content = panel;
        SettingsHost.Visibility = Visibility.Visible;
        RegularContent.Visibility = Visibility.Collapsed;
        ResizeIsland(); Recover();
    }

    internal void HideSettings(bool discard = false)
    {
        if (discard) SettingsHost.Content = null;
        SettingsHost.Visibility = Visibility.Collapsed;
        RegularContent.Visibility = Visibility.Visible;
        ResizeIsland();
    }


    private NotchPresentation EvaluatePresentation(DateTimeOffset now, bool pointer) => NotchPresence.Evaluate(
        _viewModel.Settings, _viewModel.IslandActivity, now, pointer, _foregroundFullscreen,
        KeepExpanded, _manualHidden, _pointerState.IsSteppedAside,
        _viewModel.IsDaily && DailyDashboard.HasActivity, now < _reminderUntil || (_viewModel.IsDaily && _viewModel.Daily.UnreadWork > 0));

    private void RefreshModeHeader()
    {
        ModeHeader.Visibility = _expanded ? Visibility.Visible : Visibility.Collapsed;
        CompactHeader.Visibility = !_expanded && !_viewModel.IsDaily ? Visibility.Visible : Visibility.Collapsed;
        DailyHeader.Visibility = !_expanded && _viewModel.IsDaily ? Visibility.Visible : Visibility.Collapsed;
        RefreshDailyHeader();
    }

    private void RefreshDailyHeader()
    {
        DailySummary.Text = _expanded ? "" : DailyDashboard.CompactSummary;
        var playing = !_expanded && _viewModel.IsDaily && _viewModel.Settings.DailySections.Contains(DailySection.Music) &&
                      _viewModel.Daily.Track?.Playing == true;
        CompactCover.Visibility = PlaybackBars.Visibility = playing ? Visibility.Visible : Visibility.Collapsed;
        var artwork = playing ? _viewModel.Daily.Track?.Artwork : null;
        if (!ReferenceEquals((CompactArtwork.Background as ImageBrush)?.ImageSource, artwork))
            CompactArtwork.Background = artwork is null ? null : new ImageBrush(artwork) { Stretch = Stretch.UniformToFill };
        CompactCoverFallback.Visibility = artwork is null ? Visibility.Visible : Visibility.Collapsed;
        AutomationProperties.SetName(CompactCover, _viewModel.Daily.Track?.Title ?? "");
        DailyIdleIcon.Symbol = _selectedSection is { } section ? DailySectionPicker.SectionIcon(section) : "options";
        DailyIdleIcon.Visibility = !_expanded && !playing && DailySummary.Text.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    private void OnPlaybackBarsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        var bars = (StackPanel)sender;
        for (var i = 0; i < bars.Children.Count; i++)
        {
            var bar = bars.Children[i];
            if (bar.RenderTransform is not ScaleTransform scale)
                bar.RenderTransform = scale = new ScaleTransform();
            var pulse = bars.IsVisible && SystemParameters.ClientAreaAnimation
                ? new DoubleAnimation(.38, 1, TimeSpan.FromMilliseconds(240 + 65 * i))
                    { AutoReverse = true, RepeatBehavior = RepeatBehavior.Forever }
                : null;
            scale.BeginAnimation(ScaleTransform.ScaleYProperty, pulse);
        }
    }

    private void UpdateDailyStorageStatus(string message) => DailyStorageStatus.ToolTip = DailyStorageStatus.Text = message;

    private async void OnWorkMode(object sender, RoutedEventArgs e)
    {
        _sectionSounds.Play(WorkIcon.Symbol);
        await OpenModeAsync(PeakMode.Work, reveal: false, tasks: false);
    }

    private void OnSectionNavWheel(object sender, MouseWheelEventArgs e)
    {
        if (SectionNav.ScrollableWidth <= 0) return;
        SectionNav.ScrollToHorizontalOffset(SectionNav.HorizontalOffset - Math.Sign(e.Delta) * 45);
        e.Handled = true;
    }

    private void UpdateSectionButtons(DailySection[] enabled)
    {
        if (!_navigationSections.SequenceEqual(enabled))
        {
            SectionButtons.Children.Clear();
            foreach (var section in enabled)
            {
                var button = new Button { Content = new JiggIcon { Symbol = DailySectionPicker.SectionIcon(section) }, Tag = section,
                    ToolTip = section.ToString(), Style = (Style)FindResource("SectionButton") };
                AutomationProperties.SetName(button, section.ToString());
                button.Click += OnDailySection;
                SectionButtons.Children.Add(button);
            }
            _navigationSections = enabled;
        }
        foreach (Button button in SectionButtons.Children)
            MarkSection(button, !SettingsVisible && _viewModel.IsDaily && (DailySection)button.Tag == _selectedSection);
        WorkIcon.Solid = !SettingsVisible && !_viewModel.IsDaily;
        MarkSection(WorkModeButton, !SettingsVisible && !_viewModel.IsDaily);
        SettingsButton.SetResourceReference(Control.BackgroundProperty, SettingsVisible ? "TrackBrush" : "PanelBrush");
        AutomationProperties.SetHelpText(SettingsButton, SettingsVisible ? "Settings open" : "Open settings in the notch");
        RefreshDailyHeader();
    }

    private static void MarkSection(Button button, bool selected)
    {
        button.SetResourceReference(Control.BackgroundProperty, selected ? "TrackBrush" : "SurfaceBrush");
        button.SetResourceReference(Control.ForegroundProperty, selected ? "TextBrush" : "MutedBrush");
        if (button.Content is JiggIcon icon) icon.Solid = selected;
        AutomationProperties.SetHelpText(button, selected ? "Current section" : "Open section");
    }

    private async void OnDailySection(object sender, RoutedEventArgs e)
    {
        var button = (Button)sender;
        var section = (DailySection)button.Tag;
        _sectionSounds.Play(DailySectionPicker.SectionIcon(section));
        await OpenModeAsync(PeakMode.Daily, reveal: false);
        if (!_viewModel.IsDaily) return;
        _selectedSection = section;
        ResizeIsland();
        button.BringIntoView();
        if (section == DailySection.Basketball)
        {
            ActivateForDailyInput();
            DailyDashboard.Basketball.Focus();
        }
        if (section == DailySection.Music && _viewModel.Daily.Track is { Playing: false, CanToggle: true })
            await _viewModel.Daily.ControlMediaAsync(PlaybackAction.Play);
    }
    private async void OnWorkBadge(object sender, RoutedEventArgs e) =>
        await OpenModeAsync(PeakMode.Work, reveal: true, tasks: _viewModel.Daily.LatestWorkIsTask || _viewModel.AttentionCount > 0);

    private readonly SemaphoreSlim _modeChange = new(1, 1);

    internal async Task OpenModeAsync(PeakMode mode, bool reveal, bool? tasks = null, DailySection? section = null, Guid? id = null)
    {
        await _modeChange.WaitAsync();
        try
        {
            if (_stopping || (_viewModel.Settings.Mode != mode && !await _viewModel.SetModeAsync(mode))) return;
            HideSettings();
            if (tasks.HasValue) _viewModel.SelectTasks(tasks.Value);
            if (reveal) Recover();
        }
        finally { _modeChange.Release(); }
        if (section is { } dailySection)
        {
            if (_viewModel.Settings.DailySections.Contains(dailySection)) _selectedSection = dailySection;
            ResizeIsland();
            await Dispatcher.InvokeAsync(() => DailyDashboard.Reveal(dailySection, id), System.Windows.Threading.DispatcherPriority.Loaded);
        }
    }

    internal void ActivateForDailyInput() => Activate();

    internal void ShowReminder(string message)
    {
        _reminderUntil = DateTimeOffset.UtcNow.AddSeconds(12);
        ReminderText.Text = message;
        CheckPresentation();
    }

    internal void ShowDailyDialog(Window dialog)
    {
        _dailyDialogs++;
        try { dialog.ShowDialog(); }
        finally
        {
            _dailyDialogs--;
            if (!KeepExpanded && !_platform.IsPointerOver()) _collapse.Start();
        }
    }

    private void OnCustomizeDaily(object sender, RoutedEventArgs e) => DailySettingsRequested?.Invoke(this, EventArgs.Empty);

    private void AnimateSurface(DependencyProperty property, double target, int milliseconds)
    {
        var from = (double)Surface.GetValue(property);
        Surface.BeginAnimation(property, null);
        Surface.SetValue(property, target);
        if (milliseconds == 0) return;
        var animation = new DoubleAnimationUsingKeyFrames { FillBehavior = FillBehavior.Stop };
        animation.KeyFrames.Add(new LinearDoubleKeyFrame(from, KeyTime.FromTimeSpan(TimeSpan.Zero)));
        animation.KeyFrames.Add(new SplineDoubleKeyFrame(target, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(milliseconds)),
            new KeySpline(.16, 1, .3, 1)));
        Surface.BeginAnimation(property, animation, HandoffBehavior.SnapshotAndReplace);
    }

    public void Stop()
    {
        _stopping = true;
        ThemeService.Changed -= OnThemeChanged;
        _hover.Stop(); _collapse.Stop(); _presence.Stop();
        _sectionSounds.Dispose();
        _platform.Dispose();
    }
}
