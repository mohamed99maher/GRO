namespace SmartAdaptiveLearningPlatform.BLL
{
    public class ExamSubmissionDto
    {
        public Guid BatchId { get; set; }
        public int CategoryId { get; set; }
        public List<StudentAnswerDto> Answers { get; set; }
    }
}
