namespace PRN232.Lab2.CoffeeStore.Services.Models
{
    public class CategoryModel
    {
        public int CategoryId { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public DateTime? CreatedDate { get; set; }
        public List<ProductModel>? Products { get; set; }
    }
}