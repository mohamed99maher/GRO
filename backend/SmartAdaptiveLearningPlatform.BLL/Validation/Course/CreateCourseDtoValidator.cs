using FluentValidation;
using SmartAdaptiveLearningPlatform.DAL;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class CreateCourseDtoValidator : AbstractValidator<CreateCourseDto>
    {
        public CreateCourseDtoValidator()
        {
            RuleFor(c => c.Title)
                .NotEmpty().WithMessage("Course title is required.")
                .Length(3, 100).WithMessage("Title must be between 3 and 100 characters.");

            RuleFor(c => c.Price)
                .GreaterThanOrEqualTo(0).WithMessage("Price cannot be negative.");


            RuleFor(c => c.Description)
                //.NotEmpty().WithMessage("Course description is required.")
                .MinimumLength(20).WithMessage("Description must be at least 20 characters.")
                .MaximumLength(500).WithMessage("Description must not exceed 500 characters.");

            RuleFor(c => c.CategoryId)
                .GreaterThan(0).WithMessage("Valid Category ID is required.");

            RuleFor(c => c.Level)
                .IsEnumName(typeof(CourseLevel), caseSensitive: false)
                .WithMessage("Invalid course level. Available levels: AllLevels, Beginner, Intermediate, Advanced.");

            RuleFor(c => c.Language)
                .IsEnumName(typeof(CourseLanguage), caseSensitive: false)
                .WithMessage("Invalid course language. Available languages: Arabic, English, French, Spanish.");

            RuleFor(c => c.Tags)
                .Must(tags => tags == null || tags.All(t => !string.IsNullOrWhiteSpace(t)))
                .WithMessage("Tag names cannot be empty.")
                .When(c => c.Tags != null);

            RuleForEach(c => c.Prerequisites)
                //.NotEmpty().WithMessage("Prerequisite description cannot be empty.")
                .MaximumLength(500).WithMessage("Prerequisite must not exceed 500 characters.")
                .When(c => c.Prerequisites != null);

            RuleForEach(c => c.Outcomes)
                //.NotEmpty().WithMessage("Outcome description cannot be empty.")
                .MaximumLength(500).WithMessage("Outcome must not exceed 500 characters.")
                .When(c => c.Outcomes != null);
        }
    }
}
