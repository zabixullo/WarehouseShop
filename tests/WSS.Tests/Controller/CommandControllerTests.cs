using WSS.Controller;
using WSS.Controller.Handlers;
using WSS.DAL;
using WSS.Domain;
using WSS.Domain.Enums;
using WSS.Service;
using WSS.Tests.Service;

namespace WSS.Tests.Controller;

public class CommandControllerTests
{
    private static CommandController CreateController()
    {
        var catalog = new List<Product>
        {
            new(1, "Cotton Bedsheet", ProductCategory.BedLinens, ProductSubCategory.Sheets, "Cotton", 24.99m, 40, "White", "Acme"),
            new(2, "Ceramic Mug", ProductCategory.Dishes, ProductSubCategory.Cup, "Ceramic", 4.25m, 0, "Green", "Acme"),
        };
        IProductService service = new ProductService(new FakeProductRepository(catalog));

        var handlers = new ICommandHandler[]
        {
            new ListCommandHandler(service),
            new SearchCommandHandler(service),
            new ExitCommandHandler()
        };
        return new CommandController(handlers);
    }

    [Fact]
    public void Execute_Help_ListsAllRegisteredCommands()
    {
        var controller = CreateController();

        var result = controller.Execute("HELP");

        Assert.True(result.IsSuccess);
        Assert.Contains("LIST", result.Message);
        Assert.Contains("SEARCH", result.Message);
        Assert.Contains("EXIT", result.Message);
    }

    [Fact]
    public void Execute_UnknownCommand_ReturnsError()
    {
        var controller = CreateController();

        var result = controller.Execute("FROBNICATE");

        Assert.False(result.IsSuccess);
        Assert.Contains("Unknown command", result.Message);
    }

    [Fact]
    public void Execute_Blank_ReturnsError()
    {
        var controller = CreateController();

        var result = controller.Execute("   ");

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public void Execute_List_IsCaseInsensitiveAndReturnsProducts()
    {
        var controller = CreateController();

        var result = controller.Execute("list");

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Products);
        Assert.Equal(2, result.Products!.Count);
    }

    [Fact]
    public void Execute_ListWithUndefinedNumericSortField_ReturnsError()
    {
        var controller = CreateController();

        var result = controller.Execute("LIST 23");

        Assert.False(result.IsSuccess);
        Assert.Contains("Unknown sort field '23'", result.Message);
    }

    [Fact]
    public void Execute_ListWithKeyValueArg_SuggestsSearchInstead()
    {
        var controller = CreateController();

        var result = controller.Execute("LIST id=3");

        Assert.False(result.IsSuccess);
        Assert.Contains("SEARCH id=3", result.Message);
    }

    [Fact]
    public void Execute_SearchById_CombinesWithOtherFilters()
    {
        var controller = CreateController();

        var result = controller.Execute("SEARCH id=1 category=BedLinens");

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Products);
        Assert.Single(result.Products!);
        Assert.Equal(1, result.Products![0].Id);
    }

    [Fact]
    public void Execute_SearchById_MismatchedWithOtherFilter_ReturnsNoProductsFound()
    {
        var controller = CreateController();

        // product 1 exists but is BedLinens, not Dishes — the AND of both filters should match nothing.
        var result = controller.Execute("SEARCH id=1 category=Dishes");

        Assert.True(result.IsSuccess);
        Assert.Null(result.Products);
        Assert.Equal("No products found.", result.Message);
    }

    [Fact]
    public void Execute_SearchWithBareWord_IsShorthandForNameSearch()
    {
        var controller = CreateController();

        var result = controller.Execute("SEARCH Cotton");

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Products);
        Assert.Single(result.Products!);
        Assert.Equal(1, result.Products![0].Id);
    }

    [Fact]
    public void Execute_SearchWithBareWordAndExplicitFilter_CombinesWithAndLogic()
    {
        var controller = CreateController();

        var result = controller.Execute("SEARCH Cotton category=Dishes");

        Assert.True(result.IsSuccess);
        Assert.Null(result.Products);
        Assert.Equal("No products found.", result.Message);
    }

    [Fact]
    public void Execute_SearchWithNoMatches_ReturnsNoProductsFoundMessage()
    {
        var controller = CreateController();

        var result = controller.Execute("SEARCH id=999");

        Assert.True(result.IsSuccess);
        Assert.Null(result.Products);
        Assert.Equal("No products found.", result.Message);
    }

    [Fact]
    public void Execute_SearchWithInvalidFilterValue_ReturnsError()
    {
        var controller = CreateController();

        var result = controller.Execute("SEARCH minPrice=notanumber");

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public void Execute_Exit_SetsShouldExit()
    {
        var controller = CreateController();

        var result = controller.Execute("EXIT");

        Assert.True(result.ShouldExit);
    }
}
