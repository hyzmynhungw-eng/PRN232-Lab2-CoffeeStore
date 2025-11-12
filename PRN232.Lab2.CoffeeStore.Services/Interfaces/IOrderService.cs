using PRN232.Lab2.CoffeeStore.Services.Common;
using PRN232.Lab2.CoffeeStore.Services.Models;

namespace PRN232.Lab2.CoffeeStore.Services.Interfaces
{
    public interface IOrderService
    {
        Task<ServiceResult<PagedResult<OrderModel>>> GetOrdersAsync(QueryParameters parameters);
        Task<ServiceResult<OrderModel>> GetOrderByIdAsync(int id);
        Task<ServiceResult<OrderModel>> CreateOrderAsync(OrderModel order);
        Task<ServiceResult<OrderModel>> UpdateOrderAsync(OrderModel order);
        Task<ServiceResult<bool>> DeleteOrderAsync(int id);
    }
}
