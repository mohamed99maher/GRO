using SmartAdaptiveLearningPlatform.Common;
using SmartAdaptiveLearningPlatform.DAL;
using System.Text.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class ModuleService : IModuleService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileService _fileService;

        public ModuleService(IUnitOfWork unitOfWork, IFileService fileService)
        {
            _unitOfWork = unitOfWork;
            _fileService = fileService;
        }

        public async Task<GeneralResult<ModuleResultDto>> CreateModuleAsync(CreateModuleDto dto)
        {
            var courseExists = await _unitOfWork.Courses.GetByIdAsync(dto.CourseId);
            if (courseExists == null)
                return GeneralResult<ModuleResultDto>.FailResult("Course not found.");

            var module = new Module
            {
                Title = dto.Title,
                CourseId = dto.CourseId,
                DisplayOrder = dto.DisplayOrder
            };

            _unitOfWork.Modules.Create(module);
            var result = await _unitOfWork.SaveChangesAsync();

            if (result <= 0)
                return GeneralResult<ModuleResultDto>.FailResult("Failed to create module.");

            var moduleResultDto = new ModuleResultDto
            {
                Id = module.Id,
                Title = module.Title,
                CourseId = module.CourseId,
                DisplayOrder = dto.DisplayOrder
            };

            return GeneralResult<ModuleResultDto>.SuccessResult(moduleResultDto, "Module created successfully.");
        }

        public async Task<GeneralResult<bool>> UpdateModuleAsync(int moduleId, UpdateModuleDto dto)
        {
            var module = await _unitOfWork.Modules.GetByIdAsync(moduleId);
            if (module == null)
                return GeneralResult<bool>.FailResult("Module not found.");

            module.Title = dto.Title;
            module.DisplayOrder = dto.DisplayOrder;

            _unitOfWork.Modules.Update(module);
            var result = await _unitOfWork.SaveChangesAsync();

            if (result > 0)
                return GeneralResult<bool>.SuccessResult(true, "Module updated successfully.");

            return GeneralResult<bool>.FailResult("No changes were saved.");
        }

        public async Task<GeneralResult<bool>> DeleteModuleAsync(int moduleId)
        {
            var module = await _unitOfWork.Modules.GetModuleWithLecturesAsync(moduleId);
            if (module == null)
                return GeneralResult<bool>.FailResult("Module not found.");

            foreach (var lecture in module.Lectures)
            {
                if (!string.IsNullOrEmpty(lecture.VideoUrl))
                {
                    _fileService.DeleteFile(lecture.VideoUrl);
                }
            }

            _unitOfWork.Modules.Delete(module);
            var result = await _unitOfWork.SaveChangesAsync();

            if (result > 0)
                return GeneralResult<bool>.SuccessResult(true, "Module and all its lectures were deleted successfully.");

            return GeneralResult<bool>.FailResult("Failed to delete module.");
        }

        public async Task<GeneralResult<ModuleResultDto>> GetModuleByIdAsync(int moduleId)
        {
            var module = await _unitOfWork.Modules.GetModuleWithLecturesAsync(moduleId);
            if (module == null)
                return GeneralResult<ModuleResultDto>.FailResult("Module not found.");

            var resultDto = new ModuleResultDto
            {
                Id = module.Id,
                Title = module.Title,
                DisplayOrder = module.DisplayOrder,
                Lectures = module.Lectures.Select(l => MapToLectureResultDto(l)).ToList()
            };

            return GeneralResult<ModuleResultDto>.SuccessResult(resultDto);
        }

        public async Task<GeneralResult<IEnumerable<ModuleResultDto>>> GetModulesByCourseIdAsync(int courseId)
        {
            var modules = await _unitOfWork.Modules.GetModulesByCourseIdWithLecturesAsync(courseId);

            if (modules == null)
            {
                return GeneralResult<IEnumerable<ModuleResultDto>>.SuccessResult(new List<ModuleResultDto>(), "No modules found for this course.");

            }
                var resultDto = modules.Select(m => new ModuleResultDto
            {
                Id = m.Id,
                Title = m.Title,
                DisplayOrder = m.DisplayOrder,
                Lectures = m.Lectures.Select(l => MapToLectureResultDto(l)).ToList()
            }).OrderBy(m => m.DisplayOrder);

            return GeneralResult<IEnumerable<ModuleResultDto>>.SuccessResult(resultDto);
        }
        private static LectureResultDto MapToLectureResultDto(Lecture l)
        {
            List<string> summaryPoints = new();
            if (!string.IsNullOrWhiteSpace(l.SummaryPointsJson) && l.SummaryPointsJson != "[]")
            {
                try { summaryPoints = JsonSerializer.Deserialize<List<string>>(l.SummaryPointsJson) ?? new(); }
                catch { summaryPoints = new(); }
            }

            MindMapNodeDto? mindMap = null;
            if (!string.IsNullOrWhiteSpace(l.MindMapJson) && l.MindMapJson != "{}")
            {
                try { mindMap = JsonSerializer.Deserialize<MindMapNodeDto>(l.MindMapJson); }
                catch { mindMap = null; }
            }

            return new LectureResultDto
            {
                Id = l.Id,
                ModuleId = l.ModuleId,
                Title = l.Title,
                VideoUrl = l.VideoUrl,
                DurationInMinutes = l.DurationInMinutes,
                DisplayOrder = l.DisplayOrder,
                FullTranscript = l.FullTranscript,
                SummaryPoints = summaryPoints,
                MindMap = mindMap
            };
        }
    }
}