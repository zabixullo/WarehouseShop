using WSS.Domain.Enums;
using WSS.Domain.Exceptions;

namespace WSS.Domain;

/// <summary>
/// A single warehouse item (bed linen or dish). Immutable once constructed —
/// all invariants are enforced in the constructor so an invalid Product can never exist.
/// </summary>
public sealed class Product
{
    public int Id { get; }
    public string Name { get; }
    public ProductCategory Category { get; }
    public ProductSubCategory SubCategory { get; }
    public string Material { get; }
    public decimal Price { get; }
    public int Quantity { get; }
    public string Color { get; }
    public string Supplier { get; }

    public Product(
        int id,
        string name,
        ProductCategory category,
        ProductSubCategory subCategory,
        string material,
        decimal price,
        int quantity,
        string color,
        string supplier)
    {
        if (id <= 0)
            throw new DomainValidationException("Id must be a positive integer.");
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainValidationException("Name cannot be empty.");
        if (!category.AllowsSubCategory(subCategory))
            throw new DomainValidationException($"SubCategory '{subCategory}' is not valid for category '{category}'.");
        if (price < 0)
            throw new DomainValidationException("Price cannot be negative.");
        if (quantity < 0)
            throw new DomainValidationException("Quantity cannot be negative.");

        Id = id;
        Name = name.Trim();
        Category = category;
        SubCategory = subCategory;
        Material = string.IsNullOrWhiteSpace(material) ? "N/A" : material.Trim();
        Price = price;
        Quantity = quantity;
        Color = string.IsNullOrWhiteSpace(color) ? "N/A" : color.Trim();
        Supplier = string.IsNullOrWhiteSpace(supplier) ? "N/A" : supplier.Trim();
    }
}
