using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Image = System.Windows.Controls.Image;
using Path = System.IO.Path;

// Recompose the verified native captures, preserving the real interface pixels.
// Backgrounds are separately softened versions of user-supplied screenshots.
internal static class ContextPreviews
{
    private static string Output = "", Native = "";
    private static BitmapSource Portfolio = null!, Music = null!, Logo = null!;
    private static Brush Ink => Hex("#192235");
    private static Brush Muted => Hex("#747F90");
    private sealed record Item(string File, string Title, string Description, string Caption, bool Tall = false, bool IsMusic = false, bool Compact = false);
    private static readonly Item[] Items =
    [
        new("01-music", "Your music.\nWithin reach.", "Keep YouTube Music playing.\nPause, skip, and seek from Peak.",
            "Peak music controls over a softened YouTube Music background. Actual Peak interface with fictional sample track information.", IsMusic: true),
        new("02-timer", "Stay focused.\nKeep your flow.", "Set a timer and get back to work.\nYour countdown stays close by.",
            "Peak’s timer over a softened portfolio page. Start a countdown while keeping your work in view."),
        new("03-dates", "Your plans.\nA glance away.", "Keep dates and reminders nearby\nwhile you work on what’s next.",
            "Upcoming dates in Peak over a softened portfolio page. Actual interface with fictional sample reminders."),
        new("04-notes", "A thought.\nA place for it.", "Capture ideas as you browse.\nA small scratchpad, right there.",
            "Peak’s scratchpad over a softened portfolio page. Actual interface with sample notes."),
        new("05-usage", "Your limits.\nOne clear view.", "Codex and Claude usage, together.\nSee what’s left while you work.",
            "Remaining Codex and Claude limits over a softened portfolio page. Actual Peak interface with sample usage data.", Tall: true),
        new("06-codex", "Stay in flow.\nStay in the loop.", "Follow local Codex activity.\nSee when a chat needs your attention.",
            "Peak surfaces local Codex activity and reported requests over a softened portfolio page. Fictional sample chats; respond in Codex.", Tall: true),
        new("07-light", "Your desktop.\nYour style.", "A lighter look for your workspace.\nThe same clear view of your work.",
            "Peak’s light appearance over a softened portfolio page. Actual interface with sample remaining usage.", Tall: true),
        new("08-desktop", "A little space.\nFor your day.", "Music, timers, notes, and AI work.\nAt the top of your desktop.",
            "Peak’s compact fixed notch at the top of a softened portfolio page, showing sample remaining usage.", Compact: true)
    ];

    public static void Run(string[] args)
    {
        if (args.Length != 4) throw new ArgumentException("--context <new-output> <native-captures> <background-directory> <peak-logo.png>");
        Output = Path.GetFullPath(args[0]); Native = Path.GetFullPath(args[1]);
        if (Directory.Exists(Output)) throw new IOException("Use an unused export directory.");
        Portfolio = Load(Path.Combine(Path.GetFullPath(args[2]), "portfolio-soft.png"));
        Music = Load(Path.Combine(Path.GetFullPath(args[2]), "youtube-music-soft.png"));
        Logo = Load(Path.GetFullPath(args[3]));
        Directory.CreateDirectory(Output);
        Directory.CreateDirectory(Path.Combine(Output, "previews"));
        Directory.CreateDirectory(Path.Combine(Output, "store"));

        foreach (var item in Items)
        {
            var native = Load(Path.Combine(Native, item.File + ".png"));
            var poster = WhiteStage();
            Place(poster, new Image { Source = Logo, Width = 52, Height = 52 }, 80, 58);
            Text(poster, "Peak", 148, 65, 300, 35, FontWeights.Bold);
            Text(poster, "For Windows 10 & 11", 1380, 76, 450, 20, align: TextAlignment.Right, brush: Muted);

            // Quiet geometry gives the product area the pale, airy depth of the references.
            var orbit = new Ellipse { Width = 1150, Height = 790, Stroke = Hex("#E9ECF4"), StrokeThickness = 1.2,
                RenderTransform = new RotateTransform(-16, 575, 395) };
            Place(poster, orbit, 735, 148);
            Text(poster, item.Title, 90, 378, 650, 76, FontWeights.Bold);
            Text(poster, item.Description, 94, 576, 640, 29, brush: Muted);

            AddScene(poster, item, native, 782, item.Tall ? 222 : 292, 1060, item.Tall ? 676 : 578);
            Text(poster, item.IsMusic ? "With YouTube Music" : "With Neo Rangel’s portfolio", 790, 930, 800, 19, brush: Muted);
            Text(poster, "Actual Peak interface · Sample data", 1100, 1006, 730, 17, align: TextAlignment.Right, brush: Muted);
            Save(Render(poster, 1920, 1080), "previews/" + item.File + ".png");

            var clean = WhiteStage();
            AddScene(clean, item, native, 220, item.Tall ? 92 : 168, 1480, item.Tall ? 840 : 750, clean: true);
            Save(Render(clean, 1920, 1080), "store/" + item.File + ".png");
            Console.WriteLine("Restyled " + item.File);
        }

        ContactSheet("previews"); ContactSheet("store");
        File.WriteAllText(Path.Combine(Output, "captions.json"), JsonSerializer.Serialize(Items.Select(x => new { file = x.File + ".png", caption = x.Caption }), new JsonSerializerOptions { WriteIndented = true }));
        File.WriteAllText(Path.Combine(Output, "README.txt"),
            "PEAK — WHITE CONTEXT PREVIEWS\n\n" +
            "previews/: eight 1920 x 1080 white promotional layouts with dark headlines, softened background apps, and sharp native Peak captures.\n" +
            "store/: eight matching 1920 x 1080 images without promotional headings or branding. Captions are supplied separately.\n" +
            "Music uses the supplied YouTube Music screenshot. Other scenes use the supplied Neo Rangel portfolio screenshot. Backgrounds were softened with built-in ImageGen and are illustrative context; they are not live integrations or a claim of affiliation.\n" +
            "Peak uses the previously verified native 1.0.7 captures with fictional sample data. No application files or versions were changed. Earlier exports remain available.\n" +
            "Contact sheets are review aids, not upload images.\n");
        Console.WriteLine("Complete: " + Output);
    }

