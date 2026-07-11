using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartAdaptiveLearningPlatform.BLL;
using SmartAdaptiveLearningPlatform.Common;

namespace SmartAdaptiveLearningPlatform.API
{
    [Route("api/admin/users")]
    [ApiController]
    [Authorize(Policy = Policies.Admin)]
    public class AdminUsersController : ControllerBase
    {
        private readonly IAdminUserService _adminUserService;

        public AdminUsersController(IAdminUserService adminUserService)
        {
            _adminUserService = adminUserService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(GeneralResult<PagedResult<UserListItemDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetUsers([FromQuery] UserFilterParams parameters)
        {
            var result = await _adminUserService.GetUsersAsync(parameters);
            return Ok(result);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(GeneralResult<UserDetailDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetUserById(string id)
        {
            var result = await _adminUserService.GetUserByIdAsync(id);
            if (!result.Success)
                return NotFound(result);
            return Ok(result);
        }

        [HttpPost("bulk-email")]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> SendBulkEmail([FromBody] BulkEmailDto dto)
        {
            var result = await _adminUserService.SendBulkEmailAsync(dto);
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}
