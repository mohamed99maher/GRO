using SmartAdaptiveLearningPlatform.Common;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class InstructorApplicationFilterParams : PaginationParameters
    {
        public string? SearchTerm { get; set; }
        public string? AiStatus { get; set; }
        public string? AdminAction { get; set; }
    }
}
