using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using ToTheMoonAndBeyond.Core;
using ToTheMoonAndBeyond.Core.Events;
using Xunit;

namespace ToTheMoonAndBeyond.Tests;

public class ClimbTests
{
    private const float Step = 1f / 60f;
    private static readonly ExplorerCommand Idle = new(0f, false);

    /// <summary>A quiet field: plain, still meteors only.</summary>
    private static readonly ClimbRules Plain = new(new FieldMix(200f, 200f, 100f), new FieldMix(200f, 200f, 100f), 1000f, null);

    private readonly EventBus _events = new();

    /// <summary>A climb whose countdown is already over.</summary>
    private Climb Started(ClimbRules rules, int seed = 1)
    {
        var climb = new Climb(rules, seed, _events);
        while (climb.Phase == ClimbPhase.Countdown)
        {
            climb.Update(Step, Idle);
        }

        return climb;
    }

    /// <summary>Rules where every meteor is of one kind (the first one always is).</summary>
    private static ClimbRules Only(MeteorKind kind)
    {
        var mix = new FieldMix(
            200f,
            200f,
            100f,
            Fragile: kind == MeteorKind.Fragile ? 1f : 0f,
            Slippery: kind == MeteorKind.Slippery ? 1f : 0f,
            Booster: kind == MeteorKind.Booster ? 1f : 0f);
        return new ClimbRules(mix, mix, 1000f, null);
    }

    /// <summary>Puts the explorer right above the first meteor and falls onto it.</summary>
    private static Meteor LandOnFirst(Climb climb, bool press = false)
    {
        // Time in the air first, so this press is not a late press of the previous landing.
        climb.Explorer.Position = new Vector2(climb.Explorer.Position.X, 350f);
        climb.Explorer.Velocity = Vector2.Zero;
        for (var i = 0; i < 6; i++)
        {
            climb.Update(Step, Idle);
        }

        var meteor = climb.Meteors[0];
        climb.Explorer.Position = new Vector2(meteor.XAt(climb.Time), meteor.Altitude + 5f);
        climb.Explorer.Velocity = new Vector2(0f, -600f);
        climb.Update(Step, new ExplorerCommand(0f, press));
        return meteor;
    }

    [Fact]
    public void The_countdown_holds_the_explorer_and_then_jumps()
    {
        var climb = new Climb(Plain, 1, _events);
        var started = 0;
        _events.Subscribe<ClimbStarted>(_ => started++);

        climb.Update(1f, new ExplorerCommand(1f, true));
        Assert.Equal(0f, climb.Explorer.Position.Y);
        Assert.Equal(0, started);

        climb.Update(2.1f, Idle);
        Assert.Equal(ClimbPhase.Climbing, climb.Phase);
        Assert.Equal(1, started);
        Assert.Equal(PogoRules.Default.BounceSpeed, climb.Explorer.Velocity.Y);
    }

    [Theory]
    [InlineData(MeteorKind.Rock)]
    [InlineData(MeteorKind.Booster)]
    [InlineData(MeteorKind.Fragile)]
    [InlineData(MeteorKind.Slippery)]
    public void Each_kind_bounces_with_its_own_speed(MeteorKind kind)
    {
        var climb = Started(Only(kind));

        var meteor = LandOnFirst(climb);

        Assert.Equal(kind, meteor.Kind);
        Assert.Equal(PogoRules.Default.SpeedOf(kind, false), climb.Explorer.Velocity.Y);
        Assert.Equal(kind == MeteorKind.Fragile, meteor.IsBroken);
        Assert.Equal(kind == MeteorKind.Slippery, climb.Explorer.IsSliding);
    }

    [Fact]
    public void A_broken_meteor_does_not_hold_anyone()
    {
        var climb = Started(Only(MeteorKind.Fragile));
        var broken = new List<MeteorBroke>();
        _events.Subscribe<MeteorBroke>(broken.Add);
        LandOnFirst(climb);
        LandOnFirst(climb);

        Assert.Single(broken);
        Assert.True(climb.Explorer.Velocity.Y < 0f);
    }

    [Fact]
    public void Meteors_are_solid_only_from_above()
    {
        var climb = Started(Plain);
        var meteor = climb.Meteors[0];
        climb.Explorer.Position = new Vector2(meteor.BaseX, meteor.Altitude - 5f);
        climb.Explorer.Velocity = new Vector2(0f, 600f);

        climb.Update(Step, Idle);

        Assert.True(climb.Explorer.Position.Y > meteor.Altitude);
        Assert.True(climb.Explorer.Velocity.Y > 500f);
    }

