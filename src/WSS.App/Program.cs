using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WSS.App;
using WSS.App.Options;
using WSS.Controller;
using WSS.Controller.Handlers;
using WSS.Infrastructure;
using WSS.Infrastructure.Repositories;
using WSS.Service;
using WSS.View;

var appInfo = new AppInfo(
    Name: "LinenDish Warehouse Management System",
    Version: "2.0.0",
    CreatedOn: new DateOnly(2026, 8, 16),
    DeveloperName: "[Zabikhullohkhuja_Rastamkhujaev]",
    DeveloperEmail: "[Zabikhullohkhuja_Rastamkhujaev@student.itpu.uz]");

// Anchor the content root to the build output directory (where appsettings.json is copied)
// rather than the process's working directory, so `dotnet run --project src/WSS.App` works
// the same whether it's invoked from the repo root or from inside the project folder.
var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
{
    Args = args,
    ContentRootPath = AppContext.BaseDirectory
});

builder.Services.Configure<AdminSeedOptions>(builder.Configuration.GetSection(AdminSeedOptions.SectionName));

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Missing ConnectionStrings:DefaultConnection in appsettings.json.");

// SQLite resolves a relative Data Source against the process's working directory, not the
// content root, so a relative path in appsettings.json would land in a different place
// depending on where `dotnet run` was invoked from. Anchor it to the build output directory
// (same rationale as ContentRootPath above) so the database file location is deterministic.
var sqliteConnectionStringBuilder = new SqliteConnectionStringBuilder(connectionString);
if (!Path.IsPathRooted(sqliteConnectionStringBuilder.DataSource))
    sqliteConnectionStringBuilder.DataSource = Path.Combine(AppContext.BaseDirectory, sqliteConnectionStringBuilder.DataSource);
connectionString = sqliteConnectionStringBuilder.ConnectionString;

builder.Services.AddDbContext<WarehouseDbContext>(options => options.UseSqlite(connectionString));

builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();
builder.Services.AddSingleton<ISessionContext, SessionContext>();
builder.Services.AddSingleton<IView, ConsoleView>();
builder.Services.AddSingleton(appInfo);

builder.Services.AddScoped<ICommandHandler, ListCommandHandler>();
builder.Services.AddScoped<ICommandHandler, SearchCommandHandler>();
builder.Services.AddScoped<ICommandHandler, AddCommandHandler>();
builder.Services.AddScoped<ICommandHandler, UpdateCommandHandler>();
builder.Services.AddScoped<ICommandHandler, DeleteCommandHandler>();
builder.Services.AddScoped<ICommandHandler, LoginCommandHandler>();
builder.Services.AddScoped<ICommandHandler, ExitCommandHandler>();
builder.Services.AddScoped<CommandController>();
builder.Services.AddScoped<AppRunner>();

using var host = builder.Build();

using var scope = host.Services.CreateScope();
await DbInitializer.InitializeAsync(scope.ServiceProvider);

var runner = scope.ServiceProvider.GetRequiredService<AppRunner>();
await runner.RunAsync();

return 0;
