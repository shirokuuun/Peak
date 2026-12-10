using System.IO;
using System.Windows.Media;
using UsageNotch.Core;

namespace UsageNotch.App;

internal sealed class SectionSounds : IDisposable
{
    private readonly Dictionary<string, MediaPlayer> _players = new();
    private MediaPlayer? _playing;

    public void SetEnabled(bool enabled)
    {
        if (!enabled) { Dispose(); return; }
        if (_players.Count > 0) return;
        var symbols = Enum.GetValues<DailySection>().Select(DailySectionPicker.SectionIcon).Append("clipboard-task");
        foreach (var symbol in symbols)
        {
            var path = Path.Combine(AppContext.BaseDirectory, "Assets", "IconSounds", symbol + ".wav");
            if (!File.Exists(path)) continue;
            var player = new MediaPlayer { Volume = .35 };
            player.Open(new Uri(path));
            _players.Add(symbol, player);
        }
    }

    public void Play(string symbol)
    {
        if (!_players.TryGetValue(symbol, out var player)) return;
        _playing?.Stop();
        _playing = player;
        player.Play();
    }

    public void Dispose()
    {
        foreach (var player in _players.Values) player.Close();
        _players.Clear();
        _playing = null;
    }
}
