using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartAdaptiveLearningPlatform.BLL;
namespace SmartAdaptiveLearningPlatform.API
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        [HttpGet("public")]
        public IActionResult Public()
        {
            return Ok("Everyone can access");
        }

        [Authorize]
        [HttpGet("authenticated")]
        public IActionResult Authenticated()
        {
            return Ok("Authenticated user");
        }

        [Authorize(Policy = Policies.Student)]
        [HttpGet("student")]
        public IActionResult Student()
        {
            return Ok("Student endpoint");
        }

        [Authorize(Policy = Policies.Instructor)]
        [HttpGet("instructor")]
        public IActionResult Instructor()
        {
            return Ok("Instructor endpoint");
        }

        [Authorize(Policy = Policies.Admin)]
        [HttpGet("admin")]
        public IActionResult Admin()
        {
            return Ok("Admin endpoint");
        }
    }
}