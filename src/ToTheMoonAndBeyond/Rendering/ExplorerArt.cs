using System;
using Microsoft.Xna.Framework;

namespace ToTheMoonAndBeyond.Rendering;

/// <summary>Draws the explorer and the pogo stick with primitive shapes.</summary>
public static class ExplorerArt
{
    private static readonly Color Suit = new(240, 242, 250);
    private static readonly Color SuitShade = new(188, 194, 214);
    private static readonly Color Pole = new(226, 74, 74);
    private static readonly Color Metal = new(158, 164, 184);
    private static readonly Color Visor = new(44, 60, 104);

    /// <summary>Draws the explorer.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="foot">Tip of the pogo stick, on screen.</param>
    /// <param name="facing">-1 for left, 1 for right.</param>
    /// <param name="tilt">Lean in radians; positive leans right.</param>
    /// <param name="sinceBounce">Seconds since the last bounce, for the spring.</param>
    /// <param name="falling">True while going down: the arms go up in panic.</param>
    /// <param name="scale">Size multiplier.</param>
    public static void Draw(Renderer renderer, Vector2 foot, int facing, float tilt, float sinceBounce, bool falling, float scale = 1f)
    {
        // The spring is fully compressed at the bounce and stretches back within 0.18 s.
        var squash = MathF.Max(0f, 1f - sinceBounce / 0.18f);
        var springLength = 17f - 11f * squash;
        var cos = MathF.Cos(tilt);
        var sin = MathF.Sin(tilt);

        // Everything is placed relative to the foot, X right and Y up, then rotated and scaled.
        Vector2 At(float x, float up) => foot + new Vector2(x * cos + up * sin, x * sin - up * cos) * scale;
        void Line(Vector2 a, Vector2 b, Color color, float width) => renderer.DrawLine(a, b, color, width * scale);
        void Ball(Vector2 center, float radiusX, float radiusY, Color color) => renderer.FillEllipse(center, radiusX * scale, radiusY * scale, color, tilt);

        Ball(At(0f, 2f), 7f, 3.5f, Metal);
        const int coils = 5;
        for (var i = 0; i < coils; i++)
        {
            var low = 3f + springLength * i / coils;
            var high = 3f + springLength * (i + 1) / coils;
            Line(At(i % 2 == 0 ? -5f : 5f, low), At(i % 2 == 0 ? 5f : -5f, high), Metal, 2.5f);
        }

        var pedal = 3f + springLength;
        Line(At(0f, pedal), At(0f, pedal + 46f), Pole, 5f);
        Line(At(-12f, pedal + 2f), At(12f, pedal + 2f), Pole, 5f);
        Line(At(-12f, pedal + 44f), At(12f, pedal + 44f), Pole, 5f);

        var hips = pedal + 18f - 4f * squash;

        // Backpack behind, legs, body, arms, helmet.
        Ball(At(-9f * facing, hips + 14f), 7f, 12f, SuitShade);
        Line(At(-5f, hips), At(-8f, pedal + 5f), SuitShade, 7f);
        Line(At(5f, hips), At(8f, pedal + 5f), Suit, 7f);
        Ball(At(0f, hips + 11f), 11f, 14f, Suit);
        renderer.FillRotatedRect(At(4f * facing, hips + 12f), 7f * scale, 5f * scale, new Color(90, 170, 230), tilt);

        if (falling)
        {
            Line(At(-9f, hips + 18f), At(-20f, hips + 32f), Suit, 6f);
            Line(At(9f, hips + 18f), At(10f, pedal + 45f), Suit, 6f);
            Ball(At(-20f, hips + 33f), 4f, 4f, Pole);
        }
        else
        {
            Line(At(-9f, hips + 18f), At(-10f, pedal + 45f), Suit, 6f);
            Line(At(9f, hips + 18f), At(10f, pedal + 45f), Suit, 6f);
        }

        var head = hips + 35f;
        Ball(At(0f, head), 15f, 15f, Suit);
        Ball(At(4f * facing, head), 10.5f, 9.5f, Visor);
        Ball(At(6f * facing, head + 3.5f), 4f, 2.5f, Color.White * 0.75f);
        Line(At(-7f * facing, head + 12f), At(-10f * facing, head + 22f), Metal, 2f);
        Ball(At(-10f * facing, head + 23f), 3f, 3f, Pole);
    }
}
