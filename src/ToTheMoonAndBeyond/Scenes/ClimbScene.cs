using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using ToTheMoonAndBeyond.Audio;
using ToTheMoonAndBeyond.Core;
using ToTheMoonAndBeyond.Core.Controllers;
using ToTheMoonAndBeyond.Core.Events;
using ToTheMoonAndBeyond.Core.Progression;
using ToTheMoonAndBeyond.Input;
using ToTheMoonAndBeyond.Rendering;
using ToTheMoonAndBeyond.Settings;
using ToTheMoonAndBeyond.UI;

namespace ToTheMoonAndBeyond.Scenes;

/// <summary>
/// Hosts one <see cref="Climb"/>: feeds it commands, turns its events into sounds and effects,
/// and draws it. The rules live in Core, not here.
/// </summary>
public sealed class ClimbScene : Scene
{
    private const float MaxDeltaSeconds = 1f / 30f;
    private const float OverDelaySeconds = 1.5f;

    /// <summary>The timing ring appears this long before the landing.</summary>
    private const float GuideSeconds = 0.55f;

    private readonly ClimbSetup _setup;
    private readonly EventBus _events = new();
    private readonly Climb _climb;
    private readonly ClimbCamera _camera = new();
    private readonly ClimbEffects _effects = new();
    private readonly ClimbHud _hud;
    private readonly SkyPalette _palette;
    private readonly Menu _pauseMenu;
    private readonly List<IDisposable> _subscriptions = new();

    private IExplorerController _player = null!;
    private ClimbReward? _reward;
    private bool _paused;
    private float _time;
    private float _overElapsed;
    private int _lastBeep = -1;

    /// <summary>Creates the climb described by the setup, with a new random field.</summary>
    /// <param name="services">Shared game services.</param>
    /// <param name="setup">What to play.</param>
    public ClimbScene(GameServices services, ClimbSetup setup)
        : base(services)
    {
        _setup = setup;
        _climb = new Climb(setup.Rules, GameServices.NewSeed(), _events);
        _hud = new ClimbHud(services, setup);
        _palette = SkyPalette.Of(setup.Stage?.Id);

        _pauseMenu = new Menu { Top = 320f, OnBack = Resume }
            .Add(new ButtonItem(() => Text.Get("pause.resume"), Resume))
            .Add(new ButtonItem(() => Text.Get("pause.restart"), () => Services.Scenes.Switch(new ClimbScene(Services, _setup))))
            .Add(new ButtonItem(() => Text.Get("pause.options"), () => Services.Scenes.Switch(new OptionsScene(Services, this))))
            .Add(new ButtonItem(() => Text.Get("pause.quit"), () => Services.Scenes.Switch(new MainMenuScene(Services))));
    }

    /// <inheritdoc />
    public override bool PlaysMenuMusic => _paused;

    /// <inheritdoc />
    public override void Enter()
    {
        // Re-read on every entry: the player may have changed the controls in pause, options.
        _player = ExplorerControllerFactory.Create(Services.Settings.Control, Input);

        _subscriptions.Add(_events.Subscribe<ClimbStarted>(_ => Services.Audio.Play(SoundCue.Go)));
        _subscriptions.Add(_events.Subscribe<ExplorerBounced>(OnBounced));
        _subscriptions.Add(_events.Subscribe<SuperBounced>(OnSuperBounced));
        _subscriptions.Add(_events.Subscribe<BounceMistimed>(_ => Services.Audio.Play(SoundCue.Mistimed)));
        _subscriptions.Add(_events.Subscribe<MeteorBroke>(OnMeteorBroke));
        _subscriptions.Add(_events.Subscribe<CheeseEscaping>(OnCheeseEscaping));
        _subscriptions.Add(_events.Subscribe<ClimbOver>(OnClimbOver));
    }

