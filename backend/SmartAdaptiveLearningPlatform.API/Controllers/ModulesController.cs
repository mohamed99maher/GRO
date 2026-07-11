using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartAdaptiveLearningPlatform.BLL;
using SmartAdaptiveLearningPlatform.Common;

namespace SmartAdaptiveLearningPlatform.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ModulesController : ControllerBase
    {
        private readonly IModuleService _moduleService;
        private readonly IValidator<CreateModuleDto> _createValidator;
        private readonly IValidator<UpdateModuleDto> _updateValidator;

        public ModulesController(
            IModuleService moduleService,
            IValidator<CreateModuleDto> createValidator,
            IValidator<UpdateModuleDto> updateValidator
            )
        {
            _moduleService = moduleService;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        [HttpPost]
        [Authorize(Policy = Policies.Instructor)]
        [ProducesResponseType(typeof(GeneralResult<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateModule([FromBody] CreateModuleDto dto)
        {
            var validationResult = await _createValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage);
                return BadRequest(GeneralResult<CreateModuleDto>.FailResult(string.Join(" | ", errors)));
            }

            try
            {
                var result = await _moduleService.CreateModuleAsync(dto);
                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                return BadRequest(GeneralResult<CreateModuleDto>.FailResult(ex.Message));
            }
        }

        [HttpPut("{id}")]
        [Authorize(Policy = Policies.Instructor)]
        [ProducesResponseType(typeof(GeneralResult<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateModule(int id, [FromBody] UpdateModuleDto dto)
        {
            var validationResult = await _updateValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage);
                return BadRequest(GeneralResult<bool>.FailResult(string.Join(" | ", errors)));
            }

            try
            {
                var result = await _moduleService.UpdateModuleAsync(id, dto);
                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                return BadRequest(GeneralResult<bool>.FailResult(ex.Message));
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = Policies.Instructor)]
        [ProducesResponseType(typeof(GeneralResult<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DeleteModule(int id)
        {
            if (id <= 0)
                return BadRequest(GeneralResult<bool>.FailResult("Invalid Module ID."));

            try
            {
                var result = await _moduleService.DeleteModuleAsync(id);
                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                return BadRequest(GeneralResult<bool>.FailResult(ex.Message));
            }
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(GeneralResult<ModuleResultDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetModuleById(int id)
        {
            if (id <= 0)
                return BadRequest(GeneralResult<ModuleResultDto>.FailResult("Invalid Module ID."));

            var result = await _moduleService.GetModuleByIdAsync(id);
            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpGet("course/{courseId}")]
        [ProducesResponseType(typeof(GeneralResult<ModuleResultDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetModulesByCourseId(int courseId)
        {
            if (courseId <= 0)
                return BadRequest(GeneralResult<IEnumerable<ModuleResultDto>>.FailResult("Invalid Course ID."));

            var result = await _moduleService.GetModulesByCourseIdAsync(courseId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

    }

}
