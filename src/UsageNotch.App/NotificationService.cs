using CommunityToolkit.WinUI.Notifications;
using System.IO;
using System.Media;

namespace UsageNotch.App;

internal sealed class NotificationService
{
    private SoundPlayer? _timerChime;

    private SoundPlayer? _dateChime;

    public void PlayTimerChime() => PlayChime(ref _timerChime, "Peak.TimerChime.wav");
    public void PlayDateChime() => PlayChime(ref _dateChime, "Peak.DateChime.wav");

    private static void PlayChime(ref SoundPlayer? player, string resource)
    {
        try
        {
            player ??= new SoundPlayer(typeof(NotificationService).Assembly.GetManifestResourceStream(resource)
                ?? throw new FileNotFoundException(resource));
            player.Play();
        }
        catch (Exception error) when (error is IOException or InvalidOperationException or TimeoutException)
        {
            SystemSounds.Exclamation.Play();
        }
    }

    public void Show(string message, string action = "show", Guid? id = null)
    {
        try
        {
            var toast = new ToastContentBuilder().AddText("Peak").AddText(message).AddArgument("action", action);
            if (action is "timer" or "dates") toast.AddAudio(new ToastAudio { Silent = true });
            if (id is { } reminder) toast.AddArgument("reminder", reminder.ToString("D"));
            toast.Show(notification => { notification.ExpirationTime = DateTimeOffset.Now.AddHours(1); });
        }
        catch { /* Notifications are optional; never terminate the overlay when Windows suppresses them. */ }
    }
}
