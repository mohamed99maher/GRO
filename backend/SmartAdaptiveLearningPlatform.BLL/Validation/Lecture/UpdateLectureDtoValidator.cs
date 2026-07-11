using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class UpdateLectureDtoValidator : AbstractValidator<UpdateLectureDto>
    {
        public UpdateLectureDtoValidator()
        {
            RuleFor(l => l.Title)
                .NotEmpty().WithMessage("Lecture title is required.")
                .MaximumLength(150).WithMessage("Lecture title cannot exceed 150 characters.");

            RuleFor(l => l.VideoUrl)
                .NotEmpty().WithMessage("Video URL is required.")
                .MaximumLength(500).WithMessage("Video URL cannot exceed 500 characters.");

            RuleFor(l => l.DurationInMinutes)
                .GreaterThan(0).WithMessage("Duration must be at least 1 minute.");

            RuleFor(l => l.DisplayOrder)
                .GreaterThan(0).WithMessage("Display order must be greater than 0.");
        }
    }
}
