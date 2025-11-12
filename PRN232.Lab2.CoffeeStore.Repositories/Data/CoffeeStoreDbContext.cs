using Microsoft.EntityFrameworkCore;
using PRN232.Lab2.CoffeeStore.Repositories.Models;
using BCrypt.Net;

namespace PRN232.Lab2.CoffeeStore.Repositories.Data;

public partial class CoffeeStoreDbContext(DbContextOptions<CoffeeStoreDbContext> options) : DbContext(options)
{
    public virtual DbSet<Category> Categories { get; set; }
    public virtual DbSet<Order> Orders { get; set; }
    public virtual DbSet<OrderDetail> OrderDetails { get; set; }
    public virtual DbSet<Payment> Payments { get; set; }
    public virtual DbSet<Product> Products { get; set; }
    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Có thể thêm cấu hình chuỗi kết nối nếu cần
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("PK__Category__19093A0B1AAF545E");
            entity.ToTable("Category");
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())").HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.OrderId).HasName("PK__Order__C3905BCF98683E59");
            entity.ToTable("Order");
            entity.Property(e => e.OrderDate).HasDefaultValueSql("(getdate())").HasColumnType("datetime");
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.UserId).HasMaxLength(50);

            entity.HasOne(d => d.Payment).WithMany(p => p.Orders)
                .HasForeignKey(d => d.PaymentId)
                .HasConstraintName("FK__Order__PaymentId__4222D4EF");

            entity.HasOne(d => d.User).WithMany(p => p.Orders)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_Order_User");
        });

        modelBuilder.Entity<OrderDetail>(entity =>
        {
            entity.HasKey(e => e.OrderDetailId).HasName("PK__OrderDet__D3B9D36C8E6EDA6C");
            entity.ToTable("OrderDetail");
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Order).WithMany(p => p.OrderDetails)
                .HasForeignKey(d => d.OrderId)
                .HasConstraintName("FK__OrderDeta__Order__45F365D3");

            entity.HasOne(d => d.Product).WithMany(p => p.OrderDetails)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("FK__OrderDeta__Produ__46E78A0C");
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.PaymentId).HasName("PK__Payment__9B556A38F757C8B8");
            entity.ToTable("Payment");
            entity.Property(e => e.Amount).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.PaymentDate).HasDefaultValueSql("(getdate())").HasColumnType("datetime");
            entity.Property(e => e.PaymentMethod).HasMaxLength(50);

            entity.HasOne(d => d.Order).WithMany(p => p.Payments)
                .HasForeignKey(d => d.OrderId)
                .HasConstraintName("FK_Payment_Order");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.ProductId).HasName("PK__Product__B40CC6CDBEC4A731");
            entity.ToTable("Product");
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Name).HasMaxLength(150);
            entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Category).WithMany(p => p.Products)
                .HasForeignKey(d => d.CategoryId)
                .HasConstraintName("FK__Product__Categor__3A81B327");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId);
            entity.ToTable("User");
            entity.Property(e => e.UserId).HasMaxLength(50);
            entity.Property(e => e.Username).HasMaxLength(100);
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.PasswordHash).HasMaxLength(255);
            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.LastName).HasMaxLength(100);
            entity.Property(e => e.Role).HasMaxLength(50);
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())").HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        // Seed data
        SeedData(modelBuilder);

        // Gọi phần mở rộng nếu có
        OnModelCreatingPartial(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        var adminPasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123");
        
        // Seed admin user
        modelBuilder.Entity<User>().HasData(
            new User
            {
                UserId = "00000000-0000-0000-0000-000000000001",
                Username = "admin",
                Email = "admin@coffeeshop.com",
                PasswordHash = adminPasswordHash,
                FirstName = "Super",
                LastName = "Admin",
                Role = "Admin",
                IsActive = true,
                CreatedDate = DateTime.UtcNow
            }
        );

        // Seed categories
        var categories = new List<Category>();
        for (int i = 1; i <= 20; i++)
        {
            categories.Add(new Category
            {
                CategoryId = i,
                Name = $"Category {i}",
                Description = $"Description for Category {i}",
                CreatedDate = DateTime.UtcNow
            });
        }
        modelBuilder.Entity<Category>().HasData(categories);

        // Seed products
        var products = new List<Product>();
        for (int i = 1; i <= 20; i++)
        {
            products.Add(new Product
            {
                ProductId = i,
                Name = $"Product {i}",
                Description = $"Description for Product {i}",
                Price = 15.00m + (i * 2.5m),
                CategoryId = ((i - 1) % 20) + 1,
                IsActive = true
            });
        }
        modelBuilder.Entity<Product>().HasData(products);

        // Seed orders
        var orders = new List<Order>();
        for (int i = 1; i <= 20; i++)
        {
            orders.Add(new Order
            {
                OrderId = i,
                UserId = "00000000-0000-0000-0000-000000000001",
                OrderDate = DateTime.UtcNow.AddDays(-i),
                Status = i % 2 == 0 ? "Completed" : "Pending"
            });
        }
        modelBuilder.Entity<Order>().HasData(orders);

        // Seed payments
        var payments = new List<Payment>();
        for (int i = 1; i <= 20; i++)
        {
            payments.Add(new Payment
            {
                PaymentId = i,
                OrderId = i,
                Amount = 50.00m + (i * 3.75m),
                PaymentMethod = i % 3 == 0 ? "Cash" : "Credit Card",
                PaymentDate = DateTime.UtcNow.AddDays(-i)
            });
        }
        modelBuilder.Entity<Payment>().HasData(payments);

        // Seed order details
        var orderDetails = new List<OrderDetail>();
        int orderDetailId = 1;
        for (int i = 1; i <= 20; i++)
        {
            orderDetails.Add(new OrderDetail
            {
                OrderDetailId = orderDetailId++,
                OrderId = i,
                ProductId = i,
                Quantity = 1,
                UnitPrice = 15.00m + (i * 2.5m)
            });

            orderDetails.Add(new OrderDetail
            {
                OrderDetailId = orderDetailId++,
                OrderId = i,
                ProductId = ((i % 20) + 1),
                Quantity = 1,
                UnitPrice = 15.00m + (((i % 20) + 1) * 2.5m)
            });
        }
        modelBuilder.Entity<OrderDetail>().HasData(orderDetails);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
