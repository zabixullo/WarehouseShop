using System.Globalization;
using WSS.Domain.Enums;
using WSS.Service;

namespace WSS.Controller.Handlers;

/// <summary>
/// SEARCH key=value [key=value ...] — combinable filters, AND logic.
/// Keys: id, name, category, subcategory, minPrice, maxPrice, minQty, maxQty, inStock.
/// A bare word with no key= is shorthand for a name search (e.g. `SEARCH Cotton`).
/// </summary>
public sealed class SearchCommandHandler : ICommandHandler
{
    private readonly IProductService _service;

    public SearchCommandHandler(IProductService service)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
    }

    public string Name => "SEARCH";
    public string Description => "Search products by one or more combinable filters.";
    public string Usage =>
        "SEARCH text|[id=N] [name=text] [category=BedLinens|Dishes] [subcategory=...] " +
        "[minPrice=N] [maxPrice=N] [minQty=N] [maxQty=N] [inStock=true]";

    public CommandResult Execute(string[] args)
    {
        if (args.Length == 0)
            return CommandResult.Error($"SEARCH requires at least one filter. Usage: {Usage}");

        var criteria = new ProductSearchCriteria();
        var bareWords = new List<string>();

        foreach (var arg in args)
        {
            var parts = arg.Split('=', 2);
            if (parts.Length != 2)
            {
                // A single bare word (no key=value) is shorthand for a name search,
                // e.g. `SEARCH Cotton` behaves like `SEARCH name=Cotton`.
                bareWords.Add(arg);
                continue;
            }

            var key = parts[0].Trim().ToLowerInvariant();
            var value = parts[1].Trim();

            switch (key)
            {
                case "id":
                    if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id))
                        return CommandResult.Error($"Invalid id '{value}'.");
                    criteria = criteria with { Id = id };
                    break;

                case "name":
                    criteria = criteria with { NameContains = value };
                    break;

                case "category":
                    if (!Enum.TryParse<ProductCategory>(value, ignoreCase: true, out var category))
                        return CommandResult.Error($"Unknown category '{value}'. Valid: BedLinens, Dishes.");
                    criteria = criteria with { Category = category };
                    break;

                case "subcategory":
                    if (!Enum.TryParse<ProductSubCategory>(value, ignoreCase: true, out var subCategory))
                        return CommandResult.Error($"Unknown subcategory '{value}'.");
                    criteria = criteria with { SubCategory = subCategory };
                    break;

                case "minprice":
                    if (!decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var minPrice))
                        return CommandResult.Error($"Invalid minPrice '{value}'.");
                    criteria = criteria with { MinPrice = minPrice };
                    break;

                case "maxprice":
                    if (!decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var maxPrice))
                        return CommandResult.Error($"Invalid maxPrice '{value}'.");
                    criteria = criteria with { MaxPrice = maxPrice };
                    break;

                case "minqty":
                    if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var minQty))
                        return CommandResult.Error($"Invalid minQty '{value}'.");
                    criteria = criteria with { MinQuantity = minQty };
                    break;

                case "maxqty":
                    if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var maxQty))
                        return CommandResult.Error($"Invalid maxQty '{value}'.");
                    criteria = criteria with { MaxQuantity = maxQty };
                    break;

                case "instock":
                    if (!bool.TryParse(value, out var inStock))
                        return CommandResult.Error($"Invalid inStock '{value}'. Use true or false.");
                    criteria = criteria with { InStockOnly = inStock };
                    break;

                default:
                    return CommandResult.Error(
                        $"Unknown filter key '{key}'. Valid keys: id, name, category, subcategory, minPrice, maxPrice, minQty, maxQty, inStock.");
            }
        }

        if (bareWords.Count > 0 && criteria.NameContains is null)
            criteria = criteria with { NameContains = string.Join(' ', bareWords) };

        var results = _service.Search(criteria);
        return results.Count == 0
            ? CommandResult.Ok("No products found.")
            : CommandResult.OkProducts(results);
    }
}
