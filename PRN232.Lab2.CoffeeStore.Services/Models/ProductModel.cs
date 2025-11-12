namespace PRN232.Lab2.CoffeeStore.Services.Models
{
    public class ProductModel
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
        public bool? IsActive { get; set; }
        public CategoryModel? Category { get; set; }
    }
}
