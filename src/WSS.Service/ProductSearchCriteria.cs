using WSS.Domain.Enums;

namespace WSS.Service;

/// <summary>
/// A combinable set of filters for product search. All set fields are combined with AND logic.
/// Immutable value object — use `with` expressions to build up a criteria instance.
/// </summary>
public sealed record ProductSearchCriteria
{
    public int? Id { get; init; }
    public string? NameContains { get; init; }
    public ProductCategory? Category { get; init; }
    public ProductSubCategory? SubCategory { get; init; }
    public decimal? MinPrice { get; init; }
    public decimal? MaxPrice { get; init; }
    public int? MinQuantity { get; init; }
    public int? MaxQuantity { get; init; }
    public bool InStockOnly { get; init; }
}
