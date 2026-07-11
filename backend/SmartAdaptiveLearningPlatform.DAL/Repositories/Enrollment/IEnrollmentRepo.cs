using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public interface IEnrollmentRepo : IGenericRepo<Enrollment>
    {
        Task<Enrollment?> GetByTransactionIdAsync(string transactionId);
        Task<Enrollment?> GetEnrollmentByStudentAndCourseAsync(string studentId, int courseId);
        Task<List<int>> GetPaidCourseIdsByStudentAsync(string studentId);
      //  Task<IEnumerable<Enrollment>> GetEnrollmentsByTransactionIdAsync(string transactionId);
        Task<List<Enrollment>> GetAllByTransactionIdAsync(string transactionId);
    }
}
