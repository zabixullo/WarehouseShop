using WSS.Domain;

namespace WSS.Service;

/// <summary>Business logic for the product catalog: search, filter, sort, and full CRUD.</summary>
public interface IProductService
{
    Task<IReadOnlyList<Product>> SearchAsync(ProductSearchCriteria criteria, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Product>> GetAllAsync(ProductSortField sortField = ProductSortField.Id, bool ascending = true, CancellationToken cancellationToken = default);

    /// <summary>Admin only (enforced at the Controller). Assigns the next available Id.</summary>
    Task<Product> CreateAsync(ProductUpsertRequest request, CancellationToken cancellationToken = default);

    /// <summary>Admin only (enforced at the Controller). Partially updates the product with the given Id.</summary>
    Task<Product> UpdateAsync(int id, ProductUpsertRequest request, CancellationToken cancellationToken = default);

    /// <summary>Admin only (enforced at the Controller).</summary>
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
