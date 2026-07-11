using SmartAdaptiveLearningPlatform.Common;
using SmartAdaptiveLearningPlatform.DAL;
using System.Text.Json;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class LectureService : ILectureService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileService _fileService;
        private readonly IAiCourseIntegrationService _aiCourseService;
        private readonly ICloudinaryService _cloudinaryService;
        private readonly IEmbeddingService _embeddingService;
        private readonly IPineconeService _pineconeService;

        public LectureService(IUnitOfWork unitOfWork, IFileService fileService,
            IAiCourseIntegrationService aiCourseService, ICloudinaryService cloudinaryService,
            IEmbeddingService embeddingService, IPineconeService pineconeService)
        {
            _unitOfWork = unitOfWork;
            _fileService = fileService;
            _aiCourseService = aiCourseService;
            _cloudinaryService = cloudinaryService;
            _embeddingService = embeddingService;
            _pineconeService = pineconeService;
        }

        public async Task<GeneralResult<CreateLectureDto>> CreateLectureAsync(CreateLectureDto dto)
        {
            var moduleExists = await _unitOfWork.Modules.GetByIdAsync(dto.ModuleId);
            if (moduleExists == null)
                return GeneralResult<CreateLectureDto>.FailResult("Associated Module not found.");

            string transcript = "No transcript available.";
            string summaryJson = "[]";

            try
            {
                if (!string.IsNullOrEmpty(dto.VideoUrl))
                {
                    string audioFullPath = await _fileService.ExtractAudioFromVideoAsync(dto.VideoUrl);
                    string localAudioPath = audioFullPath;

                    if (File.Exists(localAudioPath))
                    {
                        var aiResult = await _aiCourseService.ProcessLectureAudioAsync(localAudioPath);
                        transcript = aiResult.FullTranscript;

                        if (!string.IsNullOrWhiteSpace(transcript) && !transcript.StartsWith("AI Processing Failed"))
                        {
                            summaryJson = await _aiCourseService.SummarizeTranscriptAsync(transcript);
                        }

                        try { File.Delete(localAudioPath); } catch { }
                    }
                }
            }
            catch (Exception ex)
            {
                transcript = $"AI Processing Failed: {ex.Message}";
                summaryJson = "[]";
            }

            var lecture = new Lecture
            {
                ModuleId = dto.ModuleId,
                Title = dto.Title,
                VideoUrl = dto.VideoUrl,
                IsFreePreview = dto.IsFreePreview,
                DurationInMinutes = dto.DurationInMinutes,
                DisplayOrder = dto.DisplayOrder,
                FullTranscript = transcript,
                SummaryPointsJson = summaryJson
            };

            _unitOfWork.Lectures.Create(lecture);
            var result = await _unitOfWork.SaveChangesAsync();

            if (result > 0)
            {
                dto.FullTranscript = transcript;
                dto.SummaryPointsJson = summaryJson;

                if (!string.IsNullOrWhiteSpace(transcript) && !transcript.StartsWith("AI Processing Failed"))
                {
                    var chunks = _embeddingService.ChunkText(transcript);
                    var embeddings = await _embeddingService.GenerateEmbeddingsAsync(chunks);
                    await _pineconeService.UpsertLectureVectorsAsync(moduleExists.CourseId, lecture.Id, chunks, embeddings);
                }

                return GeneralResult<CreateLectureDto>.SuccessResult(dto, "Lecture created and fully processed by AI (Transcript & Summary) successfully.");
            }

            return GeneralResult<CreateLectureDto>.FailResult("Failed to create lecture.");
        }

        public async Task<GeneralResult<LectureResponseDto>> CreateDraftLectureAsync(CreateLectureDto dto)
        {
            var moduleExists = await _unitOfWork.Modules.GetByIdAsync(dto.ModuleId);
            if (moduleExists == null)
                return GeneralResult<LectureResponseDto>.FailResult("Associated Module not found.");

            var lecture = new Lecture
            {
                ModuleId = dto.ModuleId,
                Title = dto.Title,
                VideoUrl = dto.VideoUrl,
                IsFreePreview = dto.IsFreePreview,
                DurationInMinutes = dto.DurationInMinutes,
                DisplayOrder = dto.DisplayOrder,
                FullTranscript = "No transcript available.",
                SummaryPointsJson = "[]"
            };

            _unitOfWork.Lectures.Create(lecture);
            var result = await _unitOfWork.SaveChangesAsync();

            if (result > 0)
            {
                var responseDto = new LectureResponseDto
                {
                    LectureId = lecture.Id
                };

                return GeneralResult<LectureResponseDto>.SuccessResult(responseDto, "Lecture created successfully.");
            }

            return GeneralResult<LectureResponseDto>.FailResult("Failed to create lecture.");
        }

        public async Task<GeneralResult<bool>> UpdateLectureAsync(int lectureId, UpdateLectureDto dto)
        {
            var lecture = await _unitOfWork.Lectures.GetByIdAsync(lectureId);
            if (lecture == null)
                return GeneralResult<bool>.FailResult("Lecture not found.");

            if (lecture.VideoUrl != dto.VideoUrl)
            {
                if (!string.IsNullOrEmpty(lecture.VideoUrl))
                {
                    _fileService.DeleteFile(lecture.VideoUrl);
                }
                lecture.VideoUrl = dto.VideoUrl;
            }

            lecture.Title = dto.Title;
            lecture.IsFreePreview = dto.IsFreePreview;
            lecture.DurationInMinutes = dto.DurationInMinutes;
            lecture.DisplayOrder = dto.DisplayOrder;
            lecture.FullTranscript = dto.FullTranscript;
            lecture.SummaryPointsJson = dto.SummaryPointsJson;

            _unitOfWork.Lectures.Update(lecture);
            var result = await _unitOfWork.SaveChangesAsync();

            if (result > 0)
                return GeneralResult<bool>.SuccessResult(true, "Lecture updated successfully.");

            return GeneralResult<bool>.FailResult("No changes were saved.");
        }

        public async Task<GeneralResult<bool>> DeleteLectureAsync(int lectureId)
        {
            var lecture = await _unitOfWork.Lectures.GetByIdAsync(lectureId);
            if (lecture == null)
                return GeneralResult<bool>.FailResult("Lecture not found.");

            if (!string.IsNullOrEmpty(lecture.VideoUrl))
            {
                _fileService.DeleteFile(lecture.VideoUrl);
            }

            try
            {
                var module = await _unitOfWork.Modules.GetByIdAsync(lecture.ModuleId);
                if (module != null)
                {
                    await _pineconeService.DeleteLectureVectorsAsync(module.CourseId, lectureId);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Pinecone cleanup failed for lecture {lectureId}: {ex.Message}");
            }

            _unitOfWork.Lectures.Delete(lecture);
            var result = await _unitOfWork.SaveChangesAsync();

            if (result > 0)
                return GeneralResult<bool>.SuccessResult(true, "Lecture and its video file were deleted successfully.");

            return GeneralResult<bool>.FailResult("Failed to delete lecture.");
        }

        private async Task<(bool canAccess, string? courseInstructorId)> CheckLectureAccessAsync(int lectureId, string? userId, bool isAdmin)
        {
            var lecture = await _unitOfWork.Lectures.GetByIdAsync(lectureId);
            if (lecture == null)
                return (false, null);

            if (lecture.IsFreePreview)
                return (true, null);

            if (isAdmin)
                return (true, null);

            if (string.IsNullOrEmpty(userId))
                return (false, null);

            var module = await _unitOfWork.Modules.GetByIdAsync(lecture.ModuleId);
            if (module == null)
                return (false, null);

            var course = await _unitOfWork.Courses.FirstOrDefaultAsync(c => c.Id == module.CourseId, trackChanges: false);
            if (course == null)
                return (false, null);

            if (course.InstructorId == userId)
                return (true, course.InstructorId);

            var enrollment = await _unitOfWork.EnrollmentRepository.GetEnrollmentByStudentAndCourseAsync(userId, course.Id);
            if (enrollment is not null)
                return (true, course.InstructorId);

            return (false, course.InstructorId);
        }

        public async Task<GeneralResult<LectureResultDto>> GetLectureByIdAsync(int lectureId, string? userId = null, bool isAdmin = false)
        {
            var lecture = await _unitOfWork.Lectures.GetByIdAsync(lectureId);
            if (lecture == null)
                return GeneralResult<LectureResultDto>.FailResult("Lecture not found.");

            var (canAccess, _) = await CheckLectureAccessAsync(lectureId, userId, isAdmin);

            List<string> summaryPoints = new();
            if (canAccess)
            {
                if (!string.IsNullOrWhiteSpace(lecture.SummaryPointsJson) && lecture.SummaryPointsJson != "[]")
                {
                    try { summaryPoints = JsonSerializer.Deserialize<List<string>>(lecture.SummaryPointsJson) ?? new(); }
                    catch { summaryPoints = new(); }
                }
            }

            MindMapNodeDto? mindMap = null;
            if (canAccess)
            {
                if (!string.IsNullOrWhiteSpace(lecture.MindMapJson) && lecture.MindMapJson != "{}")
                {
                    try { mindMap = JsonSerializer.Deserialize<MindMapNodeDto>(lecture.MindMapJson); }
                    catch { mindMap = null; }
                }
            }

            var resultDto = new LectureResultDto
            {
                Id = lecture.Id,
                ModuleId = lecture.ModuleId,
                Title = lecture.Title,
                VideoUrl = canAccess ? lecture.VideoUrl : string.Empty,
                IsFreePreview = lecture.IsFreePreview,
                DurationInMinutes = lecture.DurationInMinutes,
                DisplayOrder = lecture.DisplayOrder,
                FullTranscript = canAccess ? lecture.FullTranscript : string.Empty,
                SummaryPoints = summaryPoints,
                MindMap = mindMap
            };

            return GeneralResult<LectureResultDto>.SuccessResult(resultDto);
        }

        public async Task<GeneralResult<string>> GetSignedVideoUrlAsync(int lectureId, string? userId = null, bool isAdmin = false)
        {
            var lecture = await _unitOfWork.Lectures.GetByIdAsync(lectureId);
            if (lecture == null)
                return GeneralResult<string>.FailResult("Lecture not found.");

            var (canAccess, _) = await CheckLectureAccessAsync(lectureId, userId, isAdmin);

            if (!canAccess)
                return GeneralResult<string>.FailResult("You do not have access to this lecture. Please enroll in the course to watch this video.");

            var hlsUrl = await _cloudinaryService.GetHlsVideoUrlAsync(lecture.VideoUrl);
            if (string.IsNullOrEmpty(hlsUrl))
                return GeneralResult<string>.FailResult("Failed to generate video URL.");

            return GeneralResult<string>.SuccessResult(hlsUrl, "HLS video URL generated successfully.");
        }

        public async Task<GeneralResult<List<QuizQuestionDto>>> GetQuestionsByLectureAsync(int lectureId)
        {
            var lecture = await _unitOfWork.Lectures.GetByIdAsync(lectureId);
            if (lecture == null)
                return GeneralResult<List<QuizQuestionDto>>.FailResult("Lecture not found.");

            var questions = await _unitOfWork.Questions.GetAllGenericAsync(q => q.LectureId == lectureId);

            var dtos = questions.Select(q =>
            {
                List<string> options = new();
                if (!string.IsNullOrWhiteSpace(q.OptionsJson) && q.OptionsJson != "[]")
                {
                    try { options = JsonSerializer.Deserialize<List<string>>(q.OptionsJson) ?? new(); }
                    catch { options = new(); }
                }

                return new QuizQuestionDto
                {
                    Id = q.Id,
                    QuestionText = q.QuestionText,
                    Options = options,
                    CorrectAnswer = q.CorrectAnswer,
                    Topic = q.Topic
                };
            }).ToList();

            return GeneralResult<List<QuizQuestionDto>>.SuccessResult(dtos);
        }
    }
}
