namespace PRN232.Lab2.CoffeeStore.Services.Models
{
    public class PaymentModel
    {
        public int PaymentId { get; set; }
        public int? OrderId { get; set; }
        public decimal Amount { get; set; }
        public DateTime? PaymentDate { get; set; }
        public string? PaymentMethod { get; set; }
        public OrderModel? Order { get; set; }
    }
}