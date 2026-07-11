using FluentValidation;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class UpdateCourseDtoValidator : AbstractValidator<UpdateCourseDto>
    {
        public UpdateCourseDtoValidator()
        {
            RuleFor(c => c.Title)
                .NotEmpty().WithMessage("Course title is required.")
                .Length(3, 100).WithMessage("Title must be between 3 and 100 characters.");

            RuleFor(c => c.Price)
                .GreaterThanOrEqualTo(0).WithMessage("Price must be a positive number or zero.");

            RuleFor(c => c.Description)
                .NotEmpty().WithMessage("Course description is required.")
                .MinimumLength(20).WithMessage("Description must be at least 20 characters.")
                .MaximumLength(500).WithMessage("Description must not exceed 500 characters.");

            RuleFor(c => c.CategoryId)
                .GreaterThan(0).WithMessage("Valid Category ID is required.");

            var allowedLevels = new[] { "AllLevels", "Beginner", "Intermediate", "Advanced" };
            RuleFor(c => c.Level)
                .NotEmpty().WithMessage("Course level is required.")
                .Must(level => allowedLevels.Contains(level))
                .WithMessage($"Invalid course level. Available levels: {string.Join(", ", allowedLevels)}");

            RuleFor(c => c.Language)
                .NotEmpty().WithMessage("Language is required.")
                .MaximumLength(50).WithMessage("Language text is too long.");

            RuleFor(c => c.Tags)
                .Must(tags => tags == null || tags.All(t => !string.IsNullOrWhiteSpace(t)))
                .WithMessage("Tag names cannot be empty.")
                .When(c => c.Tags != null);

            RuleForEach(c => c.Prerequisites)
                .NotEmpty().WithMessage("Prerequisite description cannot be empty.")
                .MaximumLength(500).WithMessage("Prerequisite must not exceed 500 characters.")
                .When(c => c.Prerequisites != null);

            RuleForEach(c => c.Outcomes)
                .NotEmpty().WithMessage("Outcome description cannot be empty.")
                .MaximumLength(500).WithMessage("Outcome must not exceed 500 characters.")
                .When(c => c.Outcomes != null);
        }
    }
}
