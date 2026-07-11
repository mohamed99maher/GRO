using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public interface IInstructorProfileRepo : IGenericRepo<InstructorProfile>
    {
        Task<InstructorProfile?> GetByInstructorIdAsync(string instructorId);
    }
}
