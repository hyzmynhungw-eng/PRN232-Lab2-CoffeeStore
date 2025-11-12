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
    public class OrderDetailService : IOrderDetailService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public OrderDetailService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ServiceResult<PagedResult<OrderDetailModel>>> GetOrderDetailsAsync(QueryParameters parameters, int? orderId = null)
        {
            try
            {
                var repository = _unitOfWork.GetRepository<OrderDetail>();

                int? numericSearch = null;
                if (!string.IsNullOrWhiteSpace(parameters.Search) && int.TryParse(parameters.Search, out var searchValue))
                {
                    numericSearch = searchValue;
                }

                Expression<Func<OrderDetail, bool>> filter = d =>
                    (!orderId.HasValue || d.OrderId == orderId.Value) &&
                    (!numericSearch.HasValue || d.OrderId == numericSearch.Value || d.ProductId == numericSearch.Value);

                Func<IQueryable<OrderDetail>, IOrderedQueryable<OrderDetail>> orderBy = parameters.SortBy?.ToLower() switch
                {
                    "quantity" => parameters.SortDesc
                        ? q => q.OrderByDescending(d => d.Quantity)
                        : q => q.OrderBy(d => d.Quantity),
                    "unitprice" => parameters.SortDesc
                        ? q => q.OrderByDescending(d => d.UnitPrice)
                        : q => q.OrderBy(d => d.UnitPrice),
                    _ => q => q.OrderBy(d => d.OrderDetailId)
                };

                var totalCount = await repository.GetCountAsync(filter);
                var skip = (parameters.Page - 1) * parameters.PageSize;

                var details = await repository.GetAsync(
                    filter: filter,
                    orderBy: orderBy,
                    includeProperties: "Order,Product",
                    skip: skip,
                    take: parameters.PageSize);

                var detailModels = _mapper.Map<IEnumerable<OrderDetailModel>>(details);

                var pagedResult = new PagedResult<OrderDetailModel>
                {
                    Data = detailModels,
                    Page = parameters.Page,
                    PageSize = parameters.PageSize,
                    TotalCount = totalCount
                };

                return ServiceResult<PagedResult<OrderDetailModel>>.SuccessResult(pagedResult);
            }
            catch (Exception ex)
            {
                return ServiceResult<PagedResult<OrderDetailModel>>.ErrorResult($"Error retrieving order details: {ex.Message}");
            }
        }

        public async Task<ServiceResult<IEnumerable<OrderDetailModel>>> GetOrderDetailsByOrderAsync(int orderId)
        {
            try
            {
                var repository = _unitOfWork.GetRepository<OrderDetail>();
                var details = await repository.GetAsync(
                    filter: d => d.OrderId == orderId,
                    includeProperties: "Order,Product");

                var models = _mapper.Map<IEnumerable<OrderDetailModel>>(details);
                return ServiceResult<IEnumerable<OrderDetailModel>>.SuccessResult(models);
            }
            catch (Exception ex)
            {
                return ServiceResult<IEnumerable<OrderDetailModel>>.ErrorResult($"Error retrieving order details: {ex.Message}");
            }
        }

        public async Task<ServiceResult<OrderDetailModel>> GetOrderDetailByIdAsync(int id)
        {
            try
            {
                var repository = _unitOfWork.GetRepository<OrderDetail>();
                var detail = await repository.GetFirstOrDefaultAsync(
                    filter: d => d.OrderDetailId == id,
                    includeProperties: "Order,Product");

                if (detail == null)
                {
                    return ServiceResult<OrderDetailModel>.ErrorResult("Order detail not found");
                }

                var model = _mapper.Map<OrderDetailModel>(detail);
                return ServiceResult<OrderDetailModel>.SuccessResult(model);
            }
            catch (Exception ex)
            {
                return ServiceResult<OrderDetailModel>.ErrorResult($"Error retrieving order detail: {ex.Message}");
            }
        }

        public async Task<ServiceResult<OrderDetailModel>> CreateOrderDetailAsync(OrderDetailModel orderDetailModel)
        {
            try
            {
                var orderRepository = _unitOfWork.GetRepository<Order>();
                var productRepository = _unitOfWork.GetRepository<Product>();

                if (!await orderRepository.ExistsAsync(o => o.OrderId == orderDetailModel.OrderId))
                {
                    return ServiceResult<OrderDetailModel>.ErrorResult("Order does not exist");
                }

                if (!await productRepository.ExistsAsync(p => p.ProductId == orderDetailModel.ProductId))
                {
                    return ServiceResult<OrderDetailModel>.ErrorResult("Product does not exist");
                }

                var repository = _unitOfWork.GetRepository<OrderDetail>();
                var orderDetail = _mapper.Map<OrderDetail>(orderDetailModel);

                repository.Add(orderDetail);
                await _unitOfWork.SaveChangesAsync();

                var createdDetail = await repository.GetFirstOrDefaultAsync(
                    filter: d => d.OrderDetailId == orderDetail.OrderDetailId,
                    includeProperties: "Order,Product");

                var resultModel = _mapper.Map<OrderDetailModel>(createdDetail);
                return ServiceResult<OrderDetailModel>.SuccessResult(resultModel, "Order detail created successfully");
            }
            catch (Exception ex)
            {
                return ServiceResult<OrderDetailModel>.ErrorResult($"Error creating order detail: {ex.Message}");
            }
        }

        public async Task<ServiceResult<OrderDetailModel>> UpdateOrderDetailAsync(OrderDetailModel orderDetailModel)
        {
            try
            {
                var repository = _unitOfWork.GetRepository<OrderDetail>();
                var existingDetail = await repository.GetByIdAsync(orderDetailModel.OrderDetailId);

                if (existingDetail == null)
                {
                    return ServiceResult<OrderDetailModel>.ErrorResult("Order detail not found");
                }

                var orderRepository = _unitOfWork.GetRepository<Order>();
                if (!await orderRepository.ExistsAsync(o => o.OrderId == orderDetailModel.OrderId))
                {
                    return ServiceResult<OrderDetailModel>.ErrorResult("Order does not exist");
                }

                var productRepository = _unitOfWork.GetRepository<Product>();
                if (!await productRepository.ExistsAsync(p => p.ProductId == orderDetailModel.ProductId))
                {
                    return ServiceResult<OrderDetailModel>.ErrorResult("Product does not exist");
                }

                existingDetail.OrderId = orderDetailModel.OrderId;
                existingDetail.ProductId = orderDetailModel.ProductId;
                existingDetail.Quantity = orderDetailModel.Quantity;
                existingDetail.UnitPrice = orderDetailModel.UnitPrice;

                repository.Update(existingDetail);
                await _unitOfWork.SaveChangesAsync();

                var updatedDetail = await repository.GetFirstOrDefaultAsync(
                    filter: d => d.OrderDetailId == existingDetail.OrderDetailId,
                    includeProperties: "Order,Product");

                var resultModel = _mapper.Map<OrderDetailModel>(updatedDetail);
                return ServiceResult<OrderDetailModel>.SuccessResult(resultModel, "Order detail updated successfully");
            }
            catch (Exception ex)
            {
                return ServiceResult<OrderDetailModel>.ErrorResult($"Error updating order detail: {ex.Message}");
            }
        }

        public async Task<ServiceResult<bool>> DeleteOrderDetailAsync(int id)
        {
            try
            {
                var repository = _unitOfWork.GetRepository<OrderDetail>();
                var existingDetail = await repository.GetByIdAsync(id);

                if (existingDetail == null)
                {
                    return ServiceResult<bool>.ErrorResult("Order detail not found");
                }

                repository.Delete(existingDetail);
                await _unitOfWork.SaveChangesAsync();

                return ServiceResult<bool>.SuccessResult(true, "Order detail deleted successfully");
            }
            catch (Exception ex)
            {
                return ServiceResult<bool>.ErrorResult($"Error deleting order detail: {ex.Message}");
            }
        }
    }
}
