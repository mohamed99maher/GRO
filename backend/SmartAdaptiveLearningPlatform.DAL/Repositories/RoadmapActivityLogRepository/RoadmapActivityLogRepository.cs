namespace SmartAdaptiveLearningPlatform.DAL
{
    public class RoadmapActivityLogRepository : GenericRepo<RoadmapActivityLog>, IRoadmapActivityLogRepository
    {
        public RoadmapActivityLogRepository(AppDbContext context) : base(context)
        {
        }
    }
}
