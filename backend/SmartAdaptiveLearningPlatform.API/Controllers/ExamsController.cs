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
    public class ExamsController : ControllerBase
    {

        private readonly IExamService _examService;

        public ExamsController(IExamService examService)
        {
            _examService = examService;
        }

        [HttpPost("submit-exam")]
        [ProducesResponseType(typeof(GeneralResult<ExamResultDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> SubmitExam([FromBody] ExamSubmissionDto submission)
        {
            // Validate Model State
            if (!ModelState.IsValid)
                return BadRequest(GeneralResult.FailResult("Exam submission data is invalid."));

            var studentId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var result = await _examService.SubmitExamAsync(submission, studentId);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("student-history")]
        [ProducesResponseType(typeof(GeneralResult<List<ExamHistoryDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status404NotFound)]
        public async Task<ActionResult> GetStudentHistory()
        {
            var studentId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var result = await _examService.GetStudentExamHistoryAsync(studentId);

        
            if (!result.Success)
                return NotFound(result);

            return Ok(result);
        }
    }
}
