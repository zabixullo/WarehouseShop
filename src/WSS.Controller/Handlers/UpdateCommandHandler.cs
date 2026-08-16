using WSS.Service;

namespace WSS.Controller.Handlers;

/// <summary>UPDATE id key=value [key=value ...] — partially updates an existing product. Admin only.</summary>
public sealed class UpdateCommandHandler : ICommandHandler
{
    private readonly IProductService _service;

    public UpdateCommandHandler(IProductService service)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
    }

    public string Name => "UPDATE";
    public string Description => "Update an existing product by Id. (Admin only)";
    public string Usage =>
        "UPDATE <id> [name=text] [category=...] [subcategory=...] [material=text] [price=N] [quantity=N] [color=text] [supplier=text]";
    public bool RequiresAdmin => true;

    public async Task<CommandResult> ExecuteAsync(string[] args)
    {
        if (args.Length < 2)
            return CommandResult.Error($"UPDATE requires an id and at least one field to change. Usage: {Usage}");

        if (!CommandArgParsing.TryParseInt(args[0], out var id))
            return CommandResult.Error($"Invalid id '{args[0]}'.");

        var (request, error) = ProductArgParser.Parse(args[1..]);
        if (error is not null)
            return CommandResult.Error(error);

        var product = await _service.UpdateAsync(id, request);
        return CommandResult.Ok($"Updated product #{product.Id} — {product.Name}.");
    }
}
