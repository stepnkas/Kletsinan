using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kletsinan.Migrations
{
    /// <inheritdoc />
    public partial class FixFKPatientAndLabTest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "PatientId",
                table: "LabTests",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_LabTests_PatientId",
                table: "LabTests",
                column: "PatientId");

            migrationBuilder.AddForeignKey(
                name: "FK_LabTests_Patients_PatientId",
                table: "LabTests",
                column: "PatientId",
                principalTable: "Patients",
                principalColumn: "PatientsId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LabTests_Patients_PatientId",
                table: "LabTests");

            migrationBuilder.DropIndex(
                name: "IX_LabTests_PatientId",
                table: "LabTests");

            migrationBuilder.DropColumn(
                name: "PatientId",
                table: "LabTests");
        }
    }
}
