using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kletsinan.Migrations
{
    /// <inheritdoc />
    public partial class AddTemplateDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Anamnesis",
                table: "MedicalRecord");

            migrationBuilder.DropColumn(
                name: "ObjectiveStatus",
                table: "MedicalRecord");

            migrationBuilder.DropColumn(
                name: "Recommendations",
                table: "MedicalRecord");

            migrationBuilder.DropColumn(
                name: "Treatment",
                table: "MedicalRecord");

            migrationBuilder.CreateTable(
                name: "MedicalTemplates",
                columns: table => new
                {
                    MedTempId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Shortcut = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedicalTemplates", x => x.MedTempId);
                });

            migrationBuilder.CreateTable(
                name: "MedicalRecordDetails",
                columns: table => new
                {
                    MedRecDetId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TemplateId = table.Column<long>(type: "bigint", nullable: true),
                    MedicalRecordId = table.Column<long>(type: "bigint", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedicalRecordDetails", x => x.MedRecDetId);
                    table.ForeignKey(
                        name: "FK_MedicalRecordDetails_MedicalRecord_MedicalRecordId",
                        column: x => x.MedicalRecordId,
                        principalTable: "MedicalRecord",
                        principalColumn: "MedicalRecordId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MedicalRecordDetails_MedicalTemplates_TemplateId",
                        column: x => x.TemplateId,
                        principalTable: "MedicalTemplates",
                        principalColumn: "MedTempId");
                });

            migrationBuilder.CreateTable(
                name: "MedicalTemplateItems",
                columns: table => new
                {
                    MedTempItemId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MedicalTemplateId = table.Column<long>(type: "bigint", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedicalTemplateItems", x => x.MedTempItemId);
                    table.ForeignKey(
                        name: "FK_MedicalTemplateItems_MedicalTemplates_MedicalTemplateId",
                        column: x => x.MedicalTemplateId,
                        principalTable: "MedicalTemplates",
                        principalColumn: "MedTempId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MedicalRecordDetails_MedicalRecordId_Type",
                table: "MedicalRecordDetails",
                columns: new[] { "MedicalRecordId", "Type" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MedicalRecordDetails_TemplateId",
                table: "MedicalRecordDetails",
                column: "TemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalTemplateItems_MedicalTemplateId",
                table: "MedicalTemplateItems",
                column: "MedicalTemplateId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MedicalRecordDetails");

            migrationBuilder.DropTable(
                name: "MedicalTemplateItems");

            migrationBuilder.DropTable(
                name: "MedicalTemplates");

            migrationBuilder.AddColumn<string>(
                name: "Anamnesis",
                table: "MedicalRecord",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ObjectiveStatus",
                table: "MedicalRecord",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Recommendations",
                table: "MedicalRecord",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Treatment",
                table: "MedicalRecord",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
