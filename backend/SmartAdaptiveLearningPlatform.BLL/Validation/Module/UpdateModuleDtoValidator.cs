using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class UpdateModuleDtoValidator : AbstractValidator<UpdateModuleDto>
    {
        public UpdateModuleDtoValidator()
        {
            RuleFor(m => m.Title)
                .NotEmpty().WithMessage("Module title is required.")
                .MaximumLength(150).WithMessage("Module title cannot exceed 150 characters.");

            RuleFor(m => m.DisplayOrder)
                .GreaterThan(0).WithMessage("Display order must be greater than 0.");
        }
    }
}
