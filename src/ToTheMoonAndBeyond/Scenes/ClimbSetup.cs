using ToTheMoonAndBeyond.Core;
using ToTheMoonAndBeyond.Core.Progression;

namespace ToTheMoonAndBeyond.Scenes;

/// <summary>What to play: a stage of the adventure or the endless climb.</summary>
/// <param name="Stage">The stage, or null for an endless climb.</param>
public sealed record ClimbSetup(Stage? Stage)
{
    /// <summary>The endless climb.</summary>
    public static ClimbSetup Endless { get; } = new((Stage?)null);

    /// <summary>Rules of the climb.</summary>
    public ClimbRules Rules => Stage?.Rules ?? ClimbRules.Endless;

    /// <summary>Translation key of the name shown on screen.</summary>
    public string NameKey => Stage is null ? "menu.endless" : $"stage.{Stage.Id}";
}
