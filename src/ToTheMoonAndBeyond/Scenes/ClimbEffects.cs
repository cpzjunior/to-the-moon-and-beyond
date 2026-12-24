using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using ToTheMoonAndBeyond.Rendering;

namespace ToTheMoonAndBeyond.Scenes;

/// <summary>Particles, floating texts and screen shake. Decoration only: the rules never read it.</summary>
public sealed class ClimbEffects
{
    private const float TextSeconds = 1f;
    private const float ParticleGravity = 500f;

    private readonly List<Particle> _particles = new();
    private readonly List<FloatingText> _texts = new();
    private readonly Random _random = new();
    private float _shake;

    /// <summary>Displacement of the image for this frame, in pixels.</summary>
    public Vector2 ShakeOffset { get; private set; }

    /// <summary>A bit of dust or rock.</summary>
    private sealed class Particle
    {
        public System.Numerics.Vector2 Position;
        public System.Numerics.Vector2 Velocity;
        public Color Color;
        public float Size;
        public float Life;
        public float MaxLife;
    }

    /// <summary>A word that rises and fades.</summary>
    private sealed class FloatingText
    {
        public Vector2 Position;
        public string Text = string.Empty;
        public Color Color;
        public float Scale;
        public float Age;
    }

    /// <summary>Moves and removes the effects.</summary>
    /// <param name="deltaSeconds">Frame duration.</param>
    public void Update(float deltaSeconds)
    {
        foreach (var particle in _particles)
        {
            particle.Life -= deltaSeconds;
            particle.Velocity -= new System.Numerics.Vector2(0f, ParticleGravity * deltaSeconds);
            particle.Position += particle.Velocity * deltaSeconds;
        }

        _particles.RemoveAll(particle => particle.Life <= 0f);

        foreach (var text in _texts)
        {
            text.Age += deltaSeconds;
            text.Position.Y -= 60f * deltaSeconds;
        }

        _texts.RemoveAll(text => text.Age >= TextSeconds);

        // The offset is picked here, not in Draw, so a paused game stays still.
        _shake *= MathF.Exp(-9f * deltaSeconds);
        ShakeOffset = _shake < 0.3f
            ? Vector2.Zero
            : new Vector2((float)_random.NextDouble() - 0.5f, (float)_random.NextDouble() - 0.5f) * 2f * _shake;
    }

    /// <summary>Throws particles from a point.</summary>
    /// <param name="position">World position.</param>
    /// <param name="count">How many.</param>
    /// <param name="color">Their color.</param>
    /// <param name="speed">Typical speed, in units/s.</param>
    /// <param name="spread">Half of the width of the area they start from.</param>
    /// <param name="size">Largest radius.</param>
    public void Burst(System.Numerics.Vector2 position, int count, Color color, float speed, float spread, float size)
    {
        for (var i = 0; i < count; i++)
        {
            var angle = (float)_random.NextDouble() * MathF.PI;
            var life = 0.35f + (float)_random.NextDouble() * 0.45f;
            _particles.Add(new Particle
            {
                Position = position + new System.Numerics.Vector2(((float)_random.NextDouble() * 2f - 1f) * spread, 0f),
                Velocity = new System.Numerics.Vector2(MathF.Cos(angle), MathF.Sin(angle) * 0.7f) * speed * (0.4f + (float)_random.NextDouble() * 0.8f),
                Color = color,
                Size = size * (0.5f + (float)_random.NextDouble() * 0.5f),
                Life = life,
                MaxLife = life,
            });
        }
    }

    /// <summary>
    /// Shows a word that rises from a point of the screen. Not of the world: after a Super Bounce
    /// the camera climbs so fast that a word left behind would be gone before it is read.
    /// </summary>
    /// <param name="position">Screen position.</param>
    /// <param name="text">Already translated text.</param>
    /// <param name="color">Text color.</param>
    /// <param name="scale">Size multiplier.</param>
    public void AddText(Vector2 position, string text, Color color, float scale) =>
        _texts.Add(new FloatingText { Position = position, Text = text, Color = color, Scale = scale });

    /// <summary>Shakes the image.</summary>
    /// <param name="strength">Largest displacement, in pixels.</param>
    public void Shake(float strength) => _shake = MathF.Max(_shake, strength);

    /// <summary>Draws the particles.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="camera">Converts positions.</param>
    public void DrawParticles(Renderer renderer, ClimbCamera camera)
    {
        foreach (var particle in _particles)
        {
            renderer.FillCircle(camera.ToScreen(particle.Position), particle.Size, particle.Color * (particle.Life / particle.MaxLife));
        }
    }

    /// <summary>Draws the floating texts, kept inside the column.</summary>
    /// <param name="renderer">Where to draw.</param>
    public void DrawTexts(Renderer renderer)
    {
        foreach (var text in _texts)
        {
            var half = renderer.MeasureWidth(renderer.UiFont, text.Text, text.Scale) / 2f + 8f;
            var screen = text.Position;
            var x = Math.Clamp(screen.X, ClimbCamera.FieldLeft + half, ClimbCamera.FieldRight - half);
            var opacity = MathF.Min(1f, (TextSeconds - text.Age) * 2.5f);
            renderer.DrawText(renderer.UiFont, text.Text, new Vector2(x + 2f, screen.Y + 2f), Color.Black * (0.5f * opacity), TextAlign.Center, text.Scale);
            renderer.DrawText(renderer.UiFont, text.Text, new Vector2(x, screen.Y), text.Color * opacity, TextAlign.Center, text.Scale);
        }
    }
}
