using Microsoft.AspNetCore.Hosting;
using SmartAdaptiveLearningPlatform.DAL;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class InstructorScreeningJobService : IInstructorScreeningJobService
    {
        private readonly HttpClient _httpClient;
        private readonly IUnitOfWork _unitOfWork;

        public InstructorScreeningJobService(
            HttpClient httpClient,
            IUnitOfWork unitOfWork,
            IWebHostEnvironment environment)
        {
            _httpClient = httpClient;
            _unitOfWork = unitOfWork;
        }

        public async Task ExecuteAsync(int applicationId, string email, string bio, string cvPath)
        {
            var application =
                await _unitOfWork.InstructorApplicationRepo
                .GetByIdAsync(applicationId);

            if (application == null)
                return;

            if (!File.Exists(cvPath))
            {
                application.Decision =
                    InstructorApplicationDecision.Rejected.ToString();

                application.ScreeningReason =
                    "CV file not found.";

                _unitOfWork.InstructorApplicationRepo.Update(application);
                await _unitOfWork.SaveChangesAsync();

                return;
            }

            try
            {
                using var content = new MultipartFormDataContent();

                var bioContent = new StringContent(bio);
                bioContent.Headers.ContentType = null;
                content.Add(bioContent, "Bio");

                var emailContent = new StringContent(email);
                emailContent.Headers.ContentType = null;
                content.Add(emailContent, "Email");

                await using var stream = File.OpenRead(cvPath);
                var fileContent = new StreamContent(stream);

                fileContent.Headers.ContentType =
                    new System.Net.Http.Headers.MediaTypeHeaderValue("application/pdf");

                content.Add(fileContent, "cv", Path.GetFileName(cvPath));

                var response = await _httpClient.PostAsync("", content);

                if (!response.IsSuccessStatusCode)
                {
                    application.Decision = InstructorApplicationDecision.Pending.ToString();

                    application.ScreeningReason =
                        "Automated screening service failed.";

                    _unitOfWork.InstructorApplicationRepo.Update(application);
                    await _unitOfWork.SaveChangesAsync();
                    return;
                }

                var review =
                    await response.Content
                        .ReadFromJsonAsync<ApplicationReviewDto>();

                if(review == null)
                {
                    application.Decision = InstructorApplicationDecision.Pending.ToString();

                    application.ScreeningReason = "Invalid AI response.";

                    _unitOfWork.InstructorApplicationRepo.Update(application);
                    await _unitOfWork.SaveChangesAsync();
                    return;
                }

                application.QualificationScore = review.QualificationScore;
                application.ScreeningReason = review.ScreeningReason??"";
                application.Decision =
                    review.QualificationScore < 50
                    ? InstructorApplicationDecision.NotEligible.ToString()
                    : InstructorApplicationDecision.Pending.ToString();

                _unitOfWork.InstructorApplicationRepo.Update(application);
                await _unitOfWork.SaveChangesAsync();
            }
            catch(Exception ex)
            {
                application.Decision = InstructorApplicationDecision.Pending.ToString();
                application.ScreeningReason = $"AI Screening Faild: {ex.Message}";

                _unitOfWork.InstructorApplicationRepo.Update(application);
                await _unitOfWork.SaveChangesAsync();
            }
            finally
            {
                try
                {
                    if (File.Exists(cvPath))
                        File.Delete(cvPath);
                }
                catch { }
            }
        }
    }
}
