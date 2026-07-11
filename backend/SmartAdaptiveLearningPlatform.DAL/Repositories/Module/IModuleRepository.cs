using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public interface IModuleRepository : IGenericRepo<Module>
    {
        Task<IEnumerable<Module>?> GetModulesByCourseIdWithLecturesAsync(int courseId);
        Task<Module?> GetModuleWithLecturesAsync(int id);
    }
}
