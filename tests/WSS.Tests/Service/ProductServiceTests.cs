using WSS.Domain;
using WSS.Domain.Enums;
using WSS.Service;

namespace WSS.Tests.Service;

public class ProductServiceTests
{
    private static Product P(int id, string name, ProductCategory category, ProductSubCategory sub,
        decimal price, int qty, string material = "Cotton") =>
        new(id, name, category, sub, material, price, qty, "White", "Acme");

    private static readonly IReadOnlyList<Product> Catalog = new List<Product>
    {
        P(1, "Cotton Bedsheet", ProductCategory.BedLinens, ProductSubCategory.Sheets, 24.99m, 40),
        P(2, "Linen Duvet Cover", ProductCategory.BedLinens, ProductSubCategory.DuvetCover, 58.75m, 0),
        P(3, "Ceramic Mug", ProductCategory.Dishes, ProductSubCategory.Cup, 4.25m, 150),
        P(4, "Porcelain Plate", ProductCategory.Dishes, ProductSubCategory.Plate, 9.75m, 120),
        P(5, "Wool Blanket", ProductCategory.BedLinens, ProductSubCategory.Blanket, 45.00m, 15),
    };

    private static IProductService CreateService() => new ProductService(new FakeProductRepository(Catalog));

    [Fact]
    public void Search_WithNoFilters_ReturnsEveryProduct()
    {
        var service = CreateService();

        var results = service.Search(new ProductSearchCriteria());

        Assert.Equal(5, results.Count);
    }

    [Fact]
    public void Search_ByCategory_ReturnsOnlyMatchingCategory()
    {
        var service = CreateService();

        var results = service.Search(new ProductSearchCriteria { Category = ProductCategory.Dishes });

        Assert.Equal(2, results.Count);
        Assert.All(results, p => Assert.Equal(ProductCategory.Dishes, p.Category));
    }

    [Fact]
    public void Search_ByNameContains_IsCaseInsensitive()
    {
        var service = CreateService();

        var results = service.Search(new ProductSearchCriteria { NameContains = "bedsheet" });

        Assert.Single(results);
        Assert.Equal(1, results[0].Id);
    }

    [Fact]
    public void Search_ByPriceRange_CombinesWithAndLogic()
    {
        var service = CreateService();

        var results = service.Search(new ProductSearchCriteria { MinPrice = 10m, MaxPrice = 50m });

        Assert.Equal(new[] { 1, 5 }, results.Select(p => p.Id).OrderBy(id => id));
    }

    [Fact]
    public void Search_InStockOnly_ExcludesZeroQuantity()
    {
        var service = CreateService();

        var results = service.Search(new ProductSearchCriteria { InStockOnly = true });

        Assert.DoesNotContain(results, p => p.Id == 2);
        Assert.Equal(4, results.Count);
    }

    [Fact]
    public void Search_CombiningCategoryAndPriceRange_AppliesBothFilters()
    {
        var service = CreateService();

        var results = service.Search(new ProductSearchCriteria
        {
            Category = ProductCategory.BedLinens,
            MaxPrice = 30m
        });

        Assert.Single(results);
        Assert.Equal(1, results[0].Id);
    }

    [Fact]
    public void Search_WithNoMatches_ReturnsEmptyList()
    {
        var service = CreateService();

        var results = service.Search(new ProductSearchCriteria { Id = 999 });

        Assert.Empty(results);
    }

    [Fact]
    public void GetAll_SortedByPriceAscending_OrdersCorrectly()
    {
        var service = CreateService();

        var results = service.GetAll(ProductSortField.Price, ascending: true);

        Assert.Equal(new[] { 3, 4, 1, 5, 2 }, results.Select(p => p.Id));
    }

    [Fact]
    public void GetAll_SortedByPriceDescending_OrdersCorrectly()
    {
        var service = CreateService();

        var results = service.GetAll(ProductSortField.Price, ascending: false);

        Assert.Equal(new[] { 2, 5, 1, 4, 3 }, results.Select(p => p.Id));
    }

    [Fact]
    public void GetAll_SortedByName_OrdersAlphabetically()
    {
        var service = CreateService();

        var results = service.GetAll(ProductSortField.Name, ascending: true);

        Assert.Equal("Ceramic Mug", results[0].Name);
        Assert.Equal("Wool Blanket", results[^1].Name);
    }

    [Fact]
    public void GetAll_DefaultSort_OrdersById()
    {
        var service = CreateService();

        var results = service.GetAll();

        Assert.Equal(new[] { 1, 2, 3, 4, 5 }, results.Select(p => p.Id));
    }
}
