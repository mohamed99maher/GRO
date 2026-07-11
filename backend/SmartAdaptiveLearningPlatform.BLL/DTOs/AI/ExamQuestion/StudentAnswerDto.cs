namespace SmartAdaptiveLearningPlatform.BLL
{
    public class StudentAnswerDto
    {
        public int QuestionId { get; set; }
        public string SelectedAnswerText { get; set; } // The student sends the text they selected
    }
}
