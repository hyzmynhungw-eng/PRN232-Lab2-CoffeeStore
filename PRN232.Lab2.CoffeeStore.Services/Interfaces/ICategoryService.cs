using PRN232.Lab2.CoffeeStore.Services.Common;
using PRN232.Lab2.CoffeeStore.Services.Models;

namespace PRN232.Lab2.CoffeeStore.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<ServiceResult<PagedResult<CategoryModel>>> GetCategoriesAsync(QueryParameters parameters);
        Task<ServiceResult<CategoryModel>> GetCategoryByIdAsync(int id);
        Task<ServiceResult<CategoryModel>> CreateCategoryAsync(CategoryModel category);
        Task<ServiceResult<CategoryModel>> UpdateCategoryAsync(CategoryModel category);
        Task<ServiceResult<bool>> DeleteCategoryAsync(int id);
        Task<ServiceResult<IEnumerable<CategoryModel>>> GetAllCategoriesAsync();
    }
}