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
    private float _time;

    /// <summary>Builds the menu.</summary>
    /// <param name="services">Shared game services.</param>
    public MainMenuScene(GameServices services)
        : base(services)
    {
        _menu = new Menu { Top = 400f, RowHeight = 54f }
            .Add(new ButtonItem(() => Text.Get("menu.adventure"), () => Services.Scenes.Switch(new AdventureScene(Services)), StarsText))
            .Add(new ButtonItem(() => Text.Get("menu.endless"), () => Services.Scenes.Switch(new ClimbScene(Services, ClimbSetup.Endless)), RecordText))
            .Add(new ButtonItem(() => Text.Get("menu.options"), () => Services.Scenes.Switch(new OptionsScene(Services, this))))
            .Add(new ButtonItem(() => Text.Get("menu.quit"), Services.Quit));
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        _time += deltaSeconds;
        Services.Backdrop.Update(deltaSeconds);
        _menu.Update(Input, Services.Audio);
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
        ScreenDrawing.DrawFooter(renderer, Text.Get("menu.hint"));
        renderer.DrawText(renderer.UiFont, GameInfo.Version, new Vector2(1260f, 695f), renderer.Theme.TextDim * 0.7f, TextAlign.Right, 0.55f);
    }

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
