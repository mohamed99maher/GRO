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
    public class ChatController : ControllerBase
    {
        private readonly IChatService _chatService;

        public ChatController(IChatService chatService) => _chatService = chatService;

        [HttpPost("ask")]
        public async Task<ActionResult<GeneralResult<ChatResponseDto>>> AskQuestion([FromBody] ChatRequestDto request)
        {
            var studentId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await _chatService.AskQuestionAsync(studentId, request);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }

        [HttpGet("history/{courseId:int}")]
        public async Task<ActionResult<GeneralResult<List<ChatHistoryDto>>>> GetHistory(int courseId)
        {
            var studentId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await _chatService.GetChatHistoryAsync(studentId, courseId);
            return Ok(result);
        }
    }
}
