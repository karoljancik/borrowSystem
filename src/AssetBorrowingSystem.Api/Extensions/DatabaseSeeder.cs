using AssetBorrowingSystem.Domain;
using AssetBorrowingSystem.Infrastructure.Data;

namespace AssetBorrowingSystem.Api.Extensions;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        
        // Ensure database is created and migrations are applied
        await context.Database.EnsureCreatedAsync();

        if (!context.Assets.Any())
        {
            var assets = new List<Asset>
            {
                new Asset("Dell XPS 15", "High performance laptop for developers"),
                new Asset("MacBook Pro M3", "Apple laptop with M3 chip"),
                new Asset("Logitech MX Master 3", "Ergonomic wireless mouse"),
                new Asset("Samsung 34' Ultrawide", "Curved ultrawide monitor"),
                new Asset("Jabra Evolve2 65", "Wireless noise-canceling headset")
            };

            await context.Assets.AddRangeAsync(assets);
            await context.SaveChangesAsync();
        }
    }
}
