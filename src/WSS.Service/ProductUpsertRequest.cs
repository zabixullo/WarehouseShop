using WSS.Domain.Enums;

namespace WSS.Service;

/// <summary>
/// Loosely-typed input for creating or partially updating a product. Unset (null) fields mean
/// "leave unchanged" on update, or "use the domain default" on create. Immutable value object.
/// </summary>
public sealed record ProductUpsertRequest
{
    public string? Name { get; init; }
    public ProductCategory? Category { get; init; }
    public ProductSubCategory? SubCategory { get; init; }
    public string? Material { get; init; }
    public decimal? Price { get; init; }
    public int? Quantity { get; init; }
    public string? Color { get; init; }
    public string? Supplier { get; init; }
}
