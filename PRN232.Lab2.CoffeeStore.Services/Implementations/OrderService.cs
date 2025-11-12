using AutoMapper;
using PRN232.Lab2.CoffeeStore.Repositories.Interfaces;
using PRN232.Lab2.CoffeeStore.Repositories.Models;
using PRN232.Lab2.CoffeeStore.Services.Common;
using PRN232.Lab2.CoffeeStore.Services.Interfaces;
using PRN232.Lab2.CoffeeStore.Services.Models;
using System.Linq;
using System.Linq.Expressions;

namespace PRN232.Lab2.CoffeeStore.Services.Implementations
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public OrderService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ServiceResult<PagedResult<OrderModel>>> GetOrdersAsync(QueryParameters parameters)
        {
            try
            {
                var repository = _unitOfWork.GetRepository<Order>();

                Expression<Func<Order, bool>>? filter = null;

                if (!string.IsNullOrWhiteSpace(parameters.Search))
                {
                    var search = parameters.Search.ToLower();
                    filter = o =>
                        (o.Status != null && o.Status.ToLower().Contains(search)) ||
                        o.UserId.ToLower().Contains(search);
                }

                Func<IQueryable<Order>, IOrderedQueryable<Order>> orderBy = parameters.SortBy?.ToLower() switch
                {
                    "orderdate" => parameters.SortDesc
                        ? q => q.OrderByDescending(o => o.OrderDate)
                        : q => q.OrderBy(o => o.OrderDate),
                    "status" => parameters.SortDesc
                        ? q => q.OrderByDescending(o => o.Status)
                        : q => q.OrderBy(o => o.Status),
                    "userid" => parameters.SortDesc
                        ? q => q.OrderByDescending(o => o.UserId)
                        : q => q.OrderBy(o => o.UserId),
                    _ => q => q.OrderBy(o => o.OrderId)
                };

                var totalCount = await repository.GetCountAsync(filter);
                var skip = (parameters.Page - 1) * parameters.PageSize;

                var orders = await repository.GetAsync(
                    filter: filter,
                    orderBy: orderBy,
                    includeProperties: "Payment,OrderDetails",
                    skip: skip,
                    take: parameters.PageSize);

                var orderModels = _mapper.Map<IEnumerable<OrderModel>>(orders);

                var pagedResult = new PagedResult<OrderModel>
                {
                    Data = orderModels,
                    Page = parameters.Page,
                    PageSize = parameters.PageSize,
                    TotalCount = totalCount
                };

                return ServiceResult<PagedResult<OrderModel>>.SuccessResult(pagedResult);
            }
            catch (Exception ex)
            {
                return ServiceResult<PagedResult<OrderModel>>.ErrorResult($"Error retrieving orders: {ex.Message}");
            }
        }

        public async Task<ServiceResult<OrderModel>> GetOrderByIdAsync(int id)
        {
            try
            {
                var repository = _unitOfWork.GetRepository<Order>();
                var order = await repository.GetFirstOrDefaultAsync(
                    filter: o => o.OrderId == id,
                    includeProperties: "Payment,OrderDetails");

                if (order == null)
                {
                    return ServiceResult<OrderModel>.ErrorResult("Order not found");
                }

                var orderModel = _mapper.Map<OrderModel>(order);
                return ServiceResult<OrderModel>.SuccessResult(orderModel);
            }
            catch (Exception ex)
            {
                return ServiceResult<OrderModel>.ErrorResult($"Error retrieving order: {ex.Message}");
            }
        }

        public async Task<ServiceResult<OrderModel>> CreateOrderAsync(OrderModel orderModel)
        {
            try
            {
                var repository = _unitOfWork.GetRepository<Order>();
                var order = _mapper.Map<Order>(orderModel);

                order.OrderDate ??= DateTime.UtcNow;

                repository.Add(order);
                await _unitOfWork.SaveChangesAsync();

                var createdOrder = await repository.GetFirstOrDefaultAsync(
                    filter: o => o.OrderId == order.OrderId,
                    includeProperties: "Payment,OrderDetails");

                var resultModel = _mapper.Map<OrderModel>(createdOrder);
                return ServiceResult<OrderModel>.SuccessResult(resultModel, "Order created successfully");
            }
            catch (Exception ex)
            {
                return ServiceResult<OrderModel>.ErrorResult($"Error creating order: {ex.Message}");
            }
        }

        public async Task<ServiceResult<OrderModel>> UpdateOrderAsync(OrderModel orderModel)
        {
            try
            {
                var repository = _unitOfWork.GetRepository<Order>();
                var existingOrder = await repository.GetByIdAsync(orderModel.OrderId);

                if (existingOrder == null)
                {
                    return ServiceResult<OrderModel>.ErrorResult("Order not found");
                }

                existingOrder.UserId = orderModel.UserId;
                existingOrder.Status = orderModel.Status;
                existingOrder.PaymentId = orderModel.PaymentId;
                existingOrder.OrderDate = orderModel.OrderDate ?? existingOrder.OrderDate;

                repository.Update(existingOrder);
                await _unitOfWork.SaveChangesAsync();

                var updatedOrder = await repository.GetFirstOrDefaultAsync(
                    filter: o => o.OrderId == existingOrder.OrderId,
                    includeProperties: "Payment,OrderDetails");

                var resultModel = _mapper.Map<OrderModel>(updatedOrder);
                return ServiceResult<OrderModel>.SuccessResult(resultModel, "Order updated successfully");
            }
            catch (Exception ex)
            {
                return ServiceResult<OrderModel>.ErrorResult($"Error updating order: {ex.Message}");
            }
        }

        public async Task<ServiceResult<bool>> DeleteOrderAsync(int id)
        {
            try
            {
                var repository = _unitOfWork.GetRepository<Order>();
                var order = await repository.GetFirstOrDefaultAsync(
                    filter: o => o.OrderId == id,
                    includeProperties: "OrderDetails,Payments");

                if (order == null)
                {
                    return ServiceResult<bool>.ErrorResult("Order not found");
                }

                if (order.OrderDetails.Any())
                {
                    return ServiceResult<bool>.ErrorResult("Cannot delete order that has order details");
                }

                if (order.Payments.Any())
                {
                    return ServiceResult<bool>.ErrorResult("Cannot delete order that has associated payments");
                }

                repository.Delete(order);
                await _unitOfWork.SaveChangesAsync();

                return ServiceResult<bool>.SuccessResult(true, "Order deleted successfully");
            }
            catch (Exception ex)
            {
                return ServiceResult<bool>.ErrorResult($"Error deleting order: {ex.Message}");
            }
        }
    }
}
