using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PRN232.Lab2.CoffeeStore.API.Models; 
using PRN232.Lab2.CoffeeStore.Services.Common;
using PRN232.Lab2.CoffeeStore.Services.Interfaces;
using PRN232.Lab2.CoffeeStore.Services.Models;
using System.Dynamic;
using System.Reflection;

namespace PRN232.Lab2.CoffeeStore.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }


        [HttpGet]
        public async Task<IActionResult> GetPayments([FromQuery] QueryRequest request)
        {
            // Map QueryRequest (Controller DTO) to QueryParameters (Service DTO)
            var parameters = new QueryParameters
            {
                Search = request.Search,
                SortBy = request.SortBy,
                SortDesc = request.SortDesc,
                Page = request.Page,
                PageSize = request.PageSize,
                Select = request.Select
            };

            var result = await _paymentService.GetPaymentsAsync(parameters);

            if (!result.Success)
            {
                return BadRequest(new { message = result.Message, errors = result.Errors });
            }

            var response = result.Data;

            // Field selection logic
            if (!string.IsNullOrEmpty(request.Select))
            {
                var selectedFields = request.Select.Split(',').Select(f => f.Trim()).ToList();
                var filteredData = response!.Data.Select(item => ApplyFieldSelection(item, selectedFields));

                return Ok(new
                {
                    data = filteredData,
                    page = response.Page,
                    pageSize = response.PageSize,
                    totalCount = response.TotalCount,
                    totalPages = response.TotalPages,
                    hasPrevious = response.HasPrevious,
                    hasNext = response.HasNext
                });
            }

            return Ok(response);
        }

        // --- GET BY ID ---
        // GET: api/Payment/5?select=PaymentId,Amount,PaymentMethod
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPayment(int id, [FromQuery] string? select)
        {
            var result = await _paymentService.GetPaymentByIdAsync(id);

            if (!result.Success)
            {
                return NotFound(new { message = result.Message });
            }

            // Field selection logic for single item
            if (!string.IsNullOrEmpty(select))
            {
                var selectedFields = select.Split(',').Select(f => f.Trim()).ToList();
                var filteredData = ApplyFieldSelection(result.Data!, selectedFields);
                return Ok(filteredData);
            }

            return Ok(result.Data);
        }

        // --- CREATE ---
        // POST: api/Payment
        [HttpPost]
        public async Task<IActionResult> CreatePayment([FromBody] PaymentRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Map Request DTO to Service Model DTO
            var paymentModel = new PaymentModel
            {
                OrderId = request.OrderId,
                Amount = request.Amount,
                PaymentMethod = request.PaymentMethod,
                // PaymentId và PaymentDate sẽ được Service thiết lập
            };

            var result = await _paymentService.CreatePaymentAsync(paymentModel);

            if (!result.Success)
            {
                return BadRequest(new { message = result.Message, errors = result.Errors });
            }

            return CreatedAtAction(nameof(GetPayment), new { id = result.Data!.PaymentId }, result.Data);
        }

        // --- UPDATE ---
        // PUT: api/Payment/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePayment(int id, [FromBody] PaymentRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var paymentModel = new PaymentModel
            {
                PaymentId = id,
                OrderId = request.OrderId,
                Amount = request.Amount,
                PaymentMethod = request.PaymentMethod
            };

            var result = await _paymentService.UpdatePaymentAsync(paymentModel);

            if (!result.Success)
            {
                if (result.Message == "Payment not found")
                    return NotFound(new { message = result.Message });

                return BadRequest(new { message = result.Message, errors = result.Errors });
            }

            // Trả về dữ liệu đã cập nhật
            return Ok(result.Data);
        }

        // --- DELETE ---
        // DELETE: api/Payment/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePayment(int id)
        {
            var result = await _paymentService.DeletePaymentAsync(id);

            if (!result.Success)
            {
                if (result.Message == "Payment not found")
                    return NotFound(new { message = result.Message });

                return BadRequest(new { message = result.Message });
            }

            return NoContent();
        }

        // --- Helper method for field selection ---
        private static object ApplyFieldSelection(object source, List<string> fields)
        {
            var expando = new ExpandoObject() as IDictionary<string, object>;
            var sourceType = source.GetType();

            foreach (var field in fields)
            {
                var property = sourceType.GetProperty(field, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
                if (property != null)
                {
                    var value = property.GetValue(source);
                    expando.Add(property.Name, value!);
                }
            }

            return expando;
        }
    }
}