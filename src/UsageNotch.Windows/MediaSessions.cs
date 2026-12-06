using System.IO;
using System.Windows.Media.Imaging;
using Windows.Media.Control;
using Windows.Storage.Streams;
using Session = Windows.Media.Control.GlobalSystemMediaTransportControlsSession;
using PlaybackStatus = Windows.Media.Control.GlobalSystemMediaTransportControlsSessionPlaybackStatus;

namespace UsageNotch.Windows;

public enum PlaybackAction { Toggle, Previous, Next, Seek, Play }

public sealed record MediaPlayer(Session Session, string Name)
{
    public override string ToString() => Name;
}

public sealed record NowPlaying(string Title, string Artist, BitmapSource? Artwork, bool Playing,
    bool CanToggle, bool CanPrevious, bool CanNext, bool CanSeek, TimeSpan Position, TimeSpan Duration);

public interface IMediaSessions : IDisposable
{
    Task<(IReadOnlyList<MediaPlayer> Players, MediaPlayer? Selected, NowPlaying? Track)> ReadAsync(
        MediaPlayer? preferred, CancellationToken cancellationToken);
    Task<bool> ControlAsync(MediaPlayer player, PlaybackAction action, TimeSpan position, CancellationToken cancellationToken);
}

public sealed class MediaSessions(Func<string, string?> appName) : IMediaSessions
{
    private GlobalSystemMediaTransportControlsSessionManager? _manager;
    private Session? _session;
    private (string Title, string Artist, BitmapSource? Art) _metadata;
    private int _revision;
    private int _readRevision = -1;
    private bool _disposed;

    public async Task<(IReadOnlyList<MediaPlayer> Players, MediaPlayer? Selected, NowPlaying? Track)> ReadAsync(
        MediaPlayer? preferred, CancellationToken cancellationToken)
    {
        if (_disposed) return ([], null, null);
        _manager ??= await GlobalSystemMediaTransportControlsSessionManager.RequestAsync().AsTask(cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        var players = _manager.GetSessions().Select(session =>
        {
            var id = session.SourceAppUserModelId;
            var name = appName(id);
            return new MediaPlayer(session, name ?? System.IO.Path.GetFileNameWithoutExtension(id.Split('!')[0]));
        }).ToArray();
        var systemPlayer = _manager.GetCurrentSession();
        var selected = players.FirstOrDefault(p => Equals(p.Session, preferred?.Session)) ??
            players.FirstOrDefault(p => Equals(p.Session, systemPlayer)) ?? players.FirstOrDefault();
        if (!Equals(selected?.Session, _session))
        {
            if (_session is not null) _session.MediaPropertiesChanged -= OnMetadataChanged;
            _session = selected?.Session;
            if (_session is not null) _session.MediaPropertiesChanged += OnMetadataChanged;
            _metadata = ("", "", null);
            _readRevision = -1;
        }
        if (_session is not { } active) return (players, null, null);
        var revision = Volatile.Read(ref _revision);
        if (_readRevision != revision)
        {
            var metadata = await active.TryGetMediaPropertiesAsync().AsTask(cancellationToken);
            BitmapSource? art = null;
            if (metadata?.Thumbnail is { } thumbnail)
            {
                try
                {
                    using var stream = await thumbnail.OpenReadAsync().AsTask(cancellationToken);
                    if (stream.Size is > 0 and <= 8 * 1024 * 1024)
                    {
                        using var reader = new DataReader(stream.GetInputStreamAt(0));
                        var loaded = await reader.LoadAsync((uint)stream.Size).AsTask(cancellationToken);
                        var bytes = new byte[loaded];
                        reader.ReadBytes(bytes);
                        using var source = new MemoryStream(bytes);
                        var bitmap = new BitmapImage();
                        bitmap.BeginInit();
                        bitmap.DecodePixelWidth = 256;
                        bitmap.CacheOption = BitmapCacheOption.OnLoad;
                        bitmap.StreamSource = source;
                        bitmap.EndInit();
                        bitmap.Freeze();
                        art = bitmap;
                    }
                }
                catch (Exception ex) when (ex is not OperationCanceledException) { }
            }
            _metadata = (metadata?.Title ?? "", metadata?.Artist ?? "", art);
            _readRevision = revision;
        }
        var info = active.GetPlaybackInfo();
        var controls = info.Controls;
        var playing = info.PlaybackStatus == PlaybackStatus.Playing;
        var timeline = active.GetTimelineProperties();
        var duration = timeline.EndTime - timeline.StartTime;
        var position = timeline.Position - timeline.StartTime;
        if (playing && info.PlaybackRate is { } rate && double.IsFinite(rate) && timeline.LastUpdatedTime > DateTimeOffset.MinValue)
            position += TimeSpan.FromSeconds(Math.Max(0, (DateTimeOffset.UtcNow - timeline.LastUpdatedTime).TotalSeconds) *
                Math.Clamp(rate, -16, 16));
        position = TimeSpan.FromTicks(Math.Clamp(position.Ticks, 0, Math.Max(0, duration.Ticks)));
        return (players, selected, new(_metadata.Title, _metadata.Artist, _metadata.Art, playing,
            controls.IsPlayPauseToggleEnabled || (playing ? controls.IsPauseEnabled : controls.IsPlayEnabled),
            controls.IsPreviousEnabled, controls.IsNextEnabled, controls.IsPlaybackPositionEnabled && duration > TimeSpan.Zero,
            position, duration));
    }

    public Task<bool> ControlAsync(MediaPlayer player, PlaybackAction action, TimeSpan position, CancellationToken cancellationToken)
    {
        var session = player.Session;
        return (action switch
        {
            PlaybackAction.Previous => session.TrySkipPreviousAsync(),
            PlaybackAction.Play => Resume(session),
            PlaybackAction.Next => session.TrySkipNextAsync(),
            PlaybackAction.Seek => session.TryChangePlaybackPositionAsync((session.GetTimelineProperties().StartTime + position).Ticks),
            _ => Toggle(session)
        }).AsTask(cancellationToken);
    }

    private static global::Windows.Foundation.IAsyncOperation<bool> Resume(Session session)
    {
        var info = session.GetPlaybackInfo();
        if (info.PlaybackStatus == PlaybackStatus.Paused && !info.Controls.IsPlayEnabled && info.Controls.IsPlayPauseToggleEnabled)
            return session.TryTogglePlayPauseAsync();
        return session.TryPlayAsync();
    }

    private static global::Windows.Foundation.IAsyncOperation<bool> Toggle(Session session)
    {
        var info = session.GetPlaybackInfo();
        if (info.Controls.IsPlayPauseToggleEnabled) return session.TryTogglePlayPauseAsync();
        return info.PlaybackStatus == PlaybackStatus.Playing ? session.TryPauseAsync() : session.TryPlayAsync();
    }

    private void OnMetadataChanged(Session sender, MediaPropertiesChangedEventArgs args) => Interlocked.Increment(ref _revision);

    public void Dispose()
    {
        _disposed = true;
        if (_session is not null) _session.MediaPropertiesChanged -= OnMetadataChanged;
        _session = null;
        _manager = null;
    }
}
