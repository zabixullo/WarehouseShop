using WSS.Service;

namespace WSS.Controller.Handlers;

/// <summary>Parses key=value command args into a <see cref="ProductUpsertRequest"/>. Shared by ADD and UPDATE.</summary>
internal static class ProductArgParser
{
    public static (ProductUpsertRequest Request, string? Error) Parse(IEnumerable<string> args)
    {
        var request = new ProductUpsertRequest();

        foreach (var arg in args)
        {
            var parts = arg.Split('=', 2);
            if (parts.Length != 2)
                return (request, $"Invalid argument '{arg}'. Expected key=value.");

            var key = parts[0].Trim().ToLowerInvariant();
            var value = parts[1].Trim();

            switch (key)
            {
                case "name":
                    request = request with { Name = value };
                    break;

                case "category":
                    if (!CommandArgParsing.TryParseCategory(value, out var category))
                        return (request, $"Unknown category '{value}'. Valid: BedLinens, Dishes.");
                    request = request with { Category = category };
                    break;

                case "subcategory":
                    if (!CommandArgParsing.TryParseSubCategory(value, out var subCategory))
                        return (request, $"Unknown subcategory '{value}'.");
                    request = request with { SubCategory = subCategory };
                    break;

                case "material":
                    request = request with { Material = value };
                    break;

                case "price":
                    if (!CommandArgParsing.TryParseDecimal(value, out var price))
                        return (request, $"Invalid price '{value}'.");
                    request = request with { Price = price };
                    break;

                case "quantity":
                    if (!CommandArgParsing.TryParseInt(value, out var quantity))
                        return (request, $"Invalid quantity '{value}'.");
                    request = request with { Quantity = quantity };
                    break;

                case "color":
                    request = request with { Color = value };
                    break;

                case "supplier":
                    request = request with { Supplier = value };
                    break;

                default:
                    return (request, $"Unknown field '{key}'. Valid: name, category, subcategory, material, price, quantity, color, supplier.");
            }
        }

        return (request, null);
    }
}
