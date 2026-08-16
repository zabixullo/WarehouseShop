using WSS.Domain;
using WSS.Domain.Exceptions;

namespace WSS.Service;

/// <summary>Builds validated <see cref="Product"/> instances from loosely-typed create/update input.</summary>
public static class ProductFactory
{
    /// <summary>Builds a brand-new product. All fields except Material/Color/Supplier are required.</summary>
    public static Product Create(int id, ProductUpsertRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.Name is null)
            throw new DomainValidationException("Name is required.");
        if (request.Category is null)
            throw new DomainValidationException("Category is required.");
        if (request.SubCategory is null)
            throw new DomainValidationException("SubCategory is required.");
        if (request.Price is null)
            throw new DomainValidationException("Price is required.");
        if (request.Quantity is null)
            throw new DomainValidationException("Quantity is required.");

        return new Product(
            id,
            request.Name,
            request.Category.Value,
            request.SubCategory.Value,
            request.Material ?? string.Empty,
            request.Price.Value,
            request.Quantity.Value,
            request.Color ?? string.Empty,
            request.Supplier ?? string.Empty);
    }

    /// <summary>Merges provided fields over an existing product's current values, re-validating the result.</summary>
    public static Product Merge(Product existing, ProductUpsertRequest request)
    {
        ArgumentNullException.ThrowIfNull(existing);
        ArgumentNullException.ThrowIfNull(request);

        return new Product(
            existing.Id,
            request.Name ?? existing.Name,
            request.Category ?? existing.Category,
            request.SubCategory ?? existing.SubCategory,
            request.Material ?? existing.Material,
            request.Price ?? existing.Price,
            request.Quantity ?? existing.Quantity,
            request.Color ?? existing.Color,
            request.Supplier ?? existing.Supplier);
    }
}
