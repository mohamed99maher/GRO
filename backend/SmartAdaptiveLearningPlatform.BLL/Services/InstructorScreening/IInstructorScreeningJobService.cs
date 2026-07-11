using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public interface IInstructorScreeningJobService
    {
        Task ExecuteAsync(
            int applicationId,
            string email,
            string bio,
            string cvPath);
    }
}
