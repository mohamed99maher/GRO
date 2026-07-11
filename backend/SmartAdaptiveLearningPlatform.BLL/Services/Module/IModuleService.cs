using SmartAdaptiveLearningPlatform.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public interface IModuleService
    {
        Task<GeneralResult<ModuleResultDto>> CreateModuleAsync(CreateModuleDto dto);
        Task<GeneralResult<bool>> UpdateModuleAsync(int moduleId, UpdateModuleDto dto);
        Task<GeneralResult<bool>> DeleteModuleAsync(int moduleId);
        Task<GeneralResult<ModuleResultDto>> GetModuleByIdAsync(int moduleId);
        Task<GeneralResult<IEnumerable<ModuleResultDto>>> GetModulesByCourseIdAsync(int courseId);
    }
}
