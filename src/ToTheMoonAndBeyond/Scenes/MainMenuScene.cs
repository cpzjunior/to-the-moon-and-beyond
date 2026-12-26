using System;
using Microsoft.Xna.Framework;
using ToTheMoonAndBeyond.Core;
using ToTheMoonAndBeyond.Core.Progression;
using ToTheMoonAndBeyond.Rendering;
using ToTheMoonAndBeyond.UI;

namespace ToTheMoonAndBeyond.Scenes;

/// <summary>Title screen: adventure, endless climb, options and quit.</summary>
public sealed class MainMenuScene : Scene
{
    private static readonly Meteor Trampoline = new(MeteorKind.Rock, 0f, 500f, 120f);

    private readonly Menu _menu;
    private readonly Menu _quitMenu;
    private bool _askingToQuit;
    private float _time;

    /// <summary>Builds the menu.</summary>
    /// <param name="services">Shared game services.</param>
    public MainMenuScene(GameServices services)
        : base(services)
    {
        // The "back" of a phone asks to quit too; elsewhere it does nothing here.
        _menu = new Menu { Top = 400f, RowHeight = 54f, OnBack = services.Platform.AsksBeforeQuitting ? Quit : null }
            .Add(new ButtonItem(() => Text.Get("menu.adventure"), () => Services.Scenes.Switch(new AdventureScene(Services)), StarsText))
            .Add(new ButtonItem(() => Text.Get("menu.endless"), () => Services.Scenes.Switch(new ClimbScene(Services, ClimbSetup.Endless)), RecordText))
            .Add(new ButtonItem(() => Text.Get("menu.options"), () => Services.Scenes.Switch(new OptionsScene(Services, this))));

        if (services.Platform.CanQuit)
        {
            _menu.Add(new ButtonItem(() => Text.Get("menu.quit"), Quit));
        }

        // "Cancel" comes first, so it is the one selected.
        _quitMenu = new Menu { Top = 350f, Width = 520f, OnBack = CancelQuit }
            .Add(new ButtonItem(() => Text.Get("quit.no"), CancelQuit))
            .Add(new ButtonItem(() => Text.Get("quit.yes"), Services.Quit));
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        _time += deltaSeconds;
        Services.Backdrop.Update(deltaSeconds);
        (_askingToQuit ? _quitMenu : _menu).Update(Input, Services.Audio);
    }

    /// <inheritdoc />
    public override void Draw(Renderer renderer)
    {
        Services.Backdrop.Draw(renderer);
        ScreenDrawing.DrawShadowedText(renderer, renderer.TitleFont, GameInfo.Title, new Vector2(640f, 40f), renderer.Theme.Text, 1f);
        ScreenDrawing.DrawShadowedText(renderer, renderer.UiFont, Text.Get("menu.subtitle"), new Vector2(640f, 118f), renderer.Theme.Accent, 1f);

        // The explorer practices on one meteor: a parabola, the same curve as in the game.
        const float period = 1.1f;
        var phase = _time % period / period;
        var height = 4f * phase * (1f - phase) * 95f;
        WorldArt.DrawMeteor(renderer, new Vector2(640f, 345f), Trampoline, SkyPalette.Of(StageId.Tranquility), _time);
        ExplorerArt.Draw(renderer, new Vector2(640f, 345f - height), 1, MathF.Sin(_time * 1.7f) * 0.08f, phase * period, phase > 0.6f);

        _menu.Draw(renderer);
        ScreenDrawing.DrawFooter(renderer, Services.Hint("menu.hint"));
        renderer.DrawText(renderer.UiFont, GameInfo.Version, new Vector2(1260f, 695f), renderer.Theme.TextDim * 0.7f, TextAlign.Right, 0.55f);

        if (_askingToQuit)
        {
            ScreenDrawing.Dim(renderer);
            renderer.FillRect(300f, 260f, 680f, 230f, renderer.Theme.Panel);
            renderer.DrawText(renderer.UiFont, Text.Get("quit.confirm"), new Vector2(640f, 285f), renderer.Theme.Accent, TextAlign.Center);
            _quitMenu.Draw(renderer);
        }
    }

    /// <summary>Closes the game, after a question on systems that need it.</summary>
    private void Quit()
    {
        if (!Services.Platform.AsksBeforeQuitting)
        {
            Services.Quit();
            return;
        }

        _quitMenu.Select(0);
        _askingToQuit = true;
    }

    /// <summary>Closes the question and goes back to the menu.</summary>
    private void CancelQuit() => _askingToQuit = false;

    /// <summary>Stars earned so far, or nothing before the first one.</summary>
    private string? StarsText()
    {
        var stars = Services.Progress.TotalStars;
        return stars == 0 ? null : Text.Format("menu.stars", stars, StageCatalog.All.Count * 3);
    }

    /// <summary>Endless record, or nothing before the first one.</summary>
    private string? RecordText()
    {
        var best = Services.Progress.EndlessBestMeters;
        return best == 0 ? null : Text.Format("hud.meters", best);
    }
}
