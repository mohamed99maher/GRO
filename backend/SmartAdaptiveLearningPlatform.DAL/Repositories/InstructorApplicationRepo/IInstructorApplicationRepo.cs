using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public interface IInstructorApplicationRepo : IGenericRepo<InstructorApplication>
    {
        Task<InstructorApplication?> GetApplicationWithUserAsync(string userId);
    }
}
