using System;
using System.Linq;
using ToTheMoonAndBeyond.Core;
using ToTheMoonAndBeyond.Core.Controllers;
using ToTheMoonAndBeyond.Core.Events;
using ToTheMoonAndBeyond.Core.Progression;
using Xunit;

namespace ToTheMoonAndBeyond.Tests;

/// <summary>Plays whole climbs with the bot, as fast as the computer can.</summary>
public static class Simulation
{
    private const float Step = 1f / 60f;

    /// <summary>Plays one climb to the end, or to a time limit.</summary>
    public static ClimbResult Run(ClimbRules rules, int seed, BotProfile profile, float maxSeconds = 600f)
    {
        var climb = new Climb(rules, seed, new EventBus());
        var bot = new BotController(profile, new Random(seed * 7 + 1));
        for (var i = 0; i < maxSeconds * 60 && climb.Phase != ClimbPhase.Over; i++)
        {
            climb.Update(Step, bot.GetCommand(climb, Step));
        }

        climb.ForceEnd(false);
        return climb.Result!;
    }

    /// <summary>Share of victories, from 0 to 1.</summary>
    public static float WinRate(StageId stage, BotProfile profile, int climbs = 200) =>
        Enumerable.Range(1, climbs).Count(seed => Run(StageCatalog.Get(stage).Rules, seed, profile).IsVictory) / (float)climbs;
}

public class BalanceTests
{
    [Fact]
    public void The_first_stage_is_really_easy()
    {
        Assert.True(Simulation.WinRate(StageId.Tranquility, BotProfile.Weak) >= 0.85f);
        Assert.True(Simulation.WinRate(StageId.Tranquility, BotProfile.Medium) >= 0.95f);
    }

    [Fact]
    public void The_first_stage_can_be_won_without_ever_pressing_the_button()
    {
        Assert.True(Simulation.WinRate(StageId.Tranquility, BotProfile.Medium with { SuperChance = 0f }) >= 0.9f);
    }

    [Fact]
    public void The_last_stage_is_hard_but_a_master_wins_most_climbs()
    {
        Assert.True(Simulation.WinRate(StageId.DeepSpace, BotProfile.Weak) <= 0.1f);
        Assert.InRange(Simulation.WinRate(StageId.DeepSpace, BotProfile.Medium), 0.25f, 0.65f);
        Assert.True(Simulation.WinRate(StageId.DeepSpace, BotProfile.Strong) >= 0.8f);
    }

    [Fact]
    public void Better_players_climb_higher_in_the_endless_mode()
    {
        double Median(BotProfile profile) => Enumerable.Range(1, 101)
            .Select(seed => Simulation.Run(ClimbRules.Endless, seed, profile).Meters).Order().ElementAt(50);

        var weak = Median(BotProfile.Weak);
        var medium = Median(BotProfile.Medium);
        var strong = Median(BotProfile.Strong);
        Assert.True(weak < medium && medium < strong, $"{weak} {medium} {strong}");
    }

    [Fact]
    public void A_climb_can_be_replayed_from_its_seed()
    {
        Assert.Equal(
            Simulation.Run(ClimbRules.Endless, 42, BotProfile.Medium),
            Simulation.Run(ClimbRules.Endless, 42, BotProfile.Medium));
    }
}

public class ClimbProgressTests
{
    private static readonly Stage First = StageCatalog.Get(StageId.Tranquility);

    private static ClimbResult Win(float seconds) => new(ClimbOutcome.CheeseCaught, 100, seconds, 10, 3, 2);

    private static ClimbResult Loss() => new(ClimbOutcome.Fell, 40, 9f, 5, 0, 0);

    [Fact]
    public void The_catalog_follows_the_order_of_the_enum_and_every_stage_has_a_cheese()
    {
        Assert.Equal(Enum.GetValues<StageId>(), StageCatalog.All.Select(stage => stage.Id));
        Assert.All(StageCatalog.All, stage =>
        {
            Assert.NotNull(stage.Rules.Cheese);
            Assert.True(stage.ThreeStarSeconds < stage.TwoStarSeconds);
            Assert.True(stage.TwoStarSeconds < stage.Rules.Cheese!.SecondsToEscape);
        });
        Assert.Null(StageCatalog.After(StageId.DeepSpace));
    }

    [Fact]
    public void Winning_opens_the_next_stage_only_once()
    {
        var progress = new ClimbProgress();
        Assert.True(progress.IsUnlocked(StageId.Tranquility));
        Assert.False(progress.IsUnlocked(StageId.CrumbleBelt));

        Assert.Null(progress.SubmitStage(First, Loss()).UnlockedStage);
        Assert.False(progress.IsUnlocked(StageId.CrumbleBelt));

        Assert.Equal(StageId.CrumbleBelt, progress.SubmitStage(First, Win(50f)).UnlockedStage);
        Assert.True(progress.IsUnlocked(StageId.CrumbleBelt));
        Assert.Null(progress.SubmitStage(First, Win(40f)).UnlockedStage);
    }

    [Fact]
    public void Stars_and_times_only_improve()
    {
        var progress = new ClimbProgress();
        Assert.Equal(3, progress.SubmitStage(First, Win(First.ThreeStarSeconds)).Stars);
        var slower = progress.SubmitStage(First, Win(First.TwoStarSeconds + 1f));

        Assert.Equal(1, slower.Stars);
        Assert.False(slower.IsNewRecord);
        Assert.Equal(3, progress.RecordOf(First.Id)!.Stars);
        Assert.Equal(First.ThreeStarSeconds, progress.RecordOf(First.Id)!.BestSeconds);
        Assert.Equal(3, progress.TotalStars);
    }

    [Fact]
    public void The_endless_record_keeps_the_highest_climb()
    {
        var progress = new ClimbProgress();
        Assert.True(progress.SubmitEndless(Loss()).IsNewRecord);
        Assert.False(progress.SubmitEndless(Loss()).IsNewRecord);
        Assert.Equal(40, progress.EndlessBestMeters);

        progress.Reset();
        Assert.Equal(0, progress.EndlessBestMeters);
    }

    [Fact]
    public void Broken_saves_are_repaired()
    {
        var progress = new ClimbProgress { EndlessBestMeters = -5 };
        progress.Stages[(StageId)77] = new StageRecord { Stars = 1, BestSeconds = 5f };
        progress.Stages[StageId.Tranquility] = new StageRecord { Stars = 9, BestSeconds = 20f };
        progress.Stages[StageId.IceTrail] = new StageRecord { Stars = 2, BestSeconds = -1f };

        progress.Sanitize();

        Assert.Equal(0, progress.EndlessBestMeters);
        Assert.Equal(StageId.Tranquility, Assert.Single(progress.Stages).Key);
        Assert.Equal(3, progress.TotalStars);
    }
}
