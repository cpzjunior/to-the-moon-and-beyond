using System;
using Microsoft.Xna.Framework;
using ToTheMoonAndBeyond.Core;
using ToTheMoonAndBeyond.Rendering;

namespace ToTheMoonAndBeyond.Scenes;

/// <summary>
/// The two panels beside the column: altitude, chain and record on the left; the race against
/// the cheese on the right. They also cover whatever the world draws past its sides.
/// </summary>
public sealed class ClimbHud
{
    private const float PanelWidth = ClimbCamera.FieldLeft;
    private const float LeftCenter = PanelWidth / 2f;
    private const float RightCenter = ClimbCamera.FieldRight + PanelWidth / 2f;
    private const float TextWidth = PanelWidth - 28f;
    private const float TrackTop = 215f;
    private const float TrackBottom = 640f;

    private readonly GameServices _services;
    private readonly ClimbSetup _setup;
    private readonly int _bestMeters;
    private float _time;

    /// <summary>Creates the panels.</summary>
    /// <param name="services">Shared game services.</param>
    /// <param name="setup">What is being played.</param>
    public ClimbHud(GameServices services, ClimbSetup setup)
    {
        _services = services;
        _setup = setup;

        // Kept from the start: the record shown must not change while it is being beaten.
        _bestMeters = services.Progress.EndlessBestMeters;
    }

    /// <summary>Advances the blinking.</summary>
    /// <param name="deltaSeconds">Frame duration.</param>
    public void Update(float deltaSeconds) => _time += deltaSeconds;

    /// <summary>Draws both panels.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="climb">The climb on screen.</param>
    public void Draw(Renderer renderer, Climb climb)
    {
        var theme = renderer.Theme;
        renderer.FillRect(0f, 0f, PanelWidth, renderer.Height, theme.Panel);
        renderer.FillRect(ClimbCamera.FieldRight, 0f, PanelWidth, renderer.Height, theme.Panel);
        renderer.FillRect(PanelWidth - 3f, 0f, 3f, renderer.Height, theme.TextDim * 0.4f);
        renderer.FillRect(ClimbCamera.FieldRight, 0f, 3f, renderer.Height, theme.TextDim * 0.4f);

        DrawLeft(renderer, climb);
        if (climb.Rules.Cheese is { } cheese)
        {
            DrawRace(renderer, climb, cheese);
        }
        else
        {
            DrawRecord(renderer, climb);
        }
    }

    /// <summary>Name of the stage, altitude, chain and the state of the bounce button.</summary>
    private void DrawLeft(Renderer renderer, Climb climb)
    {
        var theme = renderer.Theme;
        var text = _services.Localizer;
        Label(renderer, text.Get(_setup.NameKey), LeftCenter, 30f, theme.Accent, 0.85f);

        Label(renderer, text.Get("hud.altitude"), LeftCenter, 130f, theme.TextDim, 0.7f);
        var meters = text.Format("hud.meters", ClimbWorld.ToMeters(climb.Peak));
        var scale = ScreenDrawing.FitScale(renderer, renderer.TitleFont, meters, 0.75f, TextWidth);
        renderer.DrawText(renderer.TitleFont, meters, new Vector2(LeftCenter, 155f), theme.Text, TextAlign.Center, scale);

        Label(renderer, text.Get("hud.chain"), LeftCenter, 290f, theme.TextDim, 0.7f);
        var chainColor = climb.Chain > 0 ? theme.Accent : theme.TextDim;
        renderer.DrawText(renderer.TitleFont, $"x{climb.Chain}", new Vector2(LeftCenter, 315f), chainColor, TextAlign.Center, 0.7f);

        if (climb.IsBounceLocked)
        {
            Label(renderer, text.Get("climb.mistimed"), LeftCenter, 420f, theme.Bad, 0.7f);
        }
    }

    /// <summary>Time left and a vertical track with the explorer, the cheese and the escape line.</summary>
    private void DrawRace(Renderer renderer, Climb climb, CheeseRules cheese)
    {
        var theme = renderer.Theme;
        var text = _services.Localizer;
        var left = climb.CheeseSecondsLeft ?? 0f;
        var isUrgent = left <= Climb.EscapeWarningSeconds;
        var visible = !isUrgent || _time % 0.5f < 0.35f;

        Label(renderer, text.Get("hud.escapesIn"), RightCenter, 30f, theme.TextDim, 0.7f);
        if (visible)
        {
            var seconds = ((int)MathF.Ceiling(left)).ToString(text.Culture);
            renderer.DrawText(renderer.TitleFont, seconds, new Vector2(RightCenter, 55f), isUrgent ? theme.Bad : theme.Text, TextAlign.Center, 0.9f);
        }

        Label(renderer, text.Get("hud.lostForever"), RightCenter, TrackTop - 34f, theme.Bad, 0.55f);
        renderer.FillRect(RightCenter - 40f, TrackTop - 2f, 80f, 4f, theme.Bad);
        renderer.FillRect(RightCenter - 3f, TrackTop, 6f, TrackBottom - TrackTop, theme.TextDim * 0.4f);

        float TrackY(float altitude) =>
            TrackBottom - (TrackBottom - TrackTop) * Math.Clamp(altitude / cheese.EscapeAltitude, 0f, 1f);

        WorldArt.DrawCheese(renderer, new Vector2(RightCenter, TrackY(climb.CheeseAltitude ?? 0f)), 0.6f, _time);

        // The foot marks the altitude, so the little explorer stands exactly on its position.
        ExplorerArt.Draw(renderer, new Vector2(RightCenter, TrackY(climb.Explorer.Position.Y)), 1, 0f, 1f, false, 0.45f);
    }

    /// <summary>The record to beat in an endless climb.</summary>
    private void DrawRecord(Renderer renderer, Climb climb)
    {
        var theme = renderer.Theme;
        var text = _services.Localizer;
        var beaten = _bestMeters > 0 && ClimbWorld.ToMeters(climb.Peak) > _bestMeters;
        Label(renderer, text.Get(beaten ? "result.newRecord" : "hud.record"), RightCenter, 130f, beaten ? theme.Good : theme.TextDim, 0.7f);
        var meters = text.Format("hud.meters", Math.Max(_bestMeters, beaten ? ClimbWorld.ToMeters(climb.Peak) : 0));
        var scale = ScreenDrawing.FitScale(renderer, renderer.TitleFont, meters, 0.75f, TextWidth);
        renderer.DrawText(renderer.TitleFont, meters, new Vector2(RightCenter, 155f), beaten ? theme.Good : theme.Text, TextAlign.Center, scale);
    }

    /// <summary>A small text that shrinks to fit the panel.</summary>
    private static void Label(Renderer renderer, string text, float centerX, float top, Color color, float scale) =>
        renderer.DrawText(
            renderer.UiFont,
            text,
            new Vector2(centerX, top),
            color,
            TextAlign.Center,
            ScreenDrawing.FitScale(renderer, renderer.UiFont, text, scale, TextWidth));
}
