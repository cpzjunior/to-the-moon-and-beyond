using System;
using System.Collections.Generic;
using System.Linq;

namespace ToTheMoonAndBeyond.Settings;

/// <summary>Input device that drives the explorer.</summary>
public enum ControlScheme
{
    /// <summary>A/D or the arrows to steer; Space, W or Up to bounce (default).</summary>
    Keyboard,

    /// <summary>The explorer follows the pointer; left click to bounce.</summary>
    Mouse,

    /// <summary>Left stick or D-pad to steer; A to bounce.</summary>
    Gamepad,

    /// <summary>Left thumb to steer; a tap on the right side to bounce.</summary>
    Touch,
}

/// <summary>Colors of the menus and texts. The actual colors live in <c>Rendering/Themes.cs</c>.</summary>
public enum ThemeId
{
    /// <summary>Moonlit indigo (default).</summary>
    Moonlight,

    /// <summary>Dark blue.</summary>
    Midnight,

    /// <summary>Green phosphor, like an old monitor.</summary>
    RetroGreen,

    /// <summary>Purple and orange.</summary>
    Sunset,
}

/// <summary>
/// Player preferences persisted between sessions. Plain settable properties, because the
/// object is saved and loaded as JSON.
/// </summary>
public sealed class GameSettings
{
    /// <summary>Highest value of every volume.</summary>
    public const int MaxVolume = 100;

    /// <summary>Null until the player picks a language on first launch.</summary>
    public string? Language { get; set; }

    /// <summary>Overall volume (0-100), applied on top of music and effects.</summary>
    public int MasterVolume { get; set; } = 80;

    /// <summary>Menu music volume (0-100).</summary>
    public int MusicVolume { get; set; } = 60;

    /// <summary>Sound effects volume (0-100).</summary>
    public int SfxVolume { get; set; } = 80;

    /// <summary>Device that drives the explorer.</summary>
    public ControlScheme Control { get; set; } = ControlScheme.Keyboard;

    /// <summary>Borderless fullscreen instead of a window.</summary>
    public bool Fullscreen { get; set; }

    /// <summary>Colors of the menus.</summary>
    public ThemeId Theme { get; set; } = ThemeId.Moonlight;

    /// <summary>Screen shake and particles. Some players find motion effects uncomfortable.</summary>
    public bool VisualEffects { get; set; } = true;

    /// <summary>A ring that closes around the foot of the pogo stick when it is time to press.</summary>
    public bool TimingGuide { get; set; } = true;

    /// <summary>Fixes values that may have been hand-edited or saved by an older version.</summary>
    /// <param name="supportedLanguages">Language codes the game knows.</param>
    public void Sanitize(IEnumerable<string> supportedLanguages)
    {
        MasterVolume = Math.Clamp(MasterVolume, 0, MaxVolume);
        MusicVolume = Math.Clamp(MusicVolume, 0, MaxVolume);
        SfxVolume = Math.Clamp(SfxVolume, 0, MaxVolume);
        Control = Enum.IsDefined(Control) ? Control : ControlScheme.Keyboard;
        Theme = Enum.IsDefined(Theme) ? Theme : ThemeId.Moonlight;

        if (Language is not null && !supportedLanguages.Contains(Language))
        {
            Language = null;
        }
    }
}
