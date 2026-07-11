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
    public class InstructorProfilesController : ControllerBase
    {
        private readonly IInstructorProfileService _profileService;

        public InstructorProfilesController(IInstructorProfileService profileService)
        {
            _profileService = profileService;
        }

        [HttpGet("instructor-profile")]
        [Authorize(Policy = Policies.Instructor)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> GetProfile()
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(currentUserId)) return Unauthorized();

            var result = await _profileService.GetProfileAsync(currentUserId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPut("update-profile")]
        [Authorize(Policy = Policies.Instructor)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status403Forbidden)]
        public async Task<ActionResult> Update(InstructorProfileUpdateDto dto)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if(string.IsNullOrEmpty(currentUserId)) return Unauthorized();

            var result = await _profileService.UpdateProfileAsync(currentUserId, dto);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("{id}/delete-instructor")]
        [Authorize(Policy = Policies.Admin)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> Delete(int id)
        {
            var result = await _profileService.DeleteProfileAsync(id);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        //[Authorize(Roles = "Instructor")]
        //[HttpGet("my-courses")]
        //public async Task<IActionResult> GetMyCourses()
        //{
        //    var instructorId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value!;

        //    var result = await _profileService.GetMyCoursesAsync(instructorId);

        //    return Ok(result);
        //}
    }
}