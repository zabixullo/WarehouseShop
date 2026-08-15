namespace WSS.Controller.Handlers;

/// <summary>EXIT — terminates the command loop.</summary>
public sealed class ExitCommandHandler : ICommandHandler
{
    public string Name => "EXIT";
    public string Description => "Exit the application.";
    public string Usage => "EXIT";

    public CommandResult Execute(string[] args) => CommandResult.Exit("Goodbye!");
}
