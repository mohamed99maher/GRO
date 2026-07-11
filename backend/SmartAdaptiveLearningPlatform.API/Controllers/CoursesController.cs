using FluentValidation;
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
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _courseService;
        private readonly IValidator<CreateCourseDto> _createValidator;
        private readonly IValidator<UpdateCourseDto> _updateValidator;
        private readonly IFileService _fileService;
        private readonly IValidator<CreateDraftCourseDto> _createDraftValidator;

        public CoursesController(ICourseService courseService, 
            IValidator<CreateCourseDto> createValidator, 
            IValidator<UpdateCourseDto> updateValidator, 
            IFileService fileService,
            IValidator<CreateDraftCourseDto> createDraftValidator)
        {
            _courseService = courseService;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
            _fileService = fileService;
            _createDraftValidator = createDraftValidator;
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(GeneralResult<CourseDetailDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetCourseById(int id)
        {
            string? userId = User.Identity?.IsAuthenticated == true
                ? User.FindFirstValue(ClaimTypes.NameIdentifier)
                : null;
            bool isAdmin = User.IsInRole(Roles.Admin);

            var result = await _courseService.GetCourseByIdAsync(id, userId, isAdmin);
            if (!result.Success)
                return NotFound(result);
            return Ok(result);
        }

        [HttpGet]
        [ProducesResponseType(typeof(GeneralResult<PagedResult<CourseResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetPagedCourses([FromQuery] CourseFilterParameters parameters)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(GeneralResult.FailResult("Wrong parameters"));
            }

            var result = await _courseService.GetPagedCoursesAsync(parameters);

            if (result.Success)
            {
                return Ok(result);
            }

            return BadRequest(result);
        }


        [HttpPost]
        [ProducesResponseType(typeof(GeneralResult<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status400BadRequest)]
        [Authorize]
        public async Task<IActionResult> CreateCourse([FromBody] CreateCourseDto dto)
        {
            var validationResult = await _createValidator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage);
                return BadRequest(GeneralResult<bool>.FailResult(string.Join(" | ", errors)));
            }

            //string currentInstructorId = "inst-001";

             string currentInstructorId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _courseService.CreateCourseAsync(dto, currentInstructorId);

            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("upload-image")]
        [RequestSizeLimit(2097152)]
        public async Task<IActionResult> UploadImage(IFormFile file)
        {
            var allowedImageTypes = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            try
            {
                var imageUrl = await _fileService.UploadFileAsync(file, "courses", allowedImageTypes , 100 *1024);
                return Ok(GeneralResult<string>.SuccessResult(imageUrl, "Image uploaded successfully."));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(GeneralResult<string>.FailResult(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(GeneralResult<string>.FailResult(ex.Message));
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, GeneralResult<string>.FailResult("An unexpected error occurred."));
            }
        }


        [HttpDelete("delete-file")]
        public IActionResult DeleteFile([FromQuery] string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                return BadRequest(GeneralResult<bool>.FailResult("File name cannot be empty."));
            }

            var relativePath = $"/uploads/courses/{fileName}";

            var isDeleted = _fileService.DeleteFile(relativePath);

            if (isDeleted)
            {
                return Ok(GeneralResult<bool>.SuccessResult(true, "File deleted successfully."));
            }

            return BadRequest(GeneralResult<bool>.FailResult("File could not be found or deleted."));
        }

        [HttpPut("{id}")]
        [Authorize]
        [ProducesResponseType(typeof(GeneralResult<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> UpdateCourse(int id, [FromBody] UpdateCourseDto dto)
        {
            var validationResult = await _updateValidator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage);
                return BadRequest(GeneralResult<bool>.FailResult(string.Join(" | ", errors)));
            }

            try
            {
                string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                bool isAdmin = User.IsInRole(Roles.Admin);
                var result = await _courseService.UpdateCourseAsync(id, dto, userId, isAdmin);
                return result.Success ? Ok(result) : StatusCode(StatusCodes.Status403Forbidden, result);
            }
            catch (Exception ex)
            {
                return BadRequest(GeneralResult<bool>.FailResult(ex.Message));
            }
        }

        [HttpDelete("{id}")]
        [Authorize]
        [ProducesResponseType(typeof(GeneralResult<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            if (id <= 0)
            {
                return BadRequest(GeneralResult<bool>.FailResult("Invalid course ID."));
            }

            try
            {
                string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                bool isAdmin = User.IsInRole(Roles.Admin);
                var result = await _courseService.DeleteCourseAsync(id, userId, isAdmin);

                if (result.Success)
                    return Ok(result);

                return StatusCode(StatusCodes.Status403Forbidden, result);
            }
            catch (Exception ex)
            {
                return BadRequest(GeneralResult<bool>.FailResult(ex.Message));
            }
        }

        [Authorize]
        [HttpPost("rate")]
        [ProducesResponseType(typeof(GeneralResult<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddOrUpdateRating([FromBody] CourseRatingRequestDto ratingDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var studentId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(studentId))
            {
                return Unauthorized(new { message = "Unauthorized" });
            }

            var result = await _courseService.AddOrUpdateRatingAsync(studentId, ratingDto);

            
            if (result.Success)
            {
                return Ok(result); 
            }

            
            return BadRequest(result); 
        }

        [HttpGet("{courseId}/rating-distribution")]
        [ProducesResponseType(typeof(GeneralResult<CourseRatingDistributionDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetCourseRatingDistribution(int courseId)
        {
            var result = await _courseService.GetCourseRatingDistributionAsync(courseId);
            if (!result.Success)
                return NotFound(result);
            return Ok(result);
        }

        [HttpGet("{courseId}/ratings")]
        [ProducesResponseType(typeof(GeneralResult<CourseRatingsResultDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetCourseRatings(int courseId, [FromQuery] PaginationParameters parameters)
        {
            var result = await _courseService.GetCourseRatingsAsync(courseId, parameters);
            if (!result.Success)
                return NotFound(result);
            return Ok(result);
        }

        [Authorize]
        [HttpPut("ratings/{ratingId}")]
        [ProducesResponseType(typeof(GeneralResult<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateRating(int ratingId, [FromBody] UpdateCourseRatingDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _courseService.UpdateRatingAsync(ratingId, dto);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        // ── Tags ──────────────────────────────────────────
        [HttpPost("{courseId}/tags")]
        [Authorize]
        [ProducesResponseType(typeof(GeneralResult<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> AddTagsToCourse(int courseId, [FromBody] AddTagsToCourseDto dto)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isAdmin = User.IsInRole(Roles.Admin);
            var result = await _courseService.AddTagsToCourseAsync(courseId, dto, userId, isAdmin);
            return result.Success ? Ok(result) : StatusCode(StatusCodes.Status403Forbidden, result);
        }

        [HttpDelete("{courseId}/tags/{tagId}")]
        [Authorize]
        [ProducesResponseType(typeof(GeneralResult<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> RemoveTagFromCourse(int courseId, int tagId)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isAdmin = User.IsInRole(Roles.Admin);
            var result = await _courseService.RemoveTagFromCourseAsync(courseId, tagId, userId, isAdmin);
            return result.Success ? Ok(result) : StatusCode(StatusCodes.Status403Forbidden, result);
        }

        // ── Prerequisites ──────────────────────────────────
        [HttpPost("{courseId}/prerequisites")]
        [Authorize]
        [ProducesResponseType(typeof(GeneralResult<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> AddPrerequisites(int courseId, [FromBody] PrerequisiteListDto dto)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isAdmin = User.IsInRole(Roles.Admin);
            var result = await _courseService.AddPrerequisitesAsync(courseId, dto, userId, isAdmin);
            return result.Success ? Ok(result) : StatusCode(StatusCodes.Status403Forbidden, result);
        }

        [HttpPut("{courseId}/prerequisites/{prerequisiteId}")]
        [Authorize]
        [ProducesResponseType(typeof(GeneralResult<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> UpdatePrerequisite(int courseId, int prerequisiteId, [FromBody] PrerequisiteDto dto)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isAdmin = User.IsInRole(Roles.Admin);
            var result = await _courseService.UpdatePrerequisiteAsync(prerequisiteId, dto, userId, isAdmin);
            return result.Success ? Ok(result) : StatusCode(StatusCodes.Status403Forbidden, result);
        }

        [HttpDelete("{courseId}/prerequisites/{prerequisiteId}")]
        [Authorize]
        [ProducesResponseType(typeof(GeneralResult<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> RemovePrerequisite(int courseId, int prerequisiteId)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isAdmin = User.IsInRole(Roles.Admin);
            var result = await _courseService.RemovePrerequisiteAsync(prerequisiteId, userId, isAdmin);
            return result.Success ? Ok(result) : StatusCode(StatusCodes.Status403Forbidden, result);
        }

        // ── Outcomes ──────────────────────────────────────
        [HttpPost("{courseId}/outcomes")]
        [Authorize]
        [ProducesResponseType(typeof(GeneralResult<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> AddOutcomes(int courseId, [FromBody] OutcomeListDto dto)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isAdmin = User.IsInRole(Roles.Admin);
            var result = await _courseService.AddOutcomesAsync(courseId, dto, userId, isAdmin);
            return result.Success ? Ok(result) : StatusCode(StatusCodes.Status403Forbidden, result);
        }

        [HttpPut("{courseId}/outcomes/{outcomeId}")]
        [Authorize]
        [ProducesResponseType(typeof(GeneralResult<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> UpdateOutcome(int courseId, int outcomeId, [FromBody] OutcomeDto dto)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isAdmin = User.IsInRole(Roles.Admin);
            var result = await _courseService.UpdateOutcomeAsync(outcomeId, dto, userId, isAdmin);
            return result.Success ? Ok(result) : StatusCode(StatusCodes.Status403Forbidden, result);
        }

        [HttpDelete("{courseId}/outcomes/{outcomeId}")]
        [Authorize]
        [ProducesResponseType(typeof(GeneralResult<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> RemoveOutcome(int courseId, int outcomeId)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isAdmin = User.IsInRole(Roles.Admin);
            var result = await _courseService.RemoveOutcomeAsync(outcomeId, userId, isAdmin);
            return result.Success ? Ok(result) : StatusCode(StatusCodes.Status403Forbidden, result);
        }

        // draft course
        [HttpPost("draft")]
        [Authorize(Policy = Policies.Instructor)]
        [ProducesResponseType(typeof(GeneralResult<CreateDraftCourseResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateDraftCourse([FromBody] CreateDraftCourseDto dto)
        {
            var validationResult = await _createDraftValidator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(e => new Error
                        {
                            Code = e.ErrorCode,
                            Message = e.ErrorMessage
                        }).ToList()
                    );

                return BadRequest(GeneralResult<CreateDraftCourseResponseDto>.FailResult(errors));
            }

            var result = await _courseService.CreateDraftCourseAsync(dto);
            return result.Success
                ? Ok(result)
                : BadRequest(result);
        }

        [Authorize(Roles = "Instructor")]
        [HttpGet("instructor/my-courses")]
        [ProducesResponseType(typeof(GeneralResult<InstructorMyCoursesResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GeneralResult), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetMyCourses()
        {
            var instructorId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var result = await _courseService.GetMyCoursesAsync(instructorId!);

            return Ok(result);
        }

        [Authorize(Roles = "Instructor")]
        [HttpGet("instructor/{courseId}/edit")]
        public async Task<IActionResult> GetCourseForEdit(int courseId)
        {
            var instructorId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var result = await _courseService
                .GetInstructorCourseForEditAsync(courseId, instructorId!);

            return Ok(result);
        }
    }
}
