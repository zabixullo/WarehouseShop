using WSS.Domain;
using WSS.Infrastructure.Repositories;

namespace WSS.UnitTests.Service;

/// <summary>In-memory test double for IProductRepository — keeps Service tests from touching a real database.</summary>
internal sealed class FakeProductRepository : IProductRepository
{
    private readonly List<Product> _products;

    public FakeProductRepository(IEnumerable<Product> products)
    {
        _products = products.ToList();
    }

    public Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Product>>(_products.ToList());

    public Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_products.FirstOrDefault(p => p.Id == id));

    public Task AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        _products.Add(product);
        return Task.CompletedTask;
    }

    public Task<bool> UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        var index = _products.FindIndex(p => p.Id == product.Id);
        if (index < 0)
            return Task.FromResult(false);

        _products[index] = product;
        return Task.FromResult(true);
    }

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var removed = _products.RemoveAll(p => p.Id == id);
        return Task.FromResult(removed > 0);
    }
}
