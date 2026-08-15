using WSS.Domain;

namespace WSS.Service;

/// <summary>Business logic for querying the product catalog: search, filter, sort.</summary>
public interface IProductService
{
    IReadOnlyList<Product> Search(ProductSearchCriteria criteria);

    IReadOnlyList<Product> GetAll(ProductSortField sortField = ProductSortField.Id, bool ascending = true);

    /// <summary>Warnings raised while loading the underlying data (e.g. malformed rows that were skipped).</summary>
    IReadOnlyList<string> GetLoadWarnings();
}
