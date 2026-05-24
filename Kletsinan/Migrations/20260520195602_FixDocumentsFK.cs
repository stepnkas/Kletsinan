using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kletsinan.Migrations
{
    /// <inheritdoc />
    public partial class FixDocumentsFK : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Documents_MedCardId",
                table: "Documents");

            migrationBuilder.CreateIndex(
                name: "IX_Documents_MedCardId",
                table: "Documents",
                column: "MedCardId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Documents_MedCardId",
                table: "Documents");

            migrationBuilder.CreateIndex(
                name: "IX_Documents_MedCardId",
                table: "Documents",
                column: "MedCardId",
                unique: true,
                filter: "[MedCardId] IS NOT NULL");
        }
    }
}
