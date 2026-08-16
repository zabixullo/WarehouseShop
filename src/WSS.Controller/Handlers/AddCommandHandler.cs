using WSS.Service;

namespace WSS.Controller.Handlers;

/// <summary>ADD key=value [key=value ...] — creates a new product. Admin only.</summary>
public sealed class AddCommandHandler : ICommandHandler
{
    private readonly IProductService _service;

    public AddCommandHandler(IProductService service)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
    }

    public string Name => "ADD";
    public string Description => "Create a new product. (Admin only)";
    public string Usage =>
        "ADD name=text category=BedLinens|Dishes subcategory=... price=N quantity=N " +
        "[material=text] [color=text] [supplier=text]";
    public bool RequiresAdmin => true;

    public async Task<CommandResult> ExecuteAsync(string[] args)
    {
        if (args.Length == 0)
            return CommandResult.Error($"ADD requires at least name, category, subcategory, price, quantity. Usage: {Usage}");

        var (request, error) = ProductArgParser.Parse(args);
        if (error is not null)
            return CommandResult.Error(error);

        var product = await _service.CreateAsync(request);
        return CommandResult.Ok($"Added product #{product.Id} — {product.Name}.");
    }
}
