using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kletsinan.Migrations
{
    /// <inheritdoc />
    public partial class FixTestResults : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "MedicalRecordId",
                table: "TestResults",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TestResults_MedicalRecordId",
                table: "TestResults",
                column: "MedicalRecordId");

            migrationBuilder.AddForeignKey(
                name: "FK_TestResults_MedicalRecord_MedicalRecordId",
                table: "TestResults",
                column: "MedicalRecordId",
                principalTable: "MedicalRecord",
                principalColumn: "MedicalRecordId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TestResults_MedicalRecord_MedicalRecordId",
                table: "TestResults");

            migrationBuilder.DropIndex(
                name: "IX_TestResults_MedicalRecordId",
                table: "TestResults");

            migrationBuilder.DropColumn(
                name: "MedicalRecordId",
                table: "TestResults");
        }
    }
}
