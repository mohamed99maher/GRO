using FluentValidation;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class ExamSubmissionValidator : AbstractValidator<ExamSubmissionDto>
    {
        //public ExamSubmissionValidator()
        //{
        //    RuleFor(x => x.RoadmapId)
        //        .GreaterThan(0)
        //        .WithMessage("Invalid Roadmap Identifier (RoadmapId).");

        //    RuleFor(x => x.Answers)
        //        .NotEmpty()
        //        .WithMessage("Diagnostic exam answers cannot be empty.")
        //        .Must(answers => answers != null && answers.Count >= 3)
        //        .WithMessage("You must submit answers for all questions (Minimum 3 questions required).");
        //}
    }
}
