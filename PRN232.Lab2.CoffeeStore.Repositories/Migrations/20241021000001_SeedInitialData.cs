using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PRN232.Lab2.CoffeeStore.Repositories.Migrations
{
    /// <inheritdoc />
    public partial class SeedInitialData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Insert admin user with hashed password (BCrypt hash of "admin123")
            migrationBuilder.InsertData(
                table: "User",
                columns: new[] { "UserId", "Username", "Email", "PasswordHash", "FirstName", "LastName", "Role", "IsActive", "CreatedDate" },
                values: new object[] { "00000000-0000-0000-0000-000000000001", "admin", "admin@coffeeshop.com", "$2a$11$V5KDWK5RUuZUfMMm4P0ZKu8KX0uKxgPKo5Zcdm5bHu4IETmU0t1wG", "Super", "Admin", "Admin", true, new DateTime(2024, 10, 21, 0, 0, 0, 0, DateTimeKind.Unspecified) }
            );

            // Insert categories (20)
            for (int i = 1; i <= 20; i++)
            {
                migrationBuilder.InsertData(
                    table: "Category",
                    columns: new[] { "CategoryId", "Name", "Description", "CreatedDate" },
                    values: new object[] { i, $"Category {i}", $"Description for Category {i}", new DateTime(2024, 10, 21, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                );
            }

            // Insert products (20)
            for (int i = 1; i <= 20; i++)
            {
                migrationBuilder.InsertData(
                    table: "Product",
                    columns: new[] { "ProductId", "Name", "Description", "Price", "CategoryId", "IsActive" },
                    values: new object[] { i, $"Product {i}", $"Description for Product {i}", 15.00m + (i * 2.5m), ((i - 1) % 20) + 1, true }
                );
            }

            // Insert orders (20)
            for (int i = 1; i <= 20; i++)
            {
                migrationBuilder.InsertData(
                    table: "Order",
                    columns: new[] { "OrderId", "UserId", "OrderDate", "Status" },
                    values: new object[] { i, "00000000-0000-0000-0000-000000000001", new DateTime(2024, 10, 21, 0, 0, 0, 0, DateTimeKind.Unspecified).AddDays(-i), i % 2 == 0 ? "Completed" : "Pending" }
                );
            }

            // Insert payments (20)
            for (int i = 1; i <= 20; i++)
            {
                migrationBuilder.InsertData(
                    table: "Payment",
                    columns: new[] { "PaymentId", "OrderId", "Amount", "PaymentMethod", "PaymentDate" },
                    values: new object[] { i, i, 50.00m + (i * 3.75m), i % 3 == 0 ? "Cash" : "Credit Card", new DateTime(2024, 10, 21, 0, 0, 0, 0, DateTimeKind.Unspecified).AddDays(-i) }
                );
            }

            // Insert order details (40)
            int orderDetailId = 1;
            for (int i = 1; i <= 20; i++)
            {
                migrationBuilder.InsertData(
                    table: "OrderDetail",
                    columns: new[] { "OrderDetailId", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                    values: new object[] { orderDetailId++, i, i, 1, 15.00m + (i * 2.5m) }
                );

                migrationBuilder.InsertData(
                    table: "OrderDetail",
                    columns: new[] { "OrderDetailId", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                    values: new object[] { orderDetailId++, i, ((i % 20) + 1), 1, 15.00m + (((i % 20) + 1) * 2.5m) }
                );
            }
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Delete all seeded data in reverse order
            migrationBuilder.DeleteData(
                table: "OrderDetail",
                keyColumn: "OrderDetailId",
                keyValue: null
            );

            migrationBuilder.DeleteData(
                table: "Payment",
                keyColumn: "PaymentId",
                keyValue: null
            );

            migrationBuilder.DeleteData(
                table: "Order",
                keyColumn: "OrderId",
                keyValue: null
            );

            migrationBuilder.DeleteData(
                table: "Product",
                keyColumn: "ProductId",
                keyValue: null
            );

            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "CategoryId",
                keyValue: null
            );

            migrationBuilder.DeleteData(
                table: "User",
                keyColumn: "UserId",
                keyValue: "00000000-0000-0000-0000-000000000001"
            );
        }
    }
}
