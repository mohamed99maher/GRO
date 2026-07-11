using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartAdaptiveLearningPlatform.BLL;
using SmartAdaptiveLearningPlatform.Common;
using System.Security.Claims;

namespace SmartAdaptiveLearningPlatform.API
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class RoadmapsController : ControllerBase
    {
        private readonly IRoadmapService _roadmapService;
        private readonly IRoadmapExamService _roadmapExamService;
        private readonly IRoadmapCertificateService _roadmapCertificateService;

        public RoadmapsController(IRoadmapService roadmapService,
            IRoadmapExamService roadmapExamService,
            IRoadmapCertificateService roadmapCertificateService)
        {
            _roadmapService = roadmapService;
            _roadmapExamService = roadmapExamService;
            _roadmapCertificateService = roadmapCertificateService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(GeneralResult<RoadmapDisplayDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status404NotFound)]
        public async Task<ActionResult> GetRoadmap()
        {
            var studentId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var result = await _roadmapService.GetRoadmapForDisplayAsync(studentId);

            if (!result.Success)
                return NotFound(result); // Returns unified error JSON

            return Ok(result); // Returns unified success JSON
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(GeneralResult<RoadmapDisplayDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status404NotFound)]
        public async Task<ActionResult> GetRoadmapById(int id)
        {
            var studentId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await _roadmapService.GetRoadmapByIdAsync(id, studentId);

            if (!result.Success)
                return NotFound(result);

            return Ok(result);
        }

        [HttpGet("all")]
        [ProducesResponseType(typeof(GeneralResult<List<RoadmapListItemDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult> GetAllRoadmaps()
        {
            var studentId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await _roadmapService.GetStudentRoadmapsAsync(studentId);
            return Ok(result);
        }

        [HttpPost("update-progress")]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> UpdateProgress([FromBody] RoadmapProgressDto request)
        {
            // Validate Model State
            if (!ModelState.IsValid)
                return BadRequest(GeneralResult.FailResult("Progress update data is invalid."));

            var studentId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var result = await _roadmapService.UpdateRoadmapProgressAsync(
                studentId,
                request.RoadmapId,
                request.PhaseNumber,
                request.Action,
                request.Reason
            );

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("{roadmapId}/phase/{phaseNumber}/exam")]
        [ProducesResponseType(typeof(GeneralResult<List<DiagnosticExamQuestionDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult> GetPhaseExamQuestions(int roadmapId, int phaseNumber)
        {
            var result = await _roadmapExamService.GetPhaseExamQuestionsAsync(roadmapId, phaseNumber);

            if (!result.Success)
                return NotFound(result);

            return Ok(result);
        }

        [HttpGet("{roadmapId}/exam/final")]
        [ProducesResponseType(typeof(GeneralResult<List<DiagnosticExamQuestionDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult> GetFinalExamQuestions(int roadmapId)
        {
            var result = await _roadmapExamService.GetFinalExamQuestionsAsync(roadmapId);

            if (!result.Success)
                return NotFound(result);

            return Ok(result);
        }

        [HttpPost("phase-exam/submit")]
        [ProducesResponseType(typeof(GeneralResult<PhaseExamResultDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult> SubmitPhaseExam([FromBody] PhaseExamSubmissionDto request)
        {
            if (!ModelState.IsValid)
                return BadRequest(GeneralResult.FailResult("Invalid submission data."));

            var studentId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await _roadmapExamService.SubmitPhaseExamAsync(request, studentId);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPost("final-exam/generate/{roadmapId}")]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status200OK)]
        public async Task<ActionResult> GenerateFinalExam(int roadmapId)
        {
            var studentId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var result = await _roadmapExamService.GenerateFinalExamAsync(roadmapId, studentId);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPost("final-exam/submit")]
        [ProducesResponseType(typeof(GeneralResult<PhaseExamResultDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult> SubmitFinalExam([FromBody] PhaseExamSubmissionDto request)
        {
            if (!ModelState.IsValid)
                return BadRequest(GeneralResult.FailResult("Invalid submission data."));

            var studentId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await _roadmapExamService.SubmitFinalExamAsync(request, studentId);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPost("{roadmapId}/certificate")]
        [ProducesResponseType(typeof(GeneralResult<RoadmapCertificateResponseDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult> GenerateCertificate(int roadmapId)
        {
            var studentId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await _roadmapCertificateService.GenerateRoadmapCertificateAsync(studentId, roadmapId);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("certificate/{code}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(GeneralResult<RoadmapCertificateResponseDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult> GetCertificate(string code)
        {
            var result = await _roadmapCertificateService.GetRoadmapCertificateAsync(code);

            if (!result.Success)
                return NotFound(result);

            return Ok(result);
        }
    }
}
