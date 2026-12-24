using System;
using Microsoft.Xna.Framework;
using ToTheMoonAndBeyond.Core.Events;
using ToTheMoonAndBeyond.Core.Progression;
using ToTheMoonAndBeyond.Rendering;
using ToTheMoonAndBeyond.UI;

namespace ToTheMoonAndBeyond.Scenes;

/// <summary>How a climb went: outcome, stars, numbers, records and what to do next.</summary>
public sealed class ResultScene : Scene
{
    private readonly ClimbSetup _setup;
    private readonly ClimbResult _result;
    private readonly ClimbReward _reward;
    private readonly Menu _menu;

    /// <summary>Creates the result screen.</summary>
    /// <param name="services">Shared game services.</param>
    /// <param name="setup">What was played.</param>
    /// <param name="result">Numbers of the climb.</param>
    /// <param name="reward">What it changed in the progress.</param>
    public ResultScene(GameServices services, ClimbSetup setup, ClimbResult result, ClimbReward reward)
        : base(services)
    {
        _setup = setup;
        _result = result;
        _reward = reward;

        _menu = new Menu { Top = 500f, RowHeight = 52f, OnBack = Leave };
        if (result.IsVictory && setup.Stage is { } stage && StageCatalog.After(stage.Id) is { } next)
        {
            _menu.Add(new ButtonItem(() => Text.Get("result.next"), () => Play(new ClimbSetup(next))));
        }

        _menu.Add(new ButtonItem(() => Text.Get("result.again"), () => Play(setup)));
        _menu.Add(new ButtonItem(() => Text.Get(setup.Stage is null ? "result.menu" : "result.stages"), Leave));
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        Services.Backdrop.Update(deltaSeconds);
        _menu.Update(Input, Services.Audio);
    }

    /// <inheritdoc />
    public override void Draw(Renderer renderer)
    {
        Services.Backdrop.Draw(renderer);
        var theme = renderer.Theme;
        var isEndless = _setup.Stage is null;

        var title = isEndless ? Text.Format("hud.meters", _result.Meters) : Text.Get($"outcome.{_result.Outcome}");
        var titleColor = _result.IsVictory || (isEndless && _reward.IsNewRecord) ? theme.Good : theme.Text;
        ScreenDrawing.DrawShadowedText(renderer, renderer.TitleFont, title, new Vector2(640f, 60f), titleColor, 0.9f);
        ScreenDrawing.DrawShadowedText(renderer, renderer.UiFont, Text.Get(_setup.NameKey), new Vector2(640f, 25f), theme.Accent, 0.8f);

        if (_result.IsVictory)
        {
            ScreenDrawing.DrawStars(renderer, new Vector2(640f, 185f), _reward.Stars, 28f);
        }

        var top = 235f;
        renderer.FillRect(360f, top - 8f, 560f, 176f, theme.Panel * 0.85f);
        Row(renderer, ref top, "result.altitude", Text.Format("hud.meters", _result.Meters));
        Row(renderer, ref top, "result.time", Text.Format("result.seconds", _result.Seconds));
        Row(renderer, ref top, "result.bounces", _result.Bounces.ToString(Text.Culture));
        Row(renderer, ref top, "result.supers", _result.SuperBounces.ToString(Text.Culture));
        Row(renderer, ref top, "result.chain", $"x{_result.BestChain}");

        if (_reward.IsNewRecord)
        {
            ScreenDrawing.DrawShadowedText(renderer, renderer.UiFont, Text.Get("result.newRecord"), new Vector2(640f, 416f), theme.Good, 0.85f);
        }

        if (_reward.UnlockedStage is { } unlocked)
        {
            ScreenDrawing.DrawShadowedText(renderer, renderer.UiFont, Text.Format("result.unlocked", Text.Get($"stage.{unlocked}")), new Vector2(640f, 450f), theme.Accent, 0.8f);
        }
        else if (!_result.IsVictory && !isEndless)
        {
            ScreenDrawing.DrawShadowedText(renderer, renderer.UiFont, Text.Get($"tip.{_result.Outcome}"), new Vector2(640f, 432f), theme.TextDim, 0.75f);
        }

        _menu.Draw(renderer);
    }

    /// <summary>One label and value inside the panel.</summary>
    private void Row(Renderer renderer, ref float top, string key, string value)
    {
        renderer.DrawText(renderer.UiFont, Text.Get(key), new Vector2(384f, top), renderer.Theme.TextDim, TextAlign.Left, 0.75f);
        renderer.DrawText(renderer.UiFont, value, new Vector2(896f, top), renderer.Theme.Text, TextAlign.Right, 0.75f);
        top += 33f;
    }

    /// <summary>Starts another climb.</summary>
    private void Play(ClimbSetup setup) => Services.Scenes.Switch(new ClimbScene(Services, setup));

    /// <summary>Back to the stages, or to the menu after an endless climb.</summary>
    private void Leave() => Services.Scenes.Switch(_setup.Stage is null
        ? new MainMenuScene(Services)
        : new AdventureScene(Services, _setup.Stage.Id));
}
