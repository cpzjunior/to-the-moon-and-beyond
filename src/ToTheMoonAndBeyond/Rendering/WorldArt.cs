using System;
using Microsoft.Xna.Framework;
using ToTheMoonAndBeyond.Core;

namespace ToTheMoonAndBeyond.Rendering;

/// <summary>
/// Draws space, the Moon, the meteors and the cheese with primitive shapes. Every kind of
/// meteor differs in shape as well as in color, so nobody depends on telling colors apart.
/// </summary>
public static class WorldArt
{
    private static readonly Color Outline = new(20, 18, 30);

    /// <summary>
    /// A repeatable pseudo-random number for decoration. Art uses it instead of
    /// <see cref="Random"/>, because a random choice inside Draw would change every frame.
    /// </summary>
    /// <param name="n">Any number.</param>
    public static int Hash(int n)
    {
        unchecked
        {
            var h = (uint)n * 2654435761u;
            h ^= h >> 15;
            h *= 2246822519u;
            h ^= h >> 13;
            return (int)(h & 0x7FFFFFFF);
        }
    }

    /// <summary>Draws the sky, the stars and the distant Earth.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="palette">Colors of the stage.</param>
    /// <param name="altitude">Altitude of the bottom of the screen; far layers move slower (parallax).</param>
    /// <param name="progress">0 near the ground, 1 far above.</param>
    /// <param name="time">Seconds, for the twinkling.</param>
    public static void DrawSky(Renderer renderer, SkyPalette palette, float altitude, float progress, float time)
    {
        var t = Math.Clamp(progress, 0f, 1f);
        var top = Color.Lerp(palette.Low, palette.High, t);
        var bottom = Color.Lerp(palette.Glow, palette.High, t);
        renderer.FillVerticalGradient(new Rectangle(0, 0, renderer.Width, renderer.Height), top, bottom);

        DrawStars(renderer, altitude, time);

        // The Earth hangs in the sky and sinks slowly while the explorer rises.
        var earth = new Vector2(860f, 170f + altitude * 0.03f);
        if (earth.Y < renderer.Height + 80f)
        {
            renderer.FillCircle(earth, 62f, new Color(120, 170, 255) * 0.12f);
            renderer.FillCircle(earth, 52f, new Color(52, 110, 190));
            renderer.FillEllipse(earth + new Vector2(-16f, -14f), 22f, 13f, new Color(86, 158, 96), 0.5f);
            renderer.FillEllipse(earth + new Vector2(16f, 16f), 14f, 20f, new Color(86, 158, 96), -0.3f);
            renderer.FillEllipse(earth + new Vector2(6f, -30f), 22f, 5f, Color.White * 0.7f, 0.1f);
            renderer.FillEllipse(earth + new Vector2(-14f, 26f), 24f, 5f, Color.White * 0.6f, -0.1f);
        }
    }

    /// <summary>Draws two layers of stars that scroll at different speeds.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="altitude">Altitude of the bottom of the screen.</param>
    /// <param name="time">Seconds, for the twinkling.</param>
    public static void DrawStars(Renderer renderer, float altitude, float time)
    {
        for (var i = 0; i < 110; i++)
        {
            var hash = Hash(i + 11);
            var near = i % 3 == 0;
            var x = hash % renderer.Width;
            var y = Modulo(hash / 1500 % renderer.Height + altitude * (near ? 0.12f : 0.05f), renderer.Height);
            var twinkle = 0.55f + 0.35f * MathF.Sin(time * (1f + i % 5 * 0.3f) + i);
            renderer.FillCircle(new Vector2(x, y), near ? 1.9f : 1.2f, Color.White * twinkle);
        }
    }

