using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartAdaptiveLearningPlatform.BLL;
using SmartAdaptiveLearningPlatform.Common;

namespace SmartAdaptiveLearningPlatform.API
{
    [Route("api/admin/activities")]
    [ApiController]
    [Authorize(Policy = Policies.Admin)]
    public class AdminActivitiesController : ControllerBase
    {
        private readonly IActivityService _activityService;

        public AdminActivitiesController(IActivityService activityService)
        {
            _activityService = activityService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(GeneralResult<PagedResult<ActivityDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetActivities(
            [FromQuery] string? type,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            var result = await _activityService.GetActivitiesAsync(type, pageNumber, pageSize);
            return Ok(result);
        }
    }
}
