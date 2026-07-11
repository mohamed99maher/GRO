using FluentValidation;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class UserInterestsValidator : AbstractValidator<UserInterestsDto>
    {
        public UserInterestsValidator()
        {
            RuleFor(x => x.FieldOfStudy)
                .NotEmpty()
                .WithMessage("Field of study is required.")
                .MaximumLength(100)
                .WithMessage("Field of study must not exceed 100 characters.");

            RuleFor(x => x.PreferredTopics)
                .NotEmpty()
                .WithMessage("Please select at least one preferred topic to learn.")
                .Must(topics => topics != null && topics.Count > 0)
                .WithMessage("Preferred topics list cannot be empty.");
        }
    }
}
