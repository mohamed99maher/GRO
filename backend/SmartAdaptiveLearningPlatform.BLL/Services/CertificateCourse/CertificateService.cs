
using Org.BouncyCastle.Tls;
using SmartAdaptiveLearningPlatform.Common;
using SmartAdaptiveLearningPlatform.DAL;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class CertificateService : ICertificateService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPerformanceService _performanceService;

        public CertificateService(IUnitOfWork unitOfWork ,IPerformanceService performanceService )
        {
            _unitOfWork = unitOfWork;
            _performanceService= performanceService;
        }
        public async Task<GeneralResult<CertificateResponseDto>> GenerateCertificateAsync(string studentId, int courseId)
        {
            var courseExists = await _unitOfWork.Courses.AnyAsync(c => c.Id == courseId);
            if (!courseExists)
            {
                return GeneralResult<CertificateResponseDto>.FailResult("This course is not available!");
            }
            var enrollment = await _unitOfWork.EnrollmentRepository.GetEnrollmentByStudentAndCourseAsync(studentId, courseId);
            if (enrollment == null)
            {
                return GeneralResult<CertificateResponseDto>.FailResult("You have to enroll to this course first!");
            }
        /*    bool isPassed = await _performanceService.IsPassedFinalExamAsync(studentId, courseId);
            if (!isPassed)
              {
                  return GeneralResult<CertificateResponseDto>.FailResult("You have to finish all the content and pass the final test!");
              }*/
            var existingCertificate = await _unitOfWork.CourseCertificatesRepository
                .GetCertificateWithDetailsAsyncTwo(studentId, courseId);
            if (existingCertificate != null)
            {
                var existingDto = new CertificateResponseDto
                {
                    CertificateId = existingCertificate.Id,
                    CertificateCode = existingCertificate.CertificateCode,
                    Date = existingCertificate.IssuedAt,
                    DownloadUrl = existingCertificate.CertificateUrl,
                    FullName = existingCertificate.Student.FirstName + " " + existingCertificate.Student.LastName,
                    CourseName = existingCertificate.Course.Title,
                };
                return GeneralResult<CertificateResponseDto>.SuccessResult(existingDto, "Your current certificate has been retrieved successfully..");
            }
            string uniqueCode = $"ITI-CERT-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
            string downloadUrl = $"/api/enrollments/download/{uniqueCode}";
            var newCertificate = new CourseCertificate
            {
                StudentId = studentId,
                CourseId = courseId,
                CertificateCode = uniqueCode,
                CertificateUrl = downloadUrl,
                IssuedAt = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            };
            await _unitOfWork.CourseCertificatesRepository.AddCertificateAsync(newCertificate);
            await _unitOfWork.SaveChangesAsync();
            var resultDto = new CertificateResponseDto
            {
                CertificateId = newCertificate.Id,
                CertificateCode = uniqueCode,
                Date = newCertificate.IssuedAt,
                DownloadUrl = downloadUrl,
                FullName = (newCertificate.Student?.FirstName ?? "Unknown") + " " + (newCertificate.Student?.LastName ?? "User"),
                CourseName = newCertificate.Course?.Title ?? "Unknown Course",
            };
            return GeneralResult<CertificateResponseDto>.SuccessResult(resultDto, "Your certificate has been generated successfully!");
        }

       public async Task<GeneralResult<CertificateResponseDto>> DownloadCertificateByCodeAsync(string code, string studentId)
        {
           /* var certificate = await _unitOfWork.CourseCertificatesRepository
        .GetCertificateWithDetailsAsync(c => c.CertificateCode == code && c.StudentId == studentId);*/
            var certificate = await _unitOfWork.CourseCertificatesRepository
               .GetCertificateToDownloadAsyncTwo(code);

            if (certificate == null)
            {
                return GeneralResult<CertificateResponseDto>.FailResult("The certificate is not valid !");
            }
            var resultDto = new CertificateResponseDto
            {
                CertificateId = certificate.Id,
                CertificateCode = certificate.CertificateCode,
                Date = certificate.IssuedAt,
                DownloadUrl = certificate.CertificateUrl,
                FullName = (certificate.Student?.FirstName ?? "Unknown") + " " + (certificate.Student?.LastName ?? "User"),
                CourseName = certificate.Course?.Title ?? "Unknown Course",
            };

            return GeneralResult<CertificateResponseDto>.SuccessResult(resultDto, "Certificate data retrieved successfully.");
        }
    }

    }

