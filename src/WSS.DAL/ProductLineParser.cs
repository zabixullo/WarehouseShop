using System.Globalization;
using WSS.Domain;
using WSS.Domain.Enums;

namespace WSS.DAL;

/// <summary>
/// Parses a single line of the inventory data file into a <see cref="Product"/>.
///
/// File format (one product per line, UTF-8 text):
///   Id|Name|Category|SubCategory|Material|Price|Quantity|Color|Supplier
///
///   Id         - positive integer, unique per product
///   Name       - free text, must not be empty
///   Category   - BedLinens | Dishes (case-insensitive)
///   SubCategory- Sheets|Pillowcase|DuvetCover|Blanket (BedLinens)
///                or Plate|Bowl|Cup|Cutlery|Cookware (Dishes)
///   Material   - free text, e.g. Cotton, Linen, Porcelain, Stainless Steel
///   Price      - decimal, invariant culture (e.g. 24.99), must not be negative
///   Quantity   - non-negative integer, units in stock
///   Color      - free text
///   Supplier   - free text
///
/// Lines that are empty or start with '#' are treated as comments/headers and ignored.
/// Any other line that does not fit this shape is reported as a warning and skipped
/// (see IProductRepository.Warnings) rather than crashing the load.
/// </summary>
internal static class ProductLineParser
{
    private const char Delimiter = '|';
    private const int ExpectedFieldCount = 9;

    public static Product Parse(string line)
    {
        var fields = line.Split(Delimiter);
        if (fields.Length != ExpectedFieldCount)
            throw new FormatException($"expected {ExpectedFieldCount} fields separated by '|', got {fields.Length}");

        var idText = fields[0].Trim();
        var name = fields[1].Trim();
        var categoryText = fields[2].Trim();
        var subCategoryText = fields[3].Trim();
        var material = fields[4].Trim();
        var priceText = fields[5].Trim();
        var quantityText = fields[6].Trim();
        var color = fields[7].Trim();
        var supplier = fields[8].Trim();

        if (!int.TryParse(idText, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id))
            throw new FormatException($"invalid Id '{idText}'");

        if (!Enum.TryParse<ProductCategory>(categoryText, ignoreCase: true, out var category))
            throw new FormatException($"unknown category '{categoryText}'");

        if (!Enum.TryParse<ProductSubCategory>(subCategoryText, ignoreCase: true, out var subCategory))
            throw new FormatException($"unknown subcategory '{subCategoryText}'");

        if (!decimal.TryParse(priceText, NumberStyles.Number, CultureInfo.InvariantCulture, out var price))
            throw new FormatException($"invalid price '{priceText}'");

        if (!int.TryParse(quantityText, NumberStyles.Integer, CultureInfo.InvariantCulture, out var quantity))
            throw new FormatException($"invalid quantity '{quantityText}'");

        return new Product(id, name, category, subCategory, material, price, quantity, color, supplier);
    }
}
