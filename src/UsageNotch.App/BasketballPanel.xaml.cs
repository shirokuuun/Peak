using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using UsageNotch.Core;

namespace UsageNotch.App;

public partial class BasketballPanel : UserControl
{
    private TimeSpan? _lastFrame;
    private bool _rendering;
    private ShotPhase? _shownPhase;
    private BasketballGame Game => Scene.Game;

    public BasketballPanel()
    {
        InitializeComponent();
        IsVisibleChanged += (_, _) => UpdatePlayback();
        IsKeyboardFocusWithinChanged += (_, _) => UpdatePlayback();
        Unloaded += (_, _) => StopFrames();
    }

    private void OnCourtClick(object sender, MouseButtonEventArgs e)
    {
        Window.GetWindow(this)?.Activate();
        Focus();
        e.Handled = true;
    }

    private void OnGameKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Space) return;
        e.Handled = true;
        if (e.IsRepeat) return;
        Game.Press();
        UpdatePlayback();
    }

    private void OnGameKeyUp(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Space) return;
        e.Handled = true;
        Game.Release();
        UpdatePlayback();
    }

    private void UpdatePlayback()
    {
        if (!IsVisible || !IsKeyboardFocusWithin) Game.CancelCharge();
        Refresh();
        if (!IsVisible || !IsKeyboardFocusWithin || Game.Phase is ShotPhase.Title or ShotPhase.Ready)
        {
            StopFrames();
            return;
        }
        if (_rendering) return;
        _rendering = true;
        CompositionTarget.Rendering += OnFrame;
    }

    private void StopFrames()
    {
        if (_rendering) CompositionTarget.Rendering -= OnFrame;
        _rendering = false;
        _lastFrame = null;
    }

    private void OnFrame(object? sender, EventArgs args)
    {
        var now = ((RenderingEventArgs)args).RenderingTime;
        if (_lastFrame is { } last) Game.Advance((now - last).TotalSeconds);
        _lastFrame = now;
        Refresh();
        if (Game.Phase == ShotPhase.Ready) StopFrames();
    }

    private void Refresh()
    {
        Scene.InvalidateVisual();
        Power.Width = Game.Phase == ShotPhase.Charging ? Game.Charge * 70 : 0;
        if (_shownPhase == Game.Phase) return;
        _shownPhase = Game.Phase;
        StartPrompt.Visibility = Game.Phase == ShotPhase.Title ? Visibility.Visible : Visibility.Collapsed;
        Controls.Visibility = Game.Phase == ShotPhase.Title ? Visibility.Hidden : Visibility.Visible;
        SpaceKey.Visibility = Game.Phase is ShotPhase.Flight or ShotPhase.Celebrating ? Visibility.Collapsed : Visibility.Visible;
        PowerTrack.Visibility = Game.Phase is ShotPhase.Ready or ShotPhase.Charging ? Visibility.Visible : Visibility.Collapsed;
        Score.Text = $"{Game.Baskets} / {Game.Shots}";
        Hint.Text = Game.Phase switch
        {
            ShotPhase.Title => "",
            ShotPhase.Ready => "Hold to aim · release to shoot",
            ShotPhase.Charging => "Release to shoot",
            ShotPhase.Celebrating => "Basket!",
            _ => "Shot in flight"
        };
    }
}
