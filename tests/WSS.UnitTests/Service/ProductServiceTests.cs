using WSS.Domain;
using WSS.Domain.Enums;
using WSS.Domain.Exceptions;
using WSS.Service;
using WSS.Service.Exceptions;

namespace WSS.UnitTests.Service;

public class ProductServiceTests
{
    private static Product P(int id, string name, ProductCategory category, ProductSubCategory sub,
        decimal price, int qty, string material = "Cotton") =>
        new(id, name, category, sub, material, price, qty, "White", "Acme");

    private static List<Product> Catalog() => new()
    {
        P(1, "Cotton Bedsheet", ProductCategory.BedLinens, ProductSubCategory.Sheets, 24.99m, 40),
        P(2, "Linen Duvet Cover", ProductCategory.BedLinens, ProductSubCategory.DuvetCover, 58.75m, 0),
        P(3, "Ceramic Mug", ProductCategory.Dishes, ProductSubCategory.Cup, 4.25m, 150),
        P(4, "Porcelain Plate", ProductCategory.Dishes, ProductSubCategory.Plate, 9.75m, 120),
        P(5, "Wool Blanket", ProductCategory.BedLinens, ProductSubCategory.Blanket, 45.00m, 15),
    };

    private static IProductService CreateService(out FakeProductRepository repository, List<Product>? catalog = null)
    {
        repository = new FakeProductRepository(catalog ?? Catalog());
        return new ProductService(repository);
    }

    [Fact]
    public async Task Search_WithNoFilters_ReturnsEveryProduct()
    {
        var service = CreateService(out _);

        var results = await service.SearchAsync(new ProductSearchCriteria());

        Assert.Equal(5, results.Count);
    }

    [Fact]
    public async Task Search_ByCategory_ReturnsOnlyMatchingCategory()
    {
        var service = CreateService(out _);

        var results = await service.SearchAsync(new ProductSearchCriteria { Category = ProductCategory.Dishes });

        Assert.Equal(2, results.Count);
        Assert.All(results, p => Assert.Equal(ProductCategory.Dishes, p.Category));
    }

    [Fact]
    public async Task Search_ByNameContains_IsCaseInsensitive()
    {
        var service = CreateService(out _);

        var results = await service.SearchAsync(new ProductSearchCriteria { NameContains = "bedsheet" });

        Assert.Single(results);
        Assert.Equal(1, results[0].Id);
    }

    [Fact]
    public async Task Search_ByPriceRange_CombinesWithAndLogic()
    {
        var service = CreateService(out _);

        var results = await service.SearchAsync(new ProductSearchCriteria { MinPrice = 10m, MaxPrice = 50m });

        Assert.Equal(new[] { 1, 5 }, results.Select(p => p.Id).OrderBy(id => id));
    }

    [Fact]
    public async Task Search_InStockOnly_ExcludesZeroQuantity()
    {
        var service = CreateService(out _);

        var results = await service.SearchAsync(new ProductSearchCriteria { InStockOnly = true });

        Assert.DoesNotContain(results, p => p.Id == 2);
        Assert.Equal(4, results.Count);
    }

    [Fact]
    public async Task Search_CombiningCategoryAndPriceRange_AppliesBothFilters()
    {
        var service = CreateService(out _);

        var results = await service.SearchAsync(new ProductSearchCriteria
        {
            Category = ProductCategory.BedLinens,
            MaxPrice = 30m
        });

        Assert.Single(results);
        Assert.Equal(1, results[0].Id);
    }

    [Fact]
    public async Task Search_WithNoMatches_ReturnsEmptyList()
    {
        var service = CreateService(out _);

        var results = await service.SearchAsync(new ProductSearchCriteria { Id = 999 });

        Assert.Empty(results);
    }

    [Fact]
    public async Task GetAll_SortedByPriceAscending_OrdersCorrectly()
    {
        var service = CreateService(out _);

        var results = await service.GetAllAsync(ProductSortField.Price, ascending: true);

        Assert.Equal(new[] { 3, 4, 1, 5, 2 }, results.Select(p => p.Id));
    }

    [Fact]
    public async Task GetAll_SortedByPriceDescending_OrdersCorrectly()
    {
        var service = CreateService(out _);

        var results = await service.GetAllAsync(ProductSortField.Price, ascending: false);

        Assert.Equal(new[] { 2, 5, 1, 4, 3 }, results.Select(p => p.Id));
    }

    [Fact]
    public async Task GetAll_SortedByName_OrdersAlphabetically()
    {
        var service = CreateService(out _);

        var results = await service.GetAllAsync(ProductSortField.Name, ascending: true);

        Assert.Equal("Ceramic Mug", results[0].Name);
        Assert.Equal("Wool Blanket", results[^1].Name);
    }

    [Fact]
    public async Task GetAll_DefaultSort_OrdersById()
    {
        var service = CreateService(out _);

        var results = await service.GetAllAsync();

        Assert.Equal(new[] { 1, 2, 3, 4, 5 }, results.Select(p => p.Id));
    }

    [Fact]
    public async Task CreateAsync_AssignsNextAvailableId()
    {
        var service = CreateService(out _);

        var created = await service.CreateAsync(new ProductUpsertRequest
        {
            Name = "New Pillow",
            Category = ProductCategory.BedLinens,
            SubCategory = ProductSubCategory.Pillowcase,
            Price = 12.5m,
            Quantity = 3
        });

        Assert.Equal(6, created.Id);
        Assert.Equal("New Pillow", created.Name);

        var all = await service.GetAllAsync();
        Assert.Equal(6, all.Count);
    }

    [Fact]
    public async Task CreateAsync_MissingRequiredField_ThrowsDomainValidationException()
    {
        var service = CreateService(out _);

        await Assert.ThrowsAsync<DomainValidationException>(() =>
            service.CreateAsync(new ProductUpsertRequest { Name = "Incomplete" }));
    }

    [Fact]
    public async Task UpdateAsync_PartialFields_MergesOverExistingValues()
    {
        var service = CreateService(out _);

        var updated = await service.UpdateAsync(1, new ProductUpsertRequest { Price = 19.99m });

        Assert.Equal(1, updated.Id);
        Assert.Equal("Cotton Bedsheet", updated.Name);
        Assert.Equal(19.99m, updated.Price);
    }

    [Fact]
    public async Task UpdateAsync_UnknownId_ThrowsProductNotFoundException()
    {
        var service = CreateService(out _);

        await Assert.ThrowsAsync<ProductNotFoundException>(() =>
            service.UpdateAsync(999, new ProductUpsertRequest { Price = 1m }));
    }

    [Fact]
    public async Task DeleteAsync_RemovesProduct()
    {
        var service = CreateService(out _);

        await service.DeleteAsync(1);

        var all = await service.GetAllAsync();
        Assert.DoesNotContain(all, p => p.Id == 1);
    }

    [Fact]
    public async Task DeleteAsync_UnknownId_ThrowsProductNotFoundException()
    {
        var service = CreateService(out _);

        await Assert.ThrowsAsync<ProductNotFoundException>(() => service.DeleteAsync(999));
    }
}