    /// <summary>Draws the surface of the Moon.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="camera">Converts the altitude.</param>
    public static void DrawGround(Renderer renderer, ClimbCamera camera)
    {
        var top = camera.ToScreen(0f, 0f).Y;
        if (top > renderer.Height + 80f)
        {
            return;
        }

        var ground = new Color(186, 186, 198);
        for (var i = 0; i < 7; i++)
        {
            renderer.FillDome(new Vector2(i * 215f, top + 2f), 150f, 26f + Hash(i) % 34, new Color(116, 116, 134));
        }

        renderer.FillRect(0f, top, renderer.Width, renderer.Height + 100f, ground);
        renderer.FillRect(0f, top, renderer.Width, 5f, new Color(222, 222, 232));
        for (var i = 0; i < 14; i++)
        {
            var center = new Vector2(Hash(i + 50) % renderer.Width, top + 40f + Hash(i + 90) % 300);
            var radius = 18f + Hash(i + 130) % 34;
            renderer.FillEllipse(center, radius, radius * 0.34f, new Color(150, 150, 166));
            renderer.FillEllipse(center + new Vector2(0f, 3f), radius * 0.86f, radius * 0.24f, new Color(166, 166, 180));
        }
    }

    /// <summary>Draws a meteor.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="center">Center of its top, on screen.</param>
    /// <param name="meteor">What to draw.</param>
    /// <param name="palette">Colors of the stage.</param>
    /// <param name="time">Seconds, for the animations.</param>
    public static void DrawMeteor(Renderer renderer, Vector2 center, Meteor meteor, SkyPalette palette, float time)
    {
        var half = meteor.Width / 2f;
        var body = meteor.Kind switch
        {
            MeteorKind.Booster => new Color(238, 138, 62),
            MeteorKind.Fragile => new Color(150, 104, 78),
            MeteorKind.Slippery => new Color(150, 214, 240),
            _ => palette.Rock,
        };
        var dark = Color.Lerp(body, Outline, 0.42f);
        var light = Color.Lerp(body, Color.White, 0.45f);
        var seed = (int)meteor.Altitude;

        if (meteor.IsDrifting)
        {
            // Little jets on both sides announce that this one moves.
            var flicker = 5f + 3f * MathF.Sin(time * 18f + seed);
            renderer.FillEllipse(center + new Vector2(-half - 5f, 15f), 9f + flicker, 4f, new Color(255, 214, 120) * 0.65f);
            renderer.FillEllipse(center + new Vector2(half + 5f, 15f), 9f + flicker, 4f, new Color(255, 214, 120) * 0.65f);
        }

        // A lumpy body below a flat top: the flat line is exactly where the pogo stick lands.
        renderer.FillEllipse(center + new Vector2(0f, 13f), half, 19f, dark);
        renderer.FillEllipse(center + new Vector2(-half * 0.32f, 19f), half * 0.5f, 17f, dark);
        renderer.FillEllipse(center + new Vector2(half * 0.36f, 17f), half * 0.42f, 15f, dark);
        renderer.FillEllipse(center + new Vector2(0f, 10f), half * 0.97f, 13f, body);
        renderer.FillRect(center.X - half * 0.86f, center.Y, half * 1.72f, 5f, light);

        switch (meteor.Kind)
        {
            case MeteorKind.Booster:
                DrawChevrons(renderer, center, time);
                break;
            case MeteorKind.Fragile:
                DrawCracks(renderer, center, half);
                break;
            case MeteorKind.Slippery:
                DrawIce(renderer, center, half, seed);
                break;
            default:
                for (var i = 0; i < 3; i++)
                {
                    var x = (Hash(seed + i) % 1000 / 1000f - 0.5f) * half * 1.3f;
                    renderer.FillEllipse(center + new Vector2(x, 12f + i * 3f), 7f + i * 2f, 3.5f, dark * 0.7f);
                }

                break;
        }
    }

    /// <summary>Draws the runaway cheese.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="center">Center, on screen.</param>
    /// <param name="scale">Size multiplier.</param>
    /// <param name="time">Seconds, for the glow.</param>
    public static void DrawCheese(Renderer renderer, Vector2 center, float scale, float time)
    {
        var glow = 0.14f + 0.05f * MathF.Sin(time * 3f);
        renderer.FillCircle(center, 58f * scale, new Color(255, 220, 110) * glow);
        renderer.FillCircle(center, 42f * scale, new Color(255, 220, 110) * glow);

        // A wheel of cheese seen at an angle: rind, side and top.
        renderer.FillEllipse(center + new Vector2(0f, 9f) * scale, 34f * scale, 22f * scale, new Color(206, 138, 34));
        renderer.FillEllipse(center - new Vector2(0f, 3f) * scale, 34f * scale, 22f * scale, new Color(255, 206, 74));
        renderer.FillEllipse(center - new Vector2(0f, 5f) * scale, 29f * scale, 17f * scale, new Color(255, 224, 118));
        var hole = new Color(222, 160, 48);
        renderer.FillEllipse(center + new Vector2(-12f, -8f) * scale, 6f * scale, 4f * scale, hole);
        renderer.FillEllipse(center + new Vector2(9f, -11f) * scale, 4f * scale, 3f * scale, hole);
        renderer.FillEllipse(center + new Vector2(5f, 2f) * scale, 7f * scale, 4.5f * scale, hole);
        renderer.FillEllipse(center + new Vector2(-15f, 3f) * scale, 3.5f * scale, 2.5f * scale, hole);
    }

