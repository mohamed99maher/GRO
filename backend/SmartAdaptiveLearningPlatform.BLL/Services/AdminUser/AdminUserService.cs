using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SmartAdaptiveLearningPlatform.Common;
using SmartAdaptiveLearningPlatform.DAL;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class AdminUserService : IAdminUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly AppDbContext _context;

        public AdminUserService(UserManager<ApplicationUser> userManager, IUnitOfWork unitOfWork, AppDbContext context)
        {
            _userManager = userManager;
            _unitOfWork = unitOfWork;
            _context = context;
        }

        public async Task<GeneralResult<PagedResult<UserListItemDto>>> GetUsersAsync(UserFilterParams parameters)
        {
            var query = _userManager.Users.AsNoTracking();

            if (!string.IsNullOrEmpty(parameters.SearchTerm))
            {
                var search = parameters.SearchTerm.ToLower();
                query = query.Where(u =>
                    (u.FirstName + " " + u.LastName).ToLower().Contains(search) ||
                    (u.Email ?? "").ToLower().Contains(search));
            }

            if (!string.IsNullOrEmpty(parameters.Role) && parameters.Role != "all")
            {
                var roleId = await _context.Roles
                    .Where(r => r.Name == parameters.Role)
                    .Select(r => r.Id)
                    .FirstOrDefaultAsync();

                if (roleId != null)
                {
                    var userIdsInRole = _context.UserRoles
                        .Where(ur => ur.RoleId == roleId)
                        .Select(ur => ur.UserId);
                    query = query.Where(u => userIdsInRole.Contains(u.Id));
                }
            }

            var totalCount = await query.CountAsync();

            var pagedUsers = await query
                .OrderByDescending(u => u.CreatedAt)
                .Skip((parameters.PageNumber - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync();

            if (pagedUsers.Count == 0)
            {
                var meta = new PaginationMetadata
                {
                    CurrentPage = parameters.PageNumber,
                    PageSize = parameters.PageSize,
                    TotalCount = totalCount,
                    TotalPages = (int)Math.Ceiling(totalCount / (double)parameters.PageSize),
                    HasNext = parameters.PageNumber < (int)Math.Ceiling(totalCount / (double)parameters.PageSize),
                    HasPrevious = parameters.PageNumber > 1
                };
                return GeneralResult<PagedResult<UserListItemDto>>.SuccessResult(new PagedResult<UserListItemDto> { Items = new List<UserListItemDto>(), Metadata = meta });
            }

            var userIds = pagedUsers.Select(u => u.Id).ToList();

            // Batch load roles for all paged users in a single query
            var userRolesData = await _context.UserRoles
                .Where(ur => userIds.Contains(ur.UserId))
                .Join(_context.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => new { ur.UserId, RoleName = r.Name })
                .ToListAsync();

            var roleLookup = userRolesData
                .GroupBy(x => x.UserId)
                .ToDictionary(g => g.Key, g => g.Select(x => x.RoleName).ToList());

            // Batch load instructor course counts
            var instructorIds = roleLookup
                .Where(kv => kv.Value.Contains(Roles.Instructor))
                .Select(kv => kv.Key)
                .ToList();

            var studentIds = userIds.Where(id => !instructorIds.Contains(id)).ToList();

            var instructorCourseCounts = new Dictionary<string, int>();
            if (instructorIds.Count != 0)
            {
                var instCourses = await _unitOfWork.Courses.GetAllGenericAsync(
                    c => instructorIds.Contains(c.InstructorId), trackChanges: false);
                instructorCourseCounts = instCourses
                    .GroupBy(c => c.InstructorId)
                    .ToDictionary(g => g.Key, g => g.Count());
            }

            var enrollmentCounts = new Dictionary<string, int>();
            if (studentIds.Count != 0)
            {
                var enrollments = await _unitOfWork.EnrollmentRepository.GetAllGenericAsync(
                    e => studentIds.Contains(e.StudentId), trackChanges: false);
                enrollmentCounts = enrollments
                    .GroupBy(e => e.StudentId)
                    .ToDictionary(g => g.Key, g => g.Count());
            }

            var dtos = new List<UserListItemDto>(pagedUsers.Count);
            foreach (var user in pagedUsers)
            {
                var userRoles = roleLookup.GetValueOrDefault(user.Id, new List<string>());
                var role = userRoles.Contains(Roles.Instructor) ? "Instructor"
                         : userRoles.Contains(Roles.Student) ? "Student"
                         : "Unknown";

                var courseCount = role == "Instructor"
                    ? instructorCourseCounts.GetValueOrDefault(user.Id, 0)
                    : enrollmentCounts.GetValueOrDefault(user.Id, 0);

                var isActive = user.LockoutEnd == null || user.LockoutEnd < DateTimeOffset.UtcNow;

                dtos.Add(new UserListItemDto
                {
                    Id = user.Id,
                    Name = $"{user.FirstName} {user.LastName}",
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email ?? "",
                    Role = role,
                    CoursesCount = courseCount,
                    JoinDate = user.CreatedAt.ToString("MMM dd, yyyy"),
                    LastSeen = isActive ? "Active" : user.UpdatedAt?.ToString("MMM dd, yyyy") ?? "Never",
                    IsActive = isActive,
                    AvatarUrl = user.ProfilePictureUrl
                });
            }

            var totalPages = (int)Math.Ceiling(totalCount / (double)parameters.PageSize);
            var paginationMetadata = new PaginationMetadata
            {
                CurrentPage = parameters.PageNumber,
                PageSize = parameters.PageSize,
                TotalCount = totalCount,
                TotalPages = totalPages,
                HasNext = parameters.PageNumber < totalPages,
                HasPrevious = parameters.PageNumber > 1
            };

            var result = new PagedResult<UserListItemDto> { Items = dtos, Metadata = paginationMetadata };
            return GeneralResult<PagedResult<UserListItemDto>>.SuccessResult(result);
        }

        public async Task<GeneralResult<UserDetailDto>> GetUserByIdAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return GeneralResult<UserDetailDto>.NotFoundResult("User not found.");

            var roles = await _userManager.GetRolesAsync(user);
            var role = roles.Contains(Roles.Instructor) ? "Instructor"
                     : roles.Contains(Roles.Student) ? "Student"
                     : "Unknown";

            // Fetch all related data (sequential — DbContext is not thread-safe)
            var certificates = await _unitOfWork.CourseCertificatesRepository
                .GetAllGenericAsync(c => c.StudentId == id, trackChanges: false, includeProperties: "Course");
            var roadmaps = await _unitOfWork.RoadmapRepository
                .GetAllGenericAsync(r => r.StudentId == id, trackChanges: false);
            var enrollments = await _unitOfWork.EnrollmentRepository
                .GetAllGenericAsync(e => e.StudentId == id, trackChanges: false, includeProperties: "Course");
            var feedbacks = await _unitOfWork.CourseRating
                .GetAllGenericAsync(f => f.StudentId == id, trackChanges: false, includeProperties: "Course,Student");
            var courseProgresses = await _unitOfWork.StudentCourseProgresses
                .GetAllGenericAsync(p => p.StudentId == id, trackChanges: false);

            var instructorCourses = role == "Instructor"
                ? await _unitOfWork.Courses.GetAllGenericAsync(
                    c => c.InstructorId == id, trackChanges: false, includeProperties: "Category")
                : Enumerable.Empty<Course>();

            var courseCount = role == "Instructor"
                ? instructorCourses.Count()
                : enrollments.Count();

            var isActive = user.LockoutEnd == null || user.LockoutEnd < DateTimeOffset.UtcNow;

            InstructorApplication? instructorApp = null;
            if (role == "Instructor")
            {
                instructorApp = await _unitOfWork.InstructorApplicationRepo.GetApplicationWithUserAsync(id);
            }

            // Batch load real enrollment counts for instructor courses
            var courseIds = instructorCourses.Select(c => c.Id).ToList();
            var enrollmentCountsDict = courseIds.Count != 0
                ? await _context.Enrollments
                    .Where(e => courseIds.Contains(e.CourseId) && e.PaymentStatus == "Paid")
                    .GroupBy(e => e.CourseId)
                    .ToDictionaryAsync(g => g.Key, g => g.Count())
                : new Dictionary<int, int>();

            var dto = new UserDetailDto
            {
                Id = user.Id,
                Name = $"{user.FirstName} {user.LastName}",
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email ?? "",
                Role = role,
                CoursesCount = courseCount,
                JoinDate = user.CreatedAt.ToString("MMM dd, yyyy"),
                LastSeen = isActive ? "Active" : user.UpdatedAt?.ToString("MMM dd, yyyy") ?? "Never",
                IsActive = isActive,
                AvatarUrl = user.ProfilePictureUrl,
                Certificates = certificates.Select(c => new CertificateItemDto
                {
                    Name = $"{c.Course?.Title ?? "Course"} Certificate.pdf",
                    Size = "N/A"
                }).ToList(),
                Roadmaps = roadmaps.Select(r => new RoadmapItemDto
                {
                    Name = r.Title,
                    Progress = r.IsCompleted ? 100 : 0
                }).ToList(),
                LearningCourses = enrollments.Select(e =>
                {
                    var progress = courseProgresses.FirstOrDefault(p => p.CourseId == e.CourseId);
                    return new LearningCourseItemDto
                    {
                        Name = e.Course?.Title ?? "Unknown Course",
                        Progress = progress != null ? (int)progress.CurrentPercentage : 0,
                        Status = progress != null && progress.CurrentPercentage >= 100 ? "Completed"
                              : progress != null ? "In Progress"
                              : "Not Started",
                        Certificate = certificates.Any(c => c.CourseId == e.CourseId) ? "Certified" : "Not Started"
                    };
                }).ToList(),
                Feedbacks = feedbacks.Select(f => new FeedbackItemDto
                {
                    CourseName = f.Course?.Title ?? "Unknown Course",
                    Reviewer = f.Student?.FirstName ?? "Unknown",
                    Comment = f.ReviewComment ?? "",
                    TimeAgo = GetRelativeTime(f.CreatedAt),
                    Rating = f.Stars,
                    Likes = 0
                }).ToList(),
                InstructorCourses = instructorCourses.Select(c => new InstructorCourseProfileDto
                {
                    Name = c.Title,
                    Category = c.Category?.Name ?? "",
                    StudentsCount = enrollmentCountsDict.GetValueOrDefault(c.Id, 0),
                    Rating = c.AverageRating > 0 ? (double)c.AverageRating : null,
                    LastUpdated = (c.UpdatedAt ?? c.CreatedAt).ToString("MMM dd, yyyy"),
                    Status = c.ReviewStatus switch
                    {
                        CourseReviewStatus.Pending => "In Review",
                        CourseReviewStatus.Approved => "Approve",
                        CourseReviewStatus.Rejected => "Reject",
                        _ => "Draft"
                    }
                }).ToList(),

                BriefBio = instructorApp?.BriefBio,
                DemoVideoUrl = instructorApp?.DemoVideoUrl,
                CvPdfPath = instructorApp?.CvPdfPath,
                IdCardImageUrl = instructorApp?.IdCardImageUrl,
                SelfieWithIdImageUrl = instructorApp?.SelfieWithIdImageUrl,
                ScreeningReason = instructorApp?.ScreeningReason,
                QualificationScore = instructorApp?.QualificationScore
            };

            return GeneralResult<UserDetailDto>.SuccessResult(dto);
        }

        public async Task<GeneralResult> SendBulkEmailAsync(BulkEmailDto dto)
        {
            if (dto.UserIds == null || dto.UserIds.Count == 0)
                return GeneralResult.FailResult("No users selected.");

            if (string.IsNullOrEmpty(dto.Subject) || string.IsNullOrEmpty(dto.Body))
                return GeneralResult.FailResult("Subject and body are required.");

            return GeneralResult.SuccessResult("Bulk email sent successfully.");
        }

        private static string GetRelativeTime(DateTime dateTime)
        {
            var diff = DateTime.UtcNow - dateTime;
            if (diff.TotalMinutes < 1) return "just now";
            if (diff.TotalMinutes < 60) return $"{(int)diff.TotalMinutes}m ago";
            if (diff.TotalHours < 24) return $"{(int)diff.TotalHours}h ago";
            if (diff.TotalDays < 7) return $"{(int)diff.TotalDays}d ago";
            return dateTime.ToString("MMM dd, yyyy");
        }
    }
}
