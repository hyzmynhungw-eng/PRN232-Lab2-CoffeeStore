using AutoMapper;
using PRN232.Lab2.CoffeeStore.Repositories.Interfaces;
using PRN232.Lab2.CoffeeStore.Repositories.Models;
using PRN232.Lab2.CoffeeStore.Services.Common;
using PRN232.Lab2.CoffeeStore.Services.Interfaces;
using PRN232.Lab2.CoffeeStore.Services.Models;
using System.Linq.Expressions;

namespace PRN232.Lab2.CoffeeStore.Services.Implementations
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CategoryService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ServiceResult<PagedResult<CategoryModel>>> GetCategoriesAsync(QueryParameters parameters)
        {
            try
            {
                var repository = _unitOfWork.GetRepository<Category>();

                // Build filter expression
                Expression<Func<Category, bool>>? filter = null;
                if (!string.IsNullOrEmpty(parameters.Search))
                {
                    filter = c => c.Name.Contains(parameters.Search) || 
                                 (c.Description != null && c.Description.Contains(parameters.Search));
                }

                // Build sort expression
                Func<IQueryable<Category>, IOrderedQueryable<Category>>? orderBy = null;
                if (!string.IsNullOrEmpty(parameters.SortBy))
                {
                    orderBy = parameters.SortBy.ToLower() switch
                    {
                        "name" => parameters.SortDesc ? 
                            q => q.OrderByDescending(c => c.Name) : 
                            q => q.OrderBy(c => c.Name),
                        "createdate" => parameters.SortDesc ? 
                            q => q.OrderByDescending(c => c.CreatedDate) : 
                            q => q.OrderBy(c => c.CreatedDate),
                        _ => q => q.OrderBy(c => c.CategoryId)
                    };
                }
                else
                {
                    orderBy = q => q.OrderBy(c => c.CategoryId);
                }

                // Get total count
                var totalCount = await repository.GetCountAsync(filter);

                // Get paged data
                var skip = (parameters.Page - 1) * parameters.PageSize;
                var categories = await repository.GetAsync(
                    filter: filter,
                    orderBy: orderBy,
                    includeProperties: "Products",
                    skip: skip,
                    take: parameters.PageSize);

                var categoryModels = _mapper.Map<IEnumerable<CategoryModel>>(categories);

                var result = new PagedResult<CategoryModel>
                {
                    Data = categoryModels,
                    Page = parameters.Page,
                    PageSize = parameters.PageSize,
                    TotalCount = totalCount
                };

                return ServiceResult<PagedResult<CategoryModel>>.SuccessResult(result);
            }
            catch (Exception ex)
            {
                return ServiceResult<PagedResult<CategoryModel>>.ErrorResult($"Error retrieving categories: {ex.Message}");
            }
        }

        public async Task<ServiceResult<CategoryModel>> GetCategoryByIdAsync(int id)
        {
            try
            {
                var repository = _unitOfWork.GetRepository<Category>();
                var category = await repository.GetFirstOrDefaultAsync(
                    filter: c => c.CategoryId == id,
                    includeProperties: "Products");

                if (category == null)
                {
                    return ServiceResult<CategoryModel>.ErrorResult("Category not found");
                }

                var categoryModel = _mapper.Map<CategoryModel>(category);
                return ServiceResult<CategoryModel>.SuccessResult(categoryModel);
            }
            catch (Exception ex)
            {
                return ServiceResult<CategoryModel>.ErrorResult($"Error retrieving category: {ex.Message}");
            }
        }

        public async Task<ServiceResult<CategoryModel>> CreateCategoryAsync(CategoryModel categoryModel)
        {
            try
            {
                var repository = _unitOfWork.GetRepository<Category>();
                
                // Check if category name already exists
                var existingCategory = await repository.GetFirstOrDefaultAsync(
                    filter: c => c.Name == categoryModel.Name);
                
                if (existingCategory != null)
                {
                    return ServiceResult<CategoryModel>.ErrorResult("Category with this name already exists");
                }

                var category = _mapper.Map<Category>(categoryModel);
                category.CreatedDate = DateTime.Now;
                
                repository.Add(category);
                await _unitOfWork.SaveChangesAsync();

                var result = _mapper.Map<CategoryModel>(category);
                return ServiceResult<CategoryModel>.SuccessResult(result, "Category created successfully");
            }
            catch (Exception ex)
            {
                return ServiceResult<CategoryModel>.ErrorResult($"Error creating category: {ex.Message}");
            }
        }

        public async Task<ServiceResult<CategoryModel>> UpdateCategoryAsync(CategoryModel categoryModel)
        {
            try
            {
                var repository = _unitOfWork.GetRepository<Category>();
                var existingCategory = await repository.GetByIdAsync(categoryModel.CategoryId);

                if (existingCategory == null)
                {
                    return ServiceResult<CategoryModel>.ErrorResult("Category not found");
                }

                // Check if name is being changed and if new name already exists
                if (existingCategory.Name != categoryModel.Name)
                {
                    var nameExists = await repository.GetFirstOrDefaultAsync(
                        filter: c => c.Name == categoryModel.Name && c.CategoryId != categoryModel.CategoryId);
                    
                    if (nameExists != null)
                    {
                        return ServiceResult<CategoryModel>.ErrorResult("Category with this name already exists");
                    }
                }

                _mapper.Map(categoryModel, existingCategory);
                repository.Update(existingCategory);
                await _unitOfWork.SaveChangesAsync();

                var result = _mapper.Map<CategoryModel>(existingCategory);
                return ServiceResult<CategoryModel>.SuccessResult(result, "Category updated successfully");
            }
            catch (Exception ex)
            {
                return ServiceResult<CategoryModel>.ErrorResult($"Error updating category: {ex.Message}");
            }
        }

        public async Task<ServiceResult<bool>> DeleteCategoryAsync(int id)
        {
            try
            {
                var repository = _unitOfWork.GetRepository<Category>();
                var category = await repository.GetFirstOrDefaultAsync(
                    filter: c => c.CategoryId == id,
                    includeProperties: "Products");

                if (category == null)
                {
                    return ServiceResult<bool>.ErrorResult("Category not found");
                }

                // Check if category has products
                if (category.Products.Any())
                {
                    return ServiceResult<bool>.ErrorResult("Cannot delete category that has products");
                }

                repository.Delete(category);
                await _unitOfWork.SaveChangesAsync();

                return ServiceResult<bool>.SuccessResult(true, "Category deleted successfully");
            }
            catch (Exception ex)
            {
                return ServiceResult<bool>.ErrorResult($"Error deleting category: {ex.Message}");
            }
        }

        public async Task<ServiceResult<IEnumerable<CategoryModel>>> GetAllCategoriesAsync()
        {
            try
            {
                var repository = _unitOfWork.GetRepository<Category>();
                var categories = await repository.GetAllAsync();
                var categoryModels = _mapper.Map<IEnumerable<CategoryModel>>(categories);

                return ServiceResult<IEnumerable<CategoryModel>>.SuccessResult(categoryModels);
            }
            catch (Exception ex)
            {
                return ServiceResult<IEnumerable<CategoryModel>>.ErrorResult($"Error retrieving categories: {ex.Message}");
            }
        }
    }
}