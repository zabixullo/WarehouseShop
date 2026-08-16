using WSS.Domain;

namespace WSS.View;

public sealed class ConsoleView : IView
{
    public void ShowWelcome(AppInfo appInfo)
    {
        Console.WriteLine(new string('=', 60));
        Console.WriteLine($"{appInfo.Name}  v{appInfo.Version}");
        Console.WriteLine($"Created: {appInfo.CreatedOn:yyyy-MM-dd}");
        Console.WriteLine($"Developer: {appInfo.DeveloperName} <{appInfo.DeveloperEmail}>");
        Console.WriteLine(new string('=', 60));
    }

    public string? ReadCommand(string roleLabel)
    {
        Console.Write($"\n[{roleLabel}] > ");
        return Console.ReadLine();
    }

    public void ShowMessage(string message)
    {
        Console.WriteLine(message);
    }

    public void ShowError(string message)
    {
        var previous = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"Error: {message}");
        Console.ForegroundColor = previous;
    }

    private static readonly string[] Columns = { "Id", "Name", "Category", "SubCategory", "Material", "Price", "Qty", "Color", "Supplier" };
    private static readonly int[] ColumnCaps = { 4, 28, 10, 12, 14, 8, 5, 10, 16 };
    private static readonly bool[] RightAligned = { true, false, false, false, false, true, true, false, false };

    public void ShowProducts(IReadOnlyList<Product> products)
    {
        var rows = products.Select(p => new[]
        {
            p.Id.ToString(),
            p.Name,
            p.Category.ToString(),
            p.SubCategory.ToString(),
            p.Material,
            p.Price.ToString("0.00"),
            p.Quantity.ToString(),
            p.Color,
            p.Supplier
        }).ToList();

        var widths = new int[Columns.Length];
        for (var c = 0; c < Columns.Length; c++)
        {
            var maxDataWidth = rows.Count == 0 ? 0 : rows.Max(r => r[c].Length);
            widths[c] = Math.Min(ColumnCaps[c], Math.Max(Columns[c].Length, maxDataWidth));
        }

        foreach (var row in rows)
            for (var c = 0; c < Columns.Length; c++)
                row[c] = Truncate(row[c], widths[c]);

        var separator = "+" + string.Join("+", widths.Select(w => new string('-', w + 2))) + "+";

        Console.WriteLine(separator);
        Console.WriteLine(FormatRow(Columns, widths, leftAlignHeader: true));
        Console.WriteLine(separator);
        foreach (var row in rows)
            Console.WriteLine(FormatRow(row, widths));
        Console.WriteLine(separator);
        Console.WriteLine($"{products.Count} product(s).");
    }

    private static string FormatRow(IReadOnlyList<string> cells, int[] widths, bool leftAlignHeader = false)
    {
        var sb = new System.Text.StringBuilder("|");
        for (var i = 0; i < cells.Count; i++)
        {
            var cell = (!leftAlignHeader && RightAligned[i])
                ? cells[i].PadLeft(widths[i])
                : cells[i].PadRight(widths[i]);
            sb.Append(' ').Append(cell).Append(' ').Append('|');
        }
        return sb.ToString();
    }

    private static string Truncate(string value, int maxLength) =>
        value.Length <= maxLength ? value : value[..(maxLength - 1)] + "…";
}
