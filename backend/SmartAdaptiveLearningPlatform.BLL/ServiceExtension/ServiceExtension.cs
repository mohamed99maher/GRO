using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Polly;
using Polly.Extensions.Http;
using SmartAdaptiveLearningPlatform.DAL;
using System.Text;


namespace SmartAdaptiveLearningPlatform.BLL
{
    public static class ServiceExtension
    {
        public static void AddBLLExtension(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.Configure<JwtSettings>(
                configuration.GetSection("Jwt"));

            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IUserService, UserService>();

            services.AddValidatorsFromAssemblyContaining<RegisterValidator>();

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme =
                    JwtBearerDefaults.AuthenticationScheme;

                options.DefaultChallengeScheme =
                    JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters =
                    new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,

                        ValidIssuer =
                            configuration["Jwt:Issuer"],

                        ValidAudience =
                            configuration["Jwt:Audience"],

                        IssuerSigningKey =
                            new SymmetricSecurityKey(
                                Encoding.UTF8.GetBytes(
                                    configuration["Jwt:SecretKey"]!))
                    };
            });
            services.Configure<FrontendSettings>(configuration.GetSection("Frontend"));
            services.Configure<GoogleAuthSettings>(configuration.GetSection("GoogleAuth"));
            services.AddScoped<IGoogleAuthService, GoogleAuthService>();
            services.AddScoped<ITokenService, TokenService>();


            services.AddScoped<IEmailService, EmailService>();

            services.Configure<SmtpSettings>(
                configuration.GetSection("Smtp"));


            // Cloudinary Settings & Service
            services.Configure<CloudinarySettings>(configuration.GetSection("Cloudinary"));
            services.Configure<GeminiSettings>(configuration.GetSection("Gemini"));
            services.AddScoped<ICloudinaryService, CloudinaryService>();

            services.AddAuthorization(options =>
            {
                options.AddPolicy(Policies.Admin, policy =>
                    policy.RequireRole(Roles.Admin));

                options.AddPolicy(Policies.Instructor, policy =>
                    policy.RequireRole(Roles.Instructor, Roles.Admin));

                options.AddPolicy(Policies.Student, policy =>
                    policy.RequireRole(Roles.Student, Roles.Instructor, Roles.Admin));

            });
            //verification token lifespan
            services.Configure<DataProtectionTokenProviderOptions>(options =>
            {
                options.TokenLifespan = TimeSpan.FromHours(1);
            });

            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<ICourseService, CourseService>();
            services.AddScoped<IFileService, FileService>();
            services.AddScoped<IModuleService, ModuleService>();
            services.AddScoped<ILectureService, LectureService>();
            services.AddHttpContextAccessor();
            var retryPolicy = HttpPolicyExtensions
                .HandleTransientHttpError()
                .OrResult(msg => msg.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
                .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(4, retryAttempt)));

            services.AddHttpClient<IAiCourseIntegrationService, AiCourseIntegrationService>()
                .AddPolicyHandler(retryPolicy);
            services.AddHttpClient<IAIEngineService, AIEngineService>()
                .AddPolicyHandler(retryPolicy);
            services.AddValidatorsFromAssembly(typeof(ServiceExtension).Assembly);
            
            services.AddScoped<IPerformanceService, PerformanceService>();
            services.AddScoped<IExamService, ExamService>();
            services.AddScoped<IRoadmapService, RoadmapService>();
            services.AddScoped<IRoadmapCertificateService, RoadmapCertificateService>();

            services.AddScoped<IEnrollmentService, EnrollmentService>();
            services.AddScoped<IEmbeddingService, EmbeddingService>();
            services.AddScoped<IPineconeService, PineconeService>();
            services.AddScoped<IChatService, ChatService>();
            services.AddHttpClient<IEmbeddingService, EmbeddingService>();
            services.AddHttpClient<IChatService, ChatService>();
            services.AddHttpClient<IRoadmapService, RoadmapService>()
                .AddPolicyHandler(retryPolicy);
            services.AddHttpClient<IRoadmapExamService, RoadmapExamService>()
                .AddPolicyHandler(retryPolicy);
            services.AddScoped<ICertificateService, CertificateService>();
            services.AddScoped<IStudentProgressService, StudentProgressService>();
            Stripe.StripeConfiguration.ApiKey = configuration["Stripe:SecretKey"];

            services.AddScoped<IWishlistService, WishlistService>();
            services.AddScoped<IInstructorApplicationService, InstructorApplicationService>();
            services.AddScoped<IInstructorProfileService, InstructorProfileService>();
            services.AddScoped<IWalletService, WalletService>();
            services.AddScoped<IInstructorDashboardService, InstructorDashboardService>();
            //services.AddScoped<IInstructorPaymentMethod, InstructorPaymentMethod>();

            services.AddScoped<IDashboardService, DashboardService>();
            services.AddScoped<IActivityService, ActivityService>();
            services.AddScoped<IAiSourceService, AiSourceService>();
            services.AddScoped<IAdminUserService, AdminUserService>();

            services.AddValidatorsFromAssembly(typeof(ServiceExtension).Assembly);

            //services.AddHttpClient<IInstructorApplicationService, InstructorApplicationService>(client =>
            //{
            //    client.BaseAddress = new Uri("https://groiti.app.n8n.cloud/webhook/screen-cv");
            //});

            services.AddHttpClient<IInstructorScreeningJobService, InstructorScreeningJobService>(client =>
            {
                client.BaseAddress = new Uri("https://groiti.app.n8n.cloud/webhook/screen-cv");
            });
        }
    }
}