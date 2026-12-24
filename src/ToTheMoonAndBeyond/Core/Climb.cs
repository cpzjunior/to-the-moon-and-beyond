using System;
using System.Collections.Generic;
using System.Numerics;
using ToTheMoonAndBeyond.Core.Events;

namespace ToTheMoonAndBeyond.Core;

/// <summary>Stages of a climb.</summary>
public enum ClimbPhase
{
    /// <summary>3, 2, 1: the explorer waits on the ground.</summary>
    Countdown,

    /// <summary>The climb itself.</summary>
    Climbing,

    /// <summary>It ended; <see cref="Climb.Result"/> is set.</summary>
    Over,
}

/// <summary>What a controller may see of a climb. Read-only, so a controller cannot cheat by changing it.</summary>
public interface IClimbView
{
    /// <summary>Rules in use.</summary>
    ClimbRules Rules { get; }

    /// <summary>The explorer.</summary>
    Explorer Explorer { get; }

    /// <summary>Meteors around the explorer.</summary>
    IReadOnlyList<Meteor> Meteors { get; }

    /// <summary>Seconds since the climb started.</summary>
    float Time { get; }

    /// <summary>Highest altitude reached.</summary>
    float Peak { get; }

    /// <summary>Bottom of the screen: falling below it ends the climb.</summary>
    float FallLine { get; }
}

/// <summary>
/// One climb, from the countdown to the end: the only place where the rules of the game live.
/// It knows nothing about screens or sounds; it publishes events and others react.
/// </summary>
public sealed class Climb : IClimbView
{
    /// <summary>Length of the countdown, in seconds.</summary>
    public const float CountdownSeconds = 3f;

    /// <summary>The escape warning comes when this many seconds are left.</summary>
    public const float EscapeWarningSeconds = 10f;

    private readonly IEventBus _events;
    private readonly MeteorField _field;
    private readonly BounceTimer _timer;
    private MeteorKind _lastKind = MeteorKind.Rock;
    private int _bounces;
    private int _superBounces;
    private int _chain;
    private int _bestChain;
    private bool _lastBounceWasSuper = true;
    private bool _warned;

    /// <summary>Creates a climb waiting for its countdown.</summary>
    /// <param name="rules">Rules of the climb.</param>
    /// <param name="seed">Seed of the meteor field.</param>
    /// <param name="events">Where the climb tells what happens.</param>
    public Climb(ClimbRules rules, int seed, IEventBus events)
    {
        Rules = rules;
        _events = events;
        _field = new MeteorField(rules, seed);
        _timer = new BounceTimer(rules.Pogo);
        Explorer = new Explorer(rules.Pogo);
    }

    /// <inheritdoc />
    public ClimbRules Rules { get; }

    /// <inheritdoc />
    public Explorer Explorer { get; }

    /// <inheritdoc />
    public IReadOnlyList<Meteor> Meteors => _field.Meteors;

    /// <inheritdoc />
    public float Time { get; private set; }

    /// <inheritdoc />
    public float Peak { get; private set; }

    /// <inheritdoc />
    public float FallLine => Peak - ClimbWorld.ViewBelowPeak;

    /// <summary>Current phase.</summary>
    public ClimbPhase Phase { get; private set; } = ClimbPhase.Countdown;

    /// <summary>Seconds left in the countdown.</summary>
    public float CountdownLeft { get; private set; } = CountdownSeconds;

    /// <summary>Super Bounces in a row right now.</summary>
    public int Chain => _chain;

    /// <summary>True while the bounce button is ignored after a mistimed press.</summary>
    public bool IsBounceLocked => _timer.IsLocked;

    /// <summary>Altitude of the cheese, or null in an endless climb.</summary>
    public float? CheeseAltitude => Rules.Cheese?.AltitudeAt(Time);

    /// <summary>Seconds until the cheese escapes, or null in an endless climb.</summary>
    public float? CheeseSecondsLeft => Rules.Cheese is { } cheese ? MathF.Max(0f, cheese.SecondsToEscape - Time) : null;

    /// <summary>Final numbers; null until the climb is over.</summary>
    public ClimbResult? Result { get; private set; }

    /// <summary>Advances the climb by one step.</summary>
    /// <param name="deltaSeconds">Step duration (1/60 s in the game).</param>
    /// <param name="command">What the controller asks for.</param>
    public void Update(float deltaSeconds, ExplorerCommand command)
    {
        if (Phase == ClimbPhase.Over)
        {
            return;
        }

        if (Phase == ClimbPhase.Countdown)
        {
            UpdateCountdown(deltaSeconds);
            return;
        }

        Time += deltaSeconds;
        JudgePress(_timer.Update(deltaSeconds, command.Bounce));

        var before = Explorer.Position.Y;
        Explorer.Step(deltaSeconds, command.Move);
        if (Explorer.Velocity.Y < 0f)
        {
            LandOnFirstSurface(before);
        }

        Peak = MathF.Max(Peak, Explorer.Position.Y);
        _field.AdvanceTo(Peak);
        CheckEnd();
    }

