using SmartAdaptiveLearningPlatform.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public interface ILectureService
    {
        Task<GeneralResult<CreateLectureDto>> CreateLectureAsync(CreateLectureDto dto);
        Task<GeneralResult<LectureResponseDto>> CreateDraftLectureAsync(CreateLectureDto dto);
        Task<GeneralResult<bool>> UpdateLectureAsync(int lectureId, UpdateLectureDto dto);
        Task<GeneralResult<bool>> DeleteLectureAsync(int lectureId);
        Task<GeneralResult<LectureResultDto>> GetLectureByIdAsync(int lectureId, string? userId = null, bool isAdmin = false);
        Task<GeneralResult<List<QuizQuestionDto>>> GetQuestionsByLectureAsync(int lectureId);
        Task<GeneralResult<string>> GetSignedVideoUrlAsync(int lectureId, string? userId = null, bool isAdmin = false);
    }
}
