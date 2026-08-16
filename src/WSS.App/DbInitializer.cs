using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using WSS.App.Options;
using WSS.Domain;
using WSS.Domain.Enums;
using WSS.Infrastructure;
using WSS.Infrastructure.Repositories;
using WSS.Service;

namespace WSS.App;

/// <summary>Applies pending EF Core migrations and seeds the configured admin account on first run.</summary>
internal static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<WarehouseDbContext>();
        await db.Database.MigrateAsync();

        var userRepository = services.GetRequiredService<IUserRepository>();
        if (await userRepository.AnyAsync())
            return;

        var adminOptions = services.GetRequiredService<IOptions<AdminSeedOptions>>().Value;
        if (string.IsNullOrWhiteSpace(adminOptions.Password))
            throw new InvalidOperationException(
                "AdminSeed:Password must be set in appsettings.json to provision the first admin account.");

        var hasher = services.GetRequiredService<IPasswordHasher>();
        var admin = new AppUser(1, adminOptions.Username, hasher.Hash(adminOptions.Password), UserRole.Admin);
        await userRepository.AddAsync(admin);
    }
}
