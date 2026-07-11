using Hangfire;
using SmartAdaptiveLearningPlatform.DAL;
using SmartAdaptiveLearningPlatform.Common;
using System.Text.Json;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class ExamService : IExamService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAIEngineService _aiEngineService;

        public ExamService(IUnitOfWork unitOfWork, IAIEngineService aiEngineService)
        {
            _unitOfWork = unitOfWork;
            _aiEngineService = aiEngineService;
        }

        public async Task<GeneralResult<ExamResultDto>> SubmitExamAsync(ExamSubmissionDto submission, string studentId)
        {
            try
            {
                var duplicateQuestions = submission.Answers
                    .GroupBy(a => a.QuestionId)
                    .Where(g => g.Count() > 1);

                if (duplicateQuestions.Any())
                    return GeneralResult<ExamResultDto>.FailResult("Error: Multiple answers submitted for the same question. Please review your data.");

                var questions = await _unitOfWork.GeneratedExamQuestionRepository
                    .GetByBatchIdAsync(submission.BatchId);

                if (questions == null || !questions.Any())
                    return GeneralResult<ExamResultDto>.FailResult("No questions found for this exam (or the session has expired).");

                int correctCount = 0;
                var detailedResults = new List<QuestionResultDto>();

                foreach (var answer in submission.Answers)
                {
                    var question = questions.FirstOrDefault(q => q.Id == answer.QuestionId);
                    if (question != null)
                    {
                        bool isCorrect = string.Equals(question.CorrectAnswer.Trim(), answer.SelectedAnswerText.Trim(), StringComparison.OrdinalIgnoreCase);
                        if (isCorrect) correctCount++;

                        detailedResults.Add(new QuestionResultDto
                        {
                            QuestionId = question.Id,
                            QuestionText = question.QuestionText,
                            SelectedAnswer = answer.SelectedAnswerText,
                            CorrectAnswer = question.CorrectAnswer,
                            IsCorrect = isCorrect
                        });
                    }
                }

                double scorePercentage = (double)correctCount / questions.Count * 100;

                var history = new StudentExamHistory
                {
                    BatchId = submission.BatchId,
                    StudentId = studentId,
                    CategoryId = submission.CategoryId,
                    ScorePercentage = scorePercentage,
                    TotalQuestions = questions.Count,
                    CorrectAnswers = correctCount,
                    TakenAt = DateTime.UtcNow,
                    DetailedResultsJson = JsonSerializer.Serialize(detailedResults),
                    QuestionResults = detailedResults.Select(r => new ExamQuestionResult
                    {
                        QuestionId = r.QuestionId,
                        SelectedAnswer = r.SelectedAnswer,
                        CorrectAnswer = r.CorrectAnswer,
                        IsCorrect = r.IsCorrect
                    }).ToList()
                };

                _unitOfWork.ExamHistoryRepository.Create(history);
                await _unitOfWork.SaveChangesAsync();

                foreach (var question in questions)
                {
                    question.IsCompleted = true;
                    _unitOfWork.GeneratedExamQuestionRepository.Update(question);
                }
                await _unitOfWork.SaveChangesAsync();

                BackgroundJob.Enqueue<IExamService>(m =>
                    m.ProcessPerformanceReportJob(studentId, submission.CategoryId, history.Id, detailedResults));

                return GeneralResult<ExamResultDto>.SuccessResult(new ExamResultDto
                {
                    TotalQuestions = questions.Count,
                    CorrectAnswers = correctCount,
                    ScorePercentage = scorePercentage,
                    Results = detailedResults
                }, "Exam corrected successfully.");
            }
            catch (Exception ex)
            {
                return GeneralResult<ExamResultDto>.FailResult($"An error occurred while correcting the exam: {ex.Message}");
            }
        }

        public async Task<GeneralResult<List<ExamHistoryDto>>> GetStudentExamHistoryAsync(string studentId)
        {
            try
            {
                var historyList = await _unitOfWork.ExamHistoryRepository.GetHistoryByStudentIdAsync(studentId);

                var result = historyList.Select(h => new ExamHistoryDto
                {
                    HistoryId = h.Id,
                    CategoryId = h.CategoryId,
                    Score = h.ScorePercentage,
                    TotalQuestions = h.TotalQuestions,
                    CorrectAnswers = h.CorrectAnswers,
                    TakenAt = h.TakenAt,
                    Details = !string.IsNullOrEmpty(h.DetailedResultsJson)
                              ? JsonSerializer.Deserialize<List<QuestionResultDto>>(h.DetailedResultsJson) ?? new()
                              : new List<QuestionResultDto>()
                }).ToList();

                return GeneralResult<List<ExamHistoryDto>>.SuccessResult(result);
            }
            catch (Exception ex)
            {
                return GeneralResult<List<ExamHistoryDto>>.FailResult($"Failed to retrieve exam history: {ex.Message}");
            }
        }

        public async Task ProcessPerformanceReportJob(string studentId, int categoryId, int historyId, List<QuestionResultDto> results)
        {
            var existing = await _unitOfWork.ExamPerformanceReportRepository.GetByHistoryIdAsync(historyId);
            if (existing != null)
            {
                BackgroundJob.Enqueue<IRoadmapService>(service =>
                    service.GenerateAndSaveRoadmapAsync(studentId, categoryId, historyId));
                return;
            }

            var reportJson = await _aiEngineService.GeneratePerformanceReportAsync(results);

            if (string.IsNullOrWhiteSpace(reportJson))
            {
                throw new InvalidOperationException("Failed to generate performance report via AI.");
            }

            var report = new ExamPerformanceReport
            {
                StudentId = studentId,
                HistoryId = historyId,
                ReportJson = reportJson,
                GeneratedAt = DateTime.UtcNow
            };

            _unitOfWork.ExamPerformanceReportRepository.Create(report);
            await _unitOfWork.SaveChangesAsync();

            BackgroundJob.Enqueue<IRoadmapService>(service =>
                service.GenerateAndSaveRoadmapAsync(studentId, categoryId, historyId));
        }
    }
}