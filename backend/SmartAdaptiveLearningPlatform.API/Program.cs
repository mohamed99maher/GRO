using Hangfire;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using SmartAdaptiveLearningPlatform.BLL;
using SmartAdaptiveLearningPlatform.DAL;
using static System.Net.WebRequestMethods;
namespace SmartAdaptiveLearningPlatform.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Configuration
                .AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true)
                .AddUserSecrets<Program>();

            builder.Services.AddDALExtension(builder.Configuration);
            builder.Services.AddBLLExtension(builder.Configuration);
            //builder.Services.AddBLLServices(builder.Configuration);

            builder.Services.AddControllers();

            var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
                ?? new[] { "http://localhost:4200" , "https://gro-admin-dashboard.vercel.app" , "https://gro-smart-adaptive-learning-platfor.vercel.app" };
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowFrontend", policy =>
                {
                    policy.WithOrigins(allowedOrigins)
                          .AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowCredentials();
                });
            });

            builder.Services.Configure<ApiBehaviorOptions>(options =>
            {
                options.SuppressModelStateInvalidFilter = true;
            });
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

            //builder.Services.AddBLLExtension();

            builder.Services.AddOpenApi();

            // 1. Register Hangfire services and configure storage
            builder.Services.AddHangfire(configuration => configuration
                .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                .UseSimpleAssemblyNameTypeSerializer()
                .UseRecommendedSerializerSettings()
                .UseSqlServerStorage(builder.Configuration.GetConnectionString("SmartAdaptiveLearningPlatform"))); // Uses the configured ConnectionString name

            // 2. Start Hangfire Server in the background
            builder.Services.AddHangfireServer();

            var app = builder.Build();
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                await db.Database.MigrateAsync();

                var roleService =
                    scope.ServiceProvider
                         .GetRequiredService<RoleManager<IdentityRole>>();

                await RoleSeeder.SeedRolesAsync(roleService);
            }
            // Configure the HTTP request pipeline.
            app.MapOpenApi();
            app.MapScalarApiReference();

            app.UseStaticFiles();

            app.UseHangfireDashboard();


            app.UseCors("AllowFrontend");

            app.UseForwardedHeaders(new ForwardedHeadersOptions
            {
                ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
            });

            if (!app.Environment.IsProduction())
            {
                app.UseHttpsRedirection();
            }

            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}