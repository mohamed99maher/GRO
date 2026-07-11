namespace SmartAdaptiveLearningPlatform.DAL
{
    public interface IUnitOfWork
    {
       // IGenericRepo<Course> Courses { get; }
        public IEnrollmentRepo EnrollmentRepository { get; }
        ICourseCertificatesRepository CourseCertificatesRepository { get; }
        //IGenericRepo<Enrollment> Enrollments { get; }
        // Task SaveChangesAsync();
        ICourseRepository Courses { get; }
        ICategoryRepository Categories { get; }
        ILectureRepository Lectures { get; }


        Task<int> SaveChangesAsync();
        public IRoadmapRepository RoadmapRepository { get; }

        public IUserInterestRepository UserInterestRepository { get; }
        public IGeneratedExamQuestionRepository GeneratedExamQuestionRepository { get; }
        public IRoadmapActivityLogRepository RoadmapActivityLogRepository { get; }
        public IExamHistoryRepository ExamHistoryRepository { get; }
        public IExamQuestionResultRepository ExamQuestionResultRepository { get; }
        public IExamPerformanceReportRepository ExamPerformanceReportRepository { get; }
        IModuleRepository Modules { get; }
        IInstructorApplicationRepo InstructorApplicationRepo { get; }
        IInstructorProfileRepo InstructorProfileRepo { get; }
        IInstructorWalletRepo InstructorWalletRepo { get; }
        IWithdrawalRequestRepo WithdrawalRequestRepo { get; }
        IQuestionRepository Questions { get; }
        ICourseRatingRepository CourseRating { get; }
        IGenericRepo<StudentCart> StudentCarts { get; }
        IGenericRepo<StudentWishlist> StudentWishlists { get; }
        IGenericRepo<StudentProfile> StudentProfiles { get; }
        IGenericRepo<ChatMessage> ChatMessages { get; }
        IGenericRepo<Tag> Tags { get; }
        IGenericRepo<StudentLessonProgress> StudentLessonProgresses { get; }
        IGenericRepo<StudentCourseProgress> StudentCourseProgresses { get; }
        IGenericRepo<CourseTag> CourseTagsRepo { get; }
        IGenericRepo<CoursePrerequisite> CoursePrerequisitesRepo { get; }
        IGenericRepo<CourseOutcome> CourseOutcomesRepo { get; }
        IInstructorPaymentMethodRepo InstructorPaymentMethodRepo { get; }
        IRoadmapPhaseExamRepository RoadmapPhaseExamRepository { get; }
        IRoadmapCertificateRepository RoadmapCertificateRepository { get; }
        IGenericRepo<AiSource> AiSources { get; }
    }
}