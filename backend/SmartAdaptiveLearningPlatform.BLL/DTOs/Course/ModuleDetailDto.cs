namespace SmartAdaptiveLearningPlatform.BLL
{
    public class ModuleDetailDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }
        public List<LectureDetailDto> Lectures { get; set; } = new();
    }
}
