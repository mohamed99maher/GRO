using Microsoft.AspNetCore.Mvc;
using SmartAdaptiveLearningPlatform.BLL;
using SmartAdaptiveLearningPlatform.Common;

namespace SmartAdaptiveLearningPlatform.API
{
    [Route("api/[controller]")]
    [ApiController]
    public class TagsController : ControllerBase
    {
        private readonly ICourseService _courseService;

        public TagsController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        [HttpGet]
        public async Task<ActionResult<GeneralResult<List<TagDto>>>> GetAll()
        {
            var result = await _courseService.GetAllTagsAsync();
            return Ok(result);
        }
    }
}
