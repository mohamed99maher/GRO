using FluentValidation;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class InstructorApplyValidator : AbstractValidator<InstructorApplyDto>
    {
        public InstructorApplyValidator()
        {
            RuleFor(dto => dto.Bio)
                .NotEmpty().WithMessage("Brief Bio is required.")
                .MinimumLength(20).WithMessage("Bio must be at least 20 characters long.")
                .MaximumLength(1000).WithMessage("Bio cannot exceed 1000 characters.");

            RuleFor(dto => dto.Cv)
                .NotNull().WithMessage("CV file is mandatory.")
                .Must(file => BeValidSize(file, 10)).WithMessage("CV file size must be less than 10MB.")
                .Must(file => BeValidExtension(file, new[] {".pdf"})).WithMessage("Only PDF files are allowed for CV.");

            RuleFor(dto => dto.DemoVideo)
                .NotNull().WithMessage("Demo Video is mandatory.")
                .Must(file => BeValidSize(file, 100)).WithMessage("Video size must be less than 100MB")
                .Must(file => BeValidExtension(file, new[] { ".mp4", ".mov" })).WithMessage("Only MP4, MOV files are allowed.");

            RuleFor(dto => dto.IdCardImage)
                .NotNull().WithMessage("ID Card image is mandatory.")
                .Must(file => BeValidSize(file, 10)).WithMessage("Image size must be less than 10MB.")
                .Must(file => BeValidExtension(file, new[] { ".jpg", ".png" })).WithMessage("Only JPG or PNG files are allowed.");

            RuleFor(dto => dto.SelfieWithIdImage)
                .NotNull().WithMessage("Selfie with ID is mandatory.")
                .Must(file => BeValidSize(file, 10)).WithMessage("Image size must be less than 10MB.")
                .Must(file => BeValidExtension(file, new[] { ".jpg", ".png" })).WithMessage("Only JPG or PNG files are allowed.");
        }

        private bool BeValidSize(IFormFile? file, int maxSizeInMb)
        {
            if (file == null) return false;
            return file.Length <= maxSizeInMb * 1024 * 1024; 
        }

        private bool BeValidExtension(IFormFile? file, string[] allowedExtensions)
        {
            if (file == null) return false;
            var extension = Path.GetExtension(file.FileName).ToLower();
            return Array.Exists(allowedExtensions, e => e == extension);
        }
    }
}
