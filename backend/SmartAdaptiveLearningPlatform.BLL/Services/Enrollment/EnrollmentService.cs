using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SmartAdaptiveLearningPlatform.Common;
using SmartAdaptiveLearningPlatform.DAL;
using Stripe;
using Stripe.Checkout;
using Stripe.Events;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;
        public EnrollmentService(IUnitOfWork unitOfWork, IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _configuration = configuration;
        }

        public async Task<GeneralResult<EnrollmentResponseDto>> EnrollStudentAsync(string StudentId, EnrollmentRequestDto request)
        {
            var course = await _unitOfWork.Courses.GetByIdAsync(request.courseId);
            if (course == null)
            {
                return GeneralResult<EnrollmentResponseDto>.NotFoundResult("Course is not available or was not found.");
            }

            var existingEnrollment = await _unitOfWork.EnrollmentRepository.GetEnrollmentByStudentAndCourseAsync(StudentId, request.courseId);

            if (existingEnrollment != null && existingEnrollment.PaymentStatus == "Paid")
            {
                return GeneralResult<EnrollmentResponseDto>.FailResult($"You have already enrolled to this course .");
            }

            string myTransactionId = $"REQ-STRIPE-{Guid.NewGuid().ToString().Substring(0, 6).ToUpper()}";
            string initialStatus = "Pending";

            var enrollment = new Enrollment
            {
                StudentId = StudentId,
                CourseId = request.courseId,
                PaymentStatus = initialStatus,
                TransactionId = myTransactionId,
                EnrolledAt = DateTime.UtcNow
            };
            _unitOfWork.EnrollmentRepository.Create(enrollment);

            await _unitOfWork.SaveChangesAsync();  //pending to Db
            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = new List<SessionLineItemOptions>
                {
                    new SessionLineItemOptions
                    {
                        PriceData = new SessionLineItemPriceDataOptions
                        {
                            UnitAmount = (long)(course.Price * 100),
                            Currency = "usd",
                            ProductData = new SessionLineItemPriceDataProductDataOptions { Name = course.Title }
                        },
                        Quantity = 1
                    }
                },
                Mode = "payment",

                ClientReferenceId = myTransactionId,
                PaymentIntentData = new SessionPaymentIntentDataOptions
                {
                    Metadata = new Dictionary<string, string> { { "TransactionId", myTransactionId } }
                },
                Metadata = new Dictionary<string, string>
                {
                    { "TransactionId", myTransactionId }
                },

              /*  SuccessUrl = "https://smartadaptivelearningplatform.runasp.net/payment/success",
                CancelUrl = "https://smartadaptivelearningplatform.runasp.net/payment/cancel"*/
               SuccessUrl = "https://gro-smart-adaptive-learning-platfor.vercel.app/payment-success",
                CancelUrl = "https://gro-smart-adaptive-learning-platfor.vercel.app/payment-fail"


            };

            var service = new SessionService();
            Session session = await service.CreateAsync(options);
            Console.WriteLine($"Created Session = {session.Id}");
            Console.WriteLine($"TransactionId = {myTransactionId}");
            Console.WriteLine($"Session.ClientReferenceId = {session.ClientReferenceId}");

            var responseData = new EnrollmentResponseDto
            {
                EnrollmentId = enrollment.Id,
                StudentId = enrollment.StudentId,
                CourseId = enrollment.CourseId,
                CourseTitle = course.Title,
                PaymentStatus = enrollment.PaymentStatus,
                TransactionId = enrollment.TransactionId,
                PaymentUrl = session.Url
            };
            return GeneralResult<EnrollmentResponseDto>.SuccessResult(responseData, "Stripe session created successfully.");
        }

        public async Task<GeneralResult<CartCheckoutResponseDto>> CheckoutCartAsync(string studentId)
        {
            var cartItems = await _unitOfWork.StudentCarts
                .GetAllGenericAsync(sc => sc.StudentId == studentId);

            var cartList = cartItems.ToList();
            if (cartList.Count == 0)
            {
                return GeneralResult<CartCheckoutResponseDto>.FailResult("Cart is empty.");
            }

            var courseIds = cartList.Select(c => c.CourseId).ToList();

            var coursesResult = await _unitOfWork.Courses
                .GetPagedAsync(filter: c => courseIds.Contains(c.Id),
                               includeProperties: "Instructor",
                               pageSize: int.MaxValue);

            var courses = coursesResult.Items.ToList();
            if (courses.Count == 0)
            {
                return GeneralResult<CartCheckoutResponseDto>.NotFoundResult("No valid courses found in cart.");
            }

            // Check for already-enrolled courses
            var alreadyEnrolled = new List<string>();
            foreach (var course in courses)
            {
                var existing = await _unitOfWork.EnrollmentRepository
                    .GetEnrollmentByStudentAndCourseAsync(studentId, course.Id);
                if (existing != null && existing.PaymentStatus == "Paid")
                    alreadyEnrolled.Add(course.Title);
            }

            if (alreadyEnrolled.Count > 0)
            {
                return GeneralResult<CartCheckoutResponseDto>.FailResult(
                    $"Already enrolled in: {string.Join(", ", alreadyEnrolled)}");
            }

            string myTransactionId = $"CART-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
            decimal totalAmount = 0;

            // Create enrollment records (Pending) for all courses
            foreach (var course in courses)
            {
                _unitOfWork.EnrollmentRepository.Create(new Enrollment
                {
                    StudentId = studentId,
                    CourseId = course.Id,
                    PaymentStatus = "Pending",
                    TransactionId = myTransactionId,
                    EnrolledAt = DateTime.UtcNow
                });
                totalAmount += course.Price;
            }

            await _unitOfWork.SaveChangesAsync();

            // Create Stripe session with one line item per course
            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = courses.Select(course => new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        UnitAmount = (long)(course.Price * 100),
                        Currency = "usd",
                        ProductData = new SessionLineItemPriceDataProductDataOptions { Name = course.Title }
                    },
                    Quantity = 1
                }).ToList(),
                Mode = "payment",
                ClientReferenceId = myTransactionId,
                PaymentIntentData = new SessionPaymentIntentDataOptions
                {
                    Metadata = new Dictionary<string, string> { { "TransactionId", myTransactionId } }
                },
                Metadata = new Dictionary<string, string>
                {
                    { "TransactionId", myTransactionId }
                },
              
                SuccessUrl = "https://gro-smart-adaptive-learning-platfor.vercel.app/payment-success",
                CancelUrl = "https://gro-smart-adaptive-learning-platfor.vercel.app/payment-fail"
            };

            var service = new SessionService();
            Session session = await service.CreateAsync(options);

            Console.WriteLine($"Cart Checkout: Session={session.Id}, TransactionId={myTransactionId}");

            var dto = new CartCheckoutResponseDto
            {
                CoursesCount = courses.Count,
                TotalAmount = totalAmount,
                TransactionId = myTransactionId,
                PaymentUrl = session.Url
            };

            return GeneralResult<CartCheckoutResponseDto>.SuccessResult(dto, "Stripe checkout session created for cart.");
        }

        public async Task HandleStripeWebhookAsync(string jsonPayload, string stripeSignature)
        {
            var webhookSecret = _configuration["Stripe:WebhookSecret"]!;

            Event stripeEvent;
            try
            {
                stripeEvent = EventUtility.ConstructEvent(jsonPayload, stripeSignature, webhookSecret);
            }
            catch (StripeException)
            {
                Console.WriteLine("Stripe webhook signature verification failed.");
                throw;
            }

            Console.WriteLine($"Event Type: {stripeEvent.Type}");

            switch (stripeEvent.Type)
            {
                case EventTypes.CheckoutSessionCompleted when stripeEvent.Data.Object is Session session:
                    Console.WriteLine($"Success! Session Id = {session.Id}");

                    if (!string.IsNullOrEmpty(session.ClientReferenceId))
                    {
                        await UpdatePaymentStatusAsync(session.ClientReferenceId, "Paid");
                    }
                    break;

                case EventTypes.CheckoutSessionAsyncPaymentFailed when stripeEvent.Data.Object is Session failedSession:
                    if (!string.IsNullOrEmpty(failedSession.ClientReferenceId))
                    {
                        await UpdatePaymentStatusAsync(failedSession.ClientReferenceId, "Failed");
                    }
                    break;

                case "payment_intent.payment_failed" when stripeEvent.Data.Object is PaymentIntent paymentIntent:

                    var failedTransactionId = paymentIntent.Metadata?.GetValueOrDefault("TransactionId");
                    if (!string.IsNullOrEmpty(failedTransactionId))
                    {
                        await UpdatePaymentStatusAsync(failedTransactionId, "Failed");
                    }
                    break;

                case EventTypes.CheckoutSessionExpired when stripeEvent.Data.Object is Session expiredSession:
                    if (!string.IsNullOrEmpty(expiredSession.ClientReferenceId))
                    {
                        await UpdatePaymentStatusAsync(expiredSession.ClientReferenceId, "Expired");
                    }
                    break;
            }
        }
        public async Task<GeneralResult<List<EnrolledCourseResponseDto>>> GetMyCoursesAsync(string studentId)
        {
            var courseIds = await _unitOfWork.EnrollmentRepository.GetPaidCourseIdsByStudentAsync(studentId);

            if (courseIds.Count == 0)
                return GeneralResult<List<EnrolledCourseResponseDto>>.SuccessResult(new List<EnrolledCourseResponseDto>(), "No enrolled courses found.");

            var (items, _) = await _unitOfWork.Courses.GetPagedAsync(
                filter: c => courseIds.Contains(c.Id),
                includeProperties: "Instructor,Instructor.InstructorProfile",
                pageSize: int.MaxValue);

            var courses = items.ToList();

            var enrolledRecords = await _unitOfWork.EnrollmentRepository
                .GetAllGenericAsync(e => e.StudentId == studentId && e.PaymentStatus == "Paid");

            var enrolledLookup = enrolledRecords.ToDictionary(e => e.CourseId, e => e.EnrolledAt);

            var courseIdsList = courses.Select(c => c.Id).ToList();
            var progressRecords = await _unitOfWork.StudentCourseProgresses
                .GetAllGenericAsync(scp => scp.StudentId == studentId && courseIdsList.Contains(scp.CourseId));

            var progressLookup = progressRecords.ToDictionary(p => p.CourseId, p => p.CurrentPercentage);

            var result = courses.Select(course => new EnrolledCourseResponseDto
            {
                CourseId = course.Id,
                Title = course.Title,
                ImageUrl = course.ImageUrl,
                InstructorName = course.Instructor != null ? $"{course.Instructor.FirstName} {course.Instructor.LastName}" : "Unknown",
                InstructorTitle = course.Instructor?.InstructorProfile?.CurrentJobTitle,
                Level = course.Level.ToString(),
                Language = course.Language.ToString(),
                TotalDurationInMinutes = course.TotalDurationInMinutes,
                AverageRating = Math.Round(course.AverageRating, 1),
                RatingCount = course.RatingCount,
                ProgressPercentage = progressLookup.GetValueOrDefault(course.Id, 0),
                EnrolledAt = enrolledLookup.GetValueOrDefault(course.Id, DateTime.UtcNow)
            }).ToList();

            return GeneralResult<List<EnrolledCourseResponseDto>>.SuccessResult(result);
        }

        private async Task UpdatePaymentStatusAsync(string transactionId, string newStatus)
        {
            var enrollments = await _unitOfWork.EnrollmentRepository.GetAllByTransactionIdAsync(transactionId);
            if (enrollments.Count == 0) return;

            foreach (var enrollment in enrollments)
            {
                if (enrollment.PaymentStatus == "Paid") continue;

                enrollment.PaymentStatus = newStatus;

                if (newStatus == "Paid")
                {
                    var course = await _unitOfWork.Courses.GetByIdAsync(enrollment.CourseId);
                    if (course != null)
                    {
                        decimal instructorPercentage = 0.80m;
                        decimal instructorRevenue = course.Price * instructorPercentage;

                        var instructorWallet = await _unitOfWork.InstructorWalletRepo.GetByInstructorIdAsync(course.InstructorId);

                        if (instructorWallet != null)
                        {
                            instructorWallet.CurrentBalance += instructorRevenue;
                            instructorWallet.TotalEarnings += instructorRevenue;
                            _unitOfWork.InstructorWalletRepo.Update(instructorWallet);
                        }
                    }

                    // Clear the cart for this student + course
                    var cartItem = await _unitOfWork.StudentCarts
                        .FirstOrDefaultAsync(sc => sc.StudentId == enrollment.StudentId
                                                   && sc.CourseId == enrollment.CourseId,
                                             trackChanges: true);
                    if (cartItem != null)
                    {
                        _unitOfWork.StudentCarts.Delete(cartItem);
                    }
                }
            }

            await _unitOfWork.SaveChangesAsync();
        }
    }
}