using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartAdaptiveLearningPlatform.BLL;
using SmartAdaptiveLearningPlatform.Common;
using FluentValidation;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace SmartAdaptiveLearningPlatform.API
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class InstructorApplicationsController : ControllerBase
    {
        private readonly IInstructorApplicationService _instructorApplicationService;
        private readonly IValidator<InstructorApplyDto> _applyValidator;

        public InstructorApplicationsController(
            IInstructorApplicationService instructorApplicationService,
            IValidator<InstructorApplyDto> applyValidator)
        {
            _instructorApplicationService = instructorApplicationService;
            _applyValidator = applyValidator;
        }

        [HttpPost("apply")]
        [ProducesResponseType(typeof(GeneralResult<ApplicationReviewDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult<ApplicationReviewDto>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(GeneralResult<ApplicationReviewDto>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> ApplyAsInstructor([FromForm] InstructorApplyDto dto)
        {
            var validationResult = await _applyValidator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                var errors = new Dictionary<string, List<Error>>();

                foreach (var error in validationResult.Errors)
                {
                    if (!errors.ContainsKey(error.PropertyName))
                    {
                        errors[error.PropertyName] = new List<Error>();
                    }

                    errors[error.PropertyName].Add(new Error
                    {
                        Code = error.ErrorCode,
                        Message = error.ErrorMessage
                    });
                }

                return BadRequest(GeneralResult<ApplicationReviewDto>.FailResult(errors, "Validation failed for the application."));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(GeneralResult<ApplicationReviewDto>.FailResult("User ID not found in token."));
            }

            dto.UserId = userId;

            var result = await _instructorApplicationService.ApplyAsInstructorAsync(dto);

            if (result == null)
            {
                return StatusCode(500, GeneralResult<ApplicationReviewDto>.FailResult("An unexpected error occurred while processing the application."));
            }

            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet("pending")]
        [Authorize(Policy =Policies.Admin)]
        [ProducesResponseType(typeof(GeneralResult<IEnumerable<InstructorApplicationResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> GetPendingApplications()
        {
            var result = await _instructorApplicationService.GetPendingApplicationsAsync();
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet]
        [Authorize(Policy = Policies.Admin)]
        [ProducesResponseType(typeof(GeneralResult<IEnumerable<InstructorApplicationResponseDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult> GetAllApplication()
        {
            var result = await _instructorApplicationService.GetAllApplicationsAsync();
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet("{id}")]
        [Authorize(Policy = Policies.Admin)]
        [ProducesResponseType(typeof(GeneralResult<InstructorApplicationResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status404NotFound)]
        public async Task<ActionResult> GetApplicationById(int id)
        {
            var result = await _instructorApplicationService.GetApplicationByIdAsync(id);
            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpGet("dashboard")]
        [Authorize(Policy = Policies.Admin)]
        [ProducesResponseType(typeof(GeneralResult<PagedResult<InstructorApplicationDashboardDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult> GetDashboardApplications([FromQuery] InstructorApplicationFilterParams parameters)
        {
            var result = await _instructorApplicationService.GetDashboardApplicationsAsync(parameters);
            return Ok(result);
        }

        [HttpPut("{id}/decision")]
        [Authorize(Policy = Policies.Admin)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> UpdateDecision(int id, [FromBody] UpdateInstructorDecisionDto dto)
        {
            var result =
                await _instructorApplicationService.UpdateDecisionAsync(id, dto);

            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet("status")]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> GetStatus()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var result = await _instructorApplicationService.GetApplicationStatusAsync(userId);

            return result.Success ? Ok(result) : BadRequest(result);
        }

        //[HttpPut("{id}/accept")]
        //[Authorize(Policy = Policies.Admin)]
        //[ProducesResponseType(typeof(GeneralResult), StatusCodes.Status200OK)]
        //[ProducesResponseType(typeof(GeneralResult), StatusCodes.Status400BadRequest)]
        //public async Task<ActionResult> AcceptApplication(int id)
        //{
        //    var result = await _instructorApplicationService.AcceptApplicationAsync(id);
        //    return result.Success ? Ok(result) : BadRequest(result);
        //}

        //[HttpPut("{id}/reject")]
        //[Authorize(Policy = Policies.Admin)]
        //[ProducesResponseType(typeof(GeneralResult), StatusCodes.Status200OK)]
        //[ProducesResponseType(typeof(GeneralResult), StatusCodes.Status400BadRequest)]
        //public async Task<ActionResult> RejectApplication(int id)
        //{
        //    var result = await _instructorApplicationService.RejectApplicationAsync(id);
        //    return result.Success ? Ok(result) : BadRequest(result);
        //}
    }
}