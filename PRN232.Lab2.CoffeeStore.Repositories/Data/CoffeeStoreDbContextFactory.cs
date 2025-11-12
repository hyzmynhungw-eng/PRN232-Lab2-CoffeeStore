using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System;

namespace PRN232.Lab2.CoffeeStore.Repositories.Data;

/// <summary>
/// Design-time factory for creating DbContext instances during migrations
/// This allows EF Core CLI to work without dependency injection
/// </summary>
public class CoffeeStoreDbContextFactory : IDesignTimeDbContextFactory<CoffeeStoreDbContext>
{
    public CoffeeStoreDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .AddJsonFile("appsettings.Development.json", optional: true)
            .Build();

        var optionsBuilder = new DbContextOptionsBuilder<CoffeeStoreDbContext>();
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        optionsBuilder.UseSqlServer(connectionString);

        return new CoffeeStoreDbContext(optionsBuilder.Options);
    }
}
