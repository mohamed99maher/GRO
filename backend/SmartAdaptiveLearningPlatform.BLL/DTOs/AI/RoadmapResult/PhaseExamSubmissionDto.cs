namespace SmartAdaptiveLearningPlatform.BLL
{
    public class PhaseExamSubmissionDto
    {
        public Guid BatchId { get; set; }
        public int RoadmapId { get; set; }
        public int PhaseNumber { get; set; }
        public List<StudentAnswerDto> Answers { get; set; } = new();
    }
}
