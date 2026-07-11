using FluentValidation;
using SmartAdaptiveLearningPlatform.Common;
using SmartAdaptiveLearningPlatform.DAL;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class InstructorProfileService : IInstructorProfileService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<InstructorProfileUpdateDto> _updateValidator;
        public InstructorProfileService
            (IUnitOfWork unitOfWork,
            IValidator<InstructorProfileUpdateDto> updateValidator)
        {
            _unitOfWork = unitOfWork;
            _updateValidator = updateValidator;
        }

        public async Task<GeneralResult<InstructorProfileReadDto>> GetProfileAsync(string instructorId)
        {
            var profile = await _unitOfWork.InstructorProfileRepo.GetByInstructorIdAsync(instructorId);
            if (profile == null) return GeneralResult<InstructorProfileReadDto>.FailResult("Profile not found");

            var dto = new InstructorProfileReadDto
            {
                Id = profile.Id,
                InstructorId = profile.InstructorId,
                YearsOfExperience = profile.YearsOfExperience,
                SkillsJson = profile.SkillsJson,
                LinkedInUrl = profile.LinkedInUrl,
                GithubUrl = profile.GithubUrl,
                CurrentJobTitle = profile.CurrentJobTitle,
                Bio = profile.Bio,
                CreatedAt = profile.CreatedAt,
                UpdatedAt = profile.UpdatedAt,
            };
            return GeneralResult<InstructorProfileReadDto>.SuccessResult(dto, "Success");
        }

        public async Task<GeneralResult<InstructorProfileReadDto>> CreateProfileAsync(InstructorProfileCreateDto dto)
        {
            var profile = new InstructorProfile { InstructorId = dto.InstructorId, Bio = dto.Bio, CreatedAt = DateTime.UtcNow };
            _unitOfWork.InstructorProfileRepo.Create(profile);
            await _unitOfWork.SaveChangesAsync();
            var readDto = new InstructorProfileReadDto
            {
                Id = profile.Id,
                InstructorId = profile.InstructorId,
                Bio = profile.Bio,
            };

            return GeneralResult<InstructorProfileReadDto>.SuccessResult(readDto, "Created successfully");
        }

        public async Task<GeneralResult<InstructorProfileReadDto>> UpdateProfileAsync(string instructorId, InstructorProfileUpdateDto dto)
        {
            var validationResult = await _updateValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return GeneralResult<InstructorProfileReadDto>.FailResult(validationResult.Errors.First().ErrorMessage);
            }

            var profile = await _unitOfWork.InstructorProfileRepo.GetByInstructorIdAsync(instructorId);
            if (profile == null) return GeneralResult<InstructorProfileReadDto>.FailResult("Not found");

            profile.Bio = dto.Bio;
            profile.SkillsJson = dto.SkillsJson;
            profile.YearsOfExperience = dto.YearsOfExperience;
            profile.LinkedInUrl = dto.LinkedInUrl;
            profile.GithubUrl = dto.GithubUrl;
            profile.CurrentJobTitle = dto.CurrentJobTitle;
            
            profile.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.InstructorProfileRepo.Update(profile);
            await _unitOfWork.SaveChangesAsync();

            var readDto = new InstructorProfileReadDto
            {
                Id = profile.Id,
                InstructorId = profile.InstructorId,
                YearsOfExperience = profile.YearsOfExperience,
                SkillsJson = profile.SkillsJson,
                LinkedInUrl = profile.LinkedInUrl,
                GithubUrl = profile.GithubUrl,
                CurrentJobTitle = profile.CurrentJobTitle,
                Bio = profile.Bio,
                CreatedAt = profile.CreatedAt,
                UpdatedAt = profile.UpdatedAt,
            };
            return GeneralResult<InstructorProfileReadDto>.SuccessResult(readDto, "Updated successfully");
        } 

        public async Task<GeneralResult> DeleteProfileAsync(int id)
        {
            var profile = await _unitOfWork.InstructorProfileRepo.GetByIdAsync(id);
            if (profile == null) return GeneralResult.FailResult("Not found");
            _unitOfWork.InstructorProfileRepo.Delete(profile);
            await _unitOfWork.SaveChangesAsync();
            return GeneralResult.SuccessResult("Deleted Successfully");
        }


    }
}
