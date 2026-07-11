using SmartAdaptiveLearningPlatform.Common;
using SmartAdaptiveLearningPlatform.DAL;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class RoadmapCertificateService : IRoadmapCertificateService
    {
        private readonly IUnitOfWork _unitOfWork;

        public RoadmapCertificateService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<GeneralResult<RoadmapCertificateResponseDto>> GenerateRoadmapCertificateAsync(string studentId, int roadmapId)
        {
            var roadmap = await _unitOfWork.RoadmapRepository.GetByIdAsync(roadmapId);
            if (roadmap == null)
                return GeneralResult<RoadmapCertificateResponseDto>.NotFoundResult("Roadmap not found.");

            if (!roadmap.IsCompleted)
                return GeneralResult<RoadmapCertificateResponseDto>.FailResult("Roadmap is not completed yet. Pass all phases and the final exam first.");

            var phaseExams = await _unitOfWork.RoadmapPhaseExamRepository.GetByRoadmapIdAsync(roadmapId);
            var allPassed = phaseExams.All(e => e.IsPassed);
            if (!allPassed)
                return GeneralResult<RoadmapCertificateResponseDto>.FailResult("Not all phase exams are passed. Complete all exams first.");

            var existingCertificate = await _unitOfWork.RoadmapCertificateRepository
                .GetByStudentAndRoadmapAsync(studentId, roadmapId);
            if (existingCertificate != null)
            {
                return GeneralResult<RoadmapCertificateResponseDto>.SuccessResult(new RoadmapCertificateResponseDto
                {
                    CertificateId = existingCertificate.Id,
                    CertificateCode = existingCertificate.CertificateCode,
                    Date = existingCertificate.IssuedAt,
                    DownloadUrl = existingCertificate.CertificateUrl,
                    FullName = $"{existingCertificate.Student.FirstName} {existingCertificate.Student.LastName}",
                    RoadmapTitle = existingCertificate.Roadmap.Title
                }, "Certificate already exists.");
            }

            string uniqueCode = $"RDM-CERT-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
            string downloadUrl = $"/api/roadmaps/certificate/{uniqueCode}";

            var newCertificate = new RoadmapCertificate
            {
                StudentId = studentId,
                RoadmapId = roadmapId,
                CertificateCode = uniqueCode,
                CertificateUrl = downloadUrl,
                IssuedAt = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            };

            _unitOfWork.RoadmapCertificateRepository.Create(newCertificate);
            await _unitOfWork.SaveChangesAsync();

            var dto = new RoadmapCertificateResponseDto
            {
                CertificateId = newCertificate.Id,
                CertificateCode = uniqueCode,
                Date = newCertificate.IssuedAt,
                DownloadUrl = downloadUrl,
                FullName = $"{newCertificate.Student?.FirstName ?? "Unknown"} {newCertificate.Student?.LastName ?? "User"}",
                RoadmapTitle = newCertificate.Roadmap?.Title ?? "Learning Roadmap"
            };

            return GeneralResult<RoadmapCertificateResponseDto>.SuccessResult(dto, "Roadmap certificate generated successfully!");
        }

        public async Task<GeneralResult<RoadmapCertificateResponseDto>> GetRoadmapCertificateAsync(string code)
        {
            var certificate = await _unitOfWork.RoadmapCertificateRepository.GetByCodeAsync(code);
            if (certificate == null)
                return GeneralResult<RoadmapCertificateResponseDto>.NotFoundResult("Certificate not found.");

            return GeneralResult<RoadmapCertificateResponseDto>.SuccessResult(new RoadmapCertificateResponseDto
            {
                CertificateId = certificate.Id,
                CertificateCode = certificate.CertificateCode,
                Date = certificate.IssuedAt,
                DownloadUrl = certificate.CertificateUrl,
                FullName = $"{certificate.Student.FirstName} {certificate.Student.LastName}",
                RoadmapTitle = certificate.Roadmap.Title
            });
        }
    }
}
