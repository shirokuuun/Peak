using CommunityToolkit.WinUI.Notifications;
using System.IO;
using System.Media;

namespace UsageNotch.App;

internal sealed class NotificationService
{
    private SoundPlayer? _timerChime;

    public void RingTimer()
    {
        try
        {
            _timerChime ??= new SoundPlayer(typeof(NotificationService).Assembly.GetManifestResourceStream("Peak.TimerChime.wav")
                ?? throw new FileNotFoundException("Timer chime"));
            _timerChime.Play();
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
            if (action == "timer") toast.AddAudio(new ToastAudio { Silent = true });
            if (id is { } reminder) toast.AddArgument("reminder", reminder.ToString("D"));
            toast.Show(notification => { notification.ExpirationTime = DateTimeOffset.Now.AddHours(1); });
        }
        catch { /* Notifications are optional; never terminate the overlay when Windows suppresses them. */ }
    }
}
