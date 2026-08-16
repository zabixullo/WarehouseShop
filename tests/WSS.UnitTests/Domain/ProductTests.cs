using WSS.Domain;
using WSS.Domain.Enums;
using WSS.Domain.Exceptions;

namespace WSS.UnitTests.Domain;

public class ProductTests
{
    private static Product ValidProduct() => new(
        id: 1,
        name: "Cotton Bedsheet",
        category: ProductCategory.BedLinens,
        subCategory: ProductSubCategory.Sheets,
        material: "Cotton",
        price: 24.99m,
        quantity: 10,
        color: "White",
        supplier: "LinoTex Textiles");

    [Fact]
    public void Constructor_WithValidData_SetsAllProperties()
    {
        var product = ValidProduct();

        Assert.Equal(1, product.Id);
        Assert.Equal("Cotton Bedsheet", product.Name);
        Assert.Equal(ProductCategory.BedLinens, product.Category);
        Assert.Equal(ProductSubCategory.Sheets, product.SubCategory);
        Assert.Equal(24.99m, product.Price);
        Assert.Equal(10, product.Quantity);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Constructor_WithNonPositiveId_Throws(int id)
    {
        Assert.Throws<DomainValidationException>(() => new Product(
            id, "Name", ProductCategory.Dishes, ProductSubCategory.Plate, "Ceramic", 5m, 1, "White", "Acme"));
    }

    [Fact]
    public void Constructor_WithEmptyName_Throws()
    {
        Assert.Throws<DomainValidationException>(() => new Product(
            1, "   ", ProductCategory.Dishes, ProductSubCategory.Plate, "Ceramic", 5m, 1, "White", "Acme"));
    }

    [Fact]
    public void Constructor_WithNegativePrice_Throws()
    {
        Assert.Throws<DomainValidationException>(() => new Product(
            1, "Mug", ProductCategory.Dishes, ProductSubCategory.Cup, "Ceramic", -1m, 1, "White", "Acme"));
    }

    [Fact]
    public void Constructor_WithNegativeQuantity_Throws()
    {
        Assert.Throws<DomainValidationException>(() => new Product(
            1, "Mug", ProductCategory.Dishes, ProductSubCategory.Cup, "Ceramic", 5m, -1, "White", "Acme"));
    }

    [Fact]
    public void Constructor_WithSubCategoryFromWrongCategory_Throws()
    {
        // Plate belongs to Dishes, not BedLinens.
        Assert.Throws<DomainValidationException>(() => new Product(
            1, "Mismatch", ProductCategory.BedLinens, ProductSubCategory.Plate, "Cotton", 5m, 1, "White", "Acme"));
    }

    [Fact]
    public void Constructor_WithBlankOptionalFields_FallsBackToNA()
    {
        var product = new Product(
            1, "Basic Bowl", ProductCategory.Dishes, ProductSubCategory.Bowl, "  ", 3m, 5, "", "   ");

        Assert.Equal("N/A", product.Material);
        Assert.Equal("N/A", product.Color);
        Assert.Equal("N/A", product.Supplier);
    }
}
