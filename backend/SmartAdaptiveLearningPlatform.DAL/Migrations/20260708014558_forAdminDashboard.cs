using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartAdaptiveLearningPlatform.DAL.Migrations
{
    /// <inheritdoc />
    public partial class forAdminDashboard : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_StudentCourseProgresses_StudentId",
                table: "StudentCourseProgresses",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_CourseCertificates_StudentId",
                table: "CourseCertificates",
                column: "StudentId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_StudentCourseProgresses_StudentId",
                table: "StudentCourseProgresses");

            migrationBuilder.DropIndex(
                name: "IX_CourseCertificates_StudentId",
                table: "CourseCertificates");
        }
    }
}
