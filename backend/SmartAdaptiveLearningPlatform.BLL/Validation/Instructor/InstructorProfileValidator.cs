using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class InstructorProfileValidator : AbstractValidator<InstructorProfileUpdateDto>
    {
        public InstructorProfileValidator()
        {
            RuleFor(x => x.Bio)
                .MaximumLength(1000).WithMessage("Bio cannot exceed 1000 characters.");

            RuleFor(x => x.YearsOfExperience)
                .GreaterThanOrEqualTo(0).WithMessage("Experience must be a positive number.");

            RuleFor(x => x.LinkedInUrl)
                .Must(uri => Uri.IsWellFormedUriString(uri, UriKind.Absolute))
                .When(x => !string.IsNullOrEmpty(x.LinkedInUrl))
                .WithMessage("Invalid LinkedIn URL format.");

            RuleFor(x => x.GithubUrl).Must(uri => Uri.IsWellFormedUriString(uri, UriKind.Absolute))
                .When(x => !string.IsNullOrEmpty(x.GithubUrl))
                .WithMessage("Invalid Github URL format.");
        }
    }
}
