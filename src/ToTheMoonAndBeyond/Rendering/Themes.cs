using Microsoft.Xna.Framework;
using ToTheMoonAndBeyond.Settings;

namespace ToTheMoonAndBeyond.Rendering;

/// <summary>
/// Colors of the menus, panels and texts. Scenes ask the <see cref="Renderer"/> for its current
/// theme instead of hard-coding colors, so switching themes is instant. The world itself is
/// painted with the colors of its stage (<see cref="SkyPalette"/>).
/// </summary>
/// <param name="Background">Screen background (top of the menu background).</param>
/// <param name="BackgroundLow">Bottom of the menu background.</param>
/// <param name="Panel">Boxes drawn over everything else (HUD, messages).</param>
/// <param name="Text">Main text.</param>
/// <param name="TextDim">Secondary text (hints, locked stages).</param>
/// <param name="Accent">Highlights: selected menu row, titles, Super Bounces.</param>
/// <param name="Good">Good news: stars, records, victories.</param>
/// <param name="Bad">Bad news: falls, mistimed presses.</param>
public sealed record Theme(
    Color Background,
    Color BackgroundLow,
    Color Panel,
    Color Text,
    Color TextDim,
    Color Accent,
    Color Good,
    Color Bad);

/// <summary>The available themes, indexed by <see cref="ThemeId"/>.</summary>
public static class ThemeCatalog
{
    /// <summary>Returns the colors of a theme.</summary>
    /// <param name="id">Which theme.</param>
    public static Theme Get(ThemeId id) => id switch
    {
        ThemeId.Midnight => new Theme(
            new Color(11, 15, 26), new Color(26, 34, 58), new Color(20, 27, 45), new Color(230, 236, 245),
            new Color(128, 142, 170), new Color(255, 206, 84), new Color(120, 220, 140),
            new Color(255, 96, 96)),
        ThemeId.RetroGreen => new Theme(
            new Color(6, 18, 10), new Color(12, 36, 20), new Color(14, 34, 20), new Color(170, 255, 170),
            new Color(90, 150, 100), new Color(220, 255, 120), new Color(150, 255, 150),
            new Color(255, 120, 90)),
        ThemeId.Sunset => new Theme(
            new Color(38, 16, 46), new Color(120, 52, 70), new Color(56, 26, 66), new Color(255, 232, 220),
            new Color(190, 150, 170), new Color(255, 176, 84), new Color(150, 230, 160),
            new Color(255, 90, 90)),
        _ => new Theme(
            new Color(22, 24, 54), new Color(78, 80, 134), new Color(30, 32, 66), new Color(245, 246, 255),
            new Color(176, 180, 214), new Color(255, 212, 84), new Color(130, 235, 140),
            new Color(255, 110, 100)),
    };
}
