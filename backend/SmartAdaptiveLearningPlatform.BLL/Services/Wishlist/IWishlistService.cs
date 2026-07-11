using SmartAdaptiveLearningPlatform.Common;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public interface IWishlistService
    {
        Task<GeneralResult<List<WishlistItemResponseDto>>> GetWishlistAsync(string studentId);
        Task<GeneralResult> AddToWishlistAsync(string studentId, int courseId);
        Task<GeneralResult> RemoveFromWishlistAsync(string studentId, int courseId);
    }
}
