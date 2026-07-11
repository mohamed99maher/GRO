using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public class ModuleRepository : GenericRepo<Module> , IModuleRepository
    {
        public ModuleRepository(AppDbContext context):base(context)
        {
        
        }

        public async Task<Module?> GetModuleWithLecturesAsync(int id)
        {
            return await _context.Set<Module>().Include(m => m.Lectures).FirstOrDefaultAsync(m => m.Id == id);
        }
        public async Task<IEnumerable<Module>?> GetModulesByCourseIdWithLecturesAsync(int courseId)
        {
            return await _context.Set<Module>().Include(m => m.Lectures).Where(m => m.CourseId == courseId).ToListAsync();
        }
    }
}
