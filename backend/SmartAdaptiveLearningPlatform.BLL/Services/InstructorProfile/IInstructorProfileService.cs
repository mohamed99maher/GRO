using SmartAdaptiveLearningPlatform.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public interface IInstructorProfileService
    {
        Task<GeneralResult<InstructorProfileReadDto>> GetProfileAsync(string instructorId);
        Task<GeneralResult<InstructorProfileReadDto>> CreateProfileAsync(InstructorProfileCreateDto dto);
        Task<GeneralResult<InstructorProfileReadDto>> UpdateProfileAsync(string instructorId, InstructorProfileUpdateDto dto);
        Task<GeneralResult> DeleteProfileAsync(int id);

    }
}