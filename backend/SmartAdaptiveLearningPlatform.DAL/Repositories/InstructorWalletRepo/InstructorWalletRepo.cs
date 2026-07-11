using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public class InstructorWalletRepo : GenericRepo<InstructorWallet>, IInstructorWalletRepo
    {
        public InstructorWalletRepo(AppDbContext context) : base(context) { }

        public async Task<InstructorWallet?> GetByInstructorIdAsync(string instructorId)
        {
            return await _context.InstructorWallets
                .FirstOrDefaultAsync(w=>w.InstructorId == instructorId);
        }
    }
}

