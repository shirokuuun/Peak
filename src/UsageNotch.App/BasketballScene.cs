using System.Numerics;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using UsageNotch.Core;

namespace UsageNotch.App;

public sealed class BasketballScene : FrameworkElement
{
    internal BasketballGame Game { get; } = new();
    private static readonly BitmapSource Court = Sprite("Court"), Shooter = Sprite("Shooter");
    private static readonly BitmapSource[] Balls = Enumerable.Range(0, 4).Select(i => Sprite($"Ball{i}")).ToArray();
    private static readonly Brush Ink = Paint(0x253144), Skin = Paint(0xDC9064), Light = Paint(0xFFDA95),
        Net = Paint(0xF4DFB9), Metal = Paint(0x733D38), Orange = Paint(0xF7783E),
        Shadow = Paint(0x324853), Guide = Paint(0xEAB591);

    private static BitmapSource Sprite(string name)
    {
        var bitmap = new BitmapImage(new Uri($"pack://application:,,,/Peak;component/Assets/Basketball/{name}.png"));
        bitmap.Freeze();
        return bitmap;
    }

    private static Brush Paint(int rgb)
    {
        var brush = new SolidColorBrush(Color.FromRgb((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb));
        brush.Freeze();
        return brush;
    }

    protected override void OnRender(DrawingContext dc)
    {
        dc.DrawImage(Court, new Rect(0, 0, BasketballGame.Width, BasketballGame.Height));
        dc.DrawEllipse(Shadow, null, new Point(52, 115), 13, 2);
        var ball = Game.Ball;
        var jump = Game.Phase switch
        {
            ShotPhase.Charging => 5 * Game.Charge,
            ShotPhase.Celebrating => 7 * Math.Abs(Math.Sin(Game.CelebrationTime * 8)),
            ShotPhase.Flight => Math.Max(0, 5 - Math.Abs(ball.X - 60) / 4),
            _ => 0
        };
        var lift = (int)Math.Round(jump);
        var cheer = Game.Phase == ShotPhase.Celebrating;
        if (cheer) Arm(dc, 49, 98 - lift, 42, 95 - lift, 40, 87 - lift);
        dc.DrawImage(Shooter, new Rect(40, 83 - lift, 21, 31));
        if (Game.Phase is ShotPhase.Title or ShotPhase.Ready or ShotPhase.Charging)
        {
            Arm(dc, 50, 98 - lift, 55, 101 - lift, (int)ball.X - 2, (int)ball.Y + 2);
            Arm(dc, 54, 98 - lift, 62, 99 - lift - (int)(Game.Charge * 9), (int)ball.X + 1, (int)ball.Y + 3);
        }
        else if (cheer || lift > 0) Arm(dc, 54, 98 - lift, 59, 93 - lift, 61, 86 - lift);
        else Arm(dc, 54, 98, 58, 102, 61, 101);
        if (Game.Phase == ShotPhase.Charging)
        {
            var v = BasketballGame.LaunchVelocity(Game.Charge);
            for (var i = 1; i <= 6; i++)
            {
                var t = .065f * i;
                var p = ball + v * t + new Vector2(0, BasketballGame.Gravity * t * t / 2);
                dc.DrawRectangle(Guide, null, new Rect(Math.Round(p.X), Math.Round(p.Y), i < 4 ? 2 : 1, 1));
            }
        }
        var frame = (int)(Math.Abs(Game.Spin) * 1.6f) % Balls.Length;
        dc.DrawImage(Balls[frame], new Rect(Math.Round(ball.X) - 5, Math.Round(ball.Y) - 5, 11, 11));
        DrawNet(dc);
    }

    private void DrawNet(DrawingContext dc)
    {
        var t = Game.CelebrationTime;
        var swish = (int)Math.Round(6 * Math.Exp(-5 * t) * Math.Sin(t * 19));
        const int left = (int)BasketballGame.RimLeft, right = (int)BasketballGame.RimRight, y = (int)BasketballGame.RimY;
        for (var i = 0; i <= 4; i++)
        {
            var x = left + i * 6;
            var end = left + 5 + i * 3 + swish;
            Line(dc, Net, x, y + 1, end, y + 14 + swish / 2, 1);
            if (i < 4) Line(dc, Net, x + 6, y + 1, end, y + 14 + swish / 2, 1);
        }
        dc.DrawRectangle(Metal, null, new Rect(left - 1, y, right - left + 3, 3));
        dc.DrawRectangle(Orange, null, new Rect(left - 1, y - 1, right - left + 3, 2));
    }

    private static void Arm(DrawingContext dc, int x, int y, int ex, int ey, int hx, int hy)
    {
        Line(dc, Ink, x, y, ex, ey, 5); Line(dc, Ink, ex, ey, hx, hy, 4);
        Line(dc, Skin, x, y, ex, ey, 3); Line(dc, Skin, ex, ey, hx, hy, 2);
        dc.DrawRectangle(Light, null, new Rect(hx - 1, hy - 1, 3, 2));
    }

    private static void Line(DrawingContext dc, Brush brush, int x, int y, int endX, int endY, int size)
    {
        var steps = Math.Max(1, Math.Max(Math.Abs(endX - x), Math.Abs(endY - y)));
        for (var i = 0; i <= steps; i++)
            dc.DrawRectangle(brush, null, new Rect(x + (int)Math.Round((endX - x) * i / (double)steps) - size / 2,
                y + (int)Math.Round((endY - y) * i / (double)steps) - size / 2, size, size));
    }
}
