using System;

namespace ToTheMoonAndBeyond.Core.Controllers;

/// <summary>How well a bot plays.</summary>
/// <param name="AimError">Typical sideways error when aiming at a meteor, in units.</param>
/// <param name="ReactionSeconds">Delay between a bounce and the first steering.</param>
/// <param name="SuperChance">How often it tries a Super Bounce (0 to 1).</param>
/// <param name="TimingError">Typical error of the press, in seconds.</param>
public sealed record BotProfile(float AimError, float ReactionSeconds, float SuperChance, float TimingError)
{
    /// <summary>A newcomer: sloppy aim, slow, rarely tries the timing.</summary>
    public static BotProfile Weak { get; } = new(48f, 0.35f, 0.25f, 0.14f);

    /// <summary>Someone who played for an evening.</summary>
    public static BotProfile Medium { get; } = new(28f, 0.22f, 0.6f, 0.08f);

    /// <summary>Someone who mastered the pogo stick.</summary>
    public static BotProfile Strong { get; } = new(12f, 0.12f, 0.9f, 0.04f);
}

/// <summary>
/// An automatic player. It is not an opponent and never appears in the game: it exists to
/// measure the difficulty of the stages by playing hundreds of climbs in the tests.
/// </summary>
/// <remarks>
/// After every bounce it picks the highest meteor it can reach and aims at where that meteor
/// <i>will</i> be. Its mistakes come from its profile, never from hidden rules: it presses the
/// same buttons as a player.
/// </remarks>
public sealed class BotController : IExplorerController
{
    private const float HeightMargin = 12f;

    private readonly BotProfile _profile;
    private readonly Random _random;
    private Meteor? _target;
    private float _aimError;
    private float _pressLead;
    private bool _wantsSuper;
    private bool _pressed;
    private float _lastVelocityY;
    private float _sinceDecision;

    /// <summary>Creates a bot.</summary>
    /// <param name="profile">How well it plays.</param>
    /// <param name="random">Source of its mistakes; seed it to replay a climb.</param>
    public BotController(BotProfile profile, Random random)
    {
        _profile = profile;
        _random = random;
    }

    /// <inheritdoc />
    public ExplorerCommand GetCommand(IClimbView climb, float deltaSeconds)
    {
        var explorer = climb.Explorer;
        _sinceDecision += deltaSeconds;

        // The vertical speed only grows on a bounce (or on a late Super Bounce).
        if (explorer.Velocity.Y > _lastVelocityY + 1f)
        {
            Decide(climb);
        }
        else if (_target is { } missed && explorer.Velocity.Y < 0f && explorer.Position.Y < missed.Altitude)
        {
            // Flew past the target: look for something else on the way down.
            ChooseTarget(climb);
        }

        _lastVelocityY = explorer.Velocity.Y;
        return new ExplorerCommand(Steer(climb), PressNow(climb));
    }

    /// <summary>A new jump: new target, new mistakes.</summary>
    private void Decide(IClimbView climb)
    {
        _sinceDecision = 0f;
        _pressed = false;
        _wantsSuper = _random.NextDouble() < _profile.SuperChance;

        // Aims for the middle of the early window; the error may push it out on either side.
        _pressLead = climb.Rules.Pogo.EarlyWindow / 2f + Gaussian() * _profile.TimingError;
        ChooseTarget(climb);
    }

    /// <summary>Picks the highest meteor within reach, preferring boosters slightly.</summary>
    private void ChooseTarget(IClimbView climb)
    {
        var explorer = climb.Explorer;
        var pogo = climb.Rules.Pogo;
        var bestScore = float.NegativeInfinity;
        _target = null;

        foreach (var meteor in climb.Meteors)
        {
            var height = meteor.Altitude - explorer.Position.Y;
            var seconds = pogo.FallTimeTo(explorer.Velocity.Y, height + HeightMargin);
            if (meteor.IsBroken || seconds <= 0f || meteor.Altitude <= climb.FallLine)
            {
                continue;
            }

            var offset = MathF.Abs(ClimbWorld.ShortestOffset(explorer.Position.X, meteor.XAt(climb.Time + seconds)));
            var available = MathF.Max(0f, seconds - _profile.ReactionSeconds);
            var isReachable = offset - meteor.Width / 3f <= pogo.SidewaysReach(available, explorer.IsSliding) * 0.9f;
            var score = height + (meteor.Kind == MeteorKind.Booster ? 150f : 0f) - (isReachable ? 0f : 5000f + offset * 10f);
            if (score > bestScore)
            {
                bestScore = score;
                _target = meteor;
            }
        }

        _aimError = Gaussian() * _profile.AimError;
    }

    /// <summary>Steers toward the target, more gently when close, so it does not overshoot.</summary>
    private float Steer(IClimbView climb)
    {
        if (_target is not { } target || _sinceDecision < _profile.ReactionSeconds)
        {
            return 0f;
        }

        var explorer = climb.Explorer;
        var seconds = SecondsToTarget(climb, target);
        var offset = ClimbWorld.ShortestOffset(explorer.Position.X, target.XAt(climb.Time + seconds) + _aimError);

        // On ice the brakes are weak, so it must look farther ahead.
        var lookAhead = explorer.IsSliding ? 0.45f : 0.1f;
        return Math.Clamp((offset - explorer.Velocity.X * lookAhead) / 40f, -1f, 1f);
    }

    /// <summary>True on the step the bot presses the bounce button.</summary>
    private bool PressNow(IClimbView climb)
    {
        if (!_wantsSuper || _pressed || climb.Explorer.Velocity.Y >= 0f || _target is not { } target)
        {
            return false;
        }

        if (SecondsToTarget(climb, target) > _pressLead)
        {
            return false;
        }

        _pressed = true;
        return true;
    }

    /// <summary>Time until the explorer comes down to the target's height.</summary>
    private static float SecondsToTarget(IClimbView climb, Meteor target) => climb.Rules.Pogo.FallTimeTo(
        climb.Explorer.Velocity.Y,
        target.Altitude - climb.Explorer.Position.Y);

    /// <summary>A bell-curve random number (Box-Muller): small mistakes are common, big ones rare.</summary>
    private float Gaussian()
    {
        var u = 1.0 - _random.NextDouble();
        var v = _random.NextDouble();
        return (float)(Math.Sqrt(-2.0 * Math.Log(u)) * Math.Cos(2.0 * Math.PI * v));
    }
}