    /// <summary>Draws a five-pointed star.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="center">Center of the star.</param>
    /// <param name="radius">Distance from the center to a point.</param>
    /// <param name="color">Fill color.</param>
    public static void DrawStar(Renderer renderer, Vector2 center, float radius, Color color)
    {
        // Each arm is a stack of shorter and shorter bars from the center to the tip.
        const int bars = 10;
        for (var arm = 0; arm < 5; arm++)
        {
            var angle = -MathF.PI / 2f + arm * MathF.Tau / 5f;
            var direction = new Vector2(MathF.Cos(angle), MathF.Sin(angle));
            for (var i = 0; i < bars; i++)
            {
                var along = (i + 0.5f) / bars;
                var width = radius * 0.6f * (1f - along) + 1f;
                renderer.FillRotatedRect(center + direction * radius * along, radius / bars + 1f, width, color, angle);
            }
        }

        renderer.FillCircle(center, radius * 0.42f, color);
    }

    /// <summary>Two arrows pointing up that pulse: "this one throws you high".</summary>
    private static void DrawChevrons(Renderer renderer, Vector2 center, float time)
    {
        for (var i = 0; i < 2; i++)
        {
            var lift = MathF.Abs(MathF.Sin(time * 4f)) * 3f;
            var tip = center + new Vector2(0f, 7f + i * 9f - lift);
            renderer.DrawLine(tip + new Vector2(-13f, 8f), tip, new Color(255, 246, 190), 4f);
            renderer.DrawLine(tip + new Vector2(13f, 8f), tip, new Color(255, 246, 190), 4f);
        }
    }

    /// <summary>Dark cracks across the whole rock.</summary>
    private static void DrawCracks(Renderer renderer, Vector2 center, float half)
    {
        for (var i = -1; i <= 1; i++)
        {
            var x = i * half * 0.5f;
            var a = center + new Vector2(x - 5f, 0f);
            var b = center + new Vector2(x + 5f, 9f);
            var c = center + new Vector2(x - 3f, 17f);
            var d = center + new Vector2(x + 4f, 27f);
            renderer.DrawLine(a, b, Outline, 3f);
            renderer.DrawLine(b, c, Outline, 3f);
            renderer.DrawLine(c, d, Outline, 2f);
        }
    }

    /// <summary>A shiny top and icicles below.</summary>
    private static void DrawIce(Renderer renderer, Vector2 center, float half, int seed)
    {
        renderer.FillRect(center.X - half * 0.9f, center.Y - 2f, half * 1.8f, 5f, Color.White);
        renderer.DrawLine(center + new Vector2(-half * 0.4f, 16f), center + new Vector2(-half * 0.2f, 7f), Color.White * 0.8f, 3f);
        renderer.DrawLine(center + new Vector2(-half * 0.25f, 18f), center + new Vector2(-half * 0.08f, 9f), Color.White * 0.6f, 2f);
        for (var i = 0; i < 5; i++)
        {
            var x = (i - 2) * half * 0.34f;
            var length = 9f + Hash(seed + i) % 10;
            for (var j = 0; j < 3; j++)
            {
                renderer.FillRect(center.X + x - 3f + j, center.Y + 25f + j * length / 3f, 6f - j * 2f, length / 3f + 1f, new Color(206, 240, 255));
            }
        }
    }

    /// <summary>A modulo that never returns a negative number.</summary>
    private static float Modulo(float value, float size)
    {
        var result = value % size;
        return result < 0f ? result + size : result;
    }
}
