using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using UsageNotch.App;
using UsageNotch.Core;
using UsageNotch.Windows;
using Image = System.Windows.Controls.Image;

// Actual published controls with in-memory fixtures. App startup, native windows,
// provider polling, media discovery, hooks, notifications and app launch never run.
internal static class Program
{
    private static readonly DateTimeOffset Now = DateTimeOffset.UtcNow;
    private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    private static string Output = "";
    private static BitmapSource Wallpaper = null!;

    private sealed record Preview(string File, string State, string Theme, string Eyebrow,
        string Headline, string Description, string Caption, bool Tall = false);

    [STAThread]
    public static void Main(string[] args)
    {
        if (args.Length > 0 && args[0] == "--context")
        {
            ContextPreviews.Run(args.Skip(1).ToArray());
            return;
        }
        if (args.Length != 2) throw new ArgumentException("Usage: Peak.StorePreviews <new-output-directory> <wallpaper.png>");
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
        Output = Path.GetFullPath(args[0]);
        if (Directory.Exists(Output)) throw new IOException("Use a new output directory to preserve previous exports.");
        Directory.CreateDirectory(Output);
        foreach (var folder in new[] { "store", "promotional", "native" }) Directory.CreateDirectory(Path.Combine(Output, folder));
        Wallpaper = Load(Path.GetFullPath(args[1]));
        var app = new UsageNotch.App.App();
        app.InitializeComponent(); // Do not call Run/StartAsync/Show.
        var previews = new[]
        {
            new Preview("01-music", "Music", "Dark", "MUSIC, WITHIN REACH", "Your music.\nA little closer.",
                "Playback controls, right at the top of your screen.", "Control compatible Windows media players from Peak. Actual interface with fictional sample track information."),
            new Preview("02-timer", "Timer", "Dark", "ROOM TO FOCUS", "Make time\nfor what matters.",
                "A simple countdown, always close by.", "Start a countdown and switch between timer templates without leaving your desktop."),
            new Preview("03-dates", "Dates", "Dark", "THE DAY, IN VIEW", "Keep the little\nthings in mind.",
                "Dates and reminders, one glance away.", "Keep upcoming dates and reminders in view. Actual interface with fictional sample reminders."),
            new Preview("04-notes", "Notes", "Dark", "A PLACE FOR IDEAS", "Catch a thought.\nKeep your flow.",
                "A small scratchpad for whatever comes next.", "Capture quick thoughts in Peak’s local scratchpad. Actual interface with sample notes."),
            new Preview("05-usage", "limits", "Dark", "WORK, AT A GLANCE", "Your limits.\nIn one place.",
                "Codex and Claude remaining usage,\nwith reset times in view.", "View Codex and Claude remaining subscription limits and reset times. Actual interface with sample data.", true),
            new Preview("06-codex", "tasks", "Dark", "STAY WITH YOUR WORK", "Know when\nit’s your turn.",
                "See Codex activity and reported requests.\nOpen the chat when you’re needed.", "See local Codex task activity and reported requests for attention. Respond in Codex. Fictional sample chats.", true),
            new Preview("07-light", "limits", "Light", "YOUR DESKTOP, YOUR WAY", "A lighter\npoint of view.",
                "The same clear view, in a light appearance.", "Peak’s light appearance, showing remaining Codex and Claude usage with sample data.", true),
            new Preview("08-desktop", "compact", "Dark", "PEAK FOR WINDOWS", "A little space.\nFor your whole day.",
                "Music, timers, reminders, notes, and AI work.\nRight at the top of your screen.", "Peak’s compact fixed notch at the top of the desktop, showing sample remaining Codex and Claude usage.")
        };

        foreach (var preview in previews)
        {
            var capture = Capture(preview.Theme, preview.State);
            Save(capture, $"native/{preview.File}.png");
            var clean = Stage();
            var compact = preview.State == "compact";
            var width = compact ? 648 : preview.Tall ? 720 : 1080;
            Shot(clean, capture, (1920 - width) / 2d, compact ? 0 : preview.Tall ? 28 : 74, width);
            Save(Render(clean, 1920, 1080, 1), $"store/{preview.File}.png");

            var poster = Stage(shaded: true);
            if (preview.Tall)
            {
                Shot(poster, capture, 1120, 126, 700);
                Copy(poster, preview, 104, 300, 900, 94);
            }
            else
            {
                Shot(poster, capture, (1920 - width) / 2d, compact ? 0 : 72, width);
                Copy(poster, preview, 104, compact ? 500 : 638, 1600, compact ? 100 : 76);
            }
            Text(poster, "Peak", 104, 994, 600, 30, FontWeights.SemiBold);
            Text(poster, "Actual interface · Sample data", 1150, 1006, 666, 18, align: TextAlignment.Right, opacity: .7);
            Save(Render(poster, 1920, 1080, 1), $"promotional/{preview.File}.png");
            Console.WriteLine($"Rendered {preview.File}");
        }
        ContactSheet(previews, "store", "store-contact-sheet.png");
        ContactSheet(previews, "promotional", "promotional-contact-sheet.png");
        File.WriteAllText(Path.Combine(Output, "captions.json"), JsonSerializer.Serialize(
            previews.Select(p => new { file = p.File + ".png", caption = p.Caption }), new JsonSerializerOptions { WriteIndented = true }));
        File.WriteAllText(Path.Combine(Output, "README.txt"),
            "PEAK — DISPLAY PREVIEWS\n\n" +
            "store/: eight 1920 x 1080 PNG screenshots, ordered for upload. Actual Peak controls on a clean original wallpaper; no marketing overlays. Captions are in captions.json.\n" +
            "promotional/: eight matching headline compositions inspired by the supplied references, for the website, social posts, or other promotional placements. Use store/ for the Microsoft Store screenshot fields.\n" +
            "native/: transparent controls rendered at 3x for future layouts. Contact sheets are review aids, not upload images.\n\n" +
            $"Source assembly: {typeof(MainWindow).Assembly.GetName().Name} {typeof(MainWindow).Assembly.GetName().Version}. The app and Store package versions have not been changed.\n" +
            "Track, notes, reminder and provider/task values are fictional in-memory examples. No account data or private media was read. The landscape was generated with the built-in image-generation tool.\n\n" +
            "Microsoft screenshot guidance: https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/screenshots-and-images\n" +
            "PNG; desktop at least 1366 x 768; max 50 MB. Recommended 5–8 screenshots. Upload captions separately. This export does not submit or publish anything.\n");
        Console.WriteLine($"Complete: {Output}");
    }

