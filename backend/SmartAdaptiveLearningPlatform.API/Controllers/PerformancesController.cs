using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartAdaptiveLearningPlatform.BLL;
using SmartAdaptiveLearningPlatform.Common;

namespace SmartAdaptiveLearningPlatform.API
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PerformancesController : ControllerBase
    {

        private readonly IPerformanceService _performanceService;

        public PerformancesController(IPerformanceService performanceService)
        {
            _performanceService = performanceService;
        }

        [HttpGet("GetReport/{historyId}")]
        [ProducesResponseType(typeof(GeneralResult<PerformanceReportDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetReport(int historyId)
        {
            var result = await _performanceService.GetReportByHistoryIdAsync(historyId);

            if (!result.Success)
                return NotFound(result); // Or BadRequest(result) depending on error type

            return Ok(result);
        }
    }
}
