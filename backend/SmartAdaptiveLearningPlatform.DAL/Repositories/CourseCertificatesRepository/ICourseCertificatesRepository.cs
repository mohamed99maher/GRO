using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public interface ICourseCertificatesRepository : IGenericRepo<CourseCertificate>
    {
        Task<CourseCertificate?> GetCertificateWithDetailsAsync(Expression<Func<CourseCertificate, bool>> filter, string? includeProperties = null);
        Task<CourseCertificate?> GetCertificateWithDetailsAsyncTwo(string studentId, int courseId);
        Task<CourseCertificate?> GetCertificateToDownloadAsyncTwo(string code);

        Task AddCertificateAsync(CourseCertificate certificate);
    }
}
