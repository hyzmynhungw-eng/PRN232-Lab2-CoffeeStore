using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using PRN232.Lab2.CoffeeStore.Repositories.Data;
using PRN232.Lab2.CoffeeStore.Repositories.Models;

namespace PRN232.Lab2.CoffeeStore.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MaintenanceController : ControllerBase
    {
        private readonly CoffeeStoreDbContext _dbContext;
        private readonly ILogger<MaintenanceController> _logger;
        private readonly IWebHostEnvironment _environment;

        private const string AdminUserId = "00000000-0000-0000-0000-000000000001";

        public MaintenanceController(
            CoffeeStoreDbContext dbContext,
            ILogger<MaintenanceController> logger,
            IWebHostEnvironment environment)
        {
            _dbContext = dbContext;
            _logger = logger;
            _environment = environment;
        }

        [HttpPost("seed-database")]
        public async Task<IActionResult> SeedDatabase()
        {
            if (!_environment.IsDevelopment())
            {
                return Forbid("Database seeding is only allowed in the Development environment.");
            }

            // Ensure a clean schema exists in dev
            await EnsureFreshSchemaAsync();

            await using var transaction = await _dbContext.Database.BeginTransactionAsync();

            try
            {
                await ClearExistingDataAsync();
                await ReseedIdentityAsync();
                await SeedAdminUserAsync();
                await SeedCategoriesAsync();
                await SeedProductsAsync();
                await SeedOrdersAsync();
                await SeedPaymentsAsync();
                await SeedOrderDetailsAsync();

                await transaction.CommitAsync();

                return Ok(new { message = "Database reset and seeded successfully." });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Failed to seed database.");
                return StatusCode(500, new
                {
                    message = "Failed to seed database.",
                    error = ex.Message
                });
            }
        }

        private async Task EnsureFreshSchemaAsync()
        {
            var creator = _dbContext.Database.GetService<IRelationalDatabaseCreator>();

            if (!await creator.CanConnectAsync())
            {
                await creator.CreateAsync();
            }

            // If any core table is missing, drop and recreate schema (dev-only endpoint)
            var coreTables = new[] { "User", "Category", "Product", "Order", "Payment", "OrderDetail" };
            foreach (var t in coreTables)
            {
                if (!await TableExistsAsync(t))
                {
                    await _dbContext.Database.EnsureDeletedAsync();
                    await _dbContext.Database.EnsureCreatedAsync();
                    return;
                }
            }
        }

        private async Task<bool> TableExistsAsync(string tableName)
        {
            try
            {
                // Will throw if table does not exist
                await _dbContext.Database.ExecuteSqlRawAsync($"SELECT TOP 1 1 FROM [{tableName}] WITH (NOLOCK)");
                return true;
            }
            catch
            {
                return false;
            }
        }

        private async Task ClearExistingDataAsync()
        {
            await _dbContext.Database.ExecuteSqlRawAsync("DELETE FROM [OrderDetail];");
            await _dbContext.Database.ExecuteSqlRawAsync("DELETE FROM [Payment];");
            await _dbContext.Database.ExecuteSqlRawAsync("DELETE FROM [Order];");
            await _dbContext.Database.ExecuteSqlRawAsync("DELETE FROM [Product];");
            await _dbContext.Database.ExecuteSqlRawAsync("DELETE FROM [Category];");
            await _dbContext.Database.ExecuteSqlRawAsync("DELETE FROM [User];");
            _dbContext.ChangeTracker.Clear();
        }

        private async Task ReseedIdentityAsync()
        {
            await _dbContext.Database.ExecuteSqlRawAsync("DBCC CHECKIDENT ('Category', RESEED, 0);");
            await _dbContext.Database.ExecuteSqlRawAsync("DBCC CHECKIDENT ('Product', RESEED, 0);");
            await _dbContext.Database.ExecuteSqlRawAsync("DBCC CHECKIDENT ('Order', RESEED, 0);");
            await _dbContext.Database.ExecuteSqlRawAsync("DBCC CHECKIDENT ('Payment', RESEED, 0);");
            await _dbContext.Database.ExecuteSqlRawAsync("DBCC CHECKIDENT ('OrderDetail', RESEED, 0);");
        }

        private async Task SeedAdminUserAsync()
        {
            var adminUser = new User
            {
                UserId = AdminUserId,
                Username = "admin",
                Email = "admin@coffeeshop.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("password"),
                FirstName = "Super",
                LastName = "Admin",
                Role = "Admin",
                IsActive = true,
                CreatedDate = DateTime.UtcNow
            };

            _dbContext.Users.Add(adminUser);
            await _dbContext.SaveChangesAsync();
        }

        private async Task SeedCategoriesAsync()
        {
            var categories = new List<Category>();
            for (var i = 1; i <= 20; i++)
            {
                categories.Add(new Category
                {
                    Name = $"Category {i}",
                    Description = $"Description for Category {i}",
                    CreatedDate = DateTime.UtcNow
                });
            }

            _dbContext.Categories.AddRange(categories);
            await _dbContext.SaveChangesAsync();
        }

        private async Task SeedProductsAsync()
        {
            var products = new List<Product>();
            for (var i = 1; i <= 20; i++)
            {
                products.Add(new Product
                {
                    Name = $"Product {i}",
                    Description = $"Description for Product {i}",
                    Price = 15.00m + (i * 2.5m),
                    CategoryId = ((i - 1) % 20) + 1,
                    IsActive = true
                });
            }

            _dbContext.Products.AddRange(products);
            await _dbContext.SaveChangesAsync();
        }

        private async Task SeedOrdersAsync()
        {
            var orders = new List<Order>();
            for (var i = 1; i <= 20; i++)
            {
                orders.Add(new Order
                {
                    UserId = AdminUserId,
                    OrderDate = DateTime.UtcNow.AddDays(-i),
                    Status = i % 2 == 0 ? "Completed" : "Pending"
                });
            }

            _dbContext.Orders.AddRange(orders);
            await _dbContext.SaveChangesAsync();
        }

        private async Task SeedPaymentsAsync()
        {
            var payments = new List<Payment>();
            for (var i = 1; i <= 20; i++)
            {
                payments.Add(new Payment
                {
                    OrderId = i,
                    Amount = 50.00m + (i * 3.75m),
                    PaymentMethod = i % 3 == 0 ? "Cash" : "Credit Card",
                    PaymentDate = DateTime.UtcNow.AddDays(-i)
                });
            }

            _dbContext.Payments.AddRange(payments);
            await _dbContext.SaveChangesAsync();
        }

        private async Task SeedOrderDetailsAsync()
        {
            var orderDetails = new List<OrderDetail>();
            for (var i = 1; i <= 20; i++)
            {
                var unitPricePrimary = 15.00m + (i * 2.5m);
                orderDetails.Add(new OrderDetail
                {
                    OrderId = i,
                    ProductId = i,
                    Quantity = 1,
                    UnitPrice = unitPricePrimary
                });

                var secondProductId = (i % 20) + 1;
                var unitPriceSecondary = 15.00m + (secondProductId * 2.5m);
                orderDetails.Add(new OrderDetail
                {
                    OrderId = i,
                    ProductId = secondProductId,
                    Quantity = 1,
                    UnitPrice = unitPriceSecondary
                });
            }

            _dbContext.OrderDetails.AddRange(orderDetails);
            await _dbContext.SaveChangesAsync();
        }
    }
}
