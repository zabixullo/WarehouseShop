using WSS.Domain;

namespace WSS.Controller;

/// <summary>
/// The outcome of executing one command, formatted for display but with no knowledge
/// of how it will actually be rendered — that is entirely the View's job.
/// </summary>
public sealed class CommandResult
{
    public bool IsSuccess { get; }
    public string? Message { get; }
    public IReadOnlyList<Product>? Products { get; }
    public bool ShouldExit { get; }

    private CommandResult(bool isSuccess, string? message, IReadOnlyList<Product>? products, bool shouldExit)
    {
        IsSuccess = isSuccess;
        Message = message;
        Products = products;
        ShouldExit = shouldExit;
    }

    public static CommandResult Ok(string message) => new(true, message, null, false);

    public static CommandResult OkProducts(IReadOnlyList<Product> products, string? message = null) =>
        new(true, message, products, false);

    public static CommandResult Error(string message) => new(false, message, null, false);

    public static CommandResult Exit(string message) => new(true, message, null, true);
}
