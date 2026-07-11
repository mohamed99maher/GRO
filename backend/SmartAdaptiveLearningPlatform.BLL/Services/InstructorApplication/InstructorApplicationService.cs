using Hangfire;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using SmartAdaptiveLearningPlatform.Common;
using SmartAdaptiveLearningPlatform.DAL;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Http.Json;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class InstructorApplicationService : IInstructorApplicationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICloudinaryService _cloudinaryService;
        private readonly IWebHostEnvironment _environment;

        public InstructorApplicationService(HttpClient httpClient,
            IUnitOfWork unitOfWork,
            UserManager<ApplicationUser> userManager,
            ICloudinaryService cloudinaryService,
            IWebHostEnvironment environment)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _cloudinaryService = cloudinaryService;
            _environment = environment;
        }

        public async Task<GeneralResult<ApplicationReviewDto>> ApplyAsInstructorAsync(InstructorApplyDto dto)
        {
            var user = await _userManager.FindByIdAsync(dto.UserId);

            if (user == null)
                return GeneralResult<ApplicationReviewDto>.NotFoundResult($"User not found.");

            var exists = await _unitOfWork.InstructorApplicationRepo.AnyAsync(x => x.UserId == dto.UserId);

            if (exists)
            {
                return GeneralResult<ApplicationReviewDto>.FailResult(
                    "You have already submitted an instructor application.");
            }

            if (string.IsNullOrEmpty(user.Email))
                 return GeneralResult<ApplicationReviewDto>.FailResult("The user does not have a valid email address.");

            var tempFolder = Path.Combine(_environment.WebRootPath, "uploads", "temp");
            Directory.CreateDirectory(tempFolder);
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(dto.Cv.FileName)}";
            var tempCvPath = Path.Combine(tempFolder, fileName);
            using (var stream = new FileStream(tempCvPath, FileMode.Create))
            {
                await dto.Cv.CopyToAsync(stream);
            }

            string cvUrl = await _cloudinaryService.UploadPdfAsync(dto.Cv!, "CVs");
            var videoUploadResult = await _cloudinaryService.UploadVideoAsync(dto.DemoVideo!, "Videos");
            string videoUrl = videoUploadResult.VideoUrl;
            string idCardUrl = await _cloudinaryService.UploadImageAsync(dto.IdCardImage!, "IdentityCards");
            string selfieUrl = await _cloudinaryService.UploadImageAsync(dto.SelfieWithIdImage!, "Selfies");

            var applicationEntity = new InstructorApplication
            {
                UserId = dto.UserId,
                BriefBio = dto.Bio,
                CvPdfPath = cvUrl,
                DemoVideoUrl = videoUrl,
                IdCardImageUrl = idCardUrl,
                SelfieWithIdImageUrl = selfieUrl,
                Decision = InstructorApplicationDecision.Pending.ToString(),
                QualificationScore = 0,
                ScreeningReason = string.Empty
            };

            _unitOfWork.InstructorApplicationRepo.Create(applicationEntity);
            await _unitOfWork.SaveChangesAsync();

            BackgroundJob.Enqueue<IInstructorScreeningJobService>(job =>
                job.ExecuteAsync(applicationEntity.Id, user.Email!, dto.Bio ?? "", tempCvPath));

            return GeneralResult<ApplicationReviewDto>.SuccessResult (
                new ApplicationReviewDto
                {
                    Decision = InstructorApplicationDecision.Pending.ToString(),
                    QualificationScore = 0,
                    ScreeningReason = "Application submitted successfully."
                },
                "Application submitted successfully.");
        }

        public async Task<GeneralResult<IEnumerable<InstructorApplicationResponseDto>>> GetPendingApplicationsAsync()
        {
            var pendingEntities = await _unitOfWork.InstructorApplicationRepo.GetAllGenericAsync(
                filter: a => a.Decision == InstructorApplicationDecision.Pending.ToString(),
                trackChanges: false
            );

            var pendingApps = pendingEntities
                .OrderByDescending(a => a.QualificationScore)
                .Select(a => new InstructorApplicationResponseDto
                {
                    Id = a.Id,
                    UserId = a.UserId,
                    BriefBio = a.BriefBio,
                    CvPdfPath = a.CvPdfPath,
                    DemoVideoUrl = a.DemoVideoUrl,
                    IdCardImageUrl = a.IdCardImageUrl,
                    SelfieWithIdImageUrl = a.SelfieWithIdImageUrl,
                    QualificationScore = a.QualificationScore,
                    ScreeningReason = a.ScreeningReason,
                    Decision = a.Decision
                })
                .ToList();

            return GeneralResult<IEnumerable<InstructorApplicationResponseDto>>.SuccessResult(pendingApps, "Pending applications retrieved successfully.");
        }

        public async Task<GeneralResult<InstructorApplicationResponseDto>> GetApplicationByIdAsync(int id)
        {
            var application = await _unitOfWork.InstructorApplicationRepo.GetByIdAsync(id);

            if (application == null)
                return GeneralResult<InstructorApplicationResponseDto>.FailResult("Application not found.");

            var dto = new InstructorApplicationResponseDto
            {
                Id = application.Id,
                UserId = application.UserId,
                BriefBio = application.BriefBio,
                CvPdfPath = application.CvPdfPath,
                DemoVideoUrl = application.DemoVideoUrl,
                IdCardImageUrl = application.IdCardImageUrl,
                SelfieWithIdImageUrl = application.SelfieWithIdImageUrl,
                QualificationScore = application.QualificationScore,
                ScreeningReason = application.ScreeningReason,
                Decision = application.Decision
            };

            return GeneralResult<InstructorApplicationResponseDto>.SuccessResult(dto, "Success");
        }

        public async Task<GeneralResult> UpdateDecisionAsync(int applicationId, UpdateInstructorDecisionDto dto)
        {
            var application =
                await _unitOfWork.InstructorApplicationRepo.GetByIdAsync(applicationId);

            if(application==null)
                return GeneralResult.FailResult("Application not found.");

            switch (dto.Decision)
            {
                case nameof(InstructorApplicationDecision.Accepted):

                    application.Decision = InstructorApplicationDecision.Accepted.ToString();

                    var exists = await _unitOfWork.InstructorProfileRepo
                        .AnyAsync(x => x.InstructorId == application.UserId);

                    if (!exists)
                    {
                        _unitOfWork.InstructorProfileRepo.Create(new InstructorProfile
                        {
                            InstructorId = application.UserId,
                            Bio = application.BriefBio
                        });
                    }

                    var user = await _userManager.FindByIdAsync(application.UserId);

                    if (user != null)
                    {
                        if(!await _userManager.IsInRoleAsync(user, Roles.Instructor))
                        {
                            await _userManager.AddToRoleAsync(user, Roles.Instructor);
                        }
                    }

                    break;

                case nameof(InstructorApplicationDecision.Rejected):

                    application.Decision = InstructorApplicationDecision.Rejected.ToString();
                    break;

                case nameof(InstructorApplicationDecision.NotEligible):

                    application.Decision = InstructorApplicationDecision.NotEligible.ToString();
                    break;

                default:

                    return GeneralResult.FailResult("Invalid decision.");
            }

            _unitOfWork.InstructorApplicationRepo.Update(application);

            await _unitOfWork.SaveChangesAsync();

            return GeneralResult.SuccessResult("Application updated successfully.");
        }

        public async Task<GeneralResult<IEnumerable<InstructorApplicationResponseDto>>> GetAllApplicationsAsync()
        {
            var entites = 
                await _unitOfWork.InstructorApplicationRepo.GetAllGenericAsync(
                    trackChanges: false);

            var applications = entites
                .OrderByDescending(e => e.QualificationScore)
                .Select(e => new InstructorApplicationResponseDto
                {
                    Id = e.Id,
                    UserId = e.UserId,
                    BriefBio = e.BriefBio,
                    CvPdfPath = e.CvPdfPath,
                    DemoVideoUrl = e.DemoVideoUrl,
                    IdCardImageUrl = e.IdCardImageUrl,
                    SelfieWithIdImageUrl = e.SelfieWithIdImageUrl,
                    QualificationScore = e.QualificationScore,
                    ScreeningReason = e.ScreeningReason,
                    Decision = e.Decision
                })
                .ToList();

            return GeneralResult<IEnumerable<InstructorApplicationResponseDto>>
                .SuccessResult(applications, "Applications retrieved successfully.");
        }

        public async Task<GeneralResult<PagedResult<InstructorApplicationDashboardDto>>> GetDashboardApplicationsAsync(InstructorApplicationFilterParams parameters)
        {
            var allApps = await _unitOfWork.InstructorApplicationRepo.GetAllGenericAsync(trackChanges: false);
            var applications = allApps.ToList();

            var dtos = new List<InstructorApplicationDashboardDto>();

            foreach (var app in applications)
            {
                var user = await _userManager.FindByIdAsync(app.UserId);
                if (user == null) continue;

                if (!string.IsNullOrEmpty(parameters.SearchTerm))
                {
                    var search = parameters.SearchTerm.ToLower();
                    var fullName = $"{user.FirstName} {user.LastName}".ToLower();
                    if (!fullName.Contains(search) && (user.Email?.ToLower().Contains(search) == false))
                        continue;
                }

                var aiStatus = app.QualificationScore >= 70 ? "Approved"
                    : app.QualificationScore >= 40 ? "Pending"
                    : "Rejected";

                if (!string.IsNullOrEmpty(parameters.AiStatus) && parameters.AiStatus != "all")
                {
                    if (!string.Equals(aiStatus, parameters.AiStatus, StringComparison.OrdinalIgnoreCase))
                        continue;
                }

                var adminAction = app.Decision switch
                {
                    "Pending" => "In Review",
                    "Accepted" => "Approved",
                    "Rejected" => "Rejected",
                    _ => app.Decision
                };

                if (!string.IsNullOrEmpty(parameters.AdminAction) && parameters.AdminAction != "all")
                {
                    if (!string.Equals(adminAction, parameters.AdminAction, StringComparison.OrdinalIgnoreCase))
                        continue;
                }

                var identityStatus = (!string.IsNullOrEmpty(app.IdCardImageUrl) && !string.IsNullOrEmpty(app.SelfieWithIdImageUrl))
                    ? "verified"
                    : "pending";

                dtos.Add(new InstructorApplicationDashboardDto
                {
                    Id = app.Id,
                    Name = $"{user.FirstName} {user.LastName}",
                    Email = user.Email ?? "",
                    Date = app.CreatedAt.ToString("MMM dd, yyyy"),
                    AiScore = app.QualificationScore,
                    AiStatus = aiStatus,
                    IdentityStatus = identityStatus,
                    AdminAction = adminAction,
                    AvatarUrl = user.ProfilePictureUrl
                });
            }

            dtos = dtos.OrderByDescending(d => d.AiScore).ToList();

            var totalCount = dtos.Count;
            var paged = dtos.Skip((parameters.PageNumber - 1) * parameters.PageSize).Take(parameters.PageSize).ToList();
            var totalPages = (int)Math.Ceiling(totalCount / (double)parameters.PageSize);

            var metadata = new PaginationMetadata
            {
                CurrentPage = parameters.PageNumber,
                PageSize = parameters.PageSize,
                TotalCount = totalCount,
                TotalPages = totalPages,
                HasNext = parameters.PageNumber < totalPages,
                HasPrevious = parameters.PageNumber > 1
            };

            var result = new PagedResult<InstructorApplicationDashboardDto> { Items = paged, Metadata = metadata };
            return GeneralResult<PagedResult<InstructorApplicationDashboardDto>>.SuccessResult(result);
        }

        public async Task<GeneralResult> GetApplicationStatusAsync(string userId)
        {
            var applications = await _unitOfWork.InstructorApplicationRepo
                .GetAllGenericAsync(x => x.UserId == userId);

            var application = applications.FirstOrDefault();

            if (application == null)
            {
                return GeneralResult<string>.SuccessResult("NotApplied",
                    "User has not submitted an instructor application yet.");
            }

            return GeneralResult<string>.SuccessResult(
                application.Decision,
                "Application status retrieved successfully.");
        }

        //public async Task<GeneralResult> AcceptApplicationAsync(int applicationId)
        //{
        //    var application = await _unitOfWork.InstructorApplicationRepo.GetByIdAsync(applicationId);

        //    if (application == null)
        //    {
        //        return GeneralResult.FailResult("Application not found.");
        //    }

        //    if (application.Decision != InstructorApplicationDecision.Pending.ToString())
        //        return GeneralResult.FailResult("Only pending applications can be accepted.");

        //    application.Decision = InstructorApplicationDecision.Accepted.ToString();
        //    _unitOfWork.InstructorApplicationRepo.Update(application);

        //    var newProfile = new InstructorProfile
        //    {
        //        InstructorId = application.UserId,
        //        Bio = application.BriefBio,
        //        CreatedAt = DateTime.UtcNow
        //    };

        //    _unitOfWork.InstructorProfileRepo.Create(newProfile);

        //    await _unitOfWork.SaveChangesAsync();

        //    return GeneralResult.SuccessResult("Application accepted and Instructor Profile created successfully.");
        //}

        //public async Task<GeneralResult> RejectApplicationAsync(int id)
        //{
        //    var application = await _unitOfWork.InstructorApplicationRepo.GetByIdAsync(id);


        //    if (application == null)
        //        return GeneralResult.FailResult("Application not found.");

        //    if (application.Decision != InstructorApplicationDecision.Pending.ToString())
        //        return GeneralResult.FailResult("Only pending applications can be rejected.");

        //    application.Decision = InstructorApplicationDecision.Rejected.ToString();

        //    _unitOfWork.InstructorApplicationRepo.Update(application);
        //    await _unitOfWork.SaveChangesAsync();

        //    return GeneralResult.SuccessResult("Application rejected successfully.");
        //}

    }
}