using System;

namespace ToTheMoonAndBeyond.Core;

/// <summary>
/// Physics of the pogo stick. The defaults are the whole game's feel: every stage shares them,
/// so what the player learns in the first stage stays true in the last one.
/// </summary>
public sealed record PogoRules
{
    /// <summary>The default pogo stick.</summary>
    public static PogoRules Default { get; } = new();

    /// <summary>Downward acceleration, in units/s². Low, because this is the Moon.</summary>
    public float Gravity { get; init; } = 900f;

    /// <summary>Upward speed of a plain bounce, in units/s.</summary>
    public float BounceSpeed { get; init; } = 750f;

    /// <summary>Fastest fall, in units/s. Keeps long falls readable.</summary>
    public float MaxFallSpeed { get; init; } = 900f;

    /// <summary>Bounce speed multiplier of a well-timed press.</summary>
    public float SuperMultiplier { get; init; } = 1.3f;

    /// <summary>Bounce speed multiplier of a <see cref="MeteorKind.Booster"/>.</summary>
    public float BoosterMultiplier { get; init; } = 1.45f;

    /// <summary>Limit when a Super Bounce happens on a booster, so the explorer never leaves the generated field behind.</summary>
    public float MaxMultiplier { get; init; } = 1.7f;

    /// <summary>A press up to this long before landing counts, in seconds.</summary>
    public float EarlyWindow { get; init; } = 0.12f;

    /// <summary>A press up to this long after landing still counts, in seconds.</summary>
    public float LateWindow { get; init; } = 0.06f;

    /// <summary>After a mistimed press the button is ignored for this long, in seconds. Pressing meanwhile starts the wait again, so mashing never pays.</summary>
    public float MistimedLockout { get; init; } = 0.35f;

    /// <summary>Fastest sideways speed, in units/s.</summary>
    public float MoveSpeed { get; init; } = 380f;

    /// <summary>Sideways acceleration while steering, in units/s².</summary>
    public float MoveAcceleration { get; init; } = 2200f;

    /// <summary>Sideways deceleration when the player lets go, in units/s².</summary>
    public float MoveBraking { get; init; } = 1600f;

    /// <summary>Fraction of <see cref="MoveAcceleration"/> left after bouncing on ice, until the next landing.</summary>
    public float SlipperyControl { get; init; } = 0.25f;

    /// <summary>Upward speed of a bounce.</summary>
    /// <param name="kind">Meteor landed on.</param>
    /// <param name="isSuper">True for a Super Bounce.</param>
    public float SpeedOf(MeteorKind kind, bool isSuper)
    {
        var multiplier = (kind == MeteorKind.Booster ? BoosterMultiplier : 1f) * (isSuper ? SuperMultiplier : 1f);
        return BounceSpeed * MathF.Min(multiplier, MaxMultiplier);
    }

    /// <summary>Height reached by a jump: h = v² / 2g.</summary>
    /// <param name="speed">Upward speed at the start.</param>
    public float HeightOf(float speed) => speed * speed / (2f * Gravity);

    /// <summary>
    /// Seconds a jump takes to come back down to a height above its start, or 0 if it never gets there.
    /// </summary>
    /// <param name="speed">Upward speed at the start (may be negative when already falling).</param>
    /// <param name="height">Height of the landing point relative to the start.</param>
    /// <remarks>
    /// Solves height = v·t - g·t²/2 and keeps the later root: the first one is the way up, when
    /// the explorer passes through the meteor. The speed limit of the fall is ignored.
    /// </remarks>
    public float FallTimeTo(float speed, float height)
    {
        var discriminant = speed * speed - 2f * Gravity * height;
        return discriminant < 0f ? 0f : MathF.Max(0f, (speed + MathF.Sqrt(discriminant)) / Gravity);
    }

    /// <summary>
    /// Farthest sideways distance covered in a time, starting from rest: accelerate to
    /// <see cref="MoveSpeed"/>, then keep it.
    /// </summary>
    /// <param name="seconds">Time available.</param>
    /// <param name="slippery">True after bouncing on ice, when steering is weaker.</param>
    public float SidewaysReach(float seconds, bool slippery)
    {
        var acceleration = MoveAcceleration * (slippery ? SlipperyControl : 1f);
        var rampSeconds = MoveSpeed / acceleration;
        return seconds <= rampSeconds
            ? acceleration * seconds * seconds / 2f
            : MoveSpeed * (seconds - rampSeconds / 2f);
    }
}

