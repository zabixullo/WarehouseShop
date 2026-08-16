using WSS.Domain;

namespace WSS.Infrastructure.Repositories;

/// <summary>Abstraction over product persistence. Implemented against EF Core in <see cref="ProductRepository"/>.</summary>
public interface IProductRepository
{
    Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task AddAsync(Product product, CancellationToken cancellationToken = default);

    /// <summary>Replaces the persisted values for the product matching <paramref name="product"/>.Id. Returns false if no such product exists.</summary>
    Task<bool> UpdateAsync(Product product, CancellationToken cancellationToken = default);

    /// <summary>Returns false if no product with the given id exists.</summary>
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
