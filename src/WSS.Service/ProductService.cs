using WSS.Domain;
using WSS.Infrastructure.Repositories;
using WSS.Service.Exceptions;

namespace WSS.Service;

public sealed class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<IReadOnlyList<Product>> GetAllAsync(
        ProductSortField sortField = ProductSortField.Id, bool ascending = true, CancellationToken cancellationToken = default)
    {
        var products = await _repository.GetAllAsync(cancellationToken);
        return Sort(products, sortField, ascending).ToList();
    }

    public async Task<IReadOnlyList<Product>> SearchAsync(ProductSearchCriteria criteria, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(criteria);

        var query = (await _repository.GetAllAsync(cancellationToken)).AsEnumerable();

        if (criteria.Id.HasValue)
            query = query.Where(p => p.Id == criteria.Id.Value);

        if (!string.IsNullOrWhiteSpace(criteria.NameContains))
            query = query.Where(p => p.Name.Contains(criteria.NameContains, StringComparison.OrdinalIgnoreCase));

        if (criteria.Category.HasValue)
            query = query.Where(p => p.Category == criteria.Category.Value);

        if (criteria.SubCategory.HasValue)
            query = query.Where(p => p.SubCategory == criteria.SubCategory.Value);

        if (criteria.MinPrice.HasValue)
            query = query.Where(p => p.Price >= criteria.MinPrice.Value);

        if (criteria.MaxPrice.HasValue)
            query = query.Where(p => p.Price <= criteria.MaxPrice.Value);

        if (criteria.MinQuantity.HasValue)
            query = query.Where(p => p.Quantity >= criteria.MinQuantity.Value);

        if (criteria.MaxQuantity.HasValue)
            query = query.Where(p => p.Quantity <= criteria.MaxQuantity.Value);

        if (criteria.InStockOnly)
            query = query.Where(p => p.Quantity > 0);

        return query.ToList();
    }

    public async Task<Product> CreateAsync(ProductUpsertRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var existing = await _repository.GetAllAsync(cancellationToken);
        var nextId = existing.Count == 0 ? 1 : existing.Max(p => p.Id) + 1;

        var product = ProductFactory.Create(nextId, request);
        await _repository.AddAsync(product, cancellationToken);
        return product;
    }

    public async Task<Product> UpdateAsync(int id, ProductUpsertRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var current = await GetByIdOrThrowAsync(id, cancellationToken);
        var updated = ProductFactory.Merge(current, request);

        var found = await _repository.UpdateAsync(updated, cancellationToken);
        if (!found)
            throw new ProductNotFoundException(id);

        return updated;
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var deleted = await _repository.DeleteAsync(id, cancellationToken);
        if (!deleted)
            throw new ProductNotFoundException(id);
    }

    private async Task<Product> GetByIdOrThrowAsync(int id, CancellationToken cancellationToken)
    {
        var product = await _repository.GetByIdAsync(id, cancellationToken);
        return product ?? throw new ProductNotFoundException(id);
    }

    private static IEnumerable<Product> Sort(IReadOnlyList<Product> products, ProductSortField field, bool ascending)
    {
        Func<Product, IComparable> keySelector = field switch
        {
            ProductSortField.Name => p => p.Name,
            ProductSortField.Category => p => p.Category,
            ProductSortField.SubCategory => p => p.SubCategory,
            ProductSortField.Price => p => p.Price,
            ProductSortField.Quantity => p => p.Quantity,
            _ => p => p.Id
        };

        return ascending ? products.OrderBy(keySelector) : products.OrderByDescending(keySelector);
    }
}
