using SmartAdaptiveLearningPlatform.Common;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class AiSourceFilterParams : PaginationParameters
    {
        public string? SearchTerm { get; set; }
        public string? Type { get; set; }
        public string? SortBy { get; set; }
        public string? SortDir { get; set; }
    }
}