    private static void AddScene(Canvas canvas, Item item, BitmapSource native, double x, double y, double width, double height, bool clean = false)
    {
        // A clipped app workspace: the screenshot is blurred, while Peak is a separate sharp layer.
        var clip = new RectangleGeometry(new Rect(0, 0, width, height), 24, 24);
        var scene = new Canvas { Width = width, Height = height, Clip = clip,
            Background = item.IsMusic ? Hex("#151515") : Hex("#F8F9FC") };
        var background = new Image { Source = item.IsMusic ? Music : Portfolio,
            Width = width, Height = height, Stretch = Stretch.UniformToFill,
            HorizontalAlignment = HorizontalAlignment.Left };
        // A left-aligned viewport keeps the recognizable Music logo/portfolio navigation in view.
        var backgroundFrame = new Border { Width = width, Height = height,
            Background = new ImageBrush(background.Source) { Stretch = Stretch.UniformToFill,
                AlignmentX = item.IsMusic ? AlignmentX.Left : AlignmentX.Center, AlignmentY = AlignmentY.Top } };
        Place(scene, backgroundFrame, 0, 0);
        Place(scene, new Border { Width = width, Height = height, Background = Brushes.White, Opacity = item.IsMusic ? .27 : .05 }, 0, 0);
        var frame = new Border { Width = width, Height = height, CornerRadius = new CornerRadius(24), Child = scene,
            BorderBrush = Hex("#E0E5EE"), BorderThickness = new Thickness(1),
            Effect = new DropShadowEffect { BlurRadius = 42, ShadowDepth = 14, Opacity = .10, Color = Color.FromRgb(46, 59, 80) } };
        Place(canvas, frame, x, y);

        double shotWidth = item.Compact ? width * .56 : item.Tall ? (clean ? 790 : 654) : width * .87;
        double shotX = x + (width - shotWidth) / 2;
        double shotY = item.Compact ? y : item.Tall ? y + 28 : y - (clean ? 36 : 48);
        var image = new Image { Source = native, Width = shotWidth,
            Height = shotWidth * native.PixelHeight / native.PixelWidth, Stretch = Stretch.Fill,
            Effect = new DropShadowEffect { BlurRadius = 34, ShadowDepth = 12, Opacity = .23, Color = Colors.Black } };
        RenderOptions.SetBitmapScalingMode(image, BitmapScalingMode.HighQuality);
        Place(canvas, image, shotX, shotY);
    }

    private static Canvas WhiteStage() => new()
    {
        Width = 1920, Height = 1080,
        Background = new LinearGradientBrush(new GradientStopCollection
        {
            new(Colors.White, 0), new(Color.FromRgb(251, 252, 255), .54), new(Color.FromRgb(240, 244, 253), 1)
        }, new Point(0, 0), new Point(1, .5))
    };
    private static void ContactSheet(string folder)
    {
        var sheet = new Canvas { Width = 1600, Height = 1940, Background = Hex("#E7EAF0") };
        for (int i = 0; i < Items.Length; i++)
        {
            double x = 32 + i % 2 * 784, y = 28 + i / 2 * 480;
            Place(sheet, new Image { Source = Load(Path.Combine(Output, folder, Items[i].File + ".png")), Width = 752, Height = 423 }, x, y);
            Text(sheet, Items[i].File.Replace('-', ' '), x + 2, y + 434, 752, 18, brush: Muted);
        }
        Save(Render(sheet, 1600, 1940), folder + "-contact-sheet.png");
    }
    private static void Text(Canvas canvas, string value, double x, double y, double width, double size,
        FontWeight? weight = null, TextAlignment align = TextAlignment.Left, Brush? brush = null)
    {
        Place(canvas, new TextBlock { Text = value, Width = width, FontFamily = new FontFamily("Segoe UI Variable Display"),
            FontSize = size, FontWeight = weight ?? FontWeights.Normal, Foreground = brush ?? Ink,
            TextWrapping = TextWrapping.Wrap, TextAlignment = align, LineHeight = size * 1.12,
            LineStackingStrategy = LineStackingStrategy.BlockLineHeight }, x, y);
    }
    private static Brush Hex(string hex) => new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
    private static void Place(Canvas canvas, UIElement element, double x, double y)
    { Canvas.SetLeft(element, x); Canvas.SetTop(element, y); canvas.Children.Add(element); }
    private static BitmapSource Load(string path)
    {
        var bitmap = new BitmapImage(); bitmap.BeginInit(); bitmap.CacheOption = BitmapCacheOption.OnLoad;
        bitmap.UriSource = new Uri(Path.GetFullPath(path)); bitmap.EndInit(); bitmap.Freeze(); return bitmap;
    }
    private static BitmapSource Render(FrameworkElement element, int width, int height)
    {
        element.Measure(new Size(width, height)); element.Arrange(new Rect(0, 0, width, height)); element.UpdateLayout();
        var bitmap = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32); bitmap.Render(element); bitmap.Freeze(); return bitmap;
    }
    private static void Save(BitmapSource bitmap, string file)
    {
        var encoder = new PngBitmapEncoder(); encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using var stream = File.Create(Path.Combine(Output, file)); encoder.Save(stream);
    }
}
