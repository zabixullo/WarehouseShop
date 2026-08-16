using WSS.Service;

namespace WSS.Controller.Handlers;

/// <summary>DELETE id — removes a product. Admin only.</summary>
public sealed class DeleteCommandHandler : ICommandHandler
{
    private readonly IProductService _service;

    public DeleteCommandHandler(IProductService service)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
    }

    public string Name => "DELETE";
    public string Description => "Delete a product by Id. (Admin only)";
    public string Usage => "DELETE <id>";
    public bool RequiresAdmin => true;

    public async Task<CommandResult> ExecuteAsync(string[] args)
    {
        if (args.Length != 1)
            return CommandResult.Error($"Usage: {Usage}");

        if (!CommandArgParsing.TryParseInt(args[0], out var id))
            return CommandResult.Error($"Invalid id '{args[0]}'.");

        await _service.DeleteAsync(id);
        return CommandResult.Ok($"Deleted product #{id}.");
    }
}
