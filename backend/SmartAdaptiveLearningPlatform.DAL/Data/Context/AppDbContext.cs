using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {

        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Course> Courses => Set<Course>();
        public DbSet<CourseRating> CourseRatings => Set<CourseRating>();
        public DbSet<Lecture> Lectures => Set<Lecture>();
        public DbSet<Module> Modules => Set<Module>();
        public DbSet<Question> Questions => Set<Question>();
        public DbSet<InstructorApplication> InstructorApplications => Set<InstructorApplication>();
        public DbSet<InstructorProfile> InstructorProfiles => Set<InstructorProfile>();
        public DbSet<InstructorWallet> InstructorWallets => Set<InstructorWallet>();
        public DbSet<WithdrawalRequest> WithdrawalRequests => Set<WithdrawalRequest>();
        public DbSet<UserInterest> UserInterests => Set<UserInterest>();
        public DbSet<GeneratedExamQuestion> GeneratedExamQuestions => Set<GeneratedExamQuestion>();
        public DbSet<StudentRoadmap> StudentRoadmaps => Set<StudentRoadmap>();
        public DbSet<RoadmapActivityLog> RoadmapActivityLogs => Set<RoadmapActivityLog>();
        public DbSet<StudentProfile> StudentProfiles => Set<StudentProfile>();
        public DbSet<CourseCertificate> CourseCertificates => Set<CourseCertificate>();
        public DbSet<Enrollment> Enrollments => Set<Enrollment>();
        public DbSet<StudentExamHistory> StudentExamHistories => Set<StudentExamHistory>();
        public DbSet<ExamQuestionResult> ExamQuestionResults => Set<ExamQuestionResult>();
        public DbSet<ExamPerformanceReport> ExamPerformanceReports => Set<ExamPerformanceReport>();
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
        public DbSet<EmailOtp> EmailOtps => Set<EmailOtp>();
        public DbSet<StudentCart> StudentCarts => Set<StudentCart>();
        public DbSet<StudentWishlist> StudentWishlists => Set<StudentWishlist>();
        public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();
        public DbSet<StudentLessonProgress> StudentLessonProgresses => Set<StudentLessonProgress>();
        public DbSet<StudentCourseProgress> StudentCourseProgresses => Set<StudentCourseProgress>();
        public DbSet<Tag> Tags => Set<Tag>();
        public DbSet<CourseTag> CourseTags => Set<CourseTag>();
        public DbSet<CoursePrerequisite> CoursePrerequisites => Set<CoursePrerequisite>();
        public DbSet<CourseOutcome> CourseOutcomes => Set<CourseOutcome>();
        public DbSet<InstructorPaymentMethod> InstructorPaymentMethods { get; set; }
        public DbSet<AiSource> AiSources => Set<AiSource>();


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

            builder.Entity<CourseCertificate>().HasIndex(c => c.StudentId);
            builder.Entity<StudentRoadmap>().HasIndex(r => r.StudentId);
            builder.Entity<Enrollment>().HasIndex(e => e.StudentId);
            builder.Entity<CourseRating>().HasIndex(r => r.StudentId);
            builder.Entity<Course>().HasIndex(c => c.InstructorId);
            builder.Entity<StudentCourseProgress>().HasIndex(p => p.StudentId);
        }
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {

            AuditLog();

            return await base.SaveChangesAsync(cancellationToken);
        }
        private void AuditLog()
        {
            var dateTimeNow = DateTime.UtcNow;
            foreach (var entry in ChangeTracker.Entries<IAuditableEntity>())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedAt = dateTimeNow;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.UpdatedAt = dateTimeNow;
                }
            }
        }

    }
}
