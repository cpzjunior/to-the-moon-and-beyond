using System;

namespace ToTheMoonAndBeyond.Core;

/// <summary>What happens when the pogo stick lands on a meteor.</summary>
public enum MeteorKind
{
    /// <summary>Plain rock: a normal bounce.</summary>
    Rock,

    /// <summary>Springy: a much higher bounce.</summary>
    Booster,

    /// <summary>Breaks upon contact: it gives one bounce and is gone.</summary>
    Fragile,

    /// <summary>Icy: the explorer keeps sliding and steers poorly until the next landing.</summary>
    Slippery,
}

/// <summary>A meteor: a platform that is solid only from above.</summary>
public sealed class Meteor
{
    /// <summary>Farthest a drifting meteor moves to each side of its base position.</summary>
    public const float DriftAmplitude = 80f;

    private readonly float _driftSpeed;
    private readonly float _driftPhase;

    /// <summary>Creates a meteor.</summary>
    /// <param name="kind">How it reacts to a landing.</param>
    /// <param name="baseX">Center of its movement (its X, when it does not drift).</param>
    /// <param name="altitude">Altitude of its top, where the pogo stick lands.</param>
    /// <param name="width">Width of its top.</param>
    /// <param name="driftSpeed">Angular speed of the sideways drift, in radians/s; 0 stays still.</param>
    /// <param name="driftPhase">Starting angle of the drift, so meteors do not move in step.</param>
    /// <param name="isMainPath">True for the steps of the path that is guaranteed to be climbable.</param>
    public Meteor(MeteorKind kind, float baseX, float altitude, float width, float driftSpeed = 0f, float driftPhase = 0f, bool isMainPath = true)
    {
        Kind = kind;
        BaseX = baseX;
        Altitude = altitude;
        Width = width;
        IsMainPath = isMainPath;
        _driftSpeed = driftSpeed;
        _driftPhase = driftPhase;
    }

    /// <summary>How it reacts to a landing.</summary>
    public MeteorKind Kind { get; }

    /// <summary>Center of its movement.</summary>
    public float BaseX { get; }

    /// <summary>Altitude of its top.</summary>
    public float Altitude { get; }

    /// <summary>Width of its top.</summary>
    public float Width { get; }

    /// <summary>True for the steps of the guaranteed path; false for the extras beside it.</summary>
    public bool IsMainPath { get; }

    /// <summary>True if it moves sideways.</summary>
    public bool IsDrifting => _driftSpeed != 0f;

    /// <summary>True after a fragile meteor was used.</summary>
    public bool IsBroken { get; private set; }

    /// <summary>
    /// Center at a moment. The drift is a pure function of time, so the field needs no update
    /// and a controller can ask where the meteor <i>will</i> be.
    /// </summary>
    /// <param name="seconds">Seconds since the climb started.</param>
    public float XAt(float seconds) => IsDrifting
        ? ClimbWorld.Wrap(BaseX + DriftAmplitude * MathF.Sin(_driftPhase + _driftSpeed * seconds))
        : BaseX;

    /// <summary>True if a pogo stick at an X position would touch the top.</summary>
    /// <param name="x">X of the explorer.</param>
    /// <param name="seconds">Seconds since the climb started.</param>
    public bool IsUnder(float x, float seconds) =>
        !IsBroken && MathF.Abs(ClimbWorld.ShortestOffset(XAt(seconds), x)) <= Width / 2f + ClimbWorld.FootHalfWidth;

    /// <summary>Marks the meteor as gone.</summary>
    internal void Break() => IsBroken = true;
}
