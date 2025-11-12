using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PRN232.Lab2.CoffeeStore.Services.Common;
using PRN232.Lab2.CoffeeStore.Services.Models;

namespace PRN232.Lab2.CoffeeStore.Services.Interfaces
{
    public interface IPaymentService
    {
        Task<ServiceResult<PaymentModel>> CreatePaymentAsync(PaymentModel payment);
        Task<ServiceResult<PagedResult<PaymentModel>>> GetPaymentsAsync(QueryParameters parameters);
        Task<ServiceResult<PaymentModel>> GetPaymentByIdAsync(int id);
        Task<ServiceResult<PaymentModel>> UpdatePaymentAsync(PaymentModel payment);
        Task<ServiceResult<bool>> DeletePaymentAsync(int id);
    }
}