using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kletsinan.Migrations
{
    /// <inheritdoc />
    public partial class FixScheduleDoctor2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ScheduleDoctor_DoctorId",
                table: "ScheduleDoctor");

            migrationBuilder.DropIndex(
                name: "IX_ScheduleDoctor_DoctorId_DayOfWeek",
                table: "ScheduleDoctor");

            migrationBuilder.CreateIndex(
                name: "IX_ScheduleDoctor_DoctorId",
                table: "ScheduleDoctor",
                column: "DoctorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ScheduleDoctor_DoctorId",
                table: "ScheduleDoctor");

            migrationBuilder.CreateIndex(
                name: "IX_ScheduleDoctor_DoctorId",
                table: "ScheduleDoctor",
                column: "DoctorId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ScheduleDoctor_DoctorId_DayOfWeek",
                table: "ScheduleDoctor",
                columns: new[] { "DoctorId", "DayOfWeek" },
                unique: true);
        }
    }
}
