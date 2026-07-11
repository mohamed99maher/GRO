using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartAdaptiveLearningPlatform.DAL.Migrations
{
    /// <inheritdoc />
    public partial class certifcate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RoadmapCertificate",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoadmapId = table.Column<int>(type: "int", nullable: false),
                    CertificateCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CertificateUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IssuedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoadmapCertificate", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RoadmapCertificate_AspNetUsers_StudentId",
                        column: x => x.StudentId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RoadmapCertificate_StudentRoadmaps_RoadmapId",
                        column: x => x.RoadmapId,
                        principalTable: "StudentRoadmaps",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "RoadmapPhaseExam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoadmapId = table.Column<int>(type: "int", nullable: false),
                    PhaseNumber = table.Column<int>(type: "int", nullable: false),
                    ExamType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    BatchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CourseId = table.Column<int>(type: "int", nullable: true),
                    TopicKeywordsJson = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    IsPassed = table.Column<bool>(type: "bit", nullable: false),
                    Score = table.Column<double>(type: "float", nullable: true),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoadmapPhaseExam", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RoadmapPhaseExam_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RoadmapPhaseExam_StudentRoadmaps_RoadmapId",
                        column: x => x.RoadmapId,
                        principalTable: "StudentRoadmaps",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_RoadmapCertificate_CertificateCode",
                table: "RoadmapCertificate",
                column: "CertificateCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RoadmapCertificate_RoadmapId",
                table: "RoadmapCertificate",
                column: "RoadmapId");

            migrationBuilder.CreateIndex(
                name: "IX_RoadmapCertificate_StudentId_RoadmapId",
                table: "RoadmapCertificate",
                columns: new[] { "StudentId", "RoadmapId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RoadmapPhaseExam_CourseId",
                table: "RoadmapPhaseExam",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_RoadmapPhaseExam_RoadmapId",
                table: "RoadmapPhaseExam",
                column: "RoadmapId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RoadmapCertificate");

            migrationBuilder.DropTable(
                name: "RoadmapPhaseExam");
        }
    }
}
