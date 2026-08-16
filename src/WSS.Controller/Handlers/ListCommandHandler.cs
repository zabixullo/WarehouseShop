using WSS.Service;

namespace WSS.Controller.Handlers;

/// <summary>LIST [sortBy] [asc|desc] — browse the full catalog, optionally sorted.</summary>
public sealed class ListCommandHandler : ICommandHandler
{
    private readonly IProductService _service;

    public ListCommandHandler(IProductService service)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
    }

    public string Name => "LIST";
    public string Description => "List all products, optionally sorted.";
    public string Usage => "LIST [id|name|category|subcategory|price|quantity] [asc|desc]";
    public bool RequiresAdmin => false;

    public async Task<CommandResult> ExecuteAsync(string[] args)
    {
        var sortField = ProductSortField.Id;
        var ascending = true;

        if (args.Length >= 1)
        {
            if (args[0].Contains('='))
                return CommandResult.Error(
                    $"LIST does not take filters like '{args[0]}'. Did you mean 'SEARCH {string.Join(' ', args)}'? Usage: {Usage}");

            if (!Enum.TryParse(args[0], ignoreCase: true, out sortField) || !Enum.IsDefined(sortField))
                return CommandResult.Error(
                    $"Unknown sort field '{args[0]}'. Valid: id, name, category, subcategory, price, quantity.");
        }

        if (args.Length >= 2)
        {
            var direction = args[1].ToLowerInvariant();
            if (direction != "asc" && direction != "desc")
                return CommandResult.Error("Sort direction must be 'asc' or 'desc'.");
            ascending = direction == "asc";
        }

        var products = await _service.GetAllAsync(sortField, ascending);
        return products.Count == 0
            ? CommandResult.Ok("No products found.")
            : CommandResult.OkProducts(products);
    }
}
