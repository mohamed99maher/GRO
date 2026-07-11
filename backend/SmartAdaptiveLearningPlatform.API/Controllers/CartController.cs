using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartAdaptiveLearningPlatform.BLL;
using SmartAdaptiveLearningPlatform.Common;
using SmartAdaptiveLearningPlatform.DAL;
using System.Security.Claims;

namespace SmartAdaptiveLearningPlatform.API
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEnrollmentService _enrollmentService;

        public CartController(IUnitOfWork unitOfWork, IEnrollmentService enrollmentService)
        {
            _unitOfWork = unitOfWork;
            _enrollmentService = enrollmentService;
        }

        [HttpGet]
        public async Task<ActionResult<GeneralResult<List<CartItemResponseDto>>>> GetCart()
        {
            var studentId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var cartItems = (await _unitOfWork.StudentCarts
                .GetAllGenericAsync(sc => sc.StudentId == studentId))
                .ToList();

            if (cartItems.Count == 0)
                return Ok(GeneralResult<List<CartItemResponseDto>>.SuccessResult(new List<CartItemResponseDto>()));

            var courseIds = cartItems.Select(c => c.CourseId).ToList();

            var coursesResult = await _unitOfWork.Courses
                .GetPagedAsync(filter: c => courseIds.Contains(c.Id),
                               includeProperties: "Instructor,Modules",
                               pageSize: int.MaxValue);

            var courses = coursesResult.Items.ToList();

            var dto = cartItems.Select(ci =>
            {
                var course = courses.FirstOrDefault(c => c.Id == ci.CourseId);
                return new CartItemResponseDto
                {
                    CartId = ci.Id,
                    CourseId = ci.CourseId,
                    Title = course?.Title ?? "Unknown",
                    ImageUrl = course?.ImageUrl,
                    Price = course?.Price ?? 0,
                    OriginalPrice = course?.OriginalPrice,
                    InstructorName = course?.Instructor != null ? $"{course.Instructor.FirstName} {course.Instructor.LastName}" : null,
                    AverageRating = course?.AverageRating,
                    RatingCount = course?.RatingCount,
                    TotalDurationInMinutes = course?.TotalDurationInMinutes,
                    ViewCount = course?.ViewCount,
                    ModuleCount = course?.Modules?.Count ??0,
                };
            }).ToList();

            return Ok(GeneralResult<List<CartItemResponseDto>>.SuccessResult(dto));
        }

        [HttpPost("{courseId:int}")]
        public async Task<ActionResult<GeneralResult>> AddToCart(int courseId)
        {
            var studentId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var course = await _unitOfWork.Courses.GetByIdAsync(courseId);
            if (course == null)
                return NotFound(GeneralResult.NotFoundResult("Course not found."));

            var existing = await _unitOfWork.StudentCarts
                .FirstOrDefaultAsync(sc => sc.StudentId == studentId && sc.CourseId == courseId,
                                     trackChanges: true);
            if (existing != null)
                return Ok(GeneralResult.SuccessResult("Course is already in cart."));

            _unitOfWork.StudentCarts.Create(new StudentCart
            {
                StudentId = studentId,
                CourseId = courseId
            });
            await _unitOfWork.SaveChangesAsync();

            return Ok(GeneralResult.SuccessResult("Course added to cart."));
        }

        [HttpDelete("{courseId:int}")]
        public async Task<ActionResult<GeneralResult>> RemoveFromCart(int courseId)
        {
            var studentId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var cartItem = await _unitOfWork.StudentCarts
                .FirstOrDefaultAsync(sc => sc.StudentId == studentId && sc.CourseId == courseId,
                                     trackChanges: true);
            if (cartItem == null)
                return NotFound(GeneralResult.NotFoundResult("Course not found in cart."));

            _unitOfWork.StudentCarts.Delete(cartItem);
            await _unitOfWork.SaveChangesAsync();

            return Ok(GeneralResult.SuccessResult("Course removed from cart."));
        }

        [HttpPost("checkout")]
        public async Task<ActionResult<GeneralResult<CartCheckoutResponseDto>>> Checkout()
        {
            var studentId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await _enrollmentService.CheckoutCartAsync(studentId);
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }
    }
}
