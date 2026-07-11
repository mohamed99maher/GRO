using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SmartAdaptiveLearningPlatform.Common;
using SmartAdaptiveLearningPlatform.DAL;
using System.Text.Json;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class UserService : IUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileService _fileService;
        private readonly ICloudinaryService _cloudinaryService;

        public UserService(
            UserManager<ApplicationUser> userManager,
            IUnitOfWork unitOfWork,
            IFileService fileService,
            ICloudinaryService cloudinaryService)
        {
            _userManager = userManager;
            _unitOfWork = unitOfWork;
            _fileService = fileService;
            _cloudinaryService = cloudinaryService;
        }

        public async Task<GeneralResult<UserProfileDto>> GetProfileAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return GeneralResult<UserProfileDto>.NotFoundResult("User not found");

            var roles = await _userManager.GetRolesAsync(user);
            var isInstructor = roles.Contains(Roles.Instructor);
            var isStudent = roles.Contains(Roles.Student);

            if (isInstructor)
            {
                var instructorProfile = await _unitOfWork.InstructorProfileRepo
                    .GetByInstructorIdAsync(userId);

                var skills = string.IsNullOrEmpty(instructorProfile?.SkillsJson)
                    ? new List<string>()
                    : JsonSerializer.Deserialize<List<string>>(instructorProfile.SkillsJson) ?? new List<string>();

                var dto = new UserProfileDto(
                    user.FirstName,
                    user.LastName,
                    user.Email ?? "",
                    instructorProfile?.Bio,
                    instructorProfile?.CurrentJobTitle,
                    instructorProfile?.Specialization,
                    instructorProfile?.YearsOfExperience ?? 0,
                    skills,
                    instructorProfile?.LinkedInUrl,
                    instructorProfile?.GithubUrl,
                    user.ProfilePictureUrl,
                    user.EmailNotifications,
                    user.NewEnrollments,
                    user.NewReviews,
                    user.EarningsUpdates
                );

                return GeneralResult<UserProfileDto>.SuccessResult(dto);
            }

            if (isStudent)
            {
                var studentProfile = await _unitOfWork.StudentProfiles
                    .FirstOrDefaultAsync(sp => sp.StudentId == userId);

                var userInterests = (await _unitOfWork.UserInterestRepository
                    .GetAllGenericAsync(ui => ui.StudentId == userId))
                    .ToList();

                var interests = new List<InterestDto>();
                foreach (var ui in userInterests)
                {
                    var category = await _unitOfWork.Categories.GetByIdAsync(ui.CategoryId);
                    interests.Add(new InterestDto(
                        ui.CategoryId,
                        category?.Name ?? "",
                        ui.PreferredTopicsJson
                    ));
                }

                var dto = new UserProfileDto(
                    user.FirstName,
                    user.LastName,
                    user.Email ?? "",
                    user.Bio,
                    null, null, 0, new List<string>(), null, null,
                    user.ProfilePictureUrl,
                    user.EmailNotifications,
                    user.NewEnrollments,
                    user.NewReviews,
                    user.EarningsUpdates,
                    studentProfile?.AdaptiveLevel ?? "Beginner",
                    interests
                );

                return GeneralResult<UserProfileDto>.SuccessResult(dto);
            }

            var defaultDto = new UserProfileDto(
                user.FirstName,
                user.LastName,
                user.Email ?? "",
                user.Bio,
                null, null, 0, new List<string>(), null, null,
                user.ProfilePictureUrl,
                user.EmailNotifications,
                user.NewEnrollments,
                user.NewReviews,
                user.EarningsUpdates
            );

            return GeneralResult<UserProfileDto>.SuccessResult(defaultDto);
        }

        public async Task<GeneralResult> UpdateProfileAsync(string userId, UserProfileDto dto)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return GeneralResult.NotFoundResult("User not found");

            user.FirstName = dto.FirstName;
            user.LastName = dto.LastName;
            user.Bio = dto.Biography;
            user.ProfilePictureUrl = dto.ProfilePictureUrl;
            user.EmailNotifications = dto.EmailNotifications;
            user.NewEnrollments = dto.NewEnrollments;
            user.NewReviews = dto.NewReviews;
            user.EarningsUpdates = dto.EarningsUpdates;

            var roles = await _userManager.GetRolesAsync(user);
            var isInstructor = roles.Contains(Roles.Instructor);
            var isStudent = roles.Contains(Roles.Student);

            if (isInstructor)
            {
                var instructorProfile = await _unitOfWork.InstructorProfileRepo
                    .GetByInstructorIdAsync(userId);

                var skillsJson = JsonSerializer.Serialize(dto.Skills);

                if (instructorProfile == null)
                {
                    _unitOfWork.InstructorProfileRepo.Create(new InstructorProfile
                    {
                        InstructorId = userId,
                        Bio = dto.Biography,
                        CurrentJobTitle = dto.JobTitle,
                        Specialization = dto.Specialization,
                        YearsOfExperience = dto.YearsOfExperience,
                        SkillsJson = skillsJson,
                        LinkedInUrl = dto.LinkedIn,
                        GithubUrl = dto.Github,
                        CreatedAt = DateTime.UtcNow
                    });
                }
                else
                {
                    instructorProfile.Bio = dto.Biography;
                    instructorProfile.CurrentJobTitle = dto.JobTitle;
                    instructorProfile.Specialization = dto.Specialization;
                    instructorProfile.YearsOfExperience = dto.YearsOfExperience;
                    instructorProfile.SkillsJson = skillsJson;
                    instructorProfile.LinkedInUrl = dto.LinkedIn;
                    instructorProfile.GithubUrl = dto.Github;
                    instructorProfile.UpdatedAt = DateTime.UtcNow;
                }
            }

            if (isStudent && dto.Interests != null)
            {
                await _unitOfWork.UserInterestRepository
                    .ReplaceAllForStudentAsync(
                        userId,
                        dto.Interests.Select(i => (i.CategoryId, i.PreferredTopics)).ToList());
            }

            await _unitOfWork.SaveChangesAsync();

            return GeneralResult.SuccessResult("Profile updated successfully");
        }

        public async Task<GeneralResult<string>> UpdateProfilePictureAsync(string userId, IFormFile file)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return GeneralResult<string>.NotFoundResult("User not found");

            if (file == null || file.Length == 0)
                return GeneralResult<string>.FailResult("No file was uploaded.");

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var maxFileSize = 5 * 1024 * 1024;

            if (!string.IsNullOrEmpty(user.ProfilePictureUrl))
            {
                try
                {
                    var oldPublicId = await _cloudinaryService.GetPublicIdFromUrl(user.ProfilePictureUrl);
                    if (!string.IsNullOrEmpty(oldPublicId))
                        await _cloudinaryService.DeleteFileAsync(oldPublicId);
                }
                catch
                {
                }
            }

            string url;
            try
            {
                url = await _fileService.UploadFileAsync(file, "Profiles", allowedExtensions, maxFileSize);
            }
            catch (Exception ex)
            {
                return GeneralResult<string>.FailResult(ex.Message);
            }

            user.ProfilePictureUrl = url;
            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                return GeneralResult<string>.FailResult(
                    string.Join(", ", result.Errors.Select(x => x.Description)));
            }

            return GeneralResult<string>.SuccessResult(url, "Profile picture updated successfully");
        }

        public async Task<GeneralResult> ChangePasswordAsync(string userId, ChangePasswordDto dto)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return GeneralResult.NotFoundResult("User not found");

            var result = await _userManager.ChangePasswordAsync(
                user, dto.CurrentPassword, dto.NewPassword);

            return result.Succeeded
                ? GeneralResult.SuccessResult("Password changed successfully")
                : GeneralResult.FailResult(string.Join(", ",
                    result.Errors.Select(x => x.Description)));
        }
    }
}