    [Fact]
    public void The_fastest_fall_never_goes_through_a_meteor()
    {
        for (var offset = 0; offset < 30; offset++)
        {
            var climb = Started(Plain);
            var meteor = climb.Meteors[0];
            climb.Explorer.Position = new Vector2(meteor.BaseX, meteor.Altitude + 40f + offset);
            climb.Explorer.Velocity = new Vector2(0f, -PogoRules.Default.MaxFallSpeed);
            for (var i = 0; i < 6 && climb.Explorer.Velocity.Y < 0f; i++)
            {
                climb.Update(Step, Idle);
            }

            Assert.True(climb.Explorer.Velocity.Y > 0f, $"fell through from +{40 + offset}");
        }
    }

    [Fact]
    public void An_early_press_gives_a_super_bounce()
    {
        var climb = Started(Plain);
        var supers = new List<SuperBounced>();
        _events.Subscribe<SuperBounced>(supers.Add);

        LandOnFirst(climb, press: true);

        Assert.Equal(PogoRules.Default.SpeedOf(MeteorKind.Rock, true), climb.Explorer.Velocity.Y);
        Assert.Equal(1, Assert.Single(supers).Chain);
    }

    [Fact]
    public void A_late_press_adds_exactly_the_missing_speed()
    {
        var pogo = PogoRules.Default;
        var climb = Started(Plain);
        LandOnFirst(climb);

        climb.Update(Step, new ExplorerCommand(0f, true));

        Assert.Equal(pogo.SpeedOf(MeteorKind.Rock, true) - pogo.Gravity * Step, climb.Explorer.Velocity.Y, 2);
    }

    [Fact]
    public void A_plain_bounce_ends_the_chain()
    {
        var climb = Started(Plain);
        LandOnFirst(climb, press: true);
        LandOnFirst(climb, press: true);
        Assert.Equal(2, climb.Chain);

        LandOnFirst(climb);
        LandOnFirst(climb, press: true);

        Assert.Equal(1, climb.Chain);
        climb.ForceEnd(false);
        Assert.Equal(2, climb.Result!.BestChain);
        Assert.Equal(3, climb.Result.SuperBounces);
        Assert.Equal(4, climb.Result.Bounces);
    }

    [Fact]
    public void The_ground_catches_beginners_at_the_start()
    {
        var climb = Started(Plain);

        // Steering away from the first meteor is not needed: a plain jump falls back down.
        for (var i = 0; i < 60 * 20; i++)
        {
            climb.Update(Step, Idle);
        }

        Assert.Equal(ClimbPhase.Climbing, climb.Phase);
    }

    [Fact]
    public void Falling_below_the_screen_ends_the_climb()
    {
        var climb = Started(Plain);
        climb.Explorer.Position = new Vector2(climb.Explorer.Position.X, 5000f);
        climb.Update(Step, Idle);
        climb.Explorer.Position = new Vector2(climb.Explorer.Position.X, climb.FallLine - 1f);
        climb.Explorer.Velocity = Vector2.Zero;
        climb.Update(Step, Idle);

        Assert.Equal(ClimbOutcome.Fell, climb.Result!.Outcome);
        Assert.Equal(100, climb.Result.Meters);
    }

    [Fact]
    public void Reaching_the_cheese_wins()
    {
        var climb = Started(Plain with { Cheese = new CheeseRules(1000f, 10f, 2000f) });
        climb.Explorer.Position = new Vector2(0f, 1100f);
        climb.Update(Step, Idle);

        Assert.True(climb.Result!.IsVictory);
    }

    [Fact]
    public void The_cheese_warns_once_and_then_is_lost()
    {
        // 12 seconds: long enough for one warning at 10.
        var climb = Started(Plain with { Cheese = new CheeseRules(5000f, 100f, 6200f) });
        var warnings = 0;
        _events.Subscribe<CheeseEscaping>(_ => warnings++);
        for (var i = 0; i < 60 * 13; i++)
        {
            climb.Update(Step, Idle);
        }

        Assert.Equal(1, warnings);
        Assert.Equal(ClimbOutcome.CheeseLost, climb.Result!.Outcome);
        Assert.Equal(12f, climb.Result.Seconds, 1);
    }

    [Theory]
    [InlineData(true, ClimbOutcome.CheeseCaught)]
    [InlineData(false, ClimbOutcome.Fell)]
    public void The_debug_keys_end_through_the_normal_event(bool victory, ClimbOutcome expected)
    {
        var climb = Started(Plain);
        var results = new List<ClimbOver>();
        _events.Subscribe<ClimbOver>(results.Add);

        climb.ForceEnd(victory);
        climb.ForceEnd(!victory);

        Assert.Equal(expected, results.Single().Result.Outcome);
    }
}
