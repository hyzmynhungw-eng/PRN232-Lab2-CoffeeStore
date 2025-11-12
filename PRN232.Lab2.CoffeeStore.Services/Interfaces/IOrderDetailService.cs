using PRN232.Lab2.CoffeeStore.Services.Common;
using PRN232.Lab2.CoffeeStore.Services.Models;

namespace PRN232.Lab2.CoffeeStore.Services.Interfaces
{
    public interface IOrderDetailService
    {
        Task<ServiceResult<PagedResult<OrderDetailModel>>> GetOrderDetailsAsync(QueryParameters parameters, int? orderId = null);
        Task<ServiceResult<IEnumerable<OrderDetailModel>>> GetOrderDetailsByOrderAsync(int orderId);
        Task<ServiceResult<OrderDetailModel>> GetOrderDetailByIdAsync(int id);
        Task<ServiceResult<OrderDetailModel>> CreateOrderDetailAsync(OrderDetailModel orderDetail);
        Task<ServiceResult<OrderDetailModel>> UpdateOrderDetailAsync(OrderDetailModel orderDetail);
        Task<ServiceResult<bool>> DeleteOrderDetailAsync(int id);
    }
}
