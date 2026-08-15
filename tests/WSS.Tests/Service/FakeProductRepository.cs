using WSS.DAL;
using WSS.Domain;

namespace WSS.Tests.Service;

/// <summary>In-memory test double for IProductRepository — keeps Service tests from touching real files.</summary>
internal sealed class FakeProductRepository : IProductRepository
{
    private readonly IReadOnlyList<Product> _products;

    public FakeProductRepository(IReadOnlyList<Product> products)
    {
        _products = products;
    }

    public IReadOnlyList<Product> GetAll() => _products;

    public IReadOnlyList<string> Warnings { get; } = Array.Empty<string>();
}
