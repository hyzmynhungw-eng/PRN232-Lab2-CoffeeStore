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
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<IActionResult> GetCategories([FromQuery] QueryRequest request)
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

            var result = await _categoryService.GetCategoriesAsync(parameters);

            if (!result.Success)
            {
                return BadRequest(new { message = result.Message, errors = result.Errors });
            }

            var response = result.Data;
            SanitizeCategoryResult(response);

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
        public async Task<IActionResult> GetCategory(int id, [FromQuery] string? select)
        {
            var result = await _categoryService.GetCategoryByIdAsync(id);

            if (!result.Success)
            {
                return NotFound(new { message = result.Message });
            }

            SanitizeCategory(result.Data);

            if (!string.IsNullOrEmpty(select))
            {
                var selectedFields = select.Split(',').Select(f => f.Trim()).ToList();
                var filteredData = ApplyFieldSelection(result.Data!, selectedFields);
                return Ok(filteredData);
            }

            return Ok(result.Data);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory([FromBody] CategoryRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var categoryModel = new CategoryModel
            {
                Name = request.Name,
                Description = request.Description
            };

            var result = await _categoryService.CreateCategoryAsync(categoryModel);

            if (!result.Success)
            {
                return BadRequest(new { message = result.Message, errors = result.Errors });
            }

            SanitizeCategory(result.Data);

            return CreatedAtAction(nameof(GetCategory), new { id = result.Data!.CategoryId }, result.Data);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory(int id, [FromBody] CategoryRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var categoryModel = new CategoryModel
            {
                CategoryId = id,
                Name = request.Name,
                Description = request.Description
            };

            var result = await _categoryService.UpdateCategoryAsync(categoryModel);

            if (!result.Success)
            {
                if (result.Message == "Category not found")
                    return NotFound(new { message = result.Message });
                
                return BadRequest(new { message = result.Message, errors = result.Errors });
            }

            SanitizeCategory(result.Data);

            return Ok(result.Data);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var result = await _categoryService.DeleteCategoryAsync(id);

            if (!result.Success)
            {
                if (result.Message == "Category not found")
                    return NotFound(new { message = result.Message });
                
                return BadRequest(new { message = result.Message });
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

        private static void SanitizeCategoryResult(PagedResult<CategoryModel>? result)
        {
            if (result?.Data == null)
            {
                return;
            }

            foreach (var category in result.Data)
            {
                SanitizeCategory(category);
            }
        }

        private static void SanitizeCategory(CategoryModel? category)
        {
            if (category == null)
            {
                return;
            }

            if (category.Products != null)
            {
                foreach (var product in category.Products)
                {
                    product.Category = null;
                }
            }
        }
    }
}
