using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public class InstructorApplicationRepo : GenericRepo<InstructorApplication>, IInstructorApplicationRepo
    {
        public InstructorApplicationRepo(AppDbContext context) : base(context) { }

        public async Task<InstructorApplication?> GetApplicationWithUserAsync(string userId)
        {
            return await _context.InstructorApplications
                .Include(i => i.User)
                .FirstOrDefaultAsync(i=>i.UserId == userId);
        }
    }
    }