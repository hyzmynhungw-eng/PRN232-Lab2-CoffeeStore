using System.ComponentModel.DataAnnotations;

namespace PRN232.Lab2.CoffeeStore.API.Models
{
    public class CategoryRequest
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = null!;
        
        [StringLength(255)]
        public string? Description { get; set; }
    }

    public class ProductRequest
    {
        [Required]
        [StringLength(150)]
        public string Name { get; set; } = null!;
        
        [StringLength(255)]
        public string? Description { get; set; }
        
        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "CategoryId must be greater than 0")]
        public int CategoryId { get; set; }
        public bool? IsActive { get; set; }
    }

    public class QueryRequest
    {
        public string? Search { get; set; }
        public string? SortBy { get; set; }
        public bool SortDesc { get; set; } = false;
        
        [Range(1, int.MaxValue)]
        public int Page { get; set; } = 1;
        
        [Range(1, 100)]
        public int PageSize { get; set; } = 10;
        
        public string? Select { get; set; }
    }
    public class PaymentRequest
    {
        [Required(ErrorMessage = "OrderId is required")]
        public int? OrderId { get; set; }

        [Required(ErrorMessage = "Amount is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        public decimal Amount { get; set; }

        [StringLength(50, ErrorMessage = "PaymentMethod cannot exceed 50 characters")]
        public string? PaymentMethod { get; set; }

    }

    public class OrderRequest
    {
        [Required]
        [StringLength(50)]
        public string UserId { get; set; } = null!;

        public DateTime? OrderDate { get; set; }

        [StringLength(50)]
        public string? Status { get; set; }

        public int? PaymentId { get; set; }
    }

    public class OrderDetailRequest
    {
        [Required]
        public int OrderId { get; set; }

        [Required]
        public int ProductId { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal UnitPrice { get; set; }
    }
}
