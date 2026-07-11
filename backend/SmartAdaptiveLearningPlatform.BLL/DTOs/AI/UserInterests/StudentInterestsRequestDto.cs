namespace SmartAdaptiveLearningPlatform.BLL
{
    public class StudentInterestsRequestDto
    {
        public int CategoryIds { get; set; } 
        public List<string> PreferredTopics { get; set; } = new();
    }
}
