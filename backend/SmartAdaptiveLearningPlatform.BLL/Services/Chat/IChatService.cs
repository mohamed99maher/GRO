using SmartAdaptiveLearningPlatform.Common;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public interface IChatService
    {
        Task<GeneralResult<ChatResponseDto>> AskQuestionAsync(string studentId, ChatRequestDto request);
        Task<GeneralResult<List<ChatHistoryDto>>> GetChatHistoryAsync(string studentId, int courseId);
    }
}