    /// <summary>Ends the climb through the normal path, for the debug keys.</summary>
    /// <param name="victory">True to catch the cheese, false to fall.</param>
    public void ForceEnd(bool victory)
    {
        if (Phase != ClimbPhase.Over)
        {
            End(victory ? ClimbOutcome.CheeseCaught : ClimbOutcome.Fell);
        }
    }

    /// <summary>Counts down and gives the first jump.</summary>
    private void UpdateCountdown(float deltaSeconds)
    {
        CountdownLeft = MathF.Max(0f, CountdownLeft - deltaSeconds);
        if (CountdownLeft > 0f)
        {
            return;
        }

        Phase = ClimbPhase.Climbing;
        Explorer.Bounce(0f, Rules.Pogo.BounceSpeed, slippery: false);
        _events.Publish(new ClimbStarted());
    }

    /// <summary>Reacts to what the timer says about a press.</summary>
    private void JudgePress(PressResult press)
    {
        if (press == PressResult.LateSuper)
        {
            // The plain bounce already happened: add only the speed that was missing.
            var pogo = Rules.Pogo;
            var missing = pogo.SpeedOf(_lastKind, isSuper: true) - pogo.SpeedOf(_lastKind, isSuper: false);
            Explorer.Velocity += new Vector2(0f, missing);
            CountSuper();
        }
        else if (press == PressResult.Mistimed)
        {
            _events.Publish(new BounceMistimed(Explorer.Position));
        }
    }

    /// <summary>
    /// Finds the highest surface crossed in this step and bounces on it. Comparing the position
    /// before and after the step (a <i>swept</i> test) makes it impossible to fall through a
    /// meteor, however thin it is or however fast the fall.
    /// </summary>
    private void LandOnFirstSurface(float before)
    {
        var after = Explorer.Position.Y;
        Meteor? landed = null;
        foreach (var meteor in _field.Meteors)
        {
            var crossed = before >= meteor.Altitude && after < meteor.Altitude;
            if (crossed && meteor.IsUnder(Explorer.Position.X, Time) && (landed is null || meteor.Altitude > landed.Altitude))
            {
                landed = meteor;
            }
        }

        if (landed is not null)
        {
            BounceOn(landed.Kind, landed.Altitude);
            if (landed.Kind == MeteorKind.Fragile)
            {
                landed.Break();
                _events.Publish(new MeteorBroke(new Vector2(landed.XAt(Time), landed.Altitude), landed.Width));
            }
        }
        else if (after < 0f && FallLine < 0f)
        {
            // The surface of the Moon catches beginners until it leaves the screen.
            BounceOn(MeteorKind.Rock, 0f);
        }
    }

    /// <summary>Applies a bounce and tells everyone.</summary>
    private void BounceOn(MeteorKind kind, float altitude)
    {
        // The previous plain bounce can no longer be upgraded: its chain ends here.
        if (!_lastBounceWasSuper)
        {
            _chain = 0;
        }

        var isSuper = _timer.Land();
        _lastKind = kind;
        _lastBounceWasSuper = false;
        _bounces++;
        Explorer.Bounce(altitude, Rules.Pogo.SpeedOf(kind, isSuper), kind == MeteorKind.Slippery);
        _events.Publish(new ExplorerBounced(kind, Explorer.Position));
        if (isSuper)
        {
            CountSuper();
        }
    }

    /// <summary>Counts a Super Bounce and its chain.</summary>
    private void CountSuper()
    {
        _lastBounceWasSuper = true;
        _superBounces++;
        _chain++;
        _bestChain = Math.Max(_bestChain, _chain);
        _events.Publish(new SuperBounced(Explorer.Position, _chain));
    }

    /// <summary>Checks the three endings and the escape warning.</summary>
    private void CheckEnd()
    {
        // Reaching the cheese is checked first: on a tie, the explorer wins.
        if (CheeseAltitude is { } cheese && Explorer.Position.Y >= cheese)
        {
            End(ClimbOutcome.CheeseCaught);
        }
        else if (Explorer.Position.Y < FallLine)
        {
            End(ClimbOutcome.Fell);
        }
        else if (CheeseSecondsLeft is { } left)
        {
            if (left <= 0f)
            {
                End(ClimbOutcome.CheeseLost);
            }
            else if (!_warned && left <= EscapeWarningSeconds)
            {
                _warned = true;
                _events.Publish(new CheeseEscaping(left));
            }
        }
    }

    /// <summary>Freezes the numbers and announces the end.</summary>
    private void End(ClimbOutcome outcome)
    {
        Phase = ClimbPhase.Over;
        Result = new ClimbResult(outcome, ClimbWorld.ToMeters(Peak), Time, _bounces, _superBounces, _bestChain);
        _events.Publish(new ClimbOver(Result));
    }
}
