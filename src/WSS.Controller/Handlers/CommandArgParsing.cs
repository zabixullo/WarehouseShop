using System.Globalization;
using WSS.Domain.Enums;

namespace WSS.Controller.Handlers;

/// <summary>Shared primitive-parsing helpers for handlers that read key=value command arguments.</summary>
internal static class CommandArgParsing
{
    public static bool TryParseCategory(string value, out ProductCategory category) =>
        Enum.TryParse(value, ignoreCase: true, out category) && Enum.IsDefined(category);

    public static bool TryParseSubCategory(string value, out ProductSubCategory subCategory) =>
        Enum.TryParse(value, ignoreCase: true, out subCategory) && Enum.IsDefined(subCategory);

    public static bool TryParseDecimal(string value, out decimal result) =>
        decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out result);

    public static bool TryParseInt(string value, out int result) =>
        int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out result);
}
