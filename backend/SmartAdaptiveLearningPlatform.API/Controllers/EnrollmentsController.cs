using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartAdaptiveLearningPlatform.BLL;
using SmartAdaptiveLearningPlatform.Common;
using Stripe;
using System.Security.Claims;

namespace SmartAdaptiveLearningPlatform.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    //stripe listen --forward-to https://localhost:7119/api/Enrollments/stripe
    public class EnrollmentsController : ControllerBase
    {
        private readonly IEnrollmentService _enrollmentService;
        public EnrollmentsController(IEnrollmentService enrollmentService) => _enrollmentService = enrollmentService;

        [HttpPost("enroll")]
        public async Task<ActionResult<GeneralResult>> Enroll([FromBody] EnrollmentRequestDto request)
        {

            //var studentId = "MOCK-STUDENT-ID-124";
            var studentId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var result = await _enrollmentService.EnrollStudentAsync(studentId!, request);
            if (!result.Success)
            {
                return NotFound(result);
            }
            return Ok(result);
        }
        [HttpGet("my-courses")]
        [ProducesResponseType(typeof(GeneralResult<List<EnrolledCourseResponseDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMyCourses()
        {
            var studentId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value!;
            var result = await _enrollmentService.GetMyCoursesAsync(studentId);
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpPost("stripe")]
        public async Task<IActionResult> StripeWebhook()
        {
            Console.WriteLine("Webhook is hit");

            try
            {
                var jsonPayload = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
                var stripeSignature = Request.Headers["Stripe-Signature"].ToString();

                if (string.IsNullOrEmpty(stripeSignature))
                {
                    return BadRequest(GeneralResult.FailResult("Missing Stripe Signature."));
                }
                await _enrollmentService.HandleStripeWebhookAsync(jsonPayload, stripeSignature);
                return Ok(GeneralResult.SuccessResult("Webhook handled successfully."));
            }
            catch (StripeException ex)
            {
                Console.WriteLine($"Stripe webhook error: {ex.Message}");
                return BadRequest(GeneralResult.FailResult($"Stripe webhook error: {ex.Message}"));
            }
        }
    }
}
