using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartAdaptiveLearningPlatform.BLL;
using SmartAdaptiveLearningPlatform.Common;
using System.Security.Claims;

namespace SmartAdaptiveLearningPlatform.API
{
    [Route("api")]
    [ApiController]
    public class CourseReviewsController : ControllerBase
    {
        private readonly ICourseService _courseService;

        public CourseReviewsController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        [HttpPost("courses/{courseId}/submit")]
        [Authorize(Policy = Policies.Instructor)]
        [ProducesResponseType(typeof(GeneralResult<CourseReviewStatusDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> SubmitForReview(int courseId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var isAdmin = User.IsInRole("Admin");

            var result = await _courseService.SubmitForReviewAsync(courseId, userId, isAdmin);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet("courses/{courseId}/review-status")]
        [Authorize]
        [ProducesResponseType(typeof(GeneralResult<CourseReviewStatusDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetReviewStatus(int courseId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var isAdmin = User.IsInRole("Admin");

            var result = await _courseService.GetCourseReviewStatusAsync(courseId, userId, isAdmin);
            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpGet("admin/courses/reviews/pending")]
        [Authorize(Policy = Policies.Admin)]
        [ProducesResponseType(typeof(GeneralResult<PagedResult<PendingCourseReviewDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPendingReviews([FromQuery] PaginationParameters pagination)
        {
            var result = await _courseService.GetPendingReviewCoursesAsync(pagination);
            return Ok(result);
        }

        [HttpPost("admin/courses/{courseId}/review")]
        [Authorize(Policy = Policies.Admin)]
        [ProducesResponseType(typeof(GeneralResult<CourseReviewStatusDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ReviewCourse(int courseId, [FromBody] CourseReviewDecisionDto decision)
        {
            if (!ModelState.IsValid)
                return BadRequest(GeneralResult.FailResult("Invalid review data."));

            var result = await _courseService.ReviewCourseAsync(courseId, decision);
            if (!result.Success)
                return result.Message.Contains("not found")
                    ? NotFound(result)
                    : BadRequest(result);

            return Ok(result);
        }

        [HttpGet("instructor/courses")]
        [Authorize(Policy = Policies.Instructor)]
        [ProducesResponseType(typeof(GeneralResult<List<InstructorCourseListItemDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetInstructorCourses([FromQuery] string? status = null)
        {
            var instructorId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await _courseService.GetInstructorCoursesAsync(instructorId, status);
            return Ok(result);
        }
    }
}
