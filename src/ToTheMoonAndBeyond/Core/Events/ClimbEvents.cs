using System.Numerics;

namespace ToTheMoonAndBeyond.Core.Events;

/// <summary>How a climb ended.</summary>
public enum ClimbOutcome
{
    /// <summary>The explorer reached the cheese.</summary>
    CheeseCaught,

    /// <summary>The explorer fell below the screen.</summary>
    Fell,

    /// <summary>The cheese was lost forever in space.</summary>
    CheeseLost,
}

/// <summary>The countdown ended: the explorer jumps.</summary>
public sealed record ClimbStarted;

/// <summary>The explorer bounced.</summary>
/// <param name="Kind">Meteor landed on; the ground counts as rock.</param>
/// <param name="Position">Where the foot touched.</param>
public sealed record ExplorerBounced(MeteorKind Kind, Vector2 Position);

/// <summary>A bounce was well timed. Published after <see cref="ExplorerBounced"/>, up to a few frames later.</summary>
/// <param name="Position">Where the explorer is.</param>
/// <param name="Chain">Super Bounces in a row, this one included.</param>
public sealed record SuperBounced(Vector2 Position, int Chain);

/// <summary>The bounce button was pressed too early and is ignored for a moment.</summary>
/// <param name="Position">Where the explorer is.</param>
public sealed record BounceMistimed(Vector2 Position);

/// <summary>A fragile meteor broke.</summary>
/// <param name="Position">Center of its top.</param>
/// <param name="Width">Width of its top.</param>
public sealed record MeteorBroke(Vector2 Position, float Width);

/// <summary>The cheese is about to escape. Published once per climb.</summary>
/// <param name="SecondsLeft">Time left to reach it.</param>
public sealed record CheeseEscaping(float SecondsLeft);

/// <summary>Final numbers of a climb.</summary>
/// <param name="Outcome">How it ended.</param>
/// <param name="Meters">Highest altitude reached; this is the score.</param>
/// <param name="Seconds">Duration.</param>
/// <param name="Bounces">Landings.</param>
/// <param name="SuperBounces">Well-timed landings.</param>
/// <param name="BestChain">Most Super Bounces in a row.</param>
public sealed record ClimbResult(ClimbOutcome Outcome, int Meters, float Seconds, int Bounces, int SuperBounces, int BestChain)
{
    /// <summary>True if the cheese was caught.</summary>
    public bool IsVictory => Outcome == ClimbOutcome.CheeseCaught;
}

/// <summary>The climb is over.</summary>
/// <param name="Result">Final numbers.</param>
public sealed record ClimbOver(ClimbResult Result);
