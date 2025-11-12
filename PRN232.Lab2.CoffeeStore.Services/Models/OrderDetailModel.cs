namespace PRN232.Lab2.CoffeeStore.Services.Models
{
    public class OrderDetailModel
    {
        public int OrderDetailId { get; set; }
        public int? OrderId { get; set; }
        public int? ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public OrderModel? Order { get; set; }
        public ProductModel? Product { get; set; }
    }
}