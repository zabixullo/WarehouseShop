using WSS.DAL.Exceptions;
using WSS.Domain;
using WSS.Domain.Exceptions;

namespace WSS.DAL;

/// <summary>Reads product inventory from a pipe-delimited text file. See <see cref="ProductLineParser"/> for the format.</summary>
public sealed class InventoryFileProductRepository : IProductRepository
{
    private readonly string _filePath;
    private List<Product>? _cache;
    private List<string> _warnings = new();

    public InventoryFileProductRepository(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("File path cannot be empty.", nameof(filePath));
        _filePath = filePath;
    }

    public IReadOnlyList<string> Warnings => _warnings;

    public IReadOnlyList<Product> GetAll()
    {
        if (_cache is not null)
            return _cache;

        if (!File.Exists(_filePath))
            throw new DataFileNotFoundException(_filePath);

        var products = new List<Product>();
        var warnings = new List<string>();
        var lines = File.ReadAllLines(_filePath);

        for (var i = 0; i < lines.Length; i++)
        {
            var line = lines[i];
            if (string.IsNullOrWhiteSpace(line) || line.TrimStart().StartsWith('#'))
                continue;

            try
            {
                products.Add(ProductLineParser.Parse(line));
            }
            catch (Exception ex) when (ex is FormatException or DomainValidationException)
            {
                warnings.Add($"Line {i + 1}: {ex.Message} — skipped.");
            }
        }

        _cache = products;
        _warnings = warnings;
        return _cache;
    }
}