    private static BitmapSource Capture(string theme, string state)
    {
        typeof(MainWindow).Assembly.GetType("UsageNotch.App.ThemeService")!.GetMethod("Apply")!
            .Invoke(null, [new AppSettings { Theme = theme }]);
        bool dailyMode = Enum.TryParse<DailySection>(state, out var section);
        bool compact = state == "compact";
        var settings = new AppSettings
        {
            Theme = theme, Mode = dailyMode ? PeakMode.Daily : PeakMode.Work,
            NotchStyle = compact ? "FixedNotch" : "DynamicIsland",
            DailySections = [DailySection.Music, DailySection.Dates, DailySection.Apps, DailySection.Timer, DailySection.Notes, DailySection.Basketball],
            CodexEnabled = true, ClaudeEnabled = true, CodexTasksEnabled = true, ProviderConsentVersion = 1,
            NotificationsEnabled = false, DailyNotificationsEnabled = false, IconSoundsEnabled = false
        };
        var tasks = state == "tasks" ? new[]
        {
            new CodexTask("00000000-0000-0000-0000-000000000001", "Build the dashboard", "studio", CodexTaskState.ApprovalRequested, "Command execution", Now, true, IsDemo: true, StartedAt: Now.AddMinutes(-3)),
            new CodexTask("00000000-0000-0000-0000-000000000002", "Polish the settings page", "desktop", CodexTaskState.Working, "Editing files", Now, true, IsDemo: true, StartedAt: Now.AddMinutes(-1))
        } : Array.Empty<CodexTask>();
        var vm = new MainViewModel([], new SettingsStore(Path.Combine(Output, ".fixtures", state + theme)), settings,
            [Usage("codex", "Plus · sample", 24, 42), Usage("claude", "Pro · sample", 38, 27)], taskMonitor: new SampleTasks(tasks), demo: true);
        ((Task)Call(vm, "RefreshTasksAsync")!).GetAwaiter().GetResult();
        var daily = typeof(MainViewModel).GetProperty("Daily", Private)!.GetValue(vm)!;
        var tomorrow = DateOnly.FromDateTime(DateTime.Today).AddDays(1);
        Field(daily, "_state", new DailyState
        {
            Timer = new DailyTimer(15), Templates = new TimerTemplates(Selected: 1, TimerSlot: 1),
            Notes = "A little room to think.\n\nSketch the next idea.\nMake something useful.\nLeave time for a walk.",
            Reminders = [
                new(Guid.Parse("10000000-0000-0000-0000-000000000001"), "Make time for a walk", tomorrow, new TimeOnly(17, 30), DateRepeat.Daily, false),
                new(Guid.Parse("10000000-0000-0000-0000-000000000002"), "Plan the weekend", tomorrow.AddDays(2), new TimeOnly(10, 0), DateRepeat.Weekly, false),
                new(Guid.Parse("10000000-0000-0000-0000-000000000003"), "A fresh start", tomorrow.AddDays(4), null, DateRepeat.None, false)
            ]
        });
        daily.GetType().GetProperty("Track")!.SetValue(daily, new NowPlaying("Morning light", "Peak Sessions · Sample track",
            Wallpaper, true, true, true, true, true, TimeSpan.FromSeconds(92), TimeSpan.FromSeconds(246)));

        var window = new MainWindow(vm);
        Field(window, "_expanded", !compact);
        if (dailyMode) Field(window, "_selectedSection", section);
        vm.SetExpanded(!compact);
        vm.SelectTasks(state == "tasks");
        Call(window, "RefreshModeHeader");
        Call(window, "ResizeIsland", false);
        var expanded = (FrameworkElement)window.FindName("ExpandedContent");
        expanded.Visibility = compact ? Visibility.Collapsed : Visibility.Visible;
        expanded.BeginAnimation(UIElement.OpacityProperty, null);
        expanded.Opacity = 1;
        var surface = (NotchSurface)window.FindName("Surface");
        var width = compact ? 360 : 600;
        var height = compact ? 42 : dailyMode ? 276 : 560;
        surface.BeginAnimation(NotchSurface.SurfaceWidthProperty, null);
        surface.BeginAnimation(NotchSurface.SurfaceHeightProperty, null);
        surface.SurfaceWidth = width; surface.SurfaceHeight = height;
        surface.Width = width; surface.Height = height;
        var layout = (FrameworkElement)window.FindName("SurfaceLayout");
        layout.Width = width; layout.Height = height;
        var root = (FrameworkElement)window.Content;
        window.Content = null;
        root.DataContext = vm;
        root.Resources.MergedDictionaries.Add(window.Resources);
        TextElement.SetFontFamily(root, window.FontFamily);
        TextElement.SetFontSize(root, window.FontSize);
        TextElement.SetFontWeight(root, window.FontWeight);
        TextOptions.SetTextFormattingMode(root, TextFormattingMode.Ideal);
        TextElement.SetForeground(root, (Brush)System.Windows.Application.Current.Resources["TextBrush"]);
        var bitmap = Render(root, width, height, 3);
        window.Stop(); vm.DisposeAsync().GetAwaiter().GetResult();
        return bitmap;
    }

