using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartAdaptiveLearningPlatform.BLL;
using SmartAdaptiveLearningPlatform.Common;
using System.Security.Claims;

namespace SmartAdaptiveLearningPlatform.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LecturesController : ControllerBase
    {
        private readonly ILectureService _lectureService;
        private readonly IAiCourseIntegrationService _aiCourseIntegrationService;
        private readonly IValidator<CreateLectureDto> _createValidator;
        private readonly IValidator<UpdateLectureDto> _updateValidator;
        private readonly IFileService _fileService;

        public LecturesController(
            ILectureService lectureService,
            IAiCourseIntegrationService aiCourseIntegrationService,
            IValidator<CreateLectureDto> createValidator,
            IValidator<UpdateLectureDto> updateValidator,
            IFileService fileService)
        {
            _lectureService = lectureService;
            _aiCourseIntegrationService = aiCourseIntegrationService;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
            _fileService = fileService;
        }

        [HttpPost]
        [ProducesResponseType(typeof(GeneralResult<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateLecture([FromBody] CreateLectureDto dto)
        {
            var validationResult = await _createValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage);
                return BadRequest(GeneralResult<CreateLectureDto>.FailResult(string.Join(" | ", errors)));
            }

            try
            {
                var result = await _lectureService.CreateLectureAsync(dto);
                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                return BadRequest(GeneralResult<CreateLectureDto>.FailResult(ex.Message));
            }
        }

        [HttpPost("draft")]
        [ProducesResponseType(typeof(GeneralResult<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateDraftLecture([FromBody] CreateLectureDto dto)
        {
            var validationResult = await _createValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage);
                return BadRequest(GeneralResult<LectureResponseDto>.FailResult(string.Join(" | ", errors)));
            }

            try
            {
                var result = await _lectureService.CreateDraftLectureAsync(dto);
                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                return BadRequest(GeneralResult<LectureResponseDto>.FailResult(ex.Message));
            }
        }

        [HttpPut("{id}")]
        [ProducesResponseType(typeof(GeneralResult<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateLecture(int id, [FromBody] UpdateLectureDto dto)
        {
            var validationResult = await _updateValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage);
                return BadRequest(GeneralResult<bool>.FailResult(string.Join(" | ", errors)));
            }

            try
            {
                var result = await _lectureService.UpdateLectureAsync(id, dto);
                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                return BadRequest(GeneralResult<bool>.FailResult(ex.Message));
            }
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(GeneralResult<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DeleteLecture(int id)
        {
            if (id <= 0)
                return BadRequest(GeneralResult<bool>.FailResult("Invalid Lecture ID."));

            try
            {
                var result = await _lectureService.DeleteLectureAsync(id);
                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                return BadRequest(GeneralResult<bool>.FailResult(ex.Message));
            }
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(GeneralResult<LectureResultDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetLectureById(int id)
        {
            if (id <= 0)
                return BadRequest(GeneralResult<LectureResultDto>.FailResult("Invalid Lecture ID."));

            string? userId = User.Identity?.IsAuthenticated == true
                ? User.FindFirstValue(ClaimTypes.NameIdentifier)
                : null;
            bool isAdmin = User.IsInRole(Roles.Admin);

            try
            {
                var result = await _lectureService.GetLectureByIdAsync(id, userId, isAdmin);
                return result.Success ? Ok(result) : NotFound(result);
            }
            catch (Exception ex)
            {
                return BadRequest(GeneralResult<LectureResultDto>.FailResult(ex.Message));
            }
        }

        [HttpGet("{id}/questions")]
        [ProducesResponseType(typeof(GeneralResult<List<QuizQuestionDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetQuestions(int id)
        {
            if (id <= 0)
                return BadRequest(GeneralResult<List<QuizQuestionDto>>.FailResult("Invalid Lecture ID."));

            try
            {
                var result = await _lectureService.GetQuestionsByLectureAsync(id);
                return result.Success ? Ok(result) : NotFound(result);
            }
            catch (Exception ex)
            {
                return BadRequest(GeneralResult<List<QuizQuestionDto>>.FailResult(ex.Message));
            }
        }

        [HttpGet("{id}/video")]
        [ProducesResponseType(typeof(GeneralResult<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetSignedVideoUrl(int id)
        {
            if (id <= 0)
                return BadRequest(GeneralResult<string>.FailResult("Invalid Lecture ID."));

            string? userId = User.Identity?.IsAuthenticated == true
                ? User.FindFirstValue(ClaimTypes.NameIdentifier)
                : null;
            bool isAdmin = User.IsInRole(Roles.Admin);

            try
            {
                var result = await _lectureService.GetSignedVideoUrlAsync(id, userId, isAdmin);
                if (!result.Success)
                    return StatusCode(StatusCodes.Status403Forbidden, result);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(GeneralResult<string>.FailResult(ex.Message));
            }
        }

        [HttpPost("upload-video")]
        [ProducesResponseType(typeof(GeneralResult<VideoUploadResultDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UploadVideo(IFormFile videoFile)
        {
            if (videoFile == null || videoFile.Length == 0)
            {
                return BadRequest(GeneralResult<VideoUploadResultDto>.FailResult("No video file was uploaded."));
            }

            try
            {
                var allowedVideoTypes = new[] { ".mp4", ".mkv", ".avi", ".mov", ".webm" };

                var result = await _fileService.UploadVideoAsync(videoFile, "lectures", allowedVideoTypes, 18 * 1024 * 1024);

                return Ok(GeneralResult<VideoUploadResultDto>.SuccessResult(result, "Video uploaded successfully."));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(GeneralResult<VideoUploadResultDto>.FailResult(ex.Message));
            }
            catch (Exception ex)
            {
                return BadRequest(GeneralResult<VideoUploadResultDto>.FailResult($"Internal server error: {ex.Message}"));
            }
        }

        [HttpPost("{id}/generate-mindmap")]
        [ProducesResponseType(typeof(GeneralResult<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GenerateMindMap(int id)
        {
            if (id <= 0)
                return BadRequest(GeneralResult<string>.FailResult("Invalid Lecture ID."));

            try
            {
                string mindMapJson = await _aiCourseIntegrationService.GenerateMindMapAsync(id);

                if (mindMapJson == "{}")
                    return BadRequest(GeneralResult<string>.FailResult("Failed to generate Mind Map. Ensure transcript is generated first."));

                return Ok(GeneralResult<string>.SuccessResult(mindMapJson, "Mind map generated and saved successfully."));
            }
            catch (Exception ex)
            {
                return BadRequest(GeneralResult<string>.FailResult($"Error generating mind map: {ex.Message}"));
            }
        }

        [HttpPost("{id}/generate-quiz")]
        [ProducesResponseType(typeof(GeneralResult<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GenerateQuiz(int id)
        {
            if (id <= 0)
                return BadRequest(GeneralResult<string>.FailResult("Invalid Lecture ID."));

            try
            {
                string quizJson = await _aiCourseIntegrationService.GenerateQuizAsync(id);

                if (quizJson == "[]")
                    return BadRequest(GeneralResult<string>.FailResult("Failed to generate Quiz. Ensure transcript is generated first."));

                return Ok(GeneralResult<string>.SuccessResult(quizJson, "Quiz generated and saved successfully."));
            }
            catch (Exception ex)
            {
                return BadRequest(GeneralResult<string>.FailResult($"Error generating quiz: {ex.Message}"));
            }
        }


        [HttpPost("{id}/process-all-ai-features")]
        [ProducesResponseType(typeof(GeneralResult<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ProcessAllAiFeatures(int id)
        {
            if (id <= 0)
                return BadRequest(GeneralResult<bool>.FailResult("Invalid Lecture ID."));

            try
            {
                // 1. Generate and save mind map
                string mindMap = await _aiCourseIntegrationService.GenerateMindMapAsync(id);

                // 2. Generate and save quiz
                string quiz = await _aiCourseIntegrationService.GenerateQuizAsync(id);

                if (mindMap == "{}" || quiz == "[]")
                    return BadRequest(GeneralResult<bool>.FailResult("Partial or complete failure occurred during AI processing. Please check transcript availability."));

                return Ok(GeneralResult<bool>.SuccessResult(true, "All AI features (Mind Map & Quiz) processed and saved successfully."));
            }
            catch (Exception ex)
            {
                return BadRequest(GeneralResult<bool>.FailResult($"Error processing AI features: {ex.Message}"));
            }
        }
    }
}
