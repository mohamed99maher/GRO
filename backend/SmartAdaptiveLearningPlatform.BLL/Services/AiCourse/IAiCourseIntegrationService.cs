using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public interface IAiCourseIntegrationService
    {
        Task<string> GenerateMindMapAsync(int lectureId);
        Task<string> GenerateQuizAsync(int lectureId);
        Task<AiProcessingResultDto> ProcessLectureAudioAsync(string audioFullPath);
        Task<string> SummarizeTranscriptAsync(string fullTranscript);
    }
}
