namespace SmartAdaptiveLearningPlatform.DAL
{
    public interface IUserInterestRepository : IGenericRepo<UserInterest>
    {
        Task<UserInterest?> GetUserInterestByStudetIdAndCategoryId(string studetId, int categoryId);
        Task<int> CountUserInterestsAsync(string studentId);
        Task ReplaceAllForStudentAsync(string userId, List<(int CategoryId, string PreferredTopics)> interests);
    }
}