/// <summary>
/// What the meteor field looks like at one point of the climb. The field blends from one mix to
/// another as the explorer rises, which is how difficulty grows.
/// </summary>
/// <param name="GapMin">Smallest vertical distance between two steps of the main path.</param>
/// <param name="GapMax">Largest vertical distance between two steps of the main path.</param>
/// <param name="Width">Width of the meteors.</param>
/// <param name="Fragile">Chance (0 to 1) of a meteor that breaks.</param>
/// <param name="Slippery">Chance of an icy meteor.</param>
/// <param name="Booster">Chance of a booster.</param>
/// <param name="Drifting">Chance of any meteor drifting sideways.</param>
/// <param name="Extra">Chance of a second meteor beside a step, off the main path.</param>
public sealed record FieldMix(
    float GapMin,
    float GapMax,
    float Width,
    float Fragile = 0f,
    float Slippery = 0f,
    float Booster = 0f,
    float Drifting = 0f,
    float Extra = 0f)
{
    /// <summary>Blends two mixes.</summary>
    /// <param name="from">Mix at 0.</param>
    /// <param name="to">Mix at 1.</param>
    /// <param name="amount">Blend position; clamped to 0..1.</param>
    public static FieldMix Lerp(FieldMix from, FieldMix to, float amount)
    {
        var t = Math.Clamp(amount, 0f, 1f);
        float Mix(float a, float b) => a + (b - a) * t;
        return new FieldMix(
            Mix(from.GapMin, to.GapMin),
            Mix(from.GapMax, to.GapMax),
            Mix(from.Width, to.Width),
            Mix(from.Fragile, to.Fragile),
            Mix(from.Slippery, to.Slippery),
            Mix(from.Booster, to.Booster),
            Mix(from.Drifting, to.Drifting),
            Mix(from.Extra, to.Extra));
    }
}

/// <summary>How the cheese runs away.</summary>
/// <param name="HeadStart">Altitude of the cheese when the climb starts.</param>
/// <param name="Speed">How fast it floats up, in units/s.</param>
/// <param name="EscapeAltitude">Altitude where it is lost forever in space.</param>
public sealed record CheeseRules(float HeadStart, float Speed, float EscapeAltitude)
{
    /// <summary>Time limit of the climb: how long the cheese takes to escape.</summary>
    public float SecondsToEscape => (EscapeAltitude - HeadStart) / Speed;

    /// <summary>
    /// Altitude of the cheese. A pure function of time: nothing to update, nothing to drift
    /// apart between a replay and the original.
    /// </summary>
    /// <param name="seconds">Seconds since the climb started.</param>
    public float AltitudeAt(float seconds) => MathF.Min(EscapeAltitude, HeadStart + Speed * MathF.Max(0f, seconds));
}

/// <summary>All the rules of one climb. A new stage is a new value of this record, never a new <c>if</c>.</summary>
/// <param name="Start">Meteor field near the ground.</param>
/// <param name="End">Meteor field at <paramref name="RampAltitude"/> and above.</param>
/// <param name="RampAltitude">Altitude where the difficulty stops growing.</param>
/// <param name="Cheese">The cheese to chase, or null in an endless climb.</param>
public sealed record ClimbRules(FieldMix Start, FieldMix End, float RampAltitude, CheeseRules? Cheese)
{
    /// <summary>Physics of the pogo stick.</summary>
    public PogoRules Pogo { get; init; } = PogoRules.Default;

    /// <summary>The endless climb: starts gentle and, 300 meters later, uses everything at once.</summary>
    public static ClimbRules Endless { get; } = new(
        new FieldMix(110f, 170f, 128f, Booster: 0.06f, Extra: 0.5f),
        new FieldMix(180f, 258f, 84f, Fragile: 0.24f, Slippery: 0.2f, Booster: 0.08f, Drifting: 0.45f, Extra: 0.15f),
        RampAltitude: 15000f,
        Cheese: null);

    /// <summary>The meteor field at an altitude.</summary>
    /// <param name="altitude">Altitude in world units.</param>
    public FieldMix MixAt(float altitude) => FieldMix.Lerp(Start, End, altitude / RampAltitude);
}
