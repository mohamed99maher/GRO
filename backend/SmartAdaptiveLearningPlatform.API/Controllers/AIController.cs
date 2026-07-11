using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartAdaptiveLearningPlatform.BLL;
using SmartAdaptiveLearningPlatform.Common;
using System.Security.Claims;

namespace SmartAdaptiveLearningPlatform.API
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AIController : ControllerBase
    {
        private readonly IAIEngineService _aiEngineService;

        public AIController(IAIEngineService aiEngineService)
        {
            _aiEngineService = aiEngineService;
        }

        [HttpPost("submit-interests")]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> SubmitInterests([FromBody] StudentInterestsRequestDto request)
        {
            // Validate basic data
            if (request == null || request.PreferredTopics == null || request.PreferredTopics.Count == 0)
                return BadRequest(GeneralResult.FailResult("Interests data is invalid."));

            var studentId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var result = await _aiEngineService.TriggerBackgroundExamGenerationAsync(
                studentId,
                request.CategoryIds,
                request.PreferredTopics
            );

            if (!result.Success) return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("diagnostic-exam")]
        [ProducesResponseType(typeof(GeneralResult<List<DiagnosticExamQuestionDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status404NotFound)]
        public async Task<ActionResult> GetDiagnosticExam()
        {
            var studentId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var result = await _aiEngineService.GetSavedDiagnosticExamAsync(studentId);

            // If the Result is not Success (e.g., no questions), return the FailResult from BLL
            if (!result.Success)
                return NotFound(result);

            return Ok(result);
        }

    }
}
