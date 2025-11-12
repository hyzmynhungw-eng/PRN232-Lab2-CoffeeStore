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
    public class OrderDetailsController : ControllerBase
    {
        private readonly IOrderDetailService _orderDetailService;

        public OrderDetailsController(IOrderDetailService orderDetailService)
        {
            _orderDetailService = orderDetailService;
        }

        [HttpGet]
        public async Task<IActionResult> GetOrderDetails([FromQuery] QueryRequest request, [FromQuery] int? orderId)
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

            var result = await _orderDetailService.GetOrderDetailsAsync(parameters, orderId);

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
        public async Task<IActionResult> GetOrderDetail(int id, [FromQuery] string? select)
        {
            var result = await _orderDetailService.GetOrderDetailByIdAsync(id);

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

        [HttpGet("order/{orderId}")]
        public async Task<IActionResult> GetOrderDetailsByOrder(int orderId)
        {
            var result = await _orderDetailService.GetOrderDetailsByOrderAsync(orderId);

            if (!result.Success)
            {
                return BadRequest(new { message = result.Message, errors = result.Errors });
            }

            return Ok(result.Data);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrderDetail([FromBody] OrderDetailRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var detailModel = new OrderDetailModel
            {
                OrderId = request.OrderId,
                ProductId = request.ProductId,
                Quantity = request.Quantity,
                UnitPrice = request.UnitPrice
            };

            var result = await _orderDetailService.CreateOrderDetailAsync(detailModel);

            if (!result.Success)
            {
                return BadRequest(new { message = result.Message, errors = result.Errors });
            }

            return CreatedAtAction(nameof(GetOrderDetail), new { id = result.Data!.OrderDetailId }, result.Data);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrderDetail(int id, [FromBody] OrderDetailRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var detailModel = new OrderDetailModel
            {
                OrderDetailId = id,
                OrderId = request.OrderId,
                ProductId = request.ProductId,
                Quantity = request.Quantity,
                UnitPrice = request.UnitPrice
            };

            var result = await _orderDetailService.UpdateOrderDetailAsync(detailModel);

            if (!result.Success)
            {
                if (result.Message == "Order detail not found")
                {
                    return NotFound(new { message = result.Message });
                }

                return BadRequest(new { message = result.Message, errors = result.Errors });
            }

            return Ok(result.Data);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrderDetail(int id)
        {
            var result = await _orderDetailService.DeleteOrderDetailAsync(id);

            if (!result.Success)
            {
                if (result.Message == "Order detail not found")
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
