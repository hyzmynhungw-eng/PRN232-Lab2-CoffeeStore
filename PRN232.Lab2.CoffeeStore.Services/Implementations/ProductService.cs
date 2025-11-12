using AutoMapper;
using PRN232.Lab2.CoffeeStore.Repositories.Interfaces;
using PRN232.Lab2.CoffeeStore.Repositories.Models;
using PRN232.Lab2.CoffeeStore.Services.Common;
using PRN232.Lab2.CoffeeStore.Services.Interfaces;
using PRN232.Lab2.CoffeeStore.Services.Models;
using System.Linq.Expressions;

namespace PRN232.Lab2.CoffeeStore.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ServiceResult<PagedResult<ProductModel>>> GetProductsAsync(QueryParameters parameters)
        {
            try
            {
                var repository = _unitOfWork.GetRepository<Product>();

                Expression<Func<Product, bool>>? filter = null;
                if (!string.IsNullOrEmpty(parameters.Search))
                {
                    filter = p => p.Name.Contains(parameters.Search) || 
                                 (p.Description != null && p.Description.Contains(parameters.Search));
                }

                Func<IQueryable<Product>, IOrderedQueryable<Product>>? orderBy = null;
                if (!string.IsNullOrEmpty(parameters.SortBy))
                {
                    orderBy = parameters.SortBy.ToLower() switch
                    {
                        "name" => parameters.SortDesc ? 
                            q => q.OrderByDescending(p => p.Name) : 
                            q => q.OrderBy(p => p.Name),
                        "price" => parameters.SortDesc ? 
                            q => q.OrderByDescending(p => p.Price) : 
                            q => q.OrderBy(p => p.Price),
                        _ => q => q.OrderBy(p => p.ProductId)
                    };
                }
                else
                {
                    orderBy = q => q.OrderBy(p => p.ProductId);
                }

                var totalCount = await repository.GetCountAsync(filter);
                var skip = (parameters.Page - 1) * parameters.PageSize;
                var products = await repository.GetAsync(
                    filter: filter,
                    orderBy: orderBy,
                    includeProperties: "Category",
                    skip: skip,
                    take: parameters.PageSize);

                var productModels = _mapper.Map<IEnumerable<ProductModel>>(products);

                var result = new PagedResult<ProductModel>
                {
                    Data = productModels,
                    Page = parameters.Page,
                    PageSize = parameters.PageSize,
                    TotalCount = totalCount
                };

                return ServiceResult<PagedResult<ProductModel>>.SuccessResult(result);
            }
            catch (Exception ex)
            {
                return ServiceResult<PagedResult<ProductModel>>.ErrorResult($"Error retrieving products: {ex.Message}");
            }
        }

        public async Task<ServiceResult<ProductModel>> GetProductByIdAsync(int id)
        {
            try
            {
                var repository = _unitOfWork.GetRepository<Product>();
                var product = await repository.GetFirstOrDefaultAsync(
                    filter: p => p.ProductId == id,
                    includeProperties: "Category");

                if (product == null)
                {
                    return ServiceResult<ProductModel>.ErrorResult("Product not found");
                }

                var productModel = _mapper.Map<ProductModel>(product);
                return ServiceResult<ProductModel>.SuccessResult(productModel);
            }
            catch (Exception ex)
            {
                return ServiceResult<ProductModel>.ErrorResult($"Error retrieving product: {ex.Message}");
            }
        }

        public async Task<ServiceResult<ProductModel>> CreateProductAsync(ProductModel productModel)
        {
            try
            {
                if (productModel.CategoryId <= 0)
                {
                    return ServiceResult<ProductModel>.ErrorResult("A valid category is required for the product.");
                }

                var categoryRepository = _unitOfWork.GetRepository<Category>();
                var category = await categoryRepository.GetByIdAsync(productModel.CategoryId);
                if (category == null)
                {
                    return ServiceResult<ProductModel>.ErrorResult("Category not found");
                }

                var product = _mapper.Map<Product>(productModel);
                var repository = _unitOfWork.GetRepository<Product>();
                
                repository.Add(product);
                await _unitOfWork.SaveChangesAsync();

                var result = _mapper.Map<ProductModel>(product);
                result.Category = _mapper.Map<CategoryModel>(category);
                return ServiceResult<ProductModel>.SuccessResult(result, "Product created successfully");
            }
            catch (Exception ex)
            {
                var errorMessage = ex.InnerException?.Message ?? ex.Message;
                return ServiceResult<ProductModel>.ErrorResult($"Error creating product: {errorMessage}");
            }
        }

        public async Task<ServiceResult<ProductModel>> UpdateProductAsync(ProductModel productModel)
        {
            try
            {
                var repository = _unitOfWork.GetRepository<Product>();
                var existingProduct = await repository.GetByIdAsync(productModel.ProductId);

                if (existingProduct == null)
                {
                    return ServiceResult<ProductModel>.ErrorResult("Product not found");
                }

                if (productModel.CategoryId <= 0)
                {
                    return ServiceResult<ProductModel>.ErrorResult("A valid category is required for the product.");
                }

                var categoryRepository = _unitOfWork.GetRepository<Category>();
                var category = await categoryRepository.GetByIdAsync(productModel.CategoryId);
                if (category == null)
                {
                    return ServiceResult<ProductModel>.ErrorResult("Category not found");
                }

                _mapper.Map(productModel, existingProduct);
                repository.Update(existingProduct);
                await _unitOfWork.SaveChangesAsync();

                var result = _mapper.Map<ProductModel>(existingProduct);
                result.Category = _mapper.Map<CategoryModel>(category);
                return ServiceResult<ProductModel>.SuccessResult(result, "Product updated successfully");
            }
            catch (Exception ex)
            {
                var errorMessage = ex.InnerException?.Message ?? ex.Message;
                return ServiceResult<ProductModel>.ErrorResult($"Error updating product: {errorMessage}");
            }
        }

        public async Task<ServiceResult<bool>> DeleteProductAsync(int id)
        {
            try
            {
                var repository = _unitOfWork.GetRepository<Product>();
                var product = await repository.GetByIdAsync(id);

                if (product == null)
                {
                    return ServiceResult<bool>.ErrorResult("Product not found");
                }

                repository.Delete(product);
                await _unitOfWork.SaveChangesAsync();

                return ServiceResult<bool>.SuccessResult(true, "Product deleted successfully");
            }
            catch (Exception ex)
            {
                return ServiceResult<bool>.ErrorResult($"Error deleting product: {ex.Message}");
            }
        }

        public async Task<ServiceResult<IEnumerable<ProductModel>>> GetProductsByCategoryAsync(int categoryId)
        {
            try
            {
                var repository = _unitOfWork.GetRepository<Product>();
                var products = await repository.GetAsync(
                    filter: p => p.CategoryId == categoryId,
                    includeProperties: "Category");

                var productModels = _mapper.Map<IEnumerable<ProductModel>>(products);
                return ServiceResult<IEnumerable<ProductModel>>.SuccessResult(productModels);
            }
            catch (Exception ex)
            {
                return ServiceResult<IEnumerable<ProductModel>>.ErrorResult($"Error retrieving products: {ex.Message}");
            }
        }
    }
}
