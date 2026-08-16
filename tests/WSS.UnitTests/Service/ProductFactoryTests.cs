using WSS.Domain;
using WSS.Domain.Enums;
using WSS.Domain.Exceptions;
using WSS.Service;

namespace WSS.UnitTests.Service;

public class ProductFactoryTests
{
    [Fact]
    public void Create_WithAllRequiredFields_BuildsProduct()
    {
        var product = ProductFactory.Create(7, new ProductUpsertRequest
        {
            Name = "Silk Sheet",
            Category = ProductCategory.BedLinens,
            SubCategory = ProductSubCategory.Sheets,
            Price = 30m,
            Quantity = 5
        });

        Assert.Equal(7, product.Id);
        Assert.Equal("Silk Sheet", product.Name);
        Assert.Equal("N/A", product.Material);
    }

    [Theory]
    [InlineData(null, "BedLinens", "Sheets", "10", "5")]
    [InlineData("Name", null, "Sheets", "10", "5")]
    public void Create_WithMissingRequiredField_Throws(string? name, string? category, string? subCategory, string? price, string? quantity)
    {
        var request = new ProductUpsertRequest
        {
            Name = name,
            Category = category is null ? null : Enum.Parse<ProductCategory>(category),
            SubCategory = subCategory is null ? null : Enum.Parse<ProductSubCategory>(subCategory),
            Price = price is null ? null : decimal.Parse(price),
            Quantity = quantity is null ? null : int.Parse(quantity)
        };

        Assert.Throws<DomainValidationException>(() => ProductFactory.Create(1, request));
    }

    [Fact]
    public void Merge_WithPartialRequest_KeepsUnspecifiedFieldsFromExisting()
    {
        var existing = new Product(1, "Old Name", ProductCategory.Dishes, ProductSubCategory.Cup, "Ceramic", 5m, 10, "White", "Acme");

        var merged = ProductFactory.Merge(existing, new ProductUpsertRequest { Price = 9.99m });

        Assert.Equal(1, merged.Id);
        Assert.Equal("Old Name", merged.Name);
        Assert.Equal(ProductCategory.Dishes, merged.Category);
        Assert.Equal(9.99m, merged.Price);
        Assert.Equal(10, merged.Quantity);
    }
}
