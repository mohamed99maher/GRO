using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class CreateDraftCourseDtoValidator : AbstractValidator<CreateDraftCourseDto>
    {
        public CreateDraftCourseDtoValidator()
        {
            RuleFor(c => c.Title)
                .NotEmpty().WithMessage("Course title is required.")
                .Length(3, 100).WithMessage("Title must be between 3 and 100 characters.");
        }
    }
}
