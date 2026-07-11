using SmartAdaptiveLearningPlatform.Common;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public interface ICategoryService
    {
        Task<GeneralResult<List<CategoryDto>>> GetAllAsync();
        Task<GeneralResult<CategoryDto>> GetByIdAsync(int id);
        Task<GeneralResult<CategoryDto>> CreateAsync(string name, string? description);
        Task<GeneralResult<CategoryDto>> UpdateAsync(int id, string name, string? description);
        Task<GeneralResult> DeleteAsync(int id);
    }

    public class CategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}