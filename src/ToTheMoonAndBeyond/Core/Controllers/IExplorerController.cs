namespace ToTheMoonAndBeyond.Core.Controllers;

/// <summary>Decides what the explorer does. Keyboard, mouse, gamepad and the bot are interchangeable.</summary>
public interface IExplorerController
{
    /// <summary>Returns the command for one step.</summary>
    /// <param name="climb">What can be seen of the climb.</param>
    /// <param name="deltaSeconds">Step duration.</param>
    ExplorerCommand GetCommand(IClimbView climb, float deltaSeconds);
}
