using AutoMapper;
using PRN232.Lab2.CoffeeStore.Repositories.Interfaces;
using PRN232.Lab2.CoffeeStore.Repositories.Models;
using PRN232.Lab2.CoffeeStore.Services.Common;
using PRN232.Lab2.CoffeeStore.Services.Interfaces;
using PRN232.Lab2.CoffeeStore.Services.Models;
using System.Linq.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PRN232.Lab2.CoffeeStore.Services.Implementations
{
    public class PaymentService : IPaymentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public PaymentService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        // --- CREATE ---
        public async Task<ServiceResult<PaymentModel>> CreatePaymentAsync(PaymentModel paymentModel)
        {
            try
            {
                var payment = _mapper.Map<Payment>(paymentModel);
                var repository = _unitOfWork.GetRepository<Payment>();

                // Set PaymentDate if it's null (assuming it should be set upon creation)
                if (payment.PaymentDate == null)
                {
                    payment.PaymentDate = DateTime.UtcNow;
                }

                repository.Add(payment);
                await _unitOfWork.SaveChangesAsync();

                var result = _mapper.Map<PaymentModel>(payment);
                return ServiceResult<PaymentModel>.SuccessResult(result, "Payment created successfully");
            }
            catch (Exception ex)
            {
                return ServiceResult<PaymentModel>.ErrorResult($"Error creating payment: {ex.Message}");
            }
        }

        // --- READ (By ID) ---
        public async Task<ServiceResult<PaymentModel>> GetPaymentByIdAsync(int id)
        {
            try
            {
                var repository = _unitOfWork.GetRepository<Payment>();
                // Include Orders and Order (assuming these are needed for context, or remove if not)
                var payment = await repository.GetFirstOrDefaultAsync(
                    filter: p => p.PaymentId == id,
                    includeProperties: "Order,Orders");

                if (payment == null)
                {
                    return ServiceResult<PaymentModel>.ErrorResult("Payment not found");
                }

                var paymentModel = _mapper.Map<PaymentModel>(payment);
                return ServiceResult<PaymentModel>.SuccessResult(paymentModel);
            }
            catch (Exception ex)
            {
                return ServiceResult<PaymentModel>.ErrorResult($"Error retrieving payment: {ex.Message}");
            }
        }

        // --- READ (Paged List) ---
        public async Task<ServiceResult<PagedResult<PaymentModel>>> GetPaymentsAsync(QueryParameters parameters)
        {
            try
            {
                var repository = _unitOfWork.GetRepository<Payment>();

                // Filter by PaymentMethod
                Expression<Func<Payment, bool>>? filter = null;
                if (!string.IsNullOrEmpty(parameters.Search))
                {
                    filter = p => p.PaymentMethod != null && p.PaymentMethod.Contains(parameters.Search);
                }

                // Default sorting by PaymentDate
                Func<IQueryable<Payment>, IOrderedQueryable<Payment>>? orderBy = q => q.OrderByDescending(p => p.PaymentDate);

                var totalCount = await repository.GetCountAsync(filter);
                var skip = (parameters.Page - 1) * parameters.PageSize;

                var payments = await repository.GetAsync(
                    filter: filter,
                    orderBy: orderBy,
                    skip: skip,
                    take: parameters.PageSize);

                var paymentModels = _mapper.Map<IEnumerable<PaymentModel>>(payments);

                var result = new PagedResult<PaymentModel>
                {
                    Data = paymentModels,
                    Page = parameters.Page,
                    PageSize = parameters.PageSize,
                    TotalCount = totalCount
                };

                return ServiceResult<PagedResult<PaymentModel>>.SuccessResult(result);
            }
            catch (Exception ex)
            {
                return ServiceResult<PagedResult<PaymentModel>>.ErrorResult($"Error retrieving payments: {ex.Message}");
            }
        }

        // --- UPDATE ---
        public async Task<ServiceResult<PaymentModel>> UpdatePaymentAsync(PaymentModel paymentModel)
        {
            try
            {
                var repository = _unitOfWork.GetRepository<Payment>();
                var existingPayment = await repository.GetByIdAsync(paymentModel.PaymentId);

                if (existingPayment == null)
                {
                    return ServiceResult<PaymentModel>.ErrorResult("Payment not found");
                }

                // Map updated fields
                _mapper.Map(paymentModel, existingPayment);

                repository.Update(existingPayment);
                await _unitOfWork.SaveChangesAsync();

                var result = _mapper.Map<PaymentModel>(existingPayment);
                return ServiceResult<PaymentModel>.SuccessResult(result, "Payment updated successfully");
            }
            catch (Exception ex)
            {
                return ServiceResult<PaymentModel>.ErrorResult($"Error updating payment: {ex.Message}");
            }
        }

        // --- DELETE ---
        public async Task<ServiceResult<bool>> DeletePaymentAsync(int id)
        {
            try
            {
                var repository = _unitOfWork.GetRepository<Payment>();
                // Load related collections to check for dependency
                var payment = await repository.GetFirstOrDefaultAsync(
                    filter: p => p.PaymentId == id,
                    includeProperties: "Orders");

                if (payment == null)
                {
                    return ServiceResult<bool>.ErrorResult("Payment not found");
                }

                // Check if any Orders reference this payment
                if (payment.Orders.Any())
                {
                    return ServiceResult<bool>.ErrorResult("Cannot delete payment that has associated orders.");
                }

                repository.Delete(payment);
                await _unitOfWork.SaveChangesAsync();

                return ServiceResult<bool>.SuccessResult(true, "Payment deleted successfully");
            }
            catch (Exception ex)
            {
                return ServiceResult<bool>.ErrorResult($"Error deleting payment: {ex.Message}");
            }
        }
    }
}