    /// <inheritdoc />
    public override void Exit()
    {
        foreach (var subscription in _subscriptions)
        {
            subscription.Dispose();
        }

        _subscriptions.Clear();
        Services.SetMouseVisible(true);
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        var dt = MathF.Min(deltaSeconds, MaxDeltaSeconds);

        // With the mouse, the pointer is where the explorer goes: it must stay visible.
        Services.SetMouseVisible(_paused || Services.Settings.Control == ControlScheme.Mouse);

        if (_paused)
        {
            _pauseMenu.Update(Input, Services.Audio);
            return;
        }

        if ((Input.Pause || PauseButtonTapped()) && _climb.Phase != ClimbPhase.Over)
        {
            Pause();
            return;
        }

        if (GameInfo.IsDebugBuild && (Input.DebugForceWin || Input.DebugForceLoss))
        {
            _climb.ForceEnd(Input.DebugForceWin);
        }

        _climb.Update(dt, _player.GetCommand(_climb, dt));
        _time += dt;
        BeepCountdown();
        _camera.Follow(_climb);
        _effects.Update(dt);
        _hud.Update(dt);

        if (_climb.Phase == ClimbPhase.Over && _climb.Result is { } result && _reward is { } reward)
        {
            _overElapsed += dt;
            if (_overElapsed > OverDelaySeconds)
            {
                Services.Scenes.Switch(new ResultScene(Services, _setup, result, reward));
            }
        }
    }

    /// <inheritdoc />
    public override void Draw(Renderer renderer)
    {
        _camera.Shake = _effects.ShakeOffset;
        var rampAltitude = _climb.Rules.Cheese?.EscapeAltitude ?? _climb.Rules.RampAltitude;
        WorldArt.DrawSky(renderer, _palette, _camera.Bottom, _climb.Peak / rampAltitude, _time);
        WorldArt.DrawGround(renderer, _camera);

        foreach (var meteor in _climb.Meteors)
        {
            if (!meteor.IsBroken)
            {
                DrawWrapped(meteor.XAt(_climb.Time), meteor.Altitude, meteor.Width, at => WorldArt.DrawMeteor(renderer, at, meteor, _palette, _time));
            }
        }

        DrawCheese(renderer);
        _effects.DrawParticles(renderer, _camera);
        DrawExplorer(renderer);
        _effects.DrawTexts(renderer);
        _hud.Draw(renderer, _climb);
        DrawTouchControls(renderer);
        DrawMessages(renderer);

        if (GameInfo.IsDebugBuild)
        {
            renderer.DrawText(renderer.UiFont, Text.Get("debug.hint"), new Vector2(12f, 698f), renderer.Theme.TextDim * 0.8f, TextAlign.Left, 0.42f);
        }

        if (_paused)
        {
            ScreenDrawing.Dim(renderer);
            ScreenDrawing.DrawTitle(renderer, Text.Get("pause.title"), 180f);
            _pauseMenu.Draw(renderer);
        }
    }

    /// <summary>Opens the pause menu, unless the climb is over or already paused.</summary>
    public void Pause()
    {
        if (_paused || _climb.Phase == ClimbPhase.Over)
        {
            return;
        }

        _paused = true;
        _pauseMenu.Select(0);
        Services.Audio.Play(SoundCue.MenuBack);
    }

    /// <summary>True on the frame a finger taps the pause button.</summary>
    private bool PauseButtonTapped() => Input.Touches.Any(touch => touch.Started && TouchLayout.IsOnPause(touch.Position));

    /// <summary>The pause button and, only while a finger is down, the stick.</summary>
    private void DrawTouchControls(Renderer renderer)
    {
        if (Services.Settings.Control != ControlScheme.Touch && !Input.UsingTouch)
        {
            return;
        }

        if (!_paused && _player is TouchExplorerController { Stick: { IsHeld: true } stick })
        {
            DrawRing(renderer, stick.Center, TouchStick.Radius, Color.White * 0.3f, 4f);
            renderer.FillCircle(stick.Finger, 24f, Color.White * 0.3f);
        }

        var theme = renderer.Theme;
        renderer.FillCircle(TouchLayout.Pause, TouchLayout.PauseRadius, theme.TextDim * 0.4f);
        renderer.FillRect(TouchLayout.Pause.X - 10f, TouchLayout.Pause.Y - 11f, 7f, 22f, theme.Text);
        renderer.FillRect(TouchLayout.Pause.X + 3f, TouchLayout.Pause.Y - 11f, 7f, 22f, theme.Text);
    }

    /// <summary>
    /// Draws something once, or twice when it touches a side of the column, so it leaves by one
    /// side while it enters by the other.
    /// </summary>
    private void DrawWrapped(float x, float altitude, float width, Action<Vector2> draw)
    {
        draw(_camera.ToScreen(x, altitude));
        if (x < width)
        {
            draw(_camera.ToScreen(x + ClimbWorld.FieldWidth, altitude));
        }
        else if (x > ClimbWorld.FieldWidth - width)
        {
            draw(_camera.ToScreen(x - ClimbWorld.FieldWidth, altitude));
        }
    }

