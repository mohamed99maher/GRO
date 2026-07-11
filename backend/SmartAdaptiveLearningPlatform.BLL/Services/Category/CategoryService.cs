using SmartAdaptiveLearningPlatform.Common;
using SmartAdaptiveLearningPlatform.DAL;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CategoryService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<GeneralResult<List<CategoryDto>>> GetAllAsync()
        {
            var categories = await _unitOfWork.Categories.GetAllAsync();

            var result = categories.Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                CreatedAt = c.CreatedAt,
                UpdatedAt = c.UpdatedAt
            }).ToList();

            return GeneralResult<List<CategoryDto>>.SuccessResult(result);
        }

        public async Task<GeneralResult<CategoryDto>> GetByIdAsync(int id)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);
            if (category == null)
                return GeneralResult<CategoryDto>.NotFoundResult("Category not found.");

            var result = new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                CreatedAt = category.CreatedAt,
                UpdatedAt = category.UpdatedAt
            };

            return GeneralResult<CategoryDto>.SuccessResult(result);
        }

        public async Task<GeneralResult<CategoryDto>> CreateAsync(string name, string? description)
        {
            if (string.IsNullOrWhiteSpace(name))
                return GeneralResult<CategoryDto>.FailResult("Category name is required.");

            var category = new Category
            {
                Name = name,
                Description = description,
                CreatedAt = DateTime.UtcNow
            };

            _unitOfWork.Categories.Create(category);
            await _unitOfWork.SaveChangesAsync();

            var result = new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                CreatedAt = category.CreatedAt
            };

            return GeneralResult<CategoryDto>.SuccessResult(result, "Category created successfully.");
        }

        public async Task<GeneralResult<CategoryDto>> UpdateAsync(int id, string name, string? description)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);
            if (category == null)
                return GeneralResult<CategoryDto>.NotFoundResult("Category not found.");

            if (string.IsNullOrWhiteSpace(name))
                return GeneralResult<CategoryDto>.FailResult("Category name is required.");

            category.Name = name;
            category.Description = description;
            category.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Categories.Update(category);
            await _unitOfWork.SaveChangesAsync();

            var result = new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                CreatedAt = category.CreatedAt,
                UpdatedAt = category.UpdatedAt
            };

            return GeneralResult<CategoryDto>.SuccessResult(result, "Category updated successfully.");
        }

        public async Task<GeneralResult> DeleteAsync(int id)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);
            if (category == null)
                return GeneralResult.NotFoundResult("Category not found.");

            _unitOfWork.Categories.Delete(category);
            await _unitOfWork.SaveChangesAsync();

            return GeneralResult.SuccessResult("Category deleted successfully.");
        }
    }
}