    private static ProviderUsage Usage(string id, string plan, double used, double weekly)
    {
        var source = new SourceObservation("sample", SourceKind.Manual, "showcase", Now, Now, null, Now.AddHours(1), true);
        UsageWindow Limit(string key, string label, double value, TimeSpan duration, TimeSpan reset) =>
            new(key, id, label, "sample", "subscription-quota", "sample", duration, null,
                Metric<DateTimeOffset>.Reported(Now + reset, "sample"), Metric<double>.Reported(value, "sample"), Freshness.Fresh, null, "sample");
        return new(1, id, "sample", "DEMO", Metric<string>.Reported(plan, "sample"), ConnectionState.Ready,
            [source], [Limit("session", "5-hour", used, TimeSpan.FromHours(5), TimeSpan.FromHours(2)),
                Limit("weekly", "Weekly", weekly, TimeSpan.FromDays(7), TimeSpan.FromDays(4))], [], Now, null);
    }
    private sealed class SampleTasks(CodexTask[] tasks) : ICodexTaskMonitor
    {
        public event EventHandler? Changed { add { } remove { } }
        public Task<CodexTaskSnapshot> ReadAsync(CancellationToken token) => Task.FromResult(new CodexTaskSnapshot(tasks, "DEMO · Sample tasks", Now));
        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }
    private static object? Call(object instance, string method, params object[] args) => instance.GetType().GetMethod(method, Private)!.Invoke(instance, args);
    private static void Field(object instance, string name, object value) => instance.GetType().GetField(name, Private)!.SetValue(instance, value);

