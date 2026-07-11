using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class CreateModuleDtoValidator : AbstractValidator<CreateModuleDto>
    {
        public CreateModuleDtoValidator()
        {
            RuleFor(m => m.Title)
                .NotEmpty().WithMessage("Module title is required.")
                .MaximumLength(150).WithMessage("Module title cannot exceed 150 characters.");

            RuleFor(m => m.CourseId)
                .GreaterThan(0).WithMessage("Valid Course ID is required.");

            RuleFor(m => m.DisplayOrder)
                .GreaterThan(0).WithMessage("Display order must be greater than 0.");
        }
    }
}
