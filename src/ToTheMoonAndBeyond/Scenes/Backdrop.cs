using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ToTheMoonAndBeyond.Core;
using ToTheMoonAndBeyond.Core.Progression;
using ToTheMoonAndBeyond.Rendering;

namespace ToTheMoonAndBeyond.Scenes;

/// <summary>
/// The space behind the menus: stars, drifting meteors and a piece of cheese floating by. It is
/// shared by every menu screen, so it never restarts when the player moves between them.
/// </summary>
public sealed class Backdrop
{
    private static readonly MeteorKind[] Kinds = { MeteorKind.Rock, MeteorKind.Slippery, MeteorKind.Rock, MeteorKind.Booster, MeteorKind.Fragile };

    private readonly Meteor[] _meteors;
    private float _time;

    /// <summary>Creates the backdrop for a screen size.</summary>
    /// <param name="width">Virtual screen width.</param>
    /// <param name="height">Virtual screen height.</param>
    public Backdrop(int width, int height)
    {
        Width = width;
        Height = height;
        _meteors = new Meteor[Kinds.Length];
        for (var i = 0; i < _meteors.Length; i++)
        {
            _meteors[i] = new Meteor(Kinds[i], 0f, i * 37f, 84f + i * 12f);
        }
    }

    /// <summary>Virtual screen width.</summary>
    public int Width { get; }

    /// <summary>Virtual screen height.</summary>
    public int Height { get; }

    /// <summary>Advances the animation.</summary>
    /// <param name="deltaSeconds">Frame duration.</param>
    public void Update(float deltaSeconds) => _time += deltaSeconds;

    /// <summary>Draws the stars, the meteors near the sides and the cheese.</summary>
    /// <param name="renderer">Where to draw.</param>
    public void Draw(Renderer renderer)
    {
        var theme = renderer.Theme;
        renderer.FillVerticalGradient(new Rectangle(0, 0, Width, Height), theme.Background, theme.BackgroundLow);
        WorldArt.DrawStars(renderer, _time * 60f, _time);

        var palette = SkyPalette.Of(StageId.Tranquility);
        for (var i = 0; i < _meteors.Length; i++)
        {
            // Meteors sink on both sides, away from the middle, where the menus are.
            var x = i % 2 == 0 ? 90f + i * 22f : Width - 80f - i * 24f;
            var y = (i * 190f + _time * (16f + i * 4f)) % (Height + 160f) - 80f;
            WorldArt.DrawMeteor(renderer, new Vector2(x, y), _meteors[i], palette, _time);
        }

        var cheese = new Vector2(1170f + MathF.Sin(_time * 0.6f) * 28f, 250f + MathF.Sin(_time * 0.9f) * 26f);
        WorldArt.DrawCheese(renderer, cheese, 1.1f, _time);
    }
}

/// <summary>Drawing helpers shared by every screen.</summary>
public static class ScreenDrawing
{
    /// <summary>Widest a centered text may be before it shrinks.</summary>
    private const float MaxTextWidth = 1200f;

    /// <summary>Darkens everything drawn so far, for overlays and pause screens.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="amount">0 (no change) to 1 (black).</param>
    public static void Dim(Renderer renderer, float amount = 0.65f) =>
        renderer.FillRect(0f, 0f, renderer.Width, renderer.Height, Color.Black * amount);

    /// <summary>Screen title in the standard position.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="title">Text of the title.</param>
    /// <param name="y">Top of the title.</param>
    public static void DrawTitle(Renderer renderer, string title, float y = 60f) =>
        DrawShadowedText(renderer, renderer.TitleFont, title, new Vector2(renderer.Width / 2f, y), renderer.Theme.Text, 0.8f);

    /// <summary>
    /// Centered text with a soft dark shadow, readable over the backdrop in every theme. Texts
    /// that would not fit shrink: translations have very different lengths.
    /// </summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="font">Font to use.</param>
    /// <param name="text">Text to draw.</param>
    /// <param name="position">Top center of the text.</param>
    /// <param name="color">Text color.</param>
    /// <param name="scale">Size multiplier.</param>
    public static void DrawShadowedText(Renderer renderer, SpriteFont font, string text, Vector2 position, Color color, float scale)
    {
        var fitted = FitScale(renderer, font, text, scale, MaxTextWidth);
        renderer.DrawText(font, text, position + new Vector2(3f, 3f), Color.Black * 0.35f, TextAlign.Center, fitted);
        renderer.DrawText(font, text, position, color, TextAlign.Center, fitted);
    }

    /// <summary>Small dim text centered near the bottom of the screen (hints, help).</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="text">Text to draw.</param>
    /// <param name="y">Top of the text.</param>
    public static void DrawFooter(Renderer renderer, string text, float y = 665f) =>
        renderer.DrawText(
            renderer.UiFont,
            text,
            new Vector2(renderer.Width / 2f, y),
            renderer.Theme.TextDim,
            TextAlign.Center,
            FitScale(renderer, renderer.UiFont, text, 0.7f, MaxTextWidth));

    /// <summary>The largest scale, up to the wanted one, that keeps a text within a width.</summary>
    /// <param name="renderer">Measures the text.</param>
    /// <param name="font">Font to use.</param>
    /// <param name="text">Text to measure.</param>
    /// <param name="scale">Wanted scale.</param>
    /// <param name="maxWidth">Widest the text may be.</param>
    public static float FitScale(Renderer renderer, SpriteFont font, string text, float scale, float maxWidth)
    {
        var width = renderer.MeasureWidth(font, text, scale);
        return width <= maxWidth ? scale : scale * maxWidth / width;
    }

    /// <summary>A row of three stars, the earned ones lit.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="center">Center of the row.</param>
    /// <param name="earned">How many are lit.</param>
    /// <param name="radius">Size of each star.</param>
    public static void DrawStars(Renderer renderer, Vector2 center, int earned, float radius)
    {
        for (var i = 0; i < 3; i++)
        {
            var color = i < earned ? renderer.Theme.Accent : Color.Lerp(renderer.Theme.Panel, renderer.Theme.TextDim, 0.35f);
            WorldArt.DrawStar(renderer, center + new Vector2((i - 1) * radius * 2.4f, 0f), radius, color);
        }
    }
}