    private static Canvas Stage(bool shaded = false)
    {
        var canvas = new Canvas { Width = 1920, Height = 1080, Background = new ImageBrush(Wallpaper) { Stretch = Stretch.UniformToFill } };
        if (shaded) Place(canvas, new Border { Width = 1920, Height = 1080, Background = new LinearGradientBrush(
            new GradientStopCollection { new(Colors.Transparent, 0), new(Color.FromArgb(20, 6, 12, 18), .35), new(Color.FromArgb(180, 6, 12, 18), 1) }, new Point(0, 0), new Point(0, 1)) }, 0, 0);
        return canvas;
    }
    private static void Copy(Canvas canvas, Preview p, double x, double y, double width, double size)
    {
        Text(canvas, p.Eyebrow, x + 3, y, width, 18, FontWeights.SemiBold, opacity: .75);
        Text(canvas, p.Headline, x, y + 42, width, size, FontWeights.SemiBold);
        Text(canvas, p.Description, x + 3, y + 42 + size * 2.16 + 18, width, 26, opacity: .85);
    }
    private static void Shot(Canvas canvas, BitmapSource bitmap, double x, double y, double width)
    {
        var image = new Image { Source = bitmap, Width = width, Height = width * bitmap.PixelHeight / bitmap.PixelWidth,
            Stretch = Stretch.Fill, Effect = new DropShadowEffect { BlurRadius = 40, ShadowDepth = 12, Opacity = .20, Color = Colors.Black } };
        RenderOptions.SetBitmapScalingMode(image, BitmapScalingMode.HighQuality);
        Place(canvas, image, x, y);
    }
    private static void Text(Canvas canvas, string value, double x, double y, double width, double size,
        FontWeight? weight = null, TextAlignment align = TextAlignment.Left, double opacity = 1)
    {
        Place(canvas, new TextBlock { Text = value, Width = width, FontFamily = new FontFamily("Segoe UI Variable Display"),
            FontSize = size, FontWeight = weight ?? FontWeights.Normal, Foreground = Brushes.White, Opacity = opacity,
            TextWrapping = TextWrapping.Wrap, TextAlignment = align, LineHeight = size * 1.08, LineStackingStrategy = LineStackingStrategy.BlockLineHeight }, x, y);
    }
    private static void ContactSheet(Preview[] previews, string folder, string file)
    {
        var sheet = new Canvas { Width = 1600, Height = 1960, Background = new SolidColorBrush(Color.FromRgb(24, 27, 30)) };
        for (int i = 0; i < previews.Length; i++)
        {
            double x = 32 + i % 2 * 784, y = 32 + i / 2 * 482;
            Place(sheet, new Image { Source = Load(Path.Combine(Output, folder, previews[i].File + ".png")), Width = 752, Height = 423 }, x, y);
            Text(sheet, previews[i].File.Replace('-', ' '), x, y + 435, 752, 18, opacity: .7);
        }
        Save(Render(sheet, 1600, 1960, 1), file);
    }
    private static void Place(Canvas canvas, UIElement element, double x, double y)
    { Canvas.SetLeft(element, x); Canvas.SetTop(element, y); canvas.Children.Add(element); }
    private static BitmapSource Load(string file)
    {
        var image = new BitmapImage(); image.BeginInit(); image.CacheOption = BitmapCacheOption.OnLoad;
        image.UriSource = new Uri(file); image.EndInit(); image.Freeze(); return image;
    }
    private static BitmapSource Render(FrameworkElement element, int width, int height, int scale)
    {
        element.Measure(new Size(width, height)); element.Arrange(new Rect(0, 0, width, height)); element.UpdateLayout();
        var bitmap = new RenderTargetBitmap(width * scale, height * scale, 96 * scale, 96 * scale, PixelFormats.Pbgra32);
        bitmap.Render(element); bitmap.Freeze(); return bitmap;
    }
    private static void Save(BitmapSource bitmap, string file)
    {
        var encoder = new PngBitmapEncoder(); encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using var stream = File.Create(Path.Combine(Output, file)); encoder.Save(stream);
    }
}
