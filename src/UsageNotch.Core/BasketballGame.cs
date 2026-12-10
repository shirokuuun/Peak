using System.Numerics;

namespace UsageNotch.Core;

public enum ShotPhase { Title, Ready, Charging, Flight, Celebrating }

public sealed class BasketballGame
{
    public const int Width = 320, Height = 128;
    public const float Ground = 114, RimY = 61, RimLeft = 225, RimRight = 249, BoardX = 252;
    public const float BallRadius = 4.5f;
    public const float Gravity = 242;
    private const double Step = 1.0 / 180;
    private double _remainder;
    private float _elapsed, _landed, _celebration;
    public ShotPhase Phase { get; private set; }
    public Vector2 Ball { get; private set; } = Hand(0);
    public Vector2 Velocity { get; private set; }
    public float Charge { get; private set; }
    public float Spin { get; private set; }
    public float CelebrationTime => _celebration;
    public int Shots { get; private set; }
    public int Baskets { get; private set; }
    public static Vector2 Hand(float charge) => new(62 - 3 * charge, 91 - 18 * charge);
    public static Vector2 LaunchVelocity(float charge) => new(105 + 59 * charge, -116 - 60 * charge);

    public void Press()
    {
        if (Phase == ShotPhase.Title) { Phase = ShotPhase.Ready; return; }
        if (Phase != ShotPhase.Ready) return;
        _elapsed = 0;
        Phase = ShotPhase.Charging;
    }

    public void Release()
    {
        if (Phase != ShotPhase.Charging) return;
        Velocity = LaunchVelocity(Charge);
        Shots++;
        _elapsed = _landed = _celebration = 0;
        Phase = ShotPhase.Flight;
    }

    public void CancelCharge()
    {
        if (Phase == ShotPhase.Charging) ReturnBall();
    }

    public void Advance(double seconds)
    {
        if (Phase is ShotPhase.Title or ShotPhase.Ready) return;
        _remainder += Math.Clamp(seconds, 0, .1);
        while (_remainder >= Step)
        {
            _remainder -= Step;
            Tick((float)Step);
        }
    }

    private void Tick(float dt)
    {
        _elapsed += dt;
        if (Phase == ShotPhase.Charging)
        {
            Charge = 1 - Math.Abs(1 - _elapsed / 1.15f % 2);
            Ball = Hand(Charge);
            return;
        }
        if (Phase is not (ShotPhase.Flight or ShotPhase.Celebrating)) return;
        var last = Ball;
        Velocity += new Vector2(0, Gravity * dt);
        Ball += Velocity * dt;
        Spin += Velocity.X * dt / BallRadius;
        // The board is a solid upright slab. The two rim ends act as round pegs.
        var nearest = Vector2.Clamp(Ball, new(BoardX, 28), new(BoardX + 3, RimY + 3));
        Rebound(nearest, BallRadius, .76f);
        Rebound(new(RimLeft, RimY), BallRadius + 1, .62f);
        Rebound(new(RimRight, RimY), BallRadius + 1, .62f);
        if (Phase == ShotPhase.Flight && _landed == 0 && last.Y < RimY && Ball.Y >= RimY && Velocity.Y > 0)
        {
            var crossX = last.X + (Ball.X - last.X) * (RimY - last.Y) / (Ball.Y - last.Y);
            if (crossX > RimLeft + BallRadius && crossX < RimRight - BallRadius)
            {
                Baskets++;
                Phase = ShotPhase.Celebrating;
                Velocity = new(Velocity.X * .24f, Velocity.Y * .85f);
            }
        }
        if (Phase == ShotPhase.Celebrating)
        {
            _celebration += dt;
            if (Ball.Y < RimY + 17)
                Velocity = new(Velocity.X * MathF.Exp(-12 * dt), Velocity.Y);
        }
        if (Ball.Y + BallRadius >= Ground && Velocity.Y > 0)
        {
            Ball = new(Ball.X, Ground - BallRadius);
            Velocity = new(Velocity.X * .77f, -Velocity.Y * .51f);
            if (_landed == 0) _landed = _elapsed;
        }
        if (Phase == ShotPhase.Celebrating ? _celebration >= 1.1f && Ball.Y > RimY + 17 :
            (_landed > 0 && _elapsed - _landed >= .68f) || Ball.X > Width + 12 || Ball.X < -12 || _elapsed > 4)
            ReturnBall();
    }

    private void Rebound(Vector2 contact, float radius, float restitution)
    {
        var offset = Ball - contact;
        var distance = offset.Length();
        if (distance >= radius || distance < .0001f) return;
        var normal = offset / distance;
        Ball = contact + normal * radius;
        var incoming = Vector2.Dot(Velocity, normal);
        if (incoming < 0) Velocity -= (1 + restitution) * incoming * normal;
    }

    private void ReturnBall()
    {
        Charge = Spin = _elapsed = _celebration = 0;
        _remainder = 0;
        Ball = Hand(0);
        Velocity = Vector2.Zero;
        Phase = ShotPhase.Ready;
    }
}
