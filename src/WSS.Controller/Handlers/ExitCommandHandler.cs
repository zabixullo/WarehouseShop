namespace WSS.Controller.Handlers;

/// <summary>EXIT — terminates the command loop.</summary>
public sealed class ExitCommandHandler : ICommandHandler
{
    public string Name => "EXIT";
    public string Description => "Exit the application.";
    public string Usage => "EXIT";
    public bool RequiresAdmin => false;

    public Task<CommandResult> ExecuteAsync(string[] args) => Task.FromResult(CommandResult.Exit("Goodbye!"));
}
