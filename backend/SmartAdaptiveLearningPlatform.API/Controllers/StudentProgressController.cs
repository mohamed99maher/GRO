using Microsoft.AspNetCore.Mvc;
using SmartAdaptiveLearningPlatform.BLL;
using SmartAdaptiveLearningPlatform.Common;
using System.Security.Claims;

namespace SmartAdaptiveLearningPlatform.API.Controllers
{
    [Route("api/student-progress")]
    [ApiController]
    public class StudentProgressController : ControllerBase
    {
        private readonly IStudentProgressService _studentProgressService;

        public StudentProgressController(IStudentProgressService studentProgressService)
        {
            _studentProgressService = studentProgressService;
        }

        [HttpGet("{courseId}")]
        [ProducesResponseType(typeof(GeneralResult<CourseProgressResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetCourseProgress(int courseId)
        {
            var studentId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(studentId))
                return Unauthorized(GeneralResult.FailResult("User not authenticated."));

            var result = await _studentProgressService.GetCourseProgressAsync(studentId, courseId);
            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpPost("complete")]
        [ProducesResponseType(typeof(GeneralResult<LessonCompleteResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CompleteLesson([FromBody] LessonCompleteRequestDto dto)
        {
            var studentId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(studentId))
                return Unauthorized(GeneralResult.FailResult("User not authenticated."));

            var result = await _studentProgressService.CompleteLessonAsync(studentId, dto);
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}