    /// <summary>The explorer and, under the pogo stick, the ring that teaches the timing.</summary>
    private void DrawExplorer(Renderer renderer)
    {
        var explorer = _climb.Explorer;
        var tilt = explorer.Velocity.X / _climb.Rules.Pogo.MoveSpeed * 0.22f;
        var falling = explorer.Velocity.Y < -60f;
        DrawWrapped(explorer.Position.X, explorer.Position.Y, 60f, at => ExplorerArt.Draw(renderer, at, explorer.Facing, tilt, explorer.SinceBounce, falling));

        if (!Services.Settings.TimingGuide || _climb.Phase != ClimbPhase.Climbing || SecondsToLanding() is not { } seconds || seconds > GuideSeconds)
        {
            return;
        }

        // The ring closes as the landing gets near and lights up when a press would count.
        var isOpen = seconds <= _climb.Rules.Pogo.EarlyWindow;
        var color = _climb.IsBounceLocked ? renderer.Theme.Bad * 0.5f : isOpen ? renderer.Theme.Accent : renderer.Theme.Text * 0.45f;
        DrawRing(renderer, _camera.ToScreen(explorer.Position), 14f + 60f * seconds / GuideSeconds, color, isOpen ? 5f : 3f);
    }

    /// <summary>
    /// Time until the surface right below is reached, or null when there is none or the explorer
    /// is still rising.
    /// </summary>
    private float? SecondsToLanding()
    {
        var explorer = _climb.Explorer;
        if (explorer.Velocity.Y >= 0f)
        {
            return null;
        }

        float? surface = _climb.FallLine < 0f ? 0f : null;
        foreach (var meteor in _climb.Meteors)
        {
            if (meteor.Altitude <= explorer.Position.Y && meteor.IsUnder(explorer.Position.X, _climb.Time) && (surface is null || meteor.Altitude > surface))
            {
                surface = meteor.Altitude;
            }
        }

        return surface is { } altitude
            ? _climb.Rules.Pogo.FallTimeTo(explorer.Velocity.Y, altitude - explorer.Position.Y)
            : null;
    }

    /// <summary>A circle outline made of short lines.</summary>
    private static void DrawRing(Renderer renderer, Vector2 center, float radius, Color color, float thickness)
    {
        const int segments = 28;
        var previous = center + new Vector2(radius, 0f);
        for (var i = 1; i <= segments; i++)
        {
            var angle = i * MathF.Tau / segments;
            var next = center + new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * radius;
            renderer.DrawLine(previous, next, color, thickness);
            previous = next;
        }
    }

    /// <summary>The cheese, swaying; once caught, it flies into the explorer's arms.</summary>
    private void DrawCheese(Renderer renderer)
    {
        if (_climb.CheeseAltitude is not { } altitude)
        {
            return;
        }

        var sway = MathF.Sin(_time * 0.8f) * 150f;
        var position = _camera.ToScreen(ClimbWorld.FieldWidth / 2f + sway, altitude + 30f);
        if (_climb.Result is { } result)
        {
            if (result.IsVictory)
            {
                var arms = _camera.ToScreen(_climb.Explorer.Position) - new Vector2(0f, 50f);
                position = Vector2.Lerp(position, arms, MathF.Min(1f, _overElapsed * 2.5f));
            }
            else if (result.Outcome == ClimbOutcome.CheeseLost)
            {
                position.Y -= _overElapsed * 500f;
            }
        }

        if (position.Y > -80f)
        {
            WorldArt.DrawCheese(renderer, position, 1f, _time);
        }
    }

