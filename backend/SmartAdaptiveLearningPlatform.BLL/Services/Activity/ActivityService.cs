using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SmartAdaptiveLearningPlatform.Common;
using SmartAdaptiveLearningPlatform.DAL;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class ActivityService : IActivityService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUnitOfWork _unitOfWork;

        public ActivityService(UserManager<ApplicationUser> userManager, IUnitOfWork unitOfWork)
        {
            _userManager = userManager;
            _unitOfWork = unitOfWork;
        }

        public async Task<GeneralResult<PagedResult<ActivityDto>>> GetActivitiesAsync(string? type = null, int pageNumber = 1, int pageSize = 10)
        {
            var logs = await _unitOfWork.RoadmapActivityLogRepository.GetAllGenericAsync(
                trackChanges: false);

            var activities = new List<ActivityDto>();

            foreach (var log in logs.OrderByDescending(l => l.Timestamp).Take(pageSize * pageNumber))
            {
                var user = await _userManager.FindByIdAsync(log.StudentId);
                if (user == null) continue;

                var initials = $"{user.FirstName.First()}{user.LastName.First()}";
                var name = $"{user.FirstName} {user.LastName}";

                activities.Add(new ActivityDto
                {
                    Id = log.Id,
                    Type = "student",
                    Initials = initials,
                    Text = $"{name} {log.ActionTaken} phase {log.PhaseNumber}",
                    BoldText = null,
                    Role = null,
                    Time = GetRelativeTime(log.Timestamp),
                    CreatedAt = log.Timestamp
                });
            }

            var filtered = string.IsNullOrEmpty(type)
                ? activities
                : activities.Where(a => a.Type == type).ToList();

            var paged = filtered.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();
            var totalCount = filtered.Count;
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            var metadata = new PaginationMetadata
            {
                CurrentPage = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = totalPages,
                HasNext = pageNumber < totalPages,
                HasPrevious = pageNumber > 1
            };

            var result = new PagedResult<ActivityDto> { Items = paged, Metadata = metadata };
            return GeneralResult<PagedResult<ActivityDto>>.SuccessResult(result);
        }

        private static string GetRelativeTime(DateTime dateTime)
        {
            var diff = DateTime.UtcNow - dateTime;
            if (diff.TotalMinutes < 1) return "just now";
            if (diff.TotalMinutes < 60) return $"{(int)diff.TotalMinutes} min ago";
            if (diff.TotalHours < 24) return $"{(int)diff.TotalHours} hr ago";
            if (diff.TotalDays < 7) return $"{(int)diff.TotalDays} day ago";
            return dateTime.ToString("MMM dd, yyyy");
        }
    }
}
