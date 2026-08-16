using System.Text;
using WSS.Domain.Exceptions;
using WSS.Service;
using WSS.Service.Exceptions;

namespace WSS.Controller;

/// <summary>
/// Dispatches a raw input line to the matching <see cref="ICommandHandler"/>.
/// Owns no Console I/O — every outcome is returned as a <see cref="CommandResult"/> for the View to render.
/// Also the single enforcement point for Admin-only commands, so individual handlers don't
/// each need their own authorization check.
/// </summary>
public sealed class CommandController
{
    private readonly IReadOnlyDictionary<string, ICommandHandler> _handlers;
    private readonly ISessionContext _sessionContext;

    public CommandController(IEnumerable<ICommandHandler> handlers, ISessionContext sessionContext)
    {
        ArgumentNullException.ThrowIfNull(handlers);
        _handlers = handlers.ToDictionary(h => h.Name.ToUpperInvariant());
        _sessionContext = sessionContext ?? throw new ArgumentNullException(nameof(sessionContext));
    }

    public async Task<CommandResult> ExecuteAsync(string rawInput)
    {
        if (string.IsNullOrWhiteSpace(rawInput))
            return CommandResult.Error("Please enter a command. Type HELP for a list of commands.");

        var (name, args) = CommandParser.Parse(rawInput);

        if (name == "HELP")
            return CommandResult.Ok(BuildHelpText());

        if (!_handlers.TryGetValue(name, out var handler))
            return CommandResult.Error($"Unknown command '{name}'. Type HELP for a list of commands.");

        if (handler.RequiresAdmin && !_sessionContext.IsAdmin)
            return CommandResult.Error($"Access denied: '{name}' requires the Admin role. Use LOGIN to authenticate.");

        try
        {
            return await handler.ExecuteAsync(args);
        }
        catch (Exception ex) when (ex is DomainValidationException or ProductNotFoundException or AuthenticationFailedException)
        {
            return CommandResult.Error(ex.Message);
        }
        catch (Exception ex)
        {
            return CommandResult.Error($"Command failed: {ex.Message}");
        }
    }

    private string BuildHelpText()
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Available commands (role: {_sessionContext.Role}):");
        sb.AppendLine("  HELP".PadRight(60) + "  Show this list of commands.");

        foreach (var handler in _handlers.Values
                     .Where(h => !h.RequiresAdmin || _sessionContext.IsAdmin)
                     .OrderBy(h => h.Name, StringComparer.Ordinal))
            sb.AppendLine($"  {handler.Usage}".PadRight(60) + "  " + handler.Description);

        return sb.ToString().TrimEnd();
    }
}