    /// <summary>Countdown with the controls, or the final word.</summary>
    private void DrawMessages(Renderer renderer)
    {
        if (_climb.Phase == ClimbPhase.Countdown)
        {
            var number = ((int)MathF.Ceiling(_climb.CountdownLeft)).ToString(Text.Culture);
            ScreenDrawing.DrawShadowedText(renderer, renderer.ScoreFont, number, new Vector2(640f, 90f), renderer.Theme.Accent, 1f);

            var help = Text.Get($"control.help.{Services.Settings.Control.ToString().ToLowerInvariant()}");
            renderer.FillRect(ClimbCamera.FieldLeft, 480f, ClimbWorld.FieldWidth, 150f, Color.Black * 0.55f);
            renderer.DrawWrapped(renderer.UiFont, help, 640f, 492f, 680f, renderer.Theme.Text, 0.68f);
            renderer.DrawWrapped(renderer.UiFont, Text.Get("climb.hint"), 640f, 560f, 680f, renderer.Theme.Accent, 0.68f);
        }
        else if (_climb.Result is { } result)
        {
            var color = result.IsVictory ? renderer.Theme.Good : renderer.Theme.Bad;
            var word = Text.Get($"outcome.{result.Outcome}");
            var scale = ScreenDrawing.FitScale(renderer, renderer.TitleFont, word, 0.9f, ClimbWorld.FieldWidth - 40f);
            ScreenDrawing.DrawShadowedText(renderer, renderer.TitleFont, word, new Vector2(640f, 110f), color, scale);
        }
    }

    /// <summary>A beep at 3, 2 and 1.</summary>
    private void BeepCountdown()
    {
        var number = (int)MathF.Ceiling(_climb.CountdownLeft);
        if (_climb.Phase == ClimbPhase.Countdown && number != _lastBeep && number is >= 1 and <= 3)
        {
            _lastBeep = number;
            Services.Audio.Play(SoundCue.Countdown);
        }
    }

    /// <summary>Each surface has its own sound and dust.</summary>
    private void OnBounced(ExplorerBounced bounce)
    {
        var (cue, color, count) = bounce.Kind switch
        {
            MeteorKind.Booster => (SoundCue.Booster, new Color(255, 170, 90), 14),
            MeteorKind.Slippery => (SoundCue.Ice, new Color(210, 240, 255), 8),
            _ => (SoundCue.Bounce, new Color(200, 200, 212), 6),
        };
        Services.Audio.Play(cue, pan: PanOf(bounce.Position.X));
        if (Services.Settings.VisualEffects)
        {
            _effects.Burst(bounce.Position, count, color, 130f, 14f, 4f);
        }
    }

    /// <summary>A brighter sound for each link of the chain, sparks and a word.</summary>
    private void OnSuperBounced(SuperBounced super)
    {
        Services.Audio.Play(SoundCue.SuperBounce, pitch: MathF.Min(0.6f, (super.Chain - 1) * 0.1f), pan: PanOf(super.Position.X));
        var word = super.Chain > 1 ? Text.Format("climb.superChain", super.Chain) : Text.Get("climb.super");
        _effects.AddText(_camera.ToScreen(super.Position) - new Vector2(0f, 130f), word, Services.Renderer.Theme.Accent, 0.85f);
        if (Services.Settings.VisualEffects)
        {
            _effects.Burst(super.Position, 20, Services.Renderer.Theme.Accent, 260f, 10f, 5f);
            _effects.Shake(5f);
        }
    }

    /// <summary>Crumbling noise and shards.</summary>
    private void OnMeteorBroke(MeteorBroke broken)
    {
        Services.Audio.Play(SoundCue.Break, pan: PanOf(broken.Position.X));
        if (Services.Settings.VisualEffects)
        {
            _effects.Burst(broken.Position, 22, new Color(150, 104, 78), 170f, broken.Width / 2f, 9f);
        }
    }

    /// <summary>The last seconds: an alarm and a word.</summary>
    private void OnCheeseEscaping(CheeseEscaping warning)
    {
        Services.Audio.Play(SoundCue.Warning);
        _effects.AddText(new Vector2(640f, 200f), Text.Get("climb.escaping"), Services.Renderer.Theme.Bad, 0.85f);
    }

    /// <summary>Records and saves the result; the scene switches a moment later.</summary>
    private void OnClimbOver(ClimbOver over)
    {
        _reward = _setup.Stage is { } stage
            ? Services.Progress.SubmitStage(stage, over.Result)
            : Services.Progress.SubmitEndless(over.Result);
        Services.SaveProgress();
        Services.Audio.Play(over.Result.IsVictory || _reward.IsNewRecord ? SoundCue.Victory : SoundCue.Defeat);
    }

    /// <summary>Left to right position as a stereo pan, kept gentle.</summary>
    private static float PanOf(float x) => (x / ClimbWorld.FieldWidth - 0.5f) * 0.8f;

    /// <summary>Leaves the pause menu.</summary>
    private void Resume() => _paused = false;
}
