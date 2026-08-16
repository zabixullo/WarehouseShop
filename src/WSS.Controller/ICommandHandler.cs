namespace WSS.Controller;

/// <summary>One pluggable command (LIST, SEARCH, EXIT, ...). Adding a new command means adding a new handler.</summary>
public interface ICommandHandler
{
    /// <summary>The command word, e.g. "LIST". Matched case-insensitively.</summary>
    string Name { get; }

    /// <summary>Short one-line description shown in HELP.</summary>
    string Description { get; }

    /// <summary>Usage string shown in HELP, e.g. "LIST [sortBy] [asc|desc]".</summary>
    string Usage { get; }

    /// <summary>If true, only an authenticated Admin session may invoke this command.</summary>
    bool RequiresAdmin { get; }

    Task<CommandResult> ExecuteAsync(string[] args);
}
