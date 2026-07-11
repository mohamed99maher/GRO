namespace SmartAdaptiveLearningPlatform.BLL
{ 
    public class UserInterestsDto
    {
        public string FieldOfStudy { get; set; } = string.Empty; 
        public List<string> PreferredTopics { get; set; } = new(); 
    }
}
