using Microsoft.EntityFrameworkCore;

namespace PRN232.Lab2.CoffeeStore.Repositories.Data;

/// <summary>
/// Helper class to manage database migrations and seeding
/// Can be called during application startup to ensure database is up to date
/// </summary>
public static class MigrationHelper
{
    /// <summary>
    /// Applies pending migrations and seeds the database
    /// </summary>
    public static async Task ApplyMigrationsAsync(CoffeeStoreDbContext context)
    {
        try
        {
            var pendingMigrations = await context.Database.GetPendingMigrationsAsync();
            if (pendingMigrations.Any())
            {
                await context.Database.MigrateAsync();
                Console.WriteLine($"Applied {pendingMigrations.Count()} migration(s)");
            }
            else
            {
                Console.WriteLine("Database is up to date");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error applying migrations: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Verifies the seeded data exists
    /// </summary>
    public static async Task<bool> VerifySeededDataAsync(CoffeeStoreDbContext context)
    {
        try
        {
            var adminExists = await context.Users.AnyAsync(u => u.Username == "admin");
            var categoryCount = await context.Categories.CountAsync();
            var productCount = await context.Products.CountAsync();
            var orderCount = await context.Orders.CountAsync();
            var paymentCount = await context.Payments.CountAsync();
            var orderDetailCount = await context.OrderDetails.CountAsync();

            Console.WriteLine("Database Seeding Verification:");
            Console.WriteLine($"  Admin User: {(adminExists ? "✓" : "✗")}");
            Console.WriteLine($"  Categories: {categoryCount}/20");
            Console.WriteLine($"  Products: {productCount}/20");
            Console.WriteLine($"  Orders: {orderCount}/20");
            Console.WriteLine($"  Payments: {paymentCount}/20");
            Console.WriteLine($"  Order Details: {orderDetailCount}/40");

            return adminExists && categoryCount == 20 && productCount == 20 && orderCount == 20;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error verifying seeded data: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Gets the applied migrations
    /// </summary>
    public static async Task<List<string>> GetAppliedMigrationsAsync(CoffeeStoreDbContext context)
    {
        try
        {
            var appliedMigrations = await context.Database.GetAppliedMigrationsAsync();
            return appliedMigrations.ToList();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error retrieving migrations: {ex.Message}");
            return new List<string>();
        }
    }
}
