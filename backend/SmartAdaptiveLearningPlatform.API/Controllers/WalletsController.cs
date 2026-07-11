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
    public class WalletsController : ControllerBase
    {
        private readonly IWalletService _walletService;

        public WalletsController(IWalletService walletService)
        {
            _walletService = walletService;
        }

        [HttpGet("instructor-balance")]
        [Authorize(Policy = Policies.Instructor)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status404NotFound)]
        public async Task<ActionResult> GetBalance()
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(currentUserId)) return Unauthorized();

            var result = await _walletService.GetWalletBalanceAsync(currentUserId);
            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpPost("withdraw")]
        [Authorize(Policy = Policies.Instructor)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> Withdraw([FromBody] WithdrawRequestDto dto)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(currentUserId)) return Unauthorized();

            dto.InstructorId = currentUserId;

            var result = await _walletService.RequestWithdrawalAsync(dto);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("{requestId}/approve")]
        [Authorize(Policy = Policies.Admin)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> Approve(int requestId, [FromBody] AdminActionDto dto)
        {
            var result = await _walletService.ApproveWithdrawalAsync(requestId, dto.AdminNotes);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("{requestId}/reject")]
        [Authorize(Policy = Policies.Admin)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> Reject(int requestId, [FromBody] AdminActionDto dto)
        {
            var result = await _walletService.RejectWithdrawalAsync(requestId, dto.AdminNotes);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet("withdrawal-requests")]
        [Authorize(Policy = Policies.Admin)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status200OK)]
        public async Task<ActionResult> GetAllRequests([FromQuery] string? status)
        {
            var result = await _walletService.GetAllWithdrawalRequestsAsync(status);
            return Ok(result);
        }


        [HttpGet("payment-methods")]
        [Authorize(Policy = Policies.Instructor)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status200OK)]
        public async Task<ActionResult> GetPaymentMethods()
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(currentUserId))
                return Unauthorized();

            var result = await _walletService.GetPaymentMethodsAsync(currentUserId);

            return Ok(result);
        }

        [HttpPost("payment-methods")]
        [Authorize(Policy = Policies.Instructor)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> AddPaymentMethod(
    [FromBody] CreateInstructorPaymentMethodDto dto)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(currentUserId))
                return Unauthorized();

            var result = await _walletService.AddPaymentMethodAsync(currentUserId, dto);

            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("payment-methods/{id}")]
        [Authorize(Policy = Policies.Instructor)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeletePaymentMethod(int id)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(currentUserId))
                return Unauthorized();

            var result = await _walletService.DeletePaymentMethodAsync(id, currentUserId);

            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpGet("withdrawal-history")]
        [Authorize(Policy = Policies.Instructor)]
        public async Task<ActionResult> GetHistory()
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(currentUserId))
                return Unauthorized();

            var result = await _walletService
                .GetWithdrawalHistoryAsync(currentUserId);

            return Ok(result);
        }
    }
}