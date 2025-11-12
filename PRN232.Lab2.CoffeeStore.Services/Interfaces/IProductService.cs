using PRN232.Lab2.CoffeeStore.Services.Common;
using PRN232.Lab2.CoffeeStore.Services.Models;

namespace PRN232.Lab2.CoffeeStore.Services.Interfaces
{
    public interface IProductService
    {
        Task<ServiceResult<PagedResult<ProductModel>>> GetProductsAsync(QueryParameters parameters);
        Task<ServiceResult<ProductModel>> GetProductByIdAsync(int id);
        Task<ServiceResult<ProductModel>> CreateProductAsync(ProductModel product);
        Task<ServiceResult<ProductModel>> UpdateProductAsync(ProductModel product);
        Task<ServiceResult<bool>> DeleteProductAsync(int id);
        Task<ServiceResult<IEnumerable<ProductModel>>> GetProductsByCategoryAsync(int categoryId);
    }
}