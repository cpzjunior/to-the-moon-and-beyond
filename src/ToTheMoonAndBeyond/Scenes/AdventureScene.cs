using System;
using Microsoft.Xna.Framework;
using ToTheMoonAndBeyond.Core.Progression;
using ToTheMoonAndBeyond.Rendering;
using ToTheMoonAndBeyond.UI;

namespace ToTheMoonAndBeyond.Scenes;

/// <summary>The stages of the adventure, with the stars and best time of each one.</summary>
public sealed class AdventureScene : Scene
{
    private readonly Menu _menu;
    private bool _resetArmed;

    /// <summary>Builds one row per stage.</summary>
    /// <param name="services">Shared game services.</param>
    /// <param name="selected">Stage to highlight; by default, the newest one open.</param>
    public AdventureScene(GameServices services, StageId? selected = null)
        : base(services)
    {
        _menu = new Menu { Top = 130f, Width = 820f, RowHeight = 54f, OnBack = GoBack };
        var newest = 0;
        for (var i = 0; i < StageCatalog.All.Count; i++)
        {
            var stage = StageCatalog.All[i];
            _menu.Add(new ButtonItem(
                () => $"{(int)stage.Id + 1}. {Text.Get($"stage.{stage.Id}")}",
                () => Services.Scenes.Switch(new ClimbScene(Services, new ClimbSetup(stage))),
                () => StatusOf(stage.Id),
                () => Services.Progress.IsUnlocked(stage.Id)));
            newest = Services.Progress.IsUnlocked(stage.Id) ? i : newest;
        }

        _menu.Add(new ButtonItem(() => Text.Get(_resetArmed ? "adventure.resetConfirm" : "adventure.reset"), Reset));
        _menu.Add(new ButtonItem(() => Text.Get("options.back"), GoBack));
        _menu.Select(selected is { } id ? (int)id : newest);
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        Services.Backdrop.Update(deltaSeconds);
        _menu.Update(Input, Services.Audio);

        // Leaving the row cancels the reset, so a later Enter cannot erase anything by accident.
        if (_menu.SelectedIndex != StageCatalog.All.Count)
        {
            _resetArmed = false;
        }
    }

    /// <inheritdoc />
    public override void Draw(Renderer renderer)
    {
        Services.Backdrop.Draw(renderer);
        ScreenDrawing.DrawTitle(renderer, Text.Get("menu.adventure"), 30f);
        _menu.Draw(renderer);

        if (_menu.SelectedIndex < StageCatalog.All.Count)
        {
            DrawDetails(renderer, StageCatalog.All[_menu.SelectedIndex]);
        }

        ScreenDrawing.DrawFooter(renderer, Services.Hint("menu.hint"), 682f);
    }

    /// <summary>What is new in the highlighted stage, its stars and the times to beat.</summary>
    private void DrawDetails(Renderer renderer, Stage stage)
    {
        var theme = renderer.Theme;
        renderer.FillRect(230f, 522f, 820f, 148f, theme.Panel * 0.85f);
        if (!Services.Progress.IsUnlocked(stage.Id))
        {
            renderer.DrawWrapped(renderer.UiFont, Text.Get("adventure.lockedHelp"), 640f, 575f, 780f, theme.TextDim, 0.75f);
            return;
        }

        renderer.DrawWrapped(renderer.UiFont, Text.Get($"stage.{stage.Id}.description"), 640f, 530f, 780f, theme.Text, 0.72f);
        ScreenDrawing.DrawStars(renderer, new Vector2(640f, 613f), Services.Progress.RecordOf(stage.Id)?.Stars ?? 0, 15f);
        renderer.DrawText(
            renderer.UiFont,
            Text.Format("adventure.starTimes", stage.ThreeStarSeconds, stage.TwoStarSeconds),
            new Vector2(640f, 638f),
            theme.TextDim,
            TextAlign.Center,
            0.65f);
    }

    /// <summary>Text on the right of a row.</summary>
    private string StatusOf(StageId stage)
    {
        if (!Services.Progress.IsUnlocked(stage))
        {
            return Text.Get("adventure.locked");
        }

        return Services.Progress.RecordOf(stage) is { } record
            ? $"{record.Stars}/3  {Text.Format("result.seconds", record.BestSeconds)}"
            : Text.Get("adventure.new");
    }

    /// <summary>Asks once, then erases everything.</summary>
    private void Reset()
    {
        if (!_resetArmed)
        {
            _resetArmed = true;
            return;
        }

        Services.Progress.Reset();
        Services.SaveProgress();
        Services.Scenes.Switch(new AdventureScene(Services));
    }

    /// <summary>Returns to the title screen.</summary>
    private void GoBack() => Services.Scenes.Switch(new MainMenuScene(Services));
}
