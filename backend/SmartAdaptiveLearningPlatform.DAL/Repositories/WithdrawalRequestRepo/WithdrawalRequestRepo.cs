using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public class WithdrawalRequestRepo : GenericRepo<WithdrawalRequest>, IWithdrawalRequestRepo
    {
        public WithdrawalRequestRepo(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<WithdrawalRequest>> GetAllWithInstructorAsync()
        {
            return await _context.WithdrawalRequests
                .Include(r => r.Instructor)
                .ToListAsync();
        }
    }
}
