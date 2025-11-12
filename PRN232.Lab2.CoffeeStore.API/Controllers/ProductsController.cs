using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PRN232.Lab2.CoffeeStore.API.Models;
using PRN232.Lab2.CoffeeStore.Services.Common;
using PRN232.Lab2.CoffeeStore.Services.Interfaces;
using PRN232.Lab2.CoffeeStore.Services.Models;
using System.Dynamic;
using System.Linq;
using System.Reflection;

namespace PRN232.Lab2.CoffeeStore.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts([FromQuery] QueryRequest request)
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

            var result = await _productService.GetProductsAsync(parameters);

            if (!result.Success)
            {
                return BadRequest(new { message = result.Message, errors = result.Errors });
            }

            var response = result.Data;
            SanitizeProductResult(response);

            // Field selection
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
        public async Task<IActionResult> GetProduct(int id, [FromQuery] string? select)
        {
            var result = await _productService.GetProductByIdAsync(id);

            if (!result.Success)
            {
                return NotFound(new { message = result.Message });
            }

            SanitizeProduct(result.Data);

            if (!string.IsNullOrEmpty(select))
            {
                var selectedFields = select.Split(',').Select(f => f.Trim()).ToList();
                var filteredData = ApplyFieldSelection(result.Data!, selectedFields);
                return Ok(filteredData);
            }

            return Ok(result.Data);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] ProductRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var productModel = new ProductModel
            {
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                CategoryId = request.CategoryId,
                IsActive = request.IsActive ?? true
            };

            var result = await _productService.CreateProductAsync(productModel);

            if (!result.Success)
            {
                return BadRequest(new { message = result.Message, errors = result.Errors });
            }

            return CreatedAtAction(nameof(GetProduct), new { id = result.Data!.ProductId }, result.Data);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] ProductRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var productModel = new ProductModel
            {
                ProductId = id,
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                CategoryId = request.CategoryId,
                IsActive = request.IsActive
            };

            var result = await _productService.UpdateProductAsync(productModel);

            if (!result.Success)
            {
                if (result.Message == "Product not found")
                    return NotFound(new { message = result.Message });
                
                return BadRequest(new { message = result.Message, errors = result.Errors });
            }

            return Ok(result.Data);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var result = await _productService.DeleteProductAsync(id);

            if (!result.Success)
            {
                if (result.Message == "Product not found")
                    return NotFound(new { message = result.Message });
                
                return BadRequest(new { message = result.Message });
            }

            return NoContent();
        }

        [HttpGet("category/{categoryId}")]
        public async Task<IActionResult> GetProductsByCategory(int categoryId)
        {
            var result = await _productService.GetProductsByCategoryAsync(categoryId);

            if (!result.Success)
            {
                return BadRequest(new { message = result.Message });
            }

            var data = result.Data?.ToList() ?? new List<ProductModel>();
            foreach (var product in data)
            {
                SanitizeProduct(product);
            }

            return Ok(data);

        }
        [HttpGet("bycategory/{categoryId}")]
        public async Task<IActionResult> GetProductsByCategoryAlias(int categoryId)
        {
            var result = await _productService.GetProductsByCategoryAsync(categoryId);
            if (!result.Success)
            {
                return BadRequest(new { message = result.Message });
            }
            var data = result.Data?.ToList() ?? new List<ProductModel>();
            foreach (var product in data)
            {
                SanitizeProduct(product);
            }
            return Ok(data);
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

        private static void SanitizeProductResult(PagedResult<ProductModel>? result)
        {
            if (result?.Data == null)
            {
                return;
            }

            foreach (var product in result.Data)
            {
                SanitizeProduct(product);
            }
        }

        private static void SanitizeProduct(ProductModel? product)
        {
            if (product == null)
            {
                return;
            }

            if (product.Category != null)
            {
                product.Category.Products = null;
            }
        }
    }
}



