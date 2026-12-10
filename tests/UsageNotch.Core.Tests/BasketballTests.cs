using UsageNotch.Core;

namespace UsageNotch.Core.Tests;

public sealed class BasketballTests
{
    private static void Advance(BasketballGame game, int frames, int rate = 180)
    {
        for (var i = 0; i < frames; i++) game.Advance(1d / rate);
    }

    private static BasketballGame Shoot(int holdFrames)
    {
        var game = new BasketballGame();
        game.Press();
        game.Release();
        Assert.Equal(ShotPhase.Ready, game.Phase);
        Assert.Equal(0, game.Shots);
        game.Press();
        Advance(game, holdFrames);
        game.Release();
        return game;
    }

    [Fact]
    public void MadeShotFallsThroughNetBeforeReturningAfterCelebration()
    {
        var game = Shoot(153);
        for (var i = 0; i < 540 && game.Phase == ShotPhase.Flight; i++) game.Advance(1d / 180);
        Assert.Equal(ShotPhase.Celebrating, game.Phase);
        Assert.Equal(1, game.Baskets);
        Advance(game, 54);
        Assert.True(game.Ball.Y > BasketballGame.RimY + 17);
        Assert.Equal(ShotPhase.Celebrating, game.Phase);
        game.Press();
        game.Release();
        Assert.Equal(1, game.Shots);
        Advance(game, 180);
        Assert.Equal(ShotPhase.Ready, game.Phase);
        Assert.Equal(BasketballGame.Hand(0), game.Ball);
    }

    [Theory]
    [InlineData(136, false)]
    [InlineData(177, true)]
    public void RimAndBackboardDeflectTheBall(int holdFrames, bool board)
    {
        var game = Shoot(holdFrames);
        var reflected = false;
        for (var i = 0; i < 500; i++)
        {
            var before = game.Velocity;
            game.Advance(1d / 180);
            if (board ? game.Ball.X > 245 && game.Ball.Y < 56 && before.X > 0 && game.Velocity.X < 0 :
                game.Ball.X < BasketballGame.RimLeft + 5 && Math.Abs(game.Ball.Y - BasketballGame.RimY) < 9 &&
                before.Y > 0 && game.Velocity.Y < 0)
                reflected = true;
        }
        Assert.True(reflected);
    }

    [Fact]
    public void ShortMissResetsAndFocusLossCancelsAnUnreleasedShot()
    {
        var game = Shoot(5);
        Advance(game, 540);
        Assert.Equal(0, game.Baskets);
        Assert.Equal(ShotPhase.Ready, game.Phase);
        game.Press();
        Advance(game, 50);
        game.CancelCharge();
        game.Release();
        Assert.Equal(1, game.Shots);
        Assert.Equal(ShotPhase.Ready, game.Phase);
    }
}
