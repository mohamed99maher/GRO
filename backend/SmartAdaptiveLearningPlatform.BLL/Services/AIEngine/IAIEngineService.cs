using SmartAdaptiveLearningPlatform.Common;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public interface IAIEngineService
    {


        Task<string> GeneratePerformanceReportAsync(List<QuestionResultDto> results);
        Task<GeneralResult> TriggerBackgroundExamGenerationAsync(string studentId, int categoryId, List<string> preferredTopics);
        Task<GeneralResult> BackgroundGenerateAndSaveExamAsync(string studentId, int categoryId, List<string> preferredTopics);

        Task<GeneralResult<List<DiagnosticExamQuestionDto>>> GetSavedDiagnosticExamAsync(string studentId);
    }
}