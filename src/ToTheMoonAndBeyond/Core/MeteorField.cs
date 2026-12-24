using System;
using System.Collections.Generic;

namespace ToTheMoonAndBeyond.Core;

/// <summary>
/// The meteors around the explorer: generated a little above the screen, forgotten below it.
/// The same seed and rules always build the same field.
/// </summary>
/// <remarks>
/// Every meteor of the <b>main path</b> can be reached from the previous one with a plain
/// bounce: no Super Bounce, no booster, no luck. Extra meteors only add choices.
/// </remarks>
public sealed class MeteorField
{
    /// <summary>
    /// Share of a plain bounce's height that a gap may use. The rest is the player's margin.
    /// </summary>
    public const float SafeHeightShare = 0.85f;

    /// <summary>Share of the farthest sideways reach that a step may ask for.</summary>
    public const float SafeReachShare = 0.6f;

    private const float GenerateAhead = 400f;
    private const float EdgeMargin = 10f;

    private readonly ClimbRules _rules;
    private readonly Random _random;
    private readonly List<Meteor> _meteors = new();
    private Meteor? _lastStep;

    /// <summary>Creates the field with its first meteors.</summary>
    /// <param name="rules">Rules of the climb.</param>
    /// <param name="seed">Seed of every random choice.</param>
    public MeteorField(ClimbRules rules, int seed)
    {
        _rules = rules;
        _random = new Random(seed);
        AdvanceTo(0f);
    }

    /// <summary>Meteors currently in the world, from the lowest to the highest step.</summary>
    public IReadOnlyList<Meteor> Meteors => _meteors;

    /// <summary>Generates above a new highest point and forgets what fell off the screen.</summary>
    /// <param name="peakAltitude">Highest point reached so far.</param>
    public void AdvanceTo(float peakAltitude)
    {
        while ((_lastStep?.Altitude ?? 0f) < peakAltitude + ClimbWorld.ViewAbovePeak + GenerateAhead)
        {
            AddStep();
        }

        // 60 units of slack: the drawing of a meteor hangs below its top.
        _meteors.RemoveAll(meteor => meteor.Altitude < peakAltitude - ClimbWorld.ViewBelowPeak - 60f);
    }

    /// <summary>
    /// Farthest sideways offset the path may ask for after a meteor, for a gap of a given height.
    /// </summary>
    /// <param name="rules">Physics.</param>
    /// <param name="from">Kind of the meteor the jump starts on.</param>
    /// <param name="gap">Height of the next step.</param>
    public static float MaxOffset(PogoRules rules, MeteorKind from, float gap)
    {
        // The plain bounce speed even on a booster: the path never depends on a bonus.
        var seconds = rules.FallTimeTo(rules.BounceSpeed, gap);
        var reach = rules.SidewaysReach(seconds, from == MeteorKind.Slippery) * SafeReachShare;
        return MathF.Min(reach, ClimbWorld.FieldWidth / 2f);
    }

    /// <summary>Adds the next step of the main path and maybe an extra meteor beside it.</summary>
    private void AddStep()
    {
        var baseAltitude = _lastStep?.Altitude ?? 0f;
        var mix = _rules.MixAt(baseAltitude);
        var pogo = _rules.Pogo;

        var gapLimit = pogo.HeightOf(pogo.BounceSpeed) * SafeHeightShare;
        var gap = MathF.Min(Between(mix.GapMin, mix.GapMax), gapLimit);
        var altitude = baseAltitude + gap;
        var kind = PickKind(mix, _lastStep?.Kind);
        var drifting = Chance(mix.Drifting);

        float x;
        if (_lastStep is null)
        {
            // The ground covers the whole width, so the first step may be anywhere.
            x = Between(mix.Width, ClimbWorld.FieldWidth - mix.Width);
        }
        else
        {
            // Drifting meteors may be at the far end of their path when the explorer arrives.
            var slack = (drifting ? Meteor.DriftAmplitude : 0f) + (_lastStep.IsDrifting ? Meteor.DriftAmplitude : 0f);
            var limit = MathF.Max(0f, MaxOffset(pogo, _lastStep.Kind, gap) - slack);
            x = _lastStep.BaseX + Between(-limit, limit);
        }

        var step = Create(kind, x, altitude, mix.Width, drifting, isMainPath: true);
        _meteors.Add(step);

        if (Chance(mix.Extra))
        {
            // Half a column away and half a gap higher: visible as another route, never overlapping.
            var extraX = step.BaseX + ClimbWorld.FieldWidth / 2f + Between(-60f, 60f);
            _meteors.Add(Create(PickKind(mix, null), extraX, altitude + gap * 0.5f, mix.Width, false, isMainPath: false));
        }

        _lastStep = step;
    }

    /// <summary>Builds a meteor, away from the edges so its drawing is never cut in half.</summary>
    private Meteor Create(MeteorKind kind, float x, float altitude, float width, bool drifting, bool isMainPath)
    {
        var margin = width / 2f + EdgeMargin;
        var inside = Math.Clamp(ClimbWorld.Wrap(x), margin, ClimbWorld.FieldWidth - margin);
        var speed = drifting ? Between(0.7f, 1.3f) : 0f;
        var phase = drifting ? Between(0f, MathF.Tau) : 0f;
        return new Meteor(kind, inside, altitude, width, speed, phase, isMainPath);
    }

    /// <summary>
    /// Picks a kind by its chance. The same trouble never comes twice in a row on the main path:
    /// two fragile meteors would leave no way back, and two icy ones no control at all.
    /// </summary>
    private MeteorKind PickKind(FieldMix mix, MeteorKind? previous)
    {
        var roll = (float)_random.NextDouble();
        var kind = roll < mix.Fragile ? MeteorKind.Fragile
            : roll < mix.Fragile + mix.Slippery ? MeteorKind.Slippery
            : roll < mix.Fragile + mix.Slippery + mix.Booster ? MeteorKind.Booster
            : MeteorKind.Rock;
        return kind == previous ? MeteorKind.Rock : kind;
    }

    /// <summary>A random number in a range.</summary>
    private float Between(float min, float max) => min + (max - min) * (float)_random.NextDouble();

    /// <summary>True with the given probability.</summary>
    private bool Chance(float probability) => _random.NextDouble() < probability;
}
