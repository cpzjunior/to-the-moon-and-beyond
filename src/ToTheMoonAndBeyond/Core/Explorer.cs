using System;
using System.Numerics;

namespace ToTheMoonAndBeyond.Core;

/// <summary>What a controller wants in one step. The same limits apply to every device and to the bot.</summary>
/// <param name="Move">Sideways steering, from -1 (left) to 1 (right). Partial values steer slower.</param>
/// <param name="Bounce">True on the step the bounce button goes down.</param>
public readonly record struct ExplorerCommand(float Move, bool Bounce);

/// <summary>The clumsy explorer on the pogo stick: position, speed and grip.</summary>
public sealed class Explorer
{
    private readonly PogoRules _rules;

    /// <summary>Creates the explorer standing on the ground, in the middle of the column.</summary>
    /// <param name="rules">Physics of the pogo stick.</param>
    public Explorer(PogoRules rules)
    {
        _rules = rules;
        Position = new Vector2(ClimbWorld.FieldWidth / 2f, 0f);
    }

    /// <summary>X and altitude of the foot of the pogo stick.</summary>
    public Vector2 Position { get; internal set; }

    /// <summary>Speed in units/s; positive Y goes up.</summary>
    public Vector2 Velocity { get; internal set; }

    /// <summary>True after bouncing on ice, until the next landing.</summary>
    public bool IsSliding { get; internal set; }

    /// <summary>Seconds since the last bounce, for the squash animation.</summary>
    public float SinceBounce { get; private set; } = 10f;

    /// <summary>-1 or 1: the side the explorer looks at.</summary>
    public int Facing { get; private set; } = 1;

    /// <summary>
    /// Moves one step with semi-implicit Euler: first the speed changes, then the position moves
    /// with the new speed.
    /// </summary>
    /// <param name="deltaSeconds">Step duration.</param>
    /// <param name="move">Steering from -1 to 1; larger values are clamped.</param>
    internal void Step(float deltaSeconds, float move)
    {
        var steering = Math.Clamp(move, -1f, 1f);
        var velocityX = SteerSpeed(Velocity.X, steering, deltaSeconds);
        var velocityY = MathF.Max(Velocity.Y - _rules.Gravity * deltaSeconds, -_rules.MaxFallSpeed);

        Velocity = new Vector2(velocityX, velocityY);
        Position = new Vector2(
            ClimbWorld.Wrap(Position.X + velocityX * deltaSeconds),
            Position.Y + velocityY * deltaSeconds);

        SinceBounce += deltaSeconds;
        if (MathF.Abs(steering) > 0.1f)
        {
            Facing = steering < 0f ? -1 : 1;
        }
    }

    /// <summary>Bounces off a surface.</summary>
    /// <param name="altitude">Altitude of the surface.</param>
    /// <param name="speed">New upward speed.</param>
    /// <param name="slippery">True if the surface is icy.</param>
    internal void Bounce(float altitude, float speed, bool slippery)
    {
        // The speed is replaced, not added: a bounce feels the same after a long or a short fall.
        Position = new Vector2(Position.X, altitude);
        Velocity = new Vector2(Velocity.X, speed);
        IsSliding = slippery;
        SinceBounce = 0f;
    }

    /// <summary>Moves the sideways speed toward the one the player asks for.</summary>
    private float SteerSpeed(float current, float steering, float deltaSeconds)
    {
        var target = steering * _rules.MoveSpeed;
        float rate;
        if (steering == 0f)
        {
            // On ice, letting go does not brake: the momentum stays.
            rate = IsSliding ? 0f : _rules.MoveBraking;
        }
        else
        {
            rate = _rules.MoveAcceleration * (IsSliding ? _rules.SlipperyControl : 1f);
        }

        var change = rate * deltaSeconds;
        return current < target ? MathF.Min(target, current + change) : MathF.Max(target, current - change);
    }
}
