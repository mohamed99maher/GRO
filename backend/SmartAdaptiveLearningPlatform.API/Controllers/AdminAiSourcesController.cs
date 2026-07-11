using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartAdaptiveLearningPlatform.BLL;
using SmartAdaptiveLearningPlatform.Common;

namespace SmartAdaptiveLearningPlatform.API
{
    [Route("api/admin/ai-sources")]
    [ApiController]
    [Authorize(Policy = Policies.Admin)]
    public class AdminAiSourcesController : ControllerBase
    {
        private readonly IAiSourceService _aiSourceService;

        public AdminAiSourcesController(IAiSourceService aiSourceService)
        {
            _aiSourceService = aiSourceService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(GeneralResult<PagedResult<AiSourceDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAiSources([FromQuery] AiSourceFilterParams parameters)
        {
            var result = await _aiSourceService.GetAllAsync(parameters);
            return Ok(result);
        }

        [HttpPatch("{id}")]
        [ProducesResponseType(typeof(GeneralResult<AiSourceDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateAiSource(int id, [FromBody] UpdateAiSourceDto dto)
        {
            var result = await _aiSourceService.UpdateAsync(id, dto);
            return result.Success ? Ok(result) : NotFound(result);
        }
    }
}
