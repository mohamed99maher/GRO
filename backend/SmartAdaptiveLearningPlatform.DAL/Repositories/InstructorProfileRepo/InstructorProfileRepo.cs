using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public class InstructorProfileRepo : GenericRepo<InstructorProfile>, IInstructorProfileRepo
    {
        public InstructorProfileRepo(AppDbContext context) : base(context) { }

        public async Task<InstructorProfile?> GetByInstructorIdAsync(string instructorId)
        {
            return await _context.InstructorProfiles
                .FirstOrDefaultAsync(p=>p.InstructorId == instructorId);
        }
    }
}
