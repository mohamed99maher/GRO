using SmartAdaptiveLearningPlatform.Common;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public interface IAdminUserService
    {
        Task<GeneralResult<PagedResult<UserListItemDto>>> GetUsersAsync(UserFilterParams parameters);
        Task<GeneralResult<UserDetailDto>> GetUserByIdAsync(string id);
        Task<GeneralResult> SendBulkEmailAsync(BulkEmailDto dto);
    }
}
