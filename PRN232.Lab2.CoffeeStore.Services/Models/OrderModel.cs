namespace PRN232.Lab2.CoffeeStore.Services.Models
{
    public class OrderModel
    {
        public int OrderId { get; set; }
        public string UserId { get; set; } = null!;
        public DateTime? OrderDate { get; set; }
        public string? Status { get; set; }
        public int? PaymentId { get; set; }
        public UserModel? User { get; set; }
        public PaymentModel? Payment { get; set; }
        public List<OrderDetailModel>? OrderDetails { get; set; }
    }
}