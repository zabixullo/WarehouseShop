using WSS.DAL;
using WSS.Domain;

namespace WSS.Service;

public sealed class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public IReadOnlyList<string> GetLoadWarnings()
    {
        _repository.GetAll();
        return _repository.Warnings;
    }

    public IReadOnlyList<Product> GetAll(ProductSortField sortField = ProductSortField.Id, bool ascending = true) =>
        Sort(_repository.GetAll(), sortField, ascending).ToList();

    public IReadOnlyList<Product> Search(ProductSearchCriteria criteria)
    {
        ArgumentNullException.ThrowIfNull(criteria);

        var query = _repository.GetAll().AsEnumerable();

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
