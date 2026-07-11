using System.Runtime.CompilerServices;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        // public IGenericRepo<Course> Courses { get; }
        public IEnrollmentRepo EnrollmentRepository { get; }
        public ICourseCertificatesRepository CourseCertificatesRepository { get; }

        public ICourseRepository Courses { get; }
        public ICategoryRepository Categories { get; }
        public ILectureRepository Lectures { get; }
        public IModuleRepository Modules { get; }
        public IInstructorApplicationRepo InstructorApplicationRepo { get; }
        public IInstructorProfileRepo InstructorProfileRepo { get; }
        public IInstructorWalletRepo InstructorWalletRepo { get; }
        public IWithdrawalRequestRepo WithdrawalRequestRepo { get; }
        public IInstructorPaymentMethodRepo InstructorPaymentMethodRepo { get; }


        public IRoadmapRepository RoadmapRepository { get; }
        public IUserInterestRepository UserInterestRepository { get; }
        public IGeneratedExamQuestionRepository GeneratedExamQuestionRepository { get; }
        public IRoadmapActivityLogRepository RoadmapActivityLogRepository { get; }
        public IExamHistoryRepository ExamHistoryRepository { get; }
        public IExamQuestionResultRepository ExamQuestionResultRepository { get; }
        public IExamPerformanceReportRepository ExamPerformanceReportRepository { get; }
        public IQuestionRepository Questions { get; }
        public ICourseRatingRepository CourseRating { get; }
        public IGenericRepo<StudentCart> StudentCarts { get; }
        public IGenericRepo<StudentWishlist> StudentWishlists { get; }
        public IGenericRepo<StudentProfile> StudentProfiles { get; }
        public IGenericRepo<ChatMessage> ChatMessages { get; }
        public IGenericRepo<Tag> Tags { get; }
        public IGenericRepo<StudentLessonProgress> StudentLessonProgresses { get; }
        public IGenericRepo<StudentCourseProgress> StudentCourseProgresses { get; }
        public IGenericRepo<CourseTag> CourseTagsRepo { get; }
        public IGenericRepo<CoursePrerequisite> CoursePrerequisitesRepo { get; }
        public IGenericRepo<CourseOutcome> CourseOutcomesRepo { get; }
        public IRoadmapPhaseExamRepository RoadmapPhaseExamRepository { get; }
        public IRoadmapCertificateRepository RoadmapCertificateRepository { get; }
        public IGenericRepo<AiSource> AiSources { get; }

        public UnitOfWork(AppDbContext context,
        IGenericRepo<StudentCart> studentCarts,
        IGenericRepo<Tag> tags,
        IGenericRepo<StudentLessonProgress> studentLessonProgresses,
        IGenericRepo<StudentCourseProgress> studentCourseProgresses,
        IGenericRepo<CourseTag> courseTagsRepo,
        IGenericRepo<CoursePrerequisite> coursePrerequisitesRepo,
        IGenericRepo<CourseOutcome> courseOutcomesRepo,
        IGenericRepo<StudentWishlist> studentWishlists,
        IGenericRepo<StudentProfile> studentProfiles,
        IGenericRepo<ChatMessage> chatMessages,
        IInstructorApplicationRepo instructorApplicationRepo,
        IInstructorProfileRepo instructorProfileRepo,
        IInstructorWalletRepo instructorWalletRepo,
        IWithdrawalRequestRepo withdrawalRequestRepo,
        IRoadmapRepository roadmapRepository,
        IUserInterestRepository userInterestRepository,
        IGeneratedExamQuestionRepository generatedExamQuestionRepository,
        IRoadmapActivityLogRepository roadmapActivityLogRepository,
        IExamHistoryRepository examHistoryRepository,
        IExamQuestionResultRepository examQuestionResultRepository,
        IExamPerformanceReportRepository examPerformanceReportRepository,
        ICourseRepository courses,
        ICategoryRepository categories,
        IEnrollmentRepo enrollmentRepo,
        ICourseCertificatesRepository courseCertificatesRepository,
        ILectureRepository lectures,
        IModuleRepository modules,
        IQuestionRepository questions,
        ICourseRatingRepository courseRating,
        IInstructorPaymentMethodRepo paymentMethod,
        
        IRoadmapPhaseExamRepository roadmapPhaseExamRepository,
        IRoadmapCertificateRepository roadmapCertificateRepository,
        IGenericRepo<AiSource> aiSources)
        {
            _context = context;
            EnrollmentRepository =enrollmentRepo;
            RoadmapRepository = roadmapRepository;
            UserInterestRepository = userInterestRepository;
            GeneratedExamQuestionRepository = generatedExamQuestionRepository;
            RoadmapActivityLogRepository = roadmapActivityLogRepository;
            ExamHistoryRepository = examHistoryRepository;
            ExamQuestionResultRepository = examQuestionResultRepository;
            ExamPerformanceReportRepository = examPerformanceReportRepository;
            Courses = courses;
            Categories = categories;
            Lectures = lectures;
            Modules = modules;
            CourseCertificatesRepository = courseCertificatesRepository;

            InstructorApplicationRepo = instructorApplicationRepo;
            InstructorProfileRepo = instructorProfileRepo;
            InstructorWalletRepo = instructorWalletRepo;
            WithdrawalRequestRepo = withdrawalRequestRepo;
            Questions = questions;
            CourseRating = courseRating;
            StudentCarts = studentCarts;
            StudentWishlists = studentWishlists;
            StudentProfiles = studentProfiles;
            ChatMessages = chatMessages;
            Tags = tags;
            StudentLessonProgresses = studentLessonProgresses;
            StudentCourseProgresses = studentCourseProgresses;
            CourseTagsRepo = courseTagsRepo;
            CoursePrerequisitesRepo = coursePrerequisitesRepo;
            CourseOutcomesRepo = courseOutcomesRepo;
            InstructorPaymentMethodRepo = paymentMethod;

            RoadmapPhaseExamRepository = roadmapPhaseExamRepository;
            RoadmapCertificateRepository = roadmapCertificateRepository;
            AiSources = aiSources;
        }


        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

    }
}
