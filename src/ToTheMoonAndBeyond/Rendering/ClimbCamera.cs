using Microsoft.Xna.Framework;
using ToTheMoonAndBeyond.Core;

namespace ToTheMoonAndBeyond.Rendering;

/// <summary>
/// Converts world positions into virtual-screen positions. This is the only place that knows
/// that altitude grows upward while screens count downward.
/// </summary>
public sealed class ClimbCamera
{
    /// <summary>Screen X of the left side of the column.</summary>
    public const float FieldLeft = (GameInfo.VirtualWidth - ClimbWorld.FieldWidth) / 2f;

    /// <summary>Screen X of the right side of the column.</summary>
    public const float FieldRight = FieldLeft + ClimbWorld.FieldWidth;

    /// <summary>Altitude of the bottom of the screen.</summary>
    public float Bottom { get; private set; } = -ClimbWorld.ViewBelowPeak;

    /// <summary>Displacement of the whole image, in pixels, for the screen shake.</summary>
    public Vector2 Shake { get; set; }

    /// <summary>
    /// Follows the highest point reached. It never comes down, and it needs no smoothing: the
    /// peak already moves as smoothly as the explorer.
    /// </summary>
    /// <param name="climb">The climb on screen.</param>
    public void Follow(IClimbView climb) => Bottom = climb.FallLine;

    /// <summary>Screen position of a world position.</summary>
    /// <param name="world">X in the column and altitude.</param>
    public Vector2 ToScreen(System.Numerics.Vector2 world) => ToScreen(world.X, world.Y);

    /// <summary>Screen position of a world position.</summary>
    /// <param name="x">X in the column.</param>
    /// <param name="altitude">Altitude.</param>
    public Vector2 ToScreen(float x, float altitude) =>
        new Vector2(FieldLeft + x, GameInfo.VirtualHeight - (altitude - Bottom)) + Shake;
}
