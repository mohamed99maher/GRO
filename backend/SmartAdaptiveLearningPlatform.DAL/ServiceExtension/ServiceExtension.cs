using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace SmartAdaptiveLearningPlatform.DAL
{
    public static class ServiceExtension
    {
        public static void AddDALExtension(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var connectionString =
                configuration.GetConnectionString("SmartAdaptiveLearningPlatform");

            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(connectionString);
            });
            services.AddIdentityCore<ApplicationUser>()
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<AppDbContext>()
                .AddDefaultTokenProviders();


            // Repo


            services.AddScoped<ICourseRepository, CourseRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<ILectureRepository, LectureRepository>();
            services.AddScoped<IModuleRepository, ModuleRepository>();
            services.AddScoped<IQuestionRepository, QuestionRepository>();
            services.AddScoped<ICourseRatingRepository, CourseRatingRepository>();

            //Unit Of Work
            //  services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddScoped<IRoadmapRepository, RoadmapRepository>();
            services.AddScoped<IUserInterestRepository,UserInterestRepository>();
            services.AddScoped<IGeneratedExamQuestionRepository, GeneratedExamQuestionRepository>();
            services.AddScoped<IRoadmapActivityLogRepository, RoadmapActivityLogRepository>();
            services.AddScoped<IExamHistoryRepository, ExamHistoryRepository>();
            services.AddScoped<IExamQuestionResultRepository, ExamQuestionResultRepository>();
            services.AddScoped<IExamPerformanceReportRepository, ExamPerformanceReportRepository>();
            services.AddScoped<IInstructorApplicationRepo, InstructorApplicationRepo>();
            services.AddScoped<IInstructorProfileRepo, InstructorProfileRepo>();
            services.AddScoped<IInstructorWalletRepo, InstructorWalletRepo>();
            services.AddScoped<IWithdrawalRequestRepo, WithdrawalRequestRepo>();
            services.AddScoped<IInstructorPaymentMethodRepo, InstructorPaymentMethodRepo>();



            //Unit Of Work
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IEnrollmentRepo, EnrollmentRepo>();
            services.AddScoped<ICourseCertificatesRepository, CourseCertificatesRepository>();

            services.AddScoped<IGenericRepo<StudentCart>>(sp =>
                new GenericRepo<StudentCart>(sp.GetRequiredService<AppDbContext>()));
            services.AddScoped<IGenericRepo<StudentWishlist>>(sp =>
                new GenericRepo<StudentWishlist>(sp.GetRequiredService<AppDbContext>()));
            services.AddScoped<IGenericRepo<StudentProfile>>(sp =>
                new GenericRepo<StudentProfile>(sp.GetRequiredService<AppDbContext>()));
            services.AddScoped<IGenericRepo<ChatMessage>>(sp =>
                new GenericRepo<ChatMessage>(sp.GetRequiredService<AppDbContext>()));
            services.AddScoped<IGenericRepo<Tag>>(sp =>
                new GenericRepo<Tag>(sp.GetRequiredService<AppDbContext>()));
            services.AddScoped<IGenericRepo<CourseTag>>(sp =>
                new GenericRepo<CourseTag>(sp.GetRequiredService<AppDbContext>()));
            services.AddScoped<IGenericRepo<CoursePrerequisite>>(sp =>
                new GenericRepo<CoursePrerequisite>(sp.GetRequiredService<AppDbContext>()));
            services.AddScoped<IGenericRepo<CourseOutcome>>(sp =>
                new GenericRepo<CourseOutcome>(sp.GetRequiredService<AppDbContext>()));
            services.AddScoped<IGenericRepo<StudentLessonProgress>>(sp =>
                new GenericRepo<StudentLessonProgress>(sp.GetRequiredService<AppDbContext>()));
            services.AddScoped<IGenericRepo<StudentCourseProgress>>(sp =>
                new GenericRepo<StudentCourseProgress>(sp.GetRequiredService<AppDbContext>()));
            services.AddScoped<IRoadmapPhaseExamRepository, RoadmapPhaseExamRepository>();
            services.AddScoped<IRoadmapCertificateRepository, RoadmapCertificateRepository>();

            services.AddScoped<IGenericRepo<AiSource>>(sp =>
                new GenericRepo<AiSource>(sp.GetRequiredService<AppDbContext>()));

        }
    }
}