using SmartAdaptiveLearningPlatform.Common;
using SmartAdaptiveLearningPlatform.DAL;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class WishlistService : IWishlistService
    {
        private readonly IUnitOfWork _unitOfWork;

        public WishlistService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<GeneralResult<List<WishlistItemResponseDto>>> GetWishlistAsync(string studentId)
        {
            var wishlistItems = (await _unitOfWork.StudentWishlists
                .GetAllGenericAsync(sw => sw.StudentId == studentId))
                .ToList();

            if (wishlistItems.Count == 0)
                return GeneralResult<List<WishlistItemResponseDto>>.SuccessResult(new List<WishlistItemResponseDto>());

            var courseIds = wishlistItems.Select(w => w.CourseId).ToList();

            var coursesResult = await _unitOfWork.Courses
                .GetPagedAsync(filter: c => courseIds.Contains(c.Id),
                               includeProperties: "Instructor,Modules",
                               pageSize: int.MaxValue);

            var courses = coursesResult.Items.ToList();

            var dto = wishlistItems.Select(wi =>
            {
                var course = courses.FirstOrDefault(c => c.Id == wi.CourseId);
                return new WishlistItemResponseDto
                {
                    WishlistId = wi.Id,
                    CourseId = wi.CourseId,
                    Title = course?.Title ?? "Unknown",
                    ImageUrl = course?.ImageUrl,
                    Price = course?.Price ?? 0,
                    OriginalPrice = course?.OriginalPrice,
                    InstructorName = course?.Instructor != null
                        ? $"{course.Instructor.FirstName} {course.Instructor.LastName}"
                        : null,
                    AverageRating = course?.AverageRating,
                    RatingCount = course?.RatingCount,
                    TotalDurationInMinutes = course?.TotalDurationInMinutes,
                    ViewCount = course?.ViewCount,
                    ModuleCount = course?.Modules?.Count ?? 0,
                };
            }).ToList();

            return GeneralResult<List<WishlistItemResponseDto>>.SuccessResult(dto);
        }

        public async Task<GeneralResult> AddToWishlistAsync(string studentId, int courseId)
        {
            var course = await _unitOfWork.Courses.GetByIdAsync(courseId);
            if (course == null)
                return GeneralResult.NotFoundResult("Course not found.");

            var existing = await _unitOfWork.StudentWishlists
                .FirstOrDefaultAsync(sw => sw.StudentId == studentId && sw.CourseId == courseId,
                                     trackChanges: true);
            if (existing != null)
                return GeneralResult.SuccessResult("Course is already in wishlist.");

            _unitOfWork.StudentWishlists.Create(new StudentWishlist
            {
                StudentId = studentId,
                CourseId = courseId
            });
            await _unitOfWork.SaveChangesAsync();

            return GeneralResult.SuccessResult("Course added to wishlist.");
        }

        public async Task<GeneralResult> RemoveFromWishlistAsync(string studentId, int courseId)
        {
            var wishlistItem = await _unitOfWork.StudentWishlists
                .FirstOrDefaultAsync(sw => sw.StudentId == studentId && sw.CourseId == courseId,
                                     trackChanges: true);
            if (wishlistItem == null)
                return GeneralResult.NotFoundResult("Course not found in wishlist.");

            _unitOfWork.StudentWishlists.Delete(wishlistItem);
            await _unitOfWork.SaveChangesAsync();

            return GeneralResult.SuccessResult("Course removed from wishlist.");
        }
    }
}
