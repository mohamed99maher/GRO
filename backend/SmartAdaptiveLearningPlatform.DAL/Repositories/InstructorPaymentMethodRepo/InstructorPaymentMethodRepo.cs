using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public class InstructorPaymentMethodRepo : GenericRepo<InstructorPaymentMethod>, IInstructorPaymentMethodRepo
    {
        public InstructorPaymentMethodRepo(AppDbContext context)
            : base(context)
        {
        }

        public async Task<List<InstructorPaymentMethod>> GetByInstructorIdAsync(string instructorId)
        {
            return await _context.InstructorPaymentMethods
                .Where(x => x.InstructorId == instructorId)
                .OrderByDescending(x => x.IsDefault)
                .ThenByDescending(x => x.CreatedAt)
                .ToListAsync();
        }

        public async Task<InstructorPaymentMethod?> GetByIdAsync(int id, string instructorId)
        {
            return await _context.InstructorPaymentMethods
                .FirstOrDefaultAsync(x =>
                    x.Id == id &&
                    x.InstructorId == instructorId);
        }
    }
}
