using System.Text.Json;
using System.Text.Json.Serialization;
using System.IO;
using UsageNotch.Core;

namespace UsageNotch.Windows;

public sealed class SettingsStore
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web) { WriteIndented = true };
    private static readonly JsonSerializerOptions PreferenceOptions = new(JsonOptions)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    public string DataDirectory { get; }
    public SettingsStore(string? dataDirectory = null) => DataDirectory = dataDirectory ?? PeakDataPaths.Root;

    public string SettingsPath => Path.Combine(DataDirectory, "settings.json");
    public string CachePath => Path.Combine(DataDirectory, "usage-cache.json");
    public string AlertsPath => Path.Combine(DataDirectory, "alert-state.json");
    public string DailyPath => Path.Combine(DataDirectory, "daily-state.json");

    public async Task<AppSettings> LoadAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            if (!File.Exists(SettingsPath)) return new AppSettings { Mode = PeakMode.Daily };
            await using var stream = File.Open(SettingsPath, FileMode.Open, FileAccess.Read, FileShare.Read);
            var settings = await JsonSerializer.DeserializeAsync<AppSettings>(stream, PreferenceOptions, cancellationToken)
                .ConfigureAwait(false) ?? new AppSettings();
            // Add the new tab once to existing layouts, preserving order and deliberately empty layouts.
            if (settings.DailyLayoutVersion == 0 && settings.DailySections is { Length: > 0 } sections &&
                !sections.Contains(DailySection.Basketball))
                settings = settings with { DailySections = [.. sections, DailySection.Basketball] };
            return (settings with { Mode = settings.Mode ?? PeakMode.Work }).Normalize();
        }
        catch
        {
            return new AppSettings { Mode = PeakMode.Daily };
        }
    }

    public Task SaveAsync(AppSettings settings, CancellationToken cancellationToken = default) =>
        WriteAtomicAsync(SettingsPath, settings.Normalize(), cancellationToken, PreferenceOptions);

    public async Task<IReadOnlyList<ProviderUsage>> LoadCacheAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            if (!File.Exists(CachePath)) return [];
            await using var stream = File.Open(CachePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            return await JsonSerializer.DeserializeAsync<List<ProviderUsage>>(stream, JsonOptions, cancellationToken)
                .ConfigureAwait(false) ?? [];
        }
        catch
        {
            return [];
        }
    }

    public Task SaveCacheAsync(IReadOnlyList<ProviderUsage> providers, CancellationToken cancellationToken = default) =>
        WriteAtomicAsync(CachePath, providers.Select(p => p with { AccountLabel = p.ProviderId + " account" }).ToArray(), cancellationToken);

    public async Task<IReadOnlyDictionary<string, AlertCheckpoint>> LoadAlertsAsync()
    {
        try
        {
            return File.Exists(AlertsPath) ? JsonSerializer.Deserialize<Dictionary<string, AlertCheckpoint>>(
                await File.ReadAllTextAsync(AlertsPath), JsonOptions) ?? new() : new();
        }
        catch { return new Dictionary<string, AlertCheckpoint>(); }
    }

    public Task SaveAlertsAsync(IReadOnlyDictionary<string, AlertCheckpoint> state, CancellationToken cancellationToken = default) =>
        WriteAtomicAsync(AlertsPath, state, cancellationToken);

    public async Task<DailyState> LoadDailyAsync()
    {
        if (!File.Exists(DailyPath)) return new DailyState();
        await using var stream = File.Open(DailyPath, FileMode.Open, FileAccess.Read, FileShare.Read);
        var state = await JsonSerializer.DeserializeAsync<DailyState>(stream, PreferenceOptions).ConfigureAwait(false);
        if (state?.Apps is null || state.Timer is null || state.Reminders is null || state.Notes is null || state.WorkUpdates is null ||
            state.Apps.Any(app => app is null || string.IsNullOrEmpty(app.Name) || string.IsNullOrEmpty(app.Target)) ||
            state.Reminders.Any(reminder => reminder is null || string.IsNullOrEmpty(reminder.Title)) ||
            state.WorkUpdates.Any(update => update is null || string.IsNullOrEmpty(update.Key)))
            throw new JsonException("Daily data could not be read.");
        return state with { Templates = TimerTemplates.Restore(state) };
    }

    public Task SaveDailyAsync(DailyState state) => WriteAtomicAsync(DailyPath, state, CancellationToken.None, PreferenceOptions);

    private async Task WriteAtomicAsync<T>(string path, T value, CancellationToken cancellationToken, JsonSerializerOptions? options = null)
    {
        Directory.CreateDirectory(DataDirectory);
        var temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            await using (var stream = File.Create(temporary))
                await JsonSerializer.SerializeAsync(stream, value, options ?? JsonOptions, cancellationToken).ConfigureAwait(false);
            File.Move(temporary, path, overwrite: true);
        }
        finally { if (File.Exists(temporary)) File.Delete(temporary); }
    }
}
