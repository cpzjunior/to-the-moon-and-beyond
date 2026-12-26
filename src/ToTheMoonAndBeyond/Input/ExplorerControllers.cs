using System;
using System.Linq;
using Microsoft.Xna.Framework.Input;
using ToTheMoonAndBeyond.Core;
using ToTheMoonAndBeyond.Core.Controllers;
using ToTheMoonAndBeyond.Rendering;
using ToTheMoonAndBeyond.Settings;

namespace ToTheMoonAndBeyond.Input;

/// <summary>Creates the controller that matches the player's chosen <see cref="ControlScheme"/>.</summary>
public static class ExplorerControllerFactory
{
    /// <summary>Returns a controller for a scheme.</summary>
    /// <param name="scheme">Chosen device.</param>
    /// <param name="input">Shared input snapshot.</param>
    public static IExplorerController Create(ControlScheme scheme, InputState input) => scheme switch
    {
        ControlScheme.Mouse => new MouseExplorerController(input),
        ControlScheme.Gamepad => new GamePadExplorerController(input),
        ControlScheme.Touch => new TouchExplorerController(input),
        _ => new KeyboardExplorerController(input),
    };
}

/// <summary>A/D or the arrows steer while held; Space, W or Up presses the bounce button.</summary>
public sealed class KeyboardExplorerController : IExplorerController
{
    private readonly InputState _input;

    /// <summary>Creates the controller.</summary>
    /// <param name="input">Shared input snapshot.</param>
    public KeyboardExplorerController(InputState input)
    {
        _input = input;
    }

    /// <inheritdoc />
    public ExplorerCommand GetCommand(IClimbView climb, float deltaSeconds)
    {
        var left = _input.IsDown(Keys.A) || _input.IsDown(Keys.Left);
        var right = _input.IsDown(Keys.D) || _input.IsDown(Keys.Right);
        var bounce = _input.Pressed(Keys.Space) || _input.Pressed(Keys.W) || _input.Pressed(Keys.Up);

        // Both directions at once cancel out.
        return new ExplorerCommand((right ? 1f : 0f) - (left ? 1f : 0f), bounce);
    }
}

/// <summary>The explorer steers toward the pointer; the left button bounces.</summary>
public sealed class MouseExplorerController : IExplorerController
{
    private const float DeadZone = 6f;
    private const float FullSteeringDistance = 70f;

    private readonly InputState _input;

    /// <summary>Creates the controller.</summary>
    /// <param name="input">Shared input snapshot.</param>
    public MouseExplorerController(InputState input)
    {
        _input = input;
    }

    /// <inheritdoc />
    public ExplorerCommand GetCommand(IClimbView climb, float deltaSeconds)
    {
        // Straight toward the pointer, never through the side of the screen: with a pointer the
        // short way around would feel like running away from it.
        var offset = _input.MousePosition.X - ClimbCamera.FieldLeft - climb.Explorer.Position.X;
        var move = MathF.Abs(offset) < DeadZone ? 0f : Math.Clamp(offset / FullSteeringDistance, -1f, 1f);
        return new ExplorerCommand(move, _input.LeftClicked);
    }
}

/// <summary>Left stick (analog) or D-pad steers; A bounces.</summary>
public sealed class GamePadExplorerController : IExplorerController
{
    private const float DeadZone = 0.2f;

    private readonly InputState _input;

    /// <summary>Creates the controller.</summary>
    /// <param name="input">Shared input snapshot.</param>
    public GamePadExplorerController(InputState input)
    {
        _input = input;
    }

    /// <inheritdoc />
    public ExplorerCommand GetCommand(IClimbView climb, float deltaSeconds)
    {
        var stick = _input.Pad.ThumbSticks.Left.X;
        var move = MathF.Abs(stick) < DeadZone ? 0f : stick;
        if (_input.IsDown(Buttons.DPadLeft))
        {
            move = -1f;
        }
        else if (_input.IsDown(Buttons.DPadRight))
        {
            move = 1f;
        }

        return new ExplorerCommand(move, _input.Pressed(Buttons.A));
    }
}

/// <summary>
/// The left thumb steers, from anywhere on its half; a tap anywhere on the other half bounces. The
/// bounce counts when the finger lands, not when it leaves: the timing is the whole game.
/// </summary>
public sealed class TouchExplorerController : IExplorerController
{
    private readonly InputState _input;

    /// <summary>Creates the controller.</summary>
    /// <param name="input">Shared input snapshot.</param>
    public TouchExplorerController(InputState input)
    {
        _input = input;
    }

    /// <summary>The stick, which is also drawn.</summary>
    public TouchStick Stick { get; } = new(TouchLayout.IsOnStick);

    /// <inheritdoc />
    public ExplorerCommand GetCommand(IClimbView climb, float deltaSeconds)
    {
        var bounce = _input.Touches.Any(touch => touch.Started && TouchLayout.IsOnBounce(touch.Position));
        return new ExplorerCommand(Stick.Read(_input.Touches).X, bounce);
    }
}
