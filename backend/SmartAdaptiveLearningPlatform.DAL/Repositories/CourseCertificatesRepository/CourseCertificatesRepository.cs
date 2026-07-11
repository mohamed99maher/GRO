using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public class CourseCertificatesRepository : GenericRepo<CourseCertificate>, ICourseCertificatesRepository
    
    {
        public CourseCertificatesRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<CourseCertificate?> GetCertificateWithDetailsAsync(Expression<Func<CourseCertificate, bool>> filter, string? includeProperties = null)
        {
            IQueryable<CourseCertificate> query = _context.CourseCertificates;
            query = query.Where(filter);
            if (!string.IsNullOrEmpty(includeProperties))
            {
                foreach (var includeProp in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProp);
                }
            }

            return await query.FirstOrDefaultAsync();
        }
        public async Task<CourseCertificate?> GetCertificateWithDetailsAsyncTwo(string studentId , int courseId)
        {
             return await _context.CourseCertificates
                 .Include(c => c.Student)
                 //.Include(c => c.Course.Instructor)
                 .Include(c => c.Course)
                  .FirstOrDefaultAsync(c => c.CourseId == courseId &&
                   c.StudentId == studentId);
          
        }
        public async Task<CourseCertificate?> GetCertificateToDownloadAsyncTwo(string code)
        {
            return await _context.CourseCertificates
                .Include(c => c.Student)
                //.Include(c => c.Course.Instructor)
                .Include(c => c.Course)
                 .FirstOrDefaultAsync(c => c.CertificateCode == code);

        }
        
        public async Task AddCertificateAsync(CourseCertificate certificate)
        {
            await _context.CourseCertificates.AddAsync(certificate);
        }
    }
}
