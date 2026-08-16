using Moq;
using WSS.Controller;
using WSS.Controller.Handlers;
using WSS.Domain;
using WSS.Domain.Enums;
using WSS.Infrastructure.Repositories;
using WSS.Service;
using WSS.UnitTests.Service;

namespace WSS.UnitTests.Controller;

public class CommandControllerTests
{
    private const string AdminUsername = "admin";
    private const string AdminPassword = "correct-horse-battery";

    private static CommandController CreateController(out ISessionContext sessionContext)
    {
        var catalog = new List<Product>
        {
            new(1, "Cotton Bedsheet", ProductCategory.BedLinens, ProductSubCategory.Sheets, "Cotton", 24.99m, 40, "White", "Acme"),
            new(2, "Ceramic Mug", ProductCategory.Dishes, ProductSubCategory.Cup, "Ceramic", 4.25m, 0, "Green", "Acme"),
        };
        IProductService productService = new ProductService(new FakeProductRepository(catalog));

        var hasher = new Pbkdf2PasswordHasher();
        var admin = new AppUser(1, AdminUsername, hasher.Hash(AdminPassword), UserRole.Admin);

        var userRepository = new Mock<IUserRepository>();
        userRepository.Setup(r => r.GetByUsernameAsync(AdminUsername, It.IsAny<CancellationToken>())).ReturnsAsync(admin);
        userRepository.Setup(r => r.GetByUsernameAsync(It.Is<string>(u => u != AdminUsername), It.IsAny<CancellationToken>()))
            .ReturnsAsync((AppUser?)null);

        sessionContext = new SessionContext();
        IAuthService authService = new AuthService(userRepository.Object, hasher, sessionContext);

        var handlers = new ICommandHandler[]
        {
            new ListCommandHandler(productService),
            new SearchCommandHandler(productService),
            new AddCommandHandler(productService),
            new UpdateCommandHandler(productService),
            new DeleteCommandHandler(productService),
            new LoginCommandHandler(authService),
            new ExitCommandHandler()
        };
        return new CommandController(handlers, sessionContext);
    }

    private static Task<CommandResult> LoginAsAdminAsync(CommandController controller) =>
        controller.ExecuteAsync($"LOGIN {AdminUsername} {AdminPassword}");

    [Fact]
    public async Task Execute_Help_ListsAllRegisteredCommands()
    {
        var controller = CreateController(out _);

        var result = await controller.ExecuteAsync("HELP");

        Assert.True(result.IsSuccess);
        Assert.Contains("LIST", result.Message);
        Assert.Contains("SEARCH", result.Message);
        Assert.Contains("EXIT", result.Message);
    }

    [Fact]
    public async Task Execute_Help_AsAnonymousUser_HidesAdminOnlyCommands()
    {
        var controller = CreateController(out _);

        var result = await controller.ExecuteAsync("HELP");

        Assert.DoesNotContain("ADD", result.Message);
        Assert.DoesNotContain("DELETE", result.Message);
    }

    [Fact]
    public async Task Execute_Help_AfterAdminLogin_ShowsAdminOnlyCommands()
    {
        var controller = CreateController(out _);
        await LoginAsAdminAsync(controller);

        var result = await controller.ExecuteAsync("HELP");

        Assert.Contains("ADD", result.Message);
        Assert.Contains("DELETE", result.Message);
    }

    [Fact]
    public async Task Execute_UnknownCommand_ReturnsError()
    {
        var controller = CreateController(out _);

        var result = await controller.ExecuteAsync("FROBNICATE");

        Assert.False(result.IsSuccess);
        Assert.Contains("Unknown command", result.Message);
    }

    [Fact]
    public async Task Execute_Blank_ReturnsError()
    {
        var controller = CreateController(out _);

        var result = await controller.ExecuteAsync("   ");

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task Execute_List_IsCaseInsensitiveAndReturnsProducts()
    {
        var controller = CreateController(out _);

        var result = await controller.ExecuteAsync("list");

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Products);
        Assert.Equal(2, result.Products!.Count);
    }

    [Fact]
    public async Task Execute_SearchById_CombinesWithOtherFilters()
    {
        var controller = CreateController(out _);

        var result = await controller.ExecuteAsync("SEARCH id=1 category=BedLinens");

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Products);
        Assert.Single(result.Products!);
        Assert.Equal(1, result.Products![0].Id);
    }

    [Fact]
    public async Task Execute_Exit_SetsShouldExit()
    {
        var controller = CreateController(out _);

        var result = await controller.ExecuteAsync("EXIT");

        Assert.True(result.ShouldExit);
    }

    [Fact]
    public async Task Execute_AddAsAnonymousUser_IsDeniedAndDoesNotAddProduct()
    {
        var controller = CreateController(out _);

        var result = await controller.ExecuteAsync("ADD name=Towel category=BedLinens subcategory=Blanket price=9.99 quantity=5");

        Assert.False(result.IsSuccess);
        Assert.Contains("Access denied", result.Message);

        var list = await controller.ExecuteAsync("LIST");
        Assert.Equal(2, list.Products!.Count);
    }

    [Fact]
    public async Task Execute_LoginWithWrongPassword_Fails()
    {
        var controller = CreateController(out var sessionContext);

        var result = await controller.ExecuteAsync($"LOGIN {AdminUsername} wrong-password");

        Assert.False(result.IsSuccess);
        Assert.False(sessionContext.IsAdmin);
    }

    [Fact]
    public async Task Execute_AddAfterAdminLogin_Succeeds()
    {
        var controller = CreateController(out var sessionContext);

        var login = await LoginAsAdminAsync(controller);
        Assert.True(login.IsSuccess);
        Assert.True(sessionContext.IsAdmin);

        var result = await controller.ExecuteAsync("ADD name=Towel category=BedLinens subcategory=Blanket price=9.99 quantity=5");

        Assert.True(result.IsSuccess);
        Assert.Contains("Added product", result.Message);

        var list = await controller.ExecuteAsync("LIST");
        Assert.Equal(3, list.Products!.Count);
    }

    [Fact]
    public async Task Execute_UpdateAfterAdminLogin_ChangesProduct()
    {
        var controller = CreateController(out _);
        await LoginAsAdminAsync(controller);

        var result = await controller.ExecuteAsync("UPDATE 1 price=99.99");

        Assert.True(result.IsSuccess);

        var search = await controller.ExecuteAsync("SEARCH id=1");
        Assert.Equal(99.99m, search.Products![0].Price);
    }

    [Fact]
    public async Task Execute_DeleteAfterAdminLogin_RemovesProduct()
    {
        var controller = CreateController(out _);
        await LoginAsAdminAsync(controller);

        var result = await controller.ExecuteAsync("DELETE 2");

        Assert.True(result.IsSuccess);

        var list = await controller.ExecuteAsync("LIST");
        Assert.Single(list.Products!);
    }

    [Fact]
    public async Task Execute_DeleteAsAnonymousUser_IsDenied()
    {
        var controller = CreateController(out _);

        var result = await controller.ExecuteAsync("DELETE 1");

        Assert.False(result.IsSuccess);
        Assert.Contains("Access denied", result.Message);
    }

    [Fact]
    public async Task Execute_DeleteUnknownIdAsAdmin_ReturnsFriendlyError()
    {
        var controller = CreateController(out _);
        await LoginAsAdminAsync(controller);

        var result = await controller.ExecuteAsync("DELETE 999");

        Assert.False(result.IsSuccess);
        Assert.Contains("999", result.Message);
    }
}
