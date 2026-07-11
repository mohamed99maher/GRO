using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartAdaptiveLearningPlatform.BLL;
using SmartAdaptiveLearningPlatform.Common;

namespace SmartAdaptiveLearningPlatform.API
{
    [Route("api/admin/courses")]
    [ApiController]
    [Authorize(Policy = Policies.Admin)]
    public class AdminCoursesController : ControllerBase
    {
        private readonly ICourseService _courseService;

        public AdminCoursesController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(GeneralResult<PagedResult<AdminCourseListItemDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCourses([FromQuery] AdminCourseFilterParams parameters)
        {
            var result = await _courseService.GetAdminCoursesAsync(parameters);
            return Ok(result);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(GeneralResult<AdminCourseDetailDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetCourseDetail(int id)
        {
            var result = await _courseService.GetAdminCourseDetailAsync(id);
            if (!result.Success)
                return NotFound(result);
            return Ok(result);
        }

        [HttpPatch("{id}/status")]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateCourseStatus(int id, [FromBody] UpdateCourseStatusDto dto)
        {
            var result = await _courseService.UpdateCourseStatusAsync(id, dto);
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}
