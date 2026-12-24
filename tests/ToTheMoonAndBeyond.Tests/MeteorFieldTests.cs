using System;
using System.Collections.Generic;
using System.Linq;
using ToTheMoonAndBeyond.Core;
using ToTheMoonAndBeyond.Core.Progression;
using Xunit;

namespace ToTheMoonAndBeyond.Tests;

public class MeteorFieldTests
{
    /// <summary>Every rule set of the game: the stages and the endless climb.</summary>
    public static TheoryData<int> RuleSets()
    {
        var data = new TheoryData<int>();
        for (var i = 0; i <= StageCatalog.All.Count; i++)
        {
            data.Add(i);
        }

        return data;
    }

    private static ClimbRules RulesOf(int index) =>
        index < StageCatalog.All.Count ? StageCatalog.All[index].Rules : ClimbRules.Endless;

    /// <summary>Every meteor of a tall climb, in order, without repeats.</summary>
    private static List<Meteor> Collect(ClimbRules rules, int seed, float height = 20000f)
    {
        var field = new MeteorField(rules, seed);
        var seen = new HashSet<Meteor>();
        var all = new List<Meteor>();
        for (var peak = 0f; peak <= height; peak += 200f)
        {
            field.AdvanceTo(peak);
            all.AddRange(field.Meteors.Where(seen.Add));
        }

        return all;
    }

    [Theory]
    [MemberData(nameof(RuleSets))]
    public void Every_step_of_the_path_is_reachable_with_a_plain_bounce(int index)
    {
        var rules = RulesOf(index);
        var pogo = rules.Pogo;
        for (var seed = 1; seed <= 40; seed++)
        {
            var path = Collect(rules, seed).Where(m => m.IsMainPath).ToList();
            for (var i = 1; i < path.Count; i++)
            {
                var from = path[i - 1];
                var to = path[i];
                var gap = to.Altitude - from.Altitude;
                Assert.InRange(gap, 1f, pogo.HeightOf(pogo.BounceSpeed) * MeteorField.SafeHeightShare + 0.01f);

                // Worst case: both meteors at the far ends of their drift.
                var drift = (from.IsDrifting ? Meteor.DriftAmplitude : 0f) + (to.IsDrifting ? Meteor.DriftAmplitude : 0f);
                var offset = MathF.Min(MathF.Abs(ClimbWorld.ShortestOffset(from.BaseX, to.BaseX)) + drift, ClimbWorld.FieldWidth / 2f);
                var seconds = pogo.FallTimeTo(pogo.BounceSpeed, gap);
                var reach = pogo.SidewaysReach(seconds, from.Kind == MeteorKind.Slippery) + to.Width / 2f;
                Assert.True(offset <= reach, $"rules {index} seed {seed} step {i}: offset {offset} reach {reach}");
            }
        }
    }

    [Theory]
    [MemberData(nameof(RuleSets))]
    public void The_path_never_repeats_the_same_trouble(int index)
    {
        var path = Collect(RulesOf(index), 3).Where(m => m.IsMainPath).ToList();

        Assert.DoesNotContain(path.Zip(path.Skip(1)), pair => pair.First.Kind != MeteorKind.Rock && pair.First.Kind == pair.Second.Kind);
    }

    [Fact]
    public void A_gap_always_fits_on_the_screen()
    {
        var pogo = PogoRules.Default;

        Assert.True(pogo.HeightOf(pogo.BounceSpeed) * MeteorField.SafeHeightShare < ClimbWorld.ViewBelowPeak);
    }

    [Fact]
    public void Same_seed_same_field()
    {
        var first = Collect(ClimbRules.Endless, 99);
        var second = Collect(ClimbRules.Endless, 99);

        Assert.Equal(
            first.Select(m => (m.Kind, m.XAt(12.5f), m.Altitude, m.Width)),
            second.Select(m => (m.Kind, m.XAt(12.5f), m.Altitude, m.Width)));
    }

    [Fact]
    public void Old_meteors_are_forgotten()
    {
        var field = new MeteorField(ClimbRules.Endless, 1);
        for (var peak = 0f; peak < 50000f; peak += 100f)
        {
            field.AdvanceTo(peak);
        }

        Assert.InRange(field.Meteors.Count, 3, 30);
    }

    [Fact]
    public void The_field_gets_harder_with_altitude()
    {
        var low = ClimbRules.Endless.MixAt(0f);
        var high = ClimbRules.Endless.MixAt(1_000_000f);

        Assert.Equal(ClimbRules.Endless.Start, low);
        Assert.Equal(ClimbRules.Endless.End, high);
        Assert.True(high.GapMax > low.GapMax && high.Width < low.Width && high.Fragile > low.Fragile);
    }

    [Fact]
    public void A_drifting_meteor_stays_within_its_amplitude()
    {
        var meteor = new Meteor(MeteorKind.Rock, 20f, 100f, 80f, driftSpeed: 1f);

        for (var t = 0f; t < 10f; t += 0.1f)
        {
            Assert.InRange(MathF.Abs(ClimbWorld.ShortestOffset(20f, meteor.XAt(t))), 0f, Meteor.DriftAmplitude + 0.01f);
        }
    }
}
