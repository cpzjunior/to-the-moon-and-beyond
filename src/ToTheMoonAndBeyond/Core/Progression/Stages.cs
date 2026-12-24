using System;
using System.Collections.Generic;

namespace ToTheMoonAndBeyond.Core.Progression;

/// <summary>The stages of the adventure, in order.</summary>
public enum StageId
{
    /// <summary>Plain rocks and boosters over the surface of the Moon.</summary>
    Tranquility,

    /// <summary>Introduces fragile meteors.</summary>
    CrumbleBelt,

    /// <summary>Introduces icy meteors.</summary>
    IceTrail,

    /// <summary>Introduces drifting meteors.</summary>
    DriftOrbit,

    /// <summary>Everything at once.</summary>
    DeepSpace,
}

/// <summary>A stage: data only.</summary>
/// <param name="Id">Which stage.</param>
/// <param name="Rules">Rules of its climb; the cheese is never null here.</param>
/// <param name="ThreeStarSeconds">Catching the cheese this fast earns three stars.</param>
/// <param name="TwoStarSeconds">Catching the cheese this fast earns two stars.</param>
public sealed record Stage(StageId Id, ClimbRules Rules, int ThreeStarSeconds, int TwoStarSeconds)
{
    /// <summary>Stars for a catch: one for catching it at all, more for speed.</summary>
    /// <param name="seconds">Time of the climb.</param>
    public int StarsFor(float seconds) => seconds <= ThreeStarSeconds ? 3 : seconds <= TwoStarSeconds ? 2 : 1;
}

/// <summary>
/// All stages, in order. Each one introduces a single new idea, and the last one mixes them.
/// The numbers come from simulated climbs (see docs/04-progression).
/// </summary>
public static class StageCatalog
{
    /// <summary>Stages in playing order.</summary>
    public static IReadOnlyList<Stage> All { get; } = new[]
    {
        new Stage(
            StageId.Tranquility,
            new ClimbRules(
                new FieldMix(90f, 140f, 152f, Booster: 0.12f, Extra: 0.6f),
                new FieldMix(110f, 165f, 142f, Booster: 0.12f, Extra: 0.5f),
                RampAltitude: 5000f,
                new CheeseRules(HeadStart: 4500f, Speed: 30f, EscapeAltitude: 8100f)),
            ThreeStarSeconds: 20,
            TwoStarSeconds: 30),
        new Stage(
            StageId.CrumbleBelt,
            new ClimbRules(
                new FieldMix(115f, 170f, 138f, Fragile: 0.15f, Booster: 0.1f, Extra: 0.5f),
                new FieldMix(135f, 200f, 122f, Fragile: 0.32f, Booster: 0.08f, Extra: 0.4f),
                RampAltitude: 7500f,
                new CheeseRules(HeadStart: 6000f, Speed: 50f, EscapeAltitude: 10500f)),
            ThreeStarSeconds: 28,
            TwoStarSeconds: 40),
        new Stage(
            StageId.IceTrail,
            new ClimbRules(
                new FieldMix(125f, 180f, 130f, Slippery: 0.2f, Booster: 0.08f, Extra: 0.45f),
                new FieldMix(145f, 215f, 116f, Slippery: 0.36f, Booster: 0.07f, Extra: 0.35f),
                RampAltitude: 10000f,
                new CheeseRules(HeadStart: 7500f, Speed: 60f, EscapeAltitude: 13200f)),
            ThreeStarSeconds: 38,
            TwoStarSeconds: 55),
        new Stage(
            StageId.DriftOrbit,
            new ClimbRules(
                new FieldMix(140f, 200f, 116f, Fragile: 0.1f, Booster: 0.08f, Drifting: 0.5f, Extra: 0.35f),
                new FieldMix(165f, 245f, 98f, Fragile: 0.18f, Booster: 0.06f, Drifting: 0.85f, Extra: 0.2f),
                RampAltitude: 12000f,
                new CheeseRules(HeadStart: 8500f, Speed: 70f, EscapeAltitude: 15850f)),
            ThreeStarSeconds: 47,
            TwoStarSeconds: 68),
        new Stage(
            StageId.DeepSpace,
            new ClimbRules(
                new FieldMix(150f, 215f, 110f, Fragile: 0.18f, Slippery: 0.16f, Booster: 0.08f, Drifting: 0.4f, Extra: 0.3f),
                new FieldMix(180f, 255f, 92f, Fragile: 0.26f, Slippery: 0.22f, Booster: 0.06f, Drifting: 0.55f, Extra: 0.15f),
                RampAltitude: 13000f,
                new CheeseRules(HeadStart: 9500f, Speed: 85f, EscapeAltitude: 18850f)),
            ThreeStarSeconds: 58,
            TwoStarSeconds: 85),
    };

    /// <summary>Finds a stage.</summary>
    /// <param name="id">Which stage.</param>
    public static Stage Get(StageId id) => All[(int)id];

    /// <summary>The stage after another, or null after the last one.</summary>
    /// <param name="id">Current stage.</param>
    public static Stage? After(StageId id) => (int)id + 1 < All.Count ? All[(int)id + 1] : null;
}
