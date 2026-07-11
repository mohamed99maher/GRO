using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public class EnrollmentRepo : GenericRepo<Enrollment>, IEnrollmentRepo
    {
        public EnrollmentRepo(AppDbContext context) : base(context)
        {
        }

        public async Task<Enrollment?> GetByTransactionIdAsync(string transactionId)
        {
            return await _context.Enrollments
                .FirstOrDefaultAsync(e => e.TransactionId == transactionId);
        }
        public async Task<List<int>> GetPaidCourseIdsByStudentAsync(string studentId)
        {
            return await _context.Enrollments
                .Where(e => e.StudentId == studentId && e.PaymentStatus == "Paid")
                .Select(e => e.CourseId)
                .ToListAsync();
        }

        public async Task<List<Enrollment>> GetAllByTransactionIdAsync(string transactionId)
        {
            return await _context.Enrollments
                .Where(e => e.TransactionId == transactionId)
                .ToListAsync();
        }
        public async Task<Enrollment?> GetEnrollmentByStudentAndCourseAsync(string studentId, int courseId)
        {
            return await _context.Enrollments
                .FirstOrDefaultAsync(e => e.StudentId == studentId && e.CourseId == courseId && e.PaymentStatus == "Paid");
        }
      /*  public async Task<IEnumerable<Enrollment>> GetEnrollmentsByTransactionIdAsync(string transactionId)
        {
            return await _context.Enrollments
                .AsNoTracking()
                .Where(e => e.TransactionId == transactionId)
                .ToListAsync();
        }*/
    }
}
