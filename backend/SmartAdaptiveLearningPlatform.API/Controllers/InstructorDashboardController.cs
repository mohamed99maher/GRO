using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartAdaptiveLearningPlatform.BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace SmartAdaptiveLearningPlatform.API
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class InstructorDashboardController : ControllerBase
    {
        private readonly IInstructorDashboardService _service;
        public InstructorDashboardController(
            IInstructorDashboardService service)
        {
            _service = service;
        }

        [HttpGet("overview")]
        public async Task<IActionResult> Overview()
        {
            var instructorId =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;


            if (instructorId == null)
                return Unauthorized();


            var result =
                await _service.GetOverviewAsync(instructorId);


            return Ok(result);
        }

        [HttpGet("course-leaderboard")]
        public async Task<IActionResult> Leaderboard(
            [FromQuery] string? search = null)
        {

            var instructorId =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;


            if (instructorId == null)
                return Unauthorized();


            var result =
                await _service.GetCourseLeaderboardAsync(
                    instructorId,
                    search);


            return Ok(result);
        }
    }
}
