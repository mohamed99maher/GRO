using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartAdaptiveLearningPlatform.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddCouponCodeColumnsInCoursesTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CouponCode",
                table: "Courses",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Discount",
                table: "Courses",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MaxUses",
                table: "Courses",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CouponCode",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "Discount",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "MaxUses",
                table: "Courses");
        }
    }
}
