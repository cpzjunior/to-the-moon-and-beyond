namespace ToTheMoonAndBeyond.Core;

/// <summary>What a press of the bounce button meant.</summary>
public enum PressResult
{
    /// <summary>Nothing to tell: no press, an ignored one, or one waiting for the landing.</summary>
    None,

    /// <summary>The press came just after the landing and turns that bounce into a Super Bounce.</summary>
    LateSuper,

    /// <summary>The press came too early: the landing did not happen in time.</summary>
    Mistimed,
}

/// <summary>
/// Judges the timing of the bounce button. A press before the landing waits for it for a
/// moment (an <i>input buffer</i>); a press just after it still counts (a <i>grace period</i>).
/// Without both, a press that felt right would often be judged wrong by one frame.
/// </summary>
public sealed class BounceTimer
{
    private readonly PogoRules _rules;
    private float _sincePress = float.PositiveInfinity;
    private float _sinceLanding = float.PositiveInfinity;
    private float _lockout;
    private bool _pressPending;
    private bool _landingWasSuper;

    /// <summary>Creates the timer.</summary>
    /// <param name="rules">Sizes of the windows.</param>
    public BounceTimer(PogoRules rules)
    {
        _rules = rules;
    }

    /// <summary>True while the button is ignored after a mistimed press.</summary>
    public bool IsLocked => _lockout > 0f;

    /// <summary>Advances the clocks and judges a press. Call it before moving the explorer.</summary>
    /// <param name="deltaSeconds">Step duration.</param>
    /// <param name="pressed">True on the step the button went down.</param>
    public PressResult Update(float deltaSeconds, bool pressed)
    {
        _sincePress += deltaSeconds;
        _sinceLanding += deltaSeconds;
        _lockout -= deltaSeconds;

        if (pressed && IsLocked)
        {
            // Pressing again restarts the wait. Otherwise mashing would hit almost half of the
            // landings by chance; now it hits almost none.
            _lockout = _rules.MistimedLockout;
            return PressResult.None;
        }

        if (pressed && !_pressPending)
        {
            if (_sinceLanding <= _rules.LateWindow && !_landingWasSuper)
            {
                _landingWasSuper = true;
                return PressResult.LateSuper;
            }

            _pressPending = true;
            _sincePress = 0f;
            return PressResult.None;
        }

        if (_pressPending && _sincePress > _rules.EarlyWindow)
        {
            _pressPending = false;
            _lockout = _rules.MistimedLockout;
            return PressResult.Mistimed;
        }

        return PressResult.None;
    }

    /// <summary>Registers a landing and uses up a waiting press.</summary>
    /// <returns>True if the landing is a Super Bounce.</returns>
    public bool Land()
    {
        _landingWasSuper = _pressPending;
        _pressPending = false;
        _sinceLanding = 0f;
        return _landingWasSuper;
    }
}
