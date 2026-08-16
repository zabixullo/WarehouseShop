using Microsoft.EntityFrameworkCore;
using WSS.Controller;
using WSS.Controller.Handlers;
using WSS.Domain;
using WSS.Domain.Enums;
using WSS.Infrastructure;
using WSS.Infrastructure.Repositories;
using WSS.Service;

namespace WSS.IntegrationTests;

/// <summary>
/// Wires the real Controller -> Service -> Repository -> EF Core stack (InMemory provider —
/// no Docker/SQL Server needed for `dotnet test`) and exercises full command flows end-to-end.
/// </summary>
public class EndToEndFlowTests
{
    private const string AdminUsername = "admin";
    private const string AdminPassword = "Sup3rSecret!";

    private static (CommandController Controller, ISessionContext Session) BuildApp(string databaseName)
    {
        var options = new DbContextOptionsBuilder<WarehouseDbContext>()
            .UseInMemoryDatabase(databaseName)
            .Options;
        var db = new WarehouseDbContext(options);
        db.Database.EnsureCreated();

        IProductRepository productRepository = new ProductRepository(db);
        IUserRepository userRepository = new UserRepository(db);
        IPasswordHasher hasher = new Pbkdf2PasswordHasher();
        ISessionContext session = new SessionContext();

        IProductService productService = new ProductService(productRepository);
        IAuthService authService = new AuthService(userRepository, hasher, session);

        var admin = new AppUser(1, AdminUsername, hasher.Hash(AdminPassword), UserRole.Admin);
        userRepository.AddAsync(admin).GetAwaiter().GetResult();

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

        return (new CommandController(handlers, session), session);
    }

    [Fact]
    public async Task List_ReturnsSeedDataFromEntityConfiguration()
    {
        var (controller, _) = BuildApp(nameof(List_ReturnsSeedDataFromEntityConfiguration));

        var list = await controller.ExecuteAsync("LIST");

        Assert.True(list.IsSuccess);
        Assert.Equal(28, list.Products!.Count);
    }

    [Fact]
    public async Task FullProductLifecycle_LoginAddSearchUpdateDelete_WorksEndToEnd()
    {
        var (controller, session) = BuildApp(nameof(FullProductLifecycle_LoginAddSearchUpdateDelete_WorksEndToEnd));

        var login = await controller.ExecuteAsync($"LOGIN {AdminUsername} {AdminPassword}");
        Assert.True(login.IsSuccess);
        Assert.True(session.IsAdmin);

        var add = await controller.ExecuteAsync(
            "ADD name=IntegrationTowel category=BedLinens subcategory=Blanket price=15.00 quantity=8");
        Assert.True(add.IsSuccess);

        var afterAdd = await controller.ExecuteAsync("SEARCH name=IntegrationTowel");
        Assert.NotNull(afterAdd.Products);
        var newId = Assert.Single(afterAdd.Products!).Id;

        var update = await controller.ExecuteAsync($"UPDATE {newId} price=20.00 quantity=3");
        Assert.True(update.IsSuccess);

        var afterUpdate = await controller.ExecuteAsync($"SEARCH id={newId}");
        Assert.Equal(20.00m, afterUpdate.Products![0].Price);
        Assert.Equal(3, afterUpdate.Products![0].Quantity);

        var delete = await controller.ExecuteAsync($"DELETE {newId}");
        Assert.True(delete.IsSuccess);

        var afterDelete = await controller.ExecuteAsync($"SEARCH id={newId}");
        Assert.Null(afterDelete.Products);
        Assert.Equal("No products found.", afterDelete.Message);
    }

    [Fact]
    public async Task AddWithoutLogin_IsRejectedByRoleGateAndProductIsNeverPersisted()
    {
        var (controller, session) = BuildApp(nameof(AddWithoutLogin_IsRejectedByRoleGateAndProductIsNeverPersisted));

        var add = await controller.ExecuteAsync("ADD name=Rejected category=Dishes subcategory=Cup price=1 quantity=1");

        Assert.False(add.IsSuccess);
        Assert.Contains("Access denied", add.Message);
        Assert.False(session.IsAdmin);

        var search = await controller.ExecuteAsync("SEARCH name=Rejected");
        Assert.Null(search.Products);
    }

    [Fact]
    public async Task LoginWithWrongPassword_KeepsSessionAnonymousAndDeniesAdminCommands()
    {
        var (controller, session) = BuildApp(nameof(LoginWithWrongPassword_KeepsSessionAnonymousAndDeniesAdminCommands));

        var login = await controller.ExecuteAsync($"LOGIN {AdminUsername} totally-wrong");
        Assert.False(login.IsSuccess);
        Assert.False(session.IsAdmin);

        var delete = await controller.ExecuteAsync("DELETE 1");
        Assert.False(delete.IsSuccess);
        Assert.Contains("Access denied", delete.Message);
    }
}
