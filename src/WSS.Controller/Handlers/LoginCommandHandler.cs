using WSS.Service;

namespace WSS.Controller.Handlers;

/// <summary>
/// LOGIN username password — authenticates and elevates the session role for the rest of the run.
/// Known simplification: credentials are plain command args (visible in terminal scrollback),
/// a reasonable trade-off for a console course project rather than adding a masked-input
/// interactive prompt, which would require Controller to reach into Console I/O.
/// </summary>
public sealed class LoginCommandHandler : ICommandHandler
{
    private readonly IAuthService _authService;

    public LoginCommandHandler(IAuthService authService)
    {
        _authService = authService ?? throw new ArgumentNullException(nameof(authService));
    }

    public string Name => "LOGIN";
    public string Description => "Authenticate to elevate your session role (e.g. to Admin).";
    public string Usage => "LOGIN <username> <password>";
    public bool RequiresAdmin => false;

    public async Task<CommandResult> ExecuteAsync(string[] args)
    {
        if (args.Length != 2)
            return CommandResult.Error($"Usage: {Usage}");

        var user = await _authService.LoginAsync(args[0], args[1]);
        return CommandResult.Ok($"Logged in as '{user.Username}' ({user.Role}).");
    }
}
