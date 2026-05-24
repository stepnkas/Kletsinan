using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kletsinan.Migrations
{
    /// <inheritdoc />
    public partial class FixDiagnosis : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Diagnosis_MedicalRecord_MedicalRecordId",
                table: "Diagnosis");

            migrationBuilder.DropIndex(
                name: "IX_Diagnosis_MedicalRecordId",
                table: "Diagnosis");

            migrationBuilder.DropColumn(
                name: "MedicalRecordId",
                table: "Diagnosis");

            migrationBuilder.AddColumn<int>(
                name: "Level",
                table: "Diagnosis",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ParentCode",
                table: "Diagnosis",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "MedicalRecordDiagnosis",
                columns: table => new
                {
                    MedicalRecordId = table.Column<long>(type: "bigint", nullable: false),
                    DiagnosisId = table.Column<long>(type: "bigint", nullable: false),
                    Id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedicalRecordDiagnosis", x => new { x.MedicalRecordId, x.DiagnosisId });
                    table.ForeignKey(
                        name: "FK_MedicalRecordDiagnosis_Diagnosis_DiagnosisId",
                        column: x => x.DiagnosisId,
                        principalTable: "Diagnosis",
                        principalColumn: "DiagnosisId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MedicalRecordDiagnosis_MedicalRecord_MedicalRecordId",
                        column: x => x.MedicalRecordId,
                        principalTable: "MedicalRecord",
                        principalColumn: "MedicalRecordId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MedicalRecordDiagnosis_DiagnosisId",
                table: "MedicalRecordDiagnosis",
                column: "DiagnosisId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MedicalRecordDiagnosis");

            migrationBuilder.DropColumn(
                name: "Level",
                table: "Diagnosis");

            migrationBuilder.DropColumn(
                name: "ParentCode",
                table: "Diagnosis");

            migrationBuilder.AddColumn<long>(
                name: "MedicalRecordId",
                table: "Diagnosis",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_Diagnosis_MedicalRecordId",
                table: "Diagnosis",
                column: "MedicalRecordId");

            migrationBuilder.AddForeignKey(
                name: "FK_Diagnosis_MedicalRecord_MedicalRecordId",
                table: "Diagnosis",
                column: "MedicalRecordId",
                principalTable: "MedicalRecord",
                principalColumn: "MedicalRecordId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
