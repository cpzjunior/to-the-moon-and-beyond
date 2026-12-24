using System;
using ToTheMoonAndBeyond.Core;
using Xunit;

namespace ToTheMoonAndBeyond.Tests;

public class PogoTests
{
    private const float Step = 1f / 60f;
    private static readonly PogoRules Rules = PogoRules.Default;

    [Fact]
    public void A_plain_bounce_reaches_the_documented_height()
    {
        // h = v² / 2g = 750² / 1800
        Assert.Equal(312.5f, Rules.HeightOf(Rules.SpeedOf(MeteorKind.Rock, isSuper: false)));
    }

    [Fact]
    public void Super_and_booster_go_higher_and_their_mix_is_limited()
    {
        var plain = Rules.SpeedOf(MeteorKind.Rock, false);
        var super = Rules.SpeedOf(MeteorKind.Rock, true);
        var booster = Rules.SpeedOf(MeteorKind.Booster, false);
        var both = Rules.SpeedOf(MeteorKind.Booster, true);

        Assert.True(plain < super && super < booster && booster < both);
        Assert.Equal(Rules.BounceSpeed * Rules.MaxMultiplier, both);
    }

    [Fact]
    public void Simulated_flight_time_matches_the_formula()
    {
        var explorer = new Explorer(Rules);
        explorer.Bounce(0f, Rules.BounceSpeed, slippery: false);
        var seconds = 0f;
        do
        {
            explorer.Step(Step, 0f);
            seconds += Step;
        }
        while (explorer.Velocity.Y > 0f || explorer.Position.Y > 200f);

        Assert.InRange(seconds, Rules.FallTimeTo(Rules.BounceSpeed, 200f) - 0.04f, Rules.FallTimeTo(Rules.BounceSpeed, 200f) + 0.04f);
    }

    [Fact]
    public void A_height_out_of_reach_has_no_fall_time()
    {
        Assert.Equal(0f, Rules.FallTimeTo(Rules.BounceSpeed, 400f));
    }

    [Fact]
    public void Falling_speed_is_limited()
    {
        var explorer = new Explorer(Rules);
        for (var i = 0; i < 300; i++)
        {
            explorer.Step(Step, 0f);
        }

        Assert.Equal(-Rules.MaxFallSpeed, explorer.Velocity.Y);
    }

    [Fact]
    public void Leaving_one_side_enters_by_the_other()
    {
        var explorer = new Explorer(Rules);
        for (var i = 0; i < 90; i++)
        {
            explorer.Step(Step, 1f);
        }

        // 1.5 s to the right from the middle crosses the side once.
        Assert.InRange(explorer.Position.X, 0f, ClimbWorld.FieldWidth / 2f);
        Assert.True(explorer.Velocity.X > 0f);
    }

    [Theory]
    [InlineData(10f, 710f, -20f)]
    [InlineData(710f, 10f, 20f)]
    [InlineData(100f, 300f, 200f)]
    public void Shortest_way_may_cross_the_side(float from, float to, float expected)
    {
        Assert.Equal(expected, ClimbWorld.ShortestOffset(from, to), 3);
    }

    [Fact]
    public void Ice_keeps_the_momentum_and_weakens_the_steering()
    {
        var grip = new Explorer(Rules);
        var ice = new Explorer(Rules);
        foreach (var (explorer, slippery) in new[] { (grip, false), (ice, true) })
        {
            explorer.Velocity = new System.Numerics.Vector2(300f, 0f);
            explorer.Bounce(0f, Rules.BounceSpeed, slippery);
            explorer.Step(Step, 0f);
        }

        Assert.True(grip.Velocity.X < 300f);
        Assert.Equal(300f, ice.Velocity.X);

        grip.Step(Step, -1f);
        var before = ice.Velocity.X;
        ice.Step(Step, -1f);
        Assert.Equal(Rules.MoveAcceleration * Rules.SlipperyControl * Step, before - ice.Velocity.X, 2);
    }

    [Fact]
    public void Steering_beyond_the_limit_is_clamped()
    {
        var honest = new Explorer(Rules);
        var cheater = new Explorer(Rules);
        for (var i = 0; i < 30; i++)
        {
            honest.Step(Step, 1f);
            cheater.Step(Step, 50f);
        }

        Assert.Equal(honest.Position, cheater.Position);
    }
}

public class BounceTimerTests
{
    private const float Step = 1f / 60f;
    private static readonly PogoRules Rules = PogoRules.Default;

    /// <summary>Presses, waits a number of steps and lands.</summary>
    private static bool PressThenLand(int steps)
    {
        var timer = new BounceTimer(Rules);
        timer.Update(Step, pressed: true);
        for (var i = 0; i < steps; i++)
        {
            timer.Update(Step, pressed: false);
        }

        return timer.Land();
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(6, true)] // 0.10 s
    [InlineData(9, false)] // 0.15 s
    public void A_press_before_landing_counts_inside_the_window(int steps, bool expected)
    {
        Assert.Equal(expected, PressThenLand(steps));
    }

    [Theory]
    [InlineData(2, PressResult.LateSuper)] // 0.05 s after
    [InlineData(5, PressResult.None)] // 0.10 s after: it now waits for the next landing
    public void A_press_just_after_landing_still_counts(int steps, PressResult expected)
    {
        var timer = new BounceTimer(Rules);
        timer.Land();
        for (var i = 0; i < steps; i++)
        {
            timer.Update(Step, pressed: false);
        }

        Assert.Equal(expected, timer.Update(Step, pressed: true));
    }

    [Fact]
    public void One_landing_never_gives_two_super_bounces()
    {
        var timer = new BounceTimer(Rules);
        timer.Update(Step, pressed: true);
        Assert.True(timer.Land());

        Assert.Equal(PressResult.None, timer.Update(Step, pressed: true));
    }

    [Fact]
    public void A_mistimed_press_locks_the_button_for_a_moment()
    {
        var timer = new BounceTimer(Rules);
        timer.Update(Step, pressed: true);
        var result = PressResult.None;
        for (var i = 0; i < 10 && result == PressResult.None; i++)
        {
            result = timer.Update(Step, pressed: false);
        }

        Assert.Equal(PressResult.Mistimed, result);
        Assert.True(timer.IsLocked);

        // This press is ignored and starts the wait again.
        timer.Update(Step, pressed: true);
        Assert.False(timer.Land());

        for (var i = 0; i < 25; i++)
        {
            timer.Update(Step, pressed: false);
        }

        Assert.False(timer.IsLocked);
    }

    [Fact]
    public void Mashing_hits_almost_no_landing()
    {
        // Presses on every other step, with a landing every 1.3 s or so (irregular on purpose).
        var timer = new BounceTimer(Rules);
        var random = new Random(5);
        var supers = 0;
        const int landings = 2000;
        for (var i = 0; i < landings; i++)
        {
            var steps = 60 + random.Next(40);
            for (var s = 0; s < steps; s++)
            {
                if (timer.Update(Step, s % 2 == 0) == PressResult.LateSuper)
                {
                    supers++;
                }
            }

            supers += timer.Land() ? 1 : 0;
        }

        Assert.InRange(supers / (float)landings, 0f, 0.02f);
    }
}
