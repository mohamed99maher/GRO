using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public interface IInstructorPaymentMethodRepo : IGenericRepo<InstructorPaymentMethod>
    {
        Task<List<InstructorPaymentMethod>> GetByInstructorIdAsync(string instructorId);
        Task<InstructorPaymentMethod?> GetByIdAsync(int id, string instructorId);

    }
}
