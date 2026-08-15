using System.Text;

namespace WSS.Controller;

/// <summary>
/// Dispatches a raw input line to the matching <see cref="ICommandHandler"/>.
/// Owns no Console I/O — every outcome is returned as a <see cref="CommandResult"/> for the View to render.
/// </summary>
public sealed class CommandController
{
    private readonly IReadOnlyDictionary<string, ICommandHandler> _handlers;

    public CommandController(IEnumerable<ICommandHandler> handlers)
    {
        ArgumentNullException.ThrowIfNull(handlers);
        _handlers = handlers.ToDictionary(h => h.Name.ToUpperInvariant());
    }

    public CommandResult Execute(string rawInput)
    {
        if (string.IsNullOrWhiteSpace(rawInput))
            return CommandResult.Error("Please enter a command. Type HELP for a list of commands.");

        var (name, args) = CommandParser.Parse(rawInput);

        if (name == "HELP")
            return CommandResult.Ok(BuildHelpText());

        if (!_handlers.TryGetValue(name, out var handler))
            return CommandResult.Error($"Unknown command '{name}'. Type HELP for a list of commands.");

        try
        {
            return handler.Execute(args);
        }
        catch (Exception ex)
        {
            return CommandResult.Error($"Command failed: {ex.Message}");
        }
    }

    private string BuildHelpText()
    {
        var sb = new StringBuilder();
        sb.AppendLine("Available commands:");
        sb.AppendLine("  HELP".PadRight(60) + "  Show this list of commands.");

        foreach (var handler in _handlers.Values.OrderBy(h => h.Name, StringComparer.Ordinal))
            sb.AppendLine($"  {handler.Usage}".PadRight(60) + "  " + handler.Description);

        return sb.ToString().TrimEnd();
    }
}
