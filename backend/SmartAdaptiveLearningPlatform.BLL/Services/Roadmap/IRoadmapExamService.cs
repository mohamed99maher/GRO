using SmartAdaptiveLearningPlatform.Common;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public interface IRoadmapExamService
    {
        Task<GeneralResult> GeneratePhaseExamAsync(int roadmapId, int phaseNumber, string studentId, int categoryId, List<string> topics);
        Task<GeneralResult> GenerateAllPhaseExamsAsync(int roadmapId, string studentId, int categoryId, List<(int phaseNumber, List<string> topics)> phases);
        Task<GeneralResult> GenerateCourseExamAsync(int roadmapId, int phaseNumber, string studentId, int categoryId, int courseId);
        Task<GeneralResult> GenerateFinalExamAsync(int roadmapId, string studentId);
        Task<GeneralResult<PhaseExamResultDto>> SubmitPhaseExamAsync(PhaseExamSubmissionDto submission, string studentId);
        Task<GeneralResult<PhaseExamResultDto>> SubmitFinalExamAsync(PhaseExamSubmissionDto submission, string studentId);
        Task<GeneralResult<List<DiagnosticExamQuestionDto>>> GetPhaseExamQuestionsAsync(int roadmapId, int phaseNumber);
        Task<GeneralResult<List<DiagnosticExamQuestionDto>>> GetFinalExamQuestionsAsync(int roadmapId);
    }
}
