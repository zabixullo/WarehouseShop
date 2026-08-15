using WSS.Domain;

namespace WSS.DAL;

/// <summary>Abstraction over wherever product inventory data actually lives.</summary>
public interface IProductRepository
{
    /// <summary>Returns every successfully parsed product. Malformed rows are skipped, not thrown.</summary>
    IReadOnlyList<Product> GetAll();

    /// <summary>Human-readable notes about rows that were skipped during the last <see cref="GetAll"/> call.</summary>
    IReadOnlyList<string> Warnings { get; }
}
