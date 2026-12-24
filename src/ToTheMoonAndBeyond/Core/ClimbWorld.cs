using System;

namespace ToTheMoonAndBeyond.Core;

/// <summary>
/// Units and geometry of the world. One unit is one pixel of the virtual screen, X grows to the
/// right and <b>altitude grows upward</b> (screens do the opposite; only the camera flips it).
/// </summary>
public static class ClimbWorld
{
    /// <summary>Width of the column of space the explorer climbs. Leaving one side enters by the other.</summary>
    public const float FieldWidth = 720f;

    /// <summary>World units per meter shown to the player.</summary>
    public const float UnitsPerMeter = 50f;

    /// <summary>
    /// How far below the highest point reached the screen ends. Falling past it ends the climb.
    /// It must stay larger than any gap between meteors, or a fair jump could end off-screen.
    /// </summary>
    public const float ViewBelowPeak = 400f;

    /// <summary>How far above the highest point reached the screen shows.</summary>
    public const float ViewAbovePeak = 320f;

    /// <summary>Half of the width of the foot of the pogo stick, added to a meteor's half width on landing.</summary>
    public const float FootHalfWidth = 14f;

    /// <summary>Brings an X position back into the column, from 0 (included) to <see cref="FieldWidth"/>.</summary>
    /// <param name="x">Any X position.</param>
    public static float Wrap(float x)
    {
        var wrapped = x % FieldWidth;
        if (wrapped < 0f)
        {
            wrapped += FieldWidth;
        }

        // A tiny negative number plus the width can round up to the width itself.
        return wrapped >= FieldWidth ? 0f : wrapped;
    }

    /// <summary>
    /// Shortest signed way from one X to another, going through the side of the screen when that
    /// is closer. The result is never larger than half of the column.
    /// </summary>
    /// <param name="from">Start.</param>
    /// <param name="to">Destination.</param>
    public static float ShortestOffset(float from, float to)
    {
        var offset = Wrap(to - from);
        return offset > FieldWidth / 2f ? offset - FieldWidth : offset;
    }

    /// <summary>Altitude in whole meters, as shown on screen.</summary>
    /// <param name="altitude">Altitude in world units.</param>
    public static int ToMeters(float altitude) => (int)MathF.Floor(MathF.Max(0f, altitude) / UnitsPerMeter);
}
