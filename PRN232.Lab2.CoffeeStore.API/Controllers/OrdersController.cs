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
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet]
        public async Task<IActionResult> GetOrders([FromQuery] QueryRequest request)
        {
            var parameters = new QueryParameters
            {
                Search = request.Search,
                SortBy = request.SortBy,
                SortDesc = request.SortDesc,
                Page = request.Page,
                PageSize = request.PageSize,
                Select = request.Select
            };

            var result = await _orderService.GetOrdersAsync(parameters);

            if (!result.Success)
            {
                return BadRequest(new { message = result.Message, errors = result.Errors });
            }

            var response = result.Data;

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

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrder(int id, [FromQuery] string? select)
        {
            var result = await _orderService.GetOrderByIdAsync(id);

            if (!result.Success)
            {
                return NotFound(new { message = result.Message });
            }

            if (!string.IsNullOrEmpty(select))
            {
                var selectedFields = select.Split(',').Select(f => f.Trim()).ToList();
                var filteredData = ApplyFieldSelection(result.Data!, selectedFields);
                return Ok(filteredData);
            }

            return Ok(result.Data);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] OrderRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var orderModel = new OrderModel
            {
                UserId = request.UserId,
                OrderDate = request.OrderDate,
                Status = request.Status,
                PaymentId = request.PaymentId
            };

            var result = await _orderService.CreateOrderAsync(orderModel);

            if (!result.Success)
            {
                return BadRequest(new { message = result.Message, errors = result.Errors });
            }

            return CreatedAtAction(nameof(GetOrder), new { id = result.Data!.OrderId }, result.Data);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrder(int id, [FromBody] OrderRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var orderModel = new OrderModel
            {
                OrderId = id,
                UserId = request.UserId,
                OrderDate = request.OrderDate,
                Status = request.Status,
                PaymentId = request.PaymentId
            };

            var result = await _orderService.UpdateOrderAsync(orderModel);

            if (!result.Success)
            {
                if (result.Message == "Order not found")
                {
                    return NotFound(new { message = result.Message });
                }

                return BadRequest(new { message = result.Message, errors = result.Errors });
            }

            return Ok(result.Data);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var result = await _orderService.DeleteOrderAsync(id);

            if (!result.Success)
            {
                if (result.Message == "Order not found")
                {
                    return NotFound(new { message = result.Message });
                }

                return BadRequest(new { message = result.Message, errors = result.Errors });
            }

            return NoContent();
        }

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
