using SmartAdaptiveLearningPlatform.Common;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class UserFilterParams : PaginationParameters
    {
        public string? SearchTerm { get; set; }
        public string? Status { get; set; }
        public string? Role { get; set; }
    }
}
