using SmartAdaptiveLearningPlatform.Common;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public interface IEnrollmentService
    {
        Task<GeneralResult<EnrollmentResponseDto>> EnrollStudentAsync(string StudentId, EnrollmentRequestDto request);
        Task<GeneralResult<CartCheckoutResponseDto>> CheckoutCartAsync(string studentId);
        Task HandleStripeWebhookAsync(string jsonPayload, string stripeSignature);
        Task<GeneralResult<List<EnrolledCourseResponseDto>>> GetMyCoursesAsync(string studentId);
    }
}
