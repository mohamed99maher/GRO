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
    public class WishlistController : ControllerBase
    {
        private readonly IWishlistService _wishlistService;

        public WishlistController(IWishlistService wishlistService)
        {
            _wishlistService = wishlistService;
        }

        [HttpGet]
        public async Task<ActionResult<GeneralResult<List<WishlistItemResponseDto>>>> GetWishlist()
        {
            var studentId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await _wishlistService.GetWishlistAsync(studentId);
            return Ok(result);
        }

        [HttpPost("{courseId:int}")]
        public async Task<ActionResult<GeneralResult>> AddToWishlist(int courseId)
        {
            var studentId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await _wishlistService.AddToWishlistAsync(studentId, courseId);
            if (!result.Success && result.Message == "Course not found.")
                return NotFound(result);
            return Ok(result);
        }

        [HttpDelete("{courseId:int}")]
        public async Task<ActionResult<GeneralResult>> RemoveFromWishlist(int courseId)
        {
            var studentId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await _wishlistService.RemoveFromWishlistAsync(studentId, courseId);
            if (!result.Success && result.Message == "Course not found in wishlist.")
                return NotFound(result);
            return Ok(result);
        }
    }
